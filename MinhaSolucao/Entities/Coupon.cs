namespace API.Entities;

public class Coupon
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } 
    public int Percentage { get; private set; }
    public DateTime StartsAt { get; private set; }
    public DateTime EndsAt { get; private set; }

    public Coupon(string code, int percentage, DateTime startsAt, DateTime endsAt)
    {
        if (endsAt <= startsAt)
            throw new ArgumentException("End date must be after start date.");

        if (percentage <= 0 || percentage > 100)
            throw new ArgumentException("Percentage must be greater than 0 and less than or equal to 100.");

        Code = code;
        Percentage = percentage;
        StartsAt = startsAt;
        EndsAt = endsAt;
    }
}
