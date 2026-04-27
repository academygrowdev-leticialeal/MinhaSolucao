using API.Entities;

namespace UnitTests.Entities;

public class CouponTest
{
    [Theory]
    [InlineData("SAVE20", 20)]
    [InlineData("DISCOUNT50", 50)]
    [Trait("Category", "Coupon")]
    public void CreateCouponShouldReturnValidCoupon(string code, int percentage)
    {
        // Arrange
        DateTime starts = new DateTime(2025, 1, 1);
        DateTime ends = new DateTime(2025, 2, 1);

        // Act
        var coupon = new Coupon(code, percentage, starts, ends);

        // Assert
        Assert.Equal(code, coupon.Code);
        Assert.Equal(percentage, coupon.Percentage);
        Assert.Equal(starts, coupon.StartsAt);
        Assert.Equal(ends, coupon.EndsAt);
    }

    [Fact]
    [Trait("Category", "Coupon")]
    public void WhenEndDateIsBeforeStartDateShouldThrowException()
    {
        // Arrange
        DateTime starts = DateTime.Now;
        DateTime ends = starts.AddDays(-1);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Coupon("X", 10, starts, ends));
    }

    [Fact]
    [Trait("Category", "Coupon")]
    public void WhenPercentageIsZeroShouldThrowException()
    {
        // Arrange
        DateTime starts = DateTime.Now;
        DateTime ends = starts.AddDays(1);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Coupon("X", 0, starts, ends));
    }

    [Fact]
    [Trait("Category", "Coupon")]
    public void WhenPercentageIsNegativeShouldThrowException()
    {
        // Arrange
        DateTime starts = DateTime.Now;
        DateTime ends = starts.AddDays(1);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Coupon("X", -5, starts, ends));
    }

    [Fact]
    [Trait("Category", "Coupon")]
    public void WhenPercentageIsGreaterThan100ShouldThrowException()
    {
        // Arrange
        DateTime starts = DateTime.Now;
        DateTime ends = starts.AddDays(1);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Coupon("X", 101, starts, ends));
    }
}
