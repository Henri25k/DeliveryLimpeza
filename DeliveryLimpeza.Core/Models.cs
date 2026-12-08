namespace DeliveryLimpeza.Core;

public enum OrderStatus { AwaitingConfirmation, Confirmed, Preparing, OutForDelivery, Delivered, Cancelled }

public sealed class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Unit { get; set; } = "un";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool Active { get; set; } = true;
}

public sealed class Customer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
    public string Neighborhood { get; set; } = "";
    public string City { get; set; } = "";
    public string State { get; set; } = "";
}

public sealed class Promotion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public decimal DiscountPercent { get; set; }
    public DateTime StartsAt { get; set; } = DateTime.Today;
    public DateTime EndsAt { get; set; } = DateTime.Today.AddDays(7);
    public List<Guid> ProductIds { get; set; } = [];
    public bool Active { get; set; } = true;
}

public sealed class SalesRoute
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string SellerName { get; set; } = "";
    public DateTime VisitDate { get; set; } = DateTime.Today;
    public List<RouteStop> Stops { get; set; } = [];
}
public sealed record RouteStop(string CustomerName, string Address, int Sequence);

public sealed record OrderLine(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity)
{
    public decimal Total => UnitPrice * Quantity;
}

public sealed class CustomerOrder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string CustomerName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string DeliveryAddress { get; set; } = "";
    public List<OrderLine> Items { get; set; } = [];
    public decimal DeliveryFee { get; set; }
    public decimal Total => Items.Sum(item => item.Total) + DeliveryFee;
    public OrderStatus Status { get; set; } = OrderStatus.AwaitingConfirmation;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public static class OrderRules
{
    public const decimal StandardDeliveryFee = 8.90m;
    public const decimal FreeDeliveryMinimum = 150m;
    public static decimal CalculateDeliveryFee(decimal subtotal) => subtotal >= FreeDeliveryMinimum ? 0m : StandardDeliveryFee;

    public static string? ValidateNewOrder(string? name, string? phone, string? address, IEnumerable<OrderLine>? items)
    {
        if (string.IsNullOrWhiteSpace(name)) return "Informe o nome do cliente.";
        if (string.IsNullOrWhiteSpace(phone)) return "Informe o telefone do cliente.";
        if (string.IsNullOrWhiteSpace(address)) return "Informe o endereço de entrega.";
        if (items is null || !items.Any()) return "Adicione pelo menos um produto.";
        if (items.Any(item => item.Quantity <= 0 || item.UnitPrice < 0))
            return "Quantidade deve ser positiva e preço não pode ser negativo.";
        return null;
    }

    public static bool CanTransition(OrderStatus current, OrderStatus next) => (current, next) switch
    {
        (OrderStatus.AwaitingConfirmation, OrderStatus.Confirmed or OrderStatus.Cancelled) => true,
        (OrderStatus.Confirmed, OrderStatus.Preparing or OrderStatus.Cancelled) => true,
        (OrderStatus.Preparing, OrderStatus.OutForDelivery or OrderStatus.Cancelled) => true,
        (OrderStatus.OutForDelivery, OrderStatus.Delivered) => true,
        _ => false
    };

    public static decimal DiscountedPrice(decimal price, decimal discountPercent) =>
        price < 0 || discountPercent is < 0 or > 100 ? throw new ArgumentOutOfRangeException() :
        decimal.Round(price * (100 - discountPercent) / 100, 2);
}
