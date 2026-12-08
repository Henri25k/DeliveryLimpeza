using DeliveryLimpeza.Core;
using DeliveryLimpeza.Web;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddSingleton<DeliveryStore>();
var app = builder.Build();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();
app.MapGet("/api/dashboard", async (DeliveryStore store) => Results.Ok(await store.ReadAsync()));
app.MapPost("/api/products", async (Product product, DeliveryStore store) =>
    string.IsNullOrWhiteSpace(product.Name) || product.Price < 0 || product.Stock < 0
        ? Results.BadRequest(new { error = "Informe nome, preço válido e estoque não negativo." })
        : Results.Ok(await store.AddProductAsync(product)));
app.MapPost("/api/customers", async (Customer customer, DeliveryStore store) =>
    string.IsNullOrWhiteSpace(customer.Name) || string.IsNullOrWhiteSpace(customer.Phone)
        ? Results.BadRequest(new { error = "Nome e telefone do cliente são obrigatórios." })
        : Results.Ok(await store.AddCustomerAsync(customer)));
app.MapPost("/api/promotions", async (Promotion promotion, DeliveryStore store) =>
    string.IsNullOrWhiteSpace(promotion.Name) || promotion.DiscountPercent is <= 0 or > 100 || promotion.EndsAt < promotion.StartsAt
        ? Results.BadRequest(new { error = "Confira nome, desconto entre 1 e 100% e período da promoção." })
        : Results.Ok(await store.AddPromotionAsync(promotion)));
app.MapPost("/api/routes", async (SalesRoute route, DeliveryStore store) =>
    string.IsNullOrWhiteSpace(route.Name) || string.IsNullOrWhiteSpace(route.SellerName) || route.Stops.Count == 0
        ? Results.BadRequest(new { error = "Informe rota, vendedor e ao menos uma parada." })
        : Results.Ok(await store.AddRouteAsync(route)));
app.MapPost("/api/orders", async (CreateOrderRequest request, DeliveryStore store) =>
{
    var result = await store.AddOrderAsync(request);
    return result.Error is null ? Results.Ok(result.Order) : Results.BadRequest(new { error = result.Error });
});
app.MapPatch("/api/orders/{id:guid}/status", async (Guid id, ChangeOrderStatusRequest request, DeliveryStore store) =>
{
    var result = await store.ChangeStatusAsync(id, request.Status);
    return result.Error is null ? Results.Ok(result.Order) : Results.BadRequest(new { error = result.Error });
});
app.Run();

public partial class Program { }
