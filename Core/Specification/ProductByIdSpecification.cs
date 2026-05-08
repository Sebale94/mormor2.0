using Core.Entites;

namespace Core.Specification
{
    public class ProductByIdSpecification : BaseSpecification<Product>
    {
        public ProductByIdSpecification()
        {
            
        }
        public ProductByIdSpecification(string id)
        : base(p => p.Id == id)
        { }   
    }
}