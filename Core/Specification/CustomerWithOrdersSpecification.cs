using Core.Entites;

namespace Core.Specification
{
    public class CustomerWithOrdersSpecification : BaseSpecification<Customer>
    {
        public CustomerWithOrdersSpecification()
        {
            AddInclude(c => c.Orders);
        }

        public CustomerWithOrdersSpecification(string id)
        : base(c => c.Id == id)
        {
            AddInclude(c => c.Orders);
        }
    }
}