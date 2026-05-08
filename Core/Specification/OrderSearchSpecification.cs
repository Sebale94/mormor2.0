using Core.Entites;

namespace Core.Specification
{
    public class OrderSearchSpecification : BaseSpecification<Order>
    {
        public OrderSearchSpecification(string? orderNumber, DateTime? orderDate)
       : base(o =>
           (string.IsNullOrEmpty(orderNumber) || o.OrderNumber == orderNumber) &&
           (!orderDate.HasValue || o.OrderDate.Date == orderDate.Value.Date))
        {
            AddInclude(o => o.Customer);
            AddInclude(o => o.OrderItems);
            AddInclude("OrderItems.Product");
        }
    }
}