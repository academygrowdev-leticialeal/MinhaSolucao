namespace API.Entities
{
    public class Order
    {
        public Guid Id { get; private set; }
        public Customer Customer { get; private set; }
        public IReadOnlyList<OrderItem> Items { get; private set; }
        public decimal Total { get; private set; }
        public Coupon? Coupon { get; private set; }

        private Order(Customer customer, IReadOnlyList<OrderItem> items, decimal total)
        {
            Id = Guid.NewGuid();
            Customer = customer;
            Items = items;
            Total = total;
        }

        public static Order Create(Customer customer, IReadOnlyList<OrderItem> items)
        {
            if (items is null || items.Count == 0)
                throw new ArgumentException("Order must have at least one item.");

            if (items.Any(i => i.Quantity <= 0))
                throw new ArgumentException("Item quantity must be positive.");

            var total = items.Sum(i => i.UnitPrice * i.Quantity);

            return new Order(customer, items, total);
        }

        public void AddItem(OrderItem item)
        {
            if (item.Quantity <= 0)
                throw new ArgumentException("Item quantity must be positive.");
            
            var itemsList = Items.ToList();
            itemsList.Add(item);
            Items = itemsList.AsReadOnly();
            Total += item.UnitPrice * item.Quantity;
        }

        public void ApplyCoupon(Coupon coupon)
        {
            if (coupon.EndsAt < DateTime.UtcNow)
                throw new ArgumentException("Coupon is expired.");

            if (coupon.StartsAt > DateTime.UtcNow)
                throw new ArgumentException("Coupon is not valid yet.");
            
            Coupon = coupon;
            decimal discountAmount = Total * (coupon.Percentage / 100m);
            Total -= discountAmount;
        }
    }
}
