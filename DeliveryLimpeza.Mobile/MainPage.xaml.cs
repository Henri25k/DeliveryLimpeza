using DeliveryLimpeza.Core;
using System.Text.Json;

namespace DeliveryLimpeza.Mobile;

public partial class MainPage : ContentPage
{
    private readonly List<Product> _products =
    [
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
    ];
    private readonly Dictionary<Guid,int> _cart = [];
    private readonly VerticalStackLayout _root = new() { Padding=20, Spacing=14 };
    private readonly Entry _name = new() { Placeholder="Nome do cliente" };
    private readonly Entry _phone = new() { Placeholder="Telefone", Keyboard=Keyboard.Telephone };
    private readonly Entry _address = new() { Placeholder="Endereço para entrega" };
    private readonly Label _cartInfo = new() { Text="Seu carrinho está vazio.", TextColor=Color.FromArgb("#557067") };
    private readonly Label _notice = new() { TextColor=Color.FromArgb("#157553") };
    private readonly List<Customer> _customers = [];
    private readonly List<OrderDraft> _drafts = [];

    public MainPage()
    {
        InitializeComponent();
        try
        {
            _customers.AddRange(JsonSerializer.Deserialize<List<Customer>>(Preferences.Default.Get("delivery-customers", "[]")) ?? []);
            _drafts.AddRange(JsonSerializer.Deserialize<List<OrderDraft>>(Preferences.Default.Get("delivery-orders", "[]")) ?? []);
        }
        catch (JsonException) { }
        Title = "DeliveryLimpeza · Vendedor";
        BackgroundColor = Color.FromArgb("#F4F7F5");
        Content = new ScrollView { Content = _root };
        BuildOrdersPage();
    }

    private void BuildOrdersPage()
    {
        _root.Clear();
        _root.Add(Header("Pedidos"));
        _root.Add(NavigationMenu());
        _root.Add(new Label { Text="NOVO PEDIDO", FontSize=12, FontAttributes=FontAttributes.Bold, TextColor=Color.FromArgb("#18745A") });
        _root.Add(_name); _root.Add(_phone); _root.Add(_address);
        _root.Add(new Label { Text="CATÁLOGO · 12 PRODUTOS", FontSize=12, FontAttributes=FontAttributes.Bold, TextColor=Color.FromArgb("#18745A") });
        foreach (var product in _products)
        {
            var row = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }, Padding=10 };
            row.Add(new VerticalStackLayout
            {
                Spacing=2,
                Children =
                {
                    new Label { Text=product.Name, FontAttributes=FontAttributes.Bold, TextColor=Color.FromArgb("#18312B") },
                    new Label { Text=product.Category+" · "+product.Stock+" em estoque · "+product.Price.ToString("C"), FontSize=12, TextColor=Color.FromArgb("#71817B") }
                }
            },0,0);
            var add = ActionButton("+");
            add.Clicked += (_,_) => { _cart[product.Id]=_cart.GetValueOrDefault(product.Id)+1; UpdateCart(); };
            row.Add(add,1,0);
            _root.Add(row);
        }
        _root.Add(_cartInfo);
        _root.Add(ActionButton("Registrar pedido neste aparelho", SubmitOrder));
        _root.Add(_notice);
    }

    private void BuildCustomersPage()
    {
        _root.Clear();
        _root.Add(Header("Clientes"));
        _root.Add(NavigationMenu());
        var name = new Entry { Placeholder="Nome do cliente" };
        var phone = new Entry { Placeholder="Telefone", Keyboard=Keyboard.Telephone };
        var address = new Entry { Placeholder="Endereço" };
        var neighborhood = new Entry { Placeholder="Bairro" };
        var city = new Entry { Placeholder="Cidade" };
        _root.Add(new Label { Text="CADASTRO DE CLIENTE", FontSize=12, FontAttributes=FontAttributes.Bold, TextColor=Color.FromArgb("#18745A") });
        _root.Add(name); _root.Add(phone); _root.Add(address); _root.Add(neighborhood); _root.Add(city);
        _root.Add(ActionButton("Salvar cliente neste aparelho", (_,_) =>
        {
            if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(phone.Text))
            { _notice.Text="Informe nome e telefone."; return; }
            var customer = new Customer { Name=name.Text.Trim(), Phone=phone.Text.Trim(), Address=address.Text?.Trim()??"", Neighborhood=neighborhood.Text?.Trim()??"", City=city.Text?.Trim()??"" };
            _customers.Add(customer);
            Preferences.Default.Set("delivery-customers", JsonSerializer.Serialize(_customers));
            _notice.Text="Cliente salvo localmente. Toque para usar no pedido.";
            _root.Add(ActionButton(customer.Name+" · usar no pedido", (_,_) =>
            {
                _name.Text=customer.Name; _phone.Text=customer.Phone; _address.Text=customer.Address;
                BuildOrdersPage();
            }));
        }));
        _root.Add(_notice);
        foreach (var customer in _customers)
        {
            var card = new VerticalStackLayout { Spacing=4, Padding=12, BackgroundColor=Colors.White };
            card.Add(new Label { Text=customer.Name+" · "+customer.Phone+" · "+customer.Address, TextColor=Color.FromArgb("#18312B") });
            card.Add(ActionButton("Usar no pedido", (_,_) =>
            {
                _name.Text=customer.Name; _phone.Text=customer.Phone; _address.Text=customer.Address;
                BuildOrdersPage();
            }));
            _root.Add(card);
        }
    }

    private void BuildRoutePage()
    {
        _root.Clear();
        _root.Add(Header("Minha rota"));
        _root.Add(NavigationMenu());
        _root.Add(new Label { Text="ROTA DO DIA · DEMONSTRAÇÃO", FontSize=12, FontAttributes=FontAttributes.Bold, TextColor=Color.FromArgb("#18745A") });
        _root.Add(new Label { Text="Rota Centro · Vendedor Exemplo · Hoje", FontSize=17, FontAttributes=FontAttributes.Bold });
        _root.Add(new Label { Text="Paradas em ordem manual. A integração de rotas do painel requer a API publicada com HTTPS.", TextColor=Color.FromArgb("#71817B") });
        var stops = new[] { "1. Mercado Bom Dia · Av. Brasil, 120", "2. Cliente Exemplo · Rua das Flores, 50", "3. Visita livre · adicionar pedido durante a rota" };
        foreach (var stop in stops) _root.Add(new Label { Text=stop, Padding=14, BackgroundColor=Colors.White, TextColor=Color.FromArgb("#18312B") });
        _root.Add(ActionButton("Abrir pedidos", (_,_)=>BuildOrdersPage()));
    }

    private void BuildHistoryPage()
    {
        _root.Clear();
        _root.Add(Header("Meus pedidos"));
        _root.Add(NavigationMenu());
        _root.Add(new Label { Text="Pedidos registrados neste aparelho", TextColor=Color.FromArgb("#71817B") });
        foreach (var order in _drafts)
            _root.Add(new Label { Text=order.CustomerName+" · "+order.ItemCount+" itens · "+order.Total.ToString("C"), Padding=12, BackgroundColor=Colors.White });
        if (_drafts.Count==0) _root.Add(new Label { Text="Ainda não há pedidos registrados.", TextColor=Color.FromArgb("#71817B") });
    }

    private View NavigationMenu()
    {
        var nav = new Grid { ColumnDefinitions={new ColumnDefinition(GridLength.Star),new ColumnDefinition(GridLength.Star),new ColumnDefinition(GridLength.Star),new ColumnDefinition(GridLength.Star)}, ColumnSpacing=6 };
        var pages = new Action[] { BuildOrdersPage, BuildCustomersPage, BuildRoutePage, BuildHistoryPage };
        var labels = new[] { "Pedido", "Clientes", "Rota", "Histórico" };
        for (var i=0;i<labels.Length;i++)
        {
            var index=i;
            var button=ActionButton(labels[i]);
            button.FontSize=11;
            button.Clicked+=(_,_)=>pages[index]();
            nav.Add(button,index,0);
        }
        return nav;
    }

    private void SubmitOrder(object? sender, EventArgs e)
    {
        var lines=_cart.Select(entry =>
        {
            var p=_products.First(item=>item.Id==entry.Key);
            return new OrderLine(p.Id,p.Name,p.Price,entry.Value);
        }).ToList();
        var error=OrderRules.ValidateNewOrder(_name.Text,_phone.Text,_address.Text,lines);
        if (error is not null) { _notice.Text=error; return; }
        var subtotal=lines.Sum(item=>item.Total);
        var fee=OrderRules.CalculateDeliveryFee(subtotal);
        var total=subtotal+fee;
        _drafts.Insert(0,new OrderDraft(_name.Text!,lines.Sum(item=>item.Quantity),total));
        Preferences.Default.Set("delivery-orders",JsonSerializer.Serialize(_drafts));
        _cart.Clear();
        _notice.Text="Pedido registrado localmente. Total "+total.ToString("C")+" (entrega "+fee.ToString("C")+").";
        UpdateCart();
    }

    private void UpdateCart()
    {
        var count=_cart.Values.Sum();
        var subtotal=_cart.Sum(line=>_products.First(p=>p.Id==line.Key).Price*line.Value);
        var fee=OrderRules.CalculateDeliveryFee(subtotal);
        _cartInfo.Text=count==0?"Seu carrinho está vazio.":"Carrinho: "+count+" item(ns) · Produtos "+subtotal.ToString("C")+" · entrega "+fee.ToString("C")+" · total "+(subtotal+fee).ToString("C");
    }

    private Label Header(string title) => new() { Text=title, FontSize=26, FontAttributes=FontAttributes.Bold, TextColor=Color.FromArgb("#18312B") };
    private Button ActionButton(string text, EventHandler? handler=null)
    {
        var button=new Button { Text=text, BackgroundColor=Color.FromArgb("#18745A"), TextColor=Colors.White, CornerRadius=9, Padding=new Thickness(14,9), FontAttributes=FontAttributes.Bold };
        if (handler is not null) button.Clicked+=handler;
        return button;
    }
    private sealed record OrderDraft(string CustomerName,int ItemCount,decimal Total);
}



