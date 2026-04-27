using API.Entities;
using Bogus;
using Xunit.Abstractions;

namespace UnitTests.Entities;

public class OrderTest
{
    private readonly ITestOutputHelper _output;

    public OrderTest(ITestOutputHelper output)
    {
        _output = output;
    }

    public static IEnumerable<object[]> Get(int count)
    {
        var faker  = new Faker<Coupon>()
            .CustomInstantiator(f => new Coupon(
                code: f.Commerce.ProductMaterial(),
                percentage: f.Random.Int(1, 99),
                startsAt: DateTime.UtcNow.AddDays(-10),
                endsAt: DateTime.UtcNow.AddDays(10)));

        for (int i = 0; i < count; i++)
            yield return new object[] { faker.Generate() };
    }


    [Fact]
    public void CreateOrderShouldReturnValidOrder()
    {
        // Arrange
        var customer = new Customer("João da Silva", "joao@gmail.com");
        var orderItem = new OrderItem(Guid.NewGuid(), 2, 50.0m);
        var orderItems = new List<OrderItem> { orderItem };

        // Act
        var order = Order.Create(customer, orderItems);

        // Assert
        Assert.NotNull(order);
        Assert.Equal(customer, order.Customer);
        Assert.Single(order.Items);
        Assert.Equal(100.0m, order.Total);
    }

    [Fact]
    public void AddItemShouldUpdateOrderTotalAndItems()
    {
        // Arrange
        var customer = new Customer("João da Silva", "joao@gmail.com");
        var orderItem = new OrderItem(Guid.NewGuid(), 2, 50.0m);
        var orderItems = new List<OrderItem> { orderItem };
        var order = Order.Create(customer, orderItems);

        // act
        order.AddItem(new OrderItem(Guid.NewGuid(), 1, 30.0m));

        // assert
        Assert.Equal(130.0m, order.Total);
        Assert.Equal(2, order.Items.Count);
    }

    [Fact]
    public void CreateOrderWithNoItemsShouldThrowException()
    {
        // Arrange
        var customer = new Customer("João da Silva", "joao@gmail.com");
        var orderItems = new List<OrderItem> { };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Order.Create(customer, orderItems));
    }

    [Theory]
    [Trait("Category", "Coupon")]
    [MemberData(nameof(Get), parameters: 10)]
    public void ApplyCouponShouldUpdateOrderTotal(Coupon coupon)
    {
        // Arrange
        var customer = new Customer("João da Silva", "joao@gmail.com");
        var orderItem = new OrderItem(Guid.NewGuid(), 2, 50.0m);
        var orderItems = new List<OrderItem> { orderItem };
        var order = Order.Create(customer, orderItems);

        _output.WriteLine($"coupon percentage: {coupon.Percentage}");

        // act
        order.ApplyCoupon(coupon);

        // assert
        var expectedDiscount = 100m * (coupon.Percentage / 100m);
        Assert.Equal(100m - expectedDiscount, order.Total);
        _output.WriteLine($"total: {order.Total}");
    }

    [Fact]
    [Trait("Category", "Coupon")]
    public void ApplyExpiredCouponShouldThrowException()
    {
        // Arrange
        var customer = new Customer("João da Silva", "joao@gmail.com");
        var orderItem = new OrderItem(Guid.NewGuid(), 2, 50.0m);
        var orderItems = new List<OrderItem> { orderItem };
        var order = Order.Create(customer, orderItems);

        var coupon = new Coupon(
            code: "PROMO20",
            percentage: 20,
            startsAt: new DateTime(2024, 11, 10),
            endsAt: new DateTime(2024, 12, 10));

        _output.WriteLine($"coupon percentage: {coupon.Percentage}");

        // act & assert
        Assert.Throws<ArgumentException>(() => order.ApplyCoupon(coupon)); 
    }
}
