
using Core.Entites;

namespace Core.Specification
{
    public class CustomerSpecification:BaseSpecification<Customer>
    {
        public CustomerSpecification()
        {
            
        }

        public CustomerSpecification(string id):base(c => c.Id == id) {}
    }
}