using DeliveryLimpeza.Core;
using System.Text.Json;

namespace DeliveryLimpeza.Web;

public sealed class DeliveryStore
{
    private readonly string _file;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private State _state;

    public DeliveryStore(IWebHostEnvironment environment)
    {
        var directory = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(directory);
        _file = Path.Combine(directory, "delivery.json");
        _state = File.Exists(_file) ? JsonSerializer.Deserialize<State>(File.ReadAllText(_file)) ?? Seed() : Seed();
    }

    public async Task<Dashboard> ReadAsync()
    {
        await _gate.WaitAsync();
        try { return new(_state.Products.ToArray(), _state.Orders.ToArray(), _state.Customers.ToArray(), _state.Promotions.ToArray(), _state.Routes.ToArray()); }
        finally { _gate.Release(); }
    }

    public async Task<Product> AddProductAsync(Product item)
    {
        await _gate.WaitAsync();
        try { item.Id = Guid.NewGuid(); _state.Products.Add(item); await SaveAsync(); return item; }
        finally { _gate.Release(); }
    }

    public async Task<Customer> AddCustomerAsync(Customer customer)
    {
        await _gate.WaitAsync();
        try { customer.Id = Guid.NewGuid(); _state.Customers.Add(customer); await SaveAsync(); return customer; }
        finally { _gate.Release(); }
    }

    public async Task<Promotion> AddPromotionAsync(Promotion promotion)
    {
        await _gate.WaitAsync();
        try { promotion.Id = Guid.NewGuid(); _state.Promotions.Add(promotion); await SaveAsync(); return promotion; }
        finally { _gate.Release(); }
    }

    public async Task<SalesRoute> AddRouteAsync(SalesRoute route)
    {
        await _gate.WaitAsync();
        try
        {
            route.Id = Guid.NewGuid();
            route.Stops = route.Stops.OrderBy(stop => stop.Sequence).ToList();
            _state.Routes.Add(route);
            await SaveAsync();
            return route;
        }
        finally { _gate.Release(); }
    }

    public async Task<(CustomerOrder? Order, string? Error)> AddOrderAsync(CreateOrderRequest request)
    {
        await _gate.WaitAsync();
        try
        {
            var items = new List<OrderLine>();
            foreach (var line in request.Items ?? [])
            {
                var product = _state.Products.FirstOrDefault(item => item.Id == line.ProductId && item.Active);
                if (product is null) return (null, "Produto indisponível.");
                var requested = items.Where(item => item.ProductId == product.Id).Sum(item => item.Quantity) + line.Quantity;
                if (line.Quantity <= 0 || product.Stock < requested) return (null, $"Estoque insuficiente para {product.Name}.");
                items.Add(new(product.Id, product.Name, product.Price, line.Quantity));
            }
            var error = OrderRules.ValidateNewOrder(request.CustomerName, request.Phone, request.DeliveryAddress, items);
            if (error is not null) return (null, error);
            var subtotal = items.Sum(item => item.Total);
            var order = new CustomerOrder
            {
                CustomerName = request.CustomerName!.Trim(), Phone = request.Phone!.Trim(),
                DeliveryAddress = request.DeliveryAddress!.Trim(), Items = items,
                DeliveryFee = OrderRules.CalculateDeliveryFee(subtotal)
            };
            foreach (var line in items) _state.Products.First(item => item.Id == line.ProductId).Stock -= line.Quantity;
            _state.Orders.Insert(0, order);
            await SaveAsync();
            return (order, null);
        }
        finally { _gate.Release(); }
    }

    public async Task<(CustomerOrder? Order, string? Error)> ChangeStatusAsync(Guid id, OrderStatus status)
    {
        await _gate.WaitAsync();
        try
        {
            var order = _state.Orders.FirstOrDefault(item => item.Id == id);
            if (order is null) return (null, "Pedido não encontrado.");
            if (!OrderRules.CanTransition(order.Status, status)) return (null, "Mudança de status não permitida.");
            if (status == OrderStatus.Cancelled)
                foreach (var line in order.Items)
                {
                    var product = _state.Products.FirstOrDefault(item => item.Id == line.ProductId);
                    if (product is not null) product.Stock += line.Quantity;
                }
            order.Status = status;
            await SaveAsync();
            return (order, null);
        }
        finally { _gate.Release(); }
    }

    private async Task SaveAsync()
    {
        var temporary = _file + ".tmp";
        await using (var stream = File.Create(temporary)) await JsonSerializer.SerializeAsync(stream, _state);
        File.Move(temporary, _file, true);
    }

    private static State Seed()
    {
        var products = new List<Product>
        {
            new(){Name="Detergente neutro 500 ml",Category="Limpeza geral",Price=2.99m,Stock=48},
            new(){Name="Água sanitária 1 L",Category="Desinfetantes",Price=5.49m,Stock=32},
            new(){Name="Sabão em pó 1 kg",Category="Lavanderia",Price=14.90m,Stock=20},
            new(){Name="Amaciante concentrado 1 L",Category="Lavanderia",Price=18.90m,Stock=18},
            new(){Name="Desinfetante lavanda 2 L",Category="Desinfetantes",Price=9.90m,Stock=25},
            new(){Name="Limpador multiuso 500 ml",Category="Limpeza geral",Price=6.50m,Stock=30},
            new(){Name="Esponja dupla face (3 un.)",Category="Acessórios",Unit="pct",Price=4.50m,Stock=40},
            new(){Name="Pano de chão",Category="Acessórios",Price=8.90m,Stock=22},
            new(){Name="Saco de lixo 50 L (10 un.)",Category="Descartáveis",Unit="pct",Price=9.50m,Stock=25},
            new(){Name="Álcool 70% 1 L",Category="Desinfetantes",Price=11.90m,Stock=16},
            new(){Name="Luva de limpeza (par)",Category="Acessórios",Unit="par",Price=7.90m,Stock=15},
            new(){Name="Limpa-vidros 500 ml",Category="Limpeza geral",Price=7.50m,Stock=20}
        };
        var customers = new List<Customer>
        {
            new(){Name="Mercado Bom Dia",Phone="(45) 3333-1000",Address="Av. Brasil, 120",Neighborhood="Centro",City="Foz do Iguaçu",State="PR"},
            new(){Name="Ana Cliente Exemplo",Phone="(45) 99999-0000",Address="Rua das Flores, 50",Neighborhood="Centro",City="Foz do Iguaçu",State="PR"}
        };
        return new State
        {
            Products=products, Customers=customers,
            Promotions=[new(){Name="Semana da Limpeza",DiscountPercent=10,StartsAt=DateTime.Today,EndsAt=DateTime.Today.AddDays(7),ProductIds=products.Take(3).Select(p=>p.Id).ToList()}],
            Routes=[new(){Name="Rota Centro - demonstração",SellerName="Vendedor Exemplo",VisitDate=DateTime.Today,Stops=customers.Select((c,i)=>new RouteStop(c.Name,c.Address+", "+c.Neighborhood,i+1)).ToList()}]
        };
    }

    public sealed class State
    {
        public List<Product> Products { get; set; }=[];
        public List<CustomerOrder> Orders { get; set; }=[];
        public List<Customer> Customers { get; set; }=[];
        public List<Promotion> Promotions { get; set; }=[];
        public List<SalesRoute> Routes { get; set; }=[];
    }
}

public sealed record Dashboard(Product[] Products, CustomerOrder[] Orders, Customer[] Customers, Promotion[] Promotions, SalesRoute[] Routes);
public sealed class CreateOrderRequest { public string? CustomerName{get;set;} public string? Phone{get;set;} public string? DeliveryAddress{get;set;} public List<CreateOrderLine>? Items{get;set;} }
public sealed class CreateOrderLine { public Guid ProductId{get;set;} public int Quantity{get;set;} }
public sealed class ChangeOrderStatusRequest { public OrderStatus Status{get;set;} }


