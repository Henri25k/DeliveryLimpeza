using DeliveryLimpeza.Core;
using Xunit;

namespace DeliveryLimpeza.Tests;
public class OrderRulesTests
{
    [Theory]
    [InlineData(149.99, 8.90)]
    [InlineData(150, 0)]
    [InlineData(260, 0)]
    public void DeliveryFeeUsesThreshold(decimal subtotal, decimal expected) => Assert.Equal(expected, OrderRules.CalculateDeliveryFee(subtotal));

    [Fact]
    public void OrderRequiresClientAndProduct()
    {
        Assert.NotNull(OrderRules.ValidateNewOrder("", "11999990000", "Rua A", [new(Guid.NewGuid(),"Detergente",4,1)]));
        Assert.NotNull(OrderRules.ValidateNewOrder("Ana", "11999990000", "Rua A", []));
    }

    [Fact]
    public void OrderRejectsNonPositiveQuantity() =>
        Assert.NotNull(OrderRules.ValidateNewOrder("Ana","11999990000","Rua A",[new(Guid.NewGuid(),"Detergente",4,0)]));

    [Theory]
    [InlineData(OrderStatus.AwaitingConfirmation,OrderStatus.Confirmed,true)]
    [InlineData(OrderStatus.Confirmed,OrderStatus.Preparing,true)]
    [InlineData(OrderStatus.Preparing,OrderStatus.OutForDelivery,true)]
    [InlineData(OrderStatus.OutForDelivery,OrderStatus.Delivered,true)]
    [InlineData(OrderStatus.Delivered,OrderStatus.Preparing,false)]
    [InlineData(OrderStatus.Cancelled,OrderStatus.Confirmed,false)]
    public void StatusTransitionsFollowWorkflow(OrderStatus current,OrderStatus next,bool allowed) =>
        Assert.Equal(allowed,OrderRules.CanTransition(current,next));

    [Fact]
    public void PromotionDiscountRoundsToCents() => Assert.Equal(9m,OrderRules.DiscountedPrice(10m,10m));
}
