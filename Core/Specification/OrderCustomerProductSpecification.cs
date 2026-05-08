using Core.Entites;

namespace Core.Specification
{
    public class OrderCustomerProductSpecification:BaseSpecification<Order>
    {
         public OrderCustomerProductSpecification()
    {
        AddInclude(o => o.Customer);
        AddInclude(o => o.OrderItems);
        AddInclude("OrderItems.Product");
    }

    public OrderCustomerProductSpecification(string id)
        : base(o => o.Id == id)
    {
        AddInclude(o => o.Customer);
        AddInclude(o => o.OrderItems);
        AddInclude("OrderItems.Product");
    }
    }
}