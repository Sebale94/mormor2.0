using Api.DTOs.Products;
using AutoMapper;
using Core.Entites;
using Core.Interfaces;
using Core.Specification;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{

    public class ProductsController(IUnitOfWork uow, IMapper mapper) : BaseApiController
    {

        [HttpGet()]
        public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetProducts()
        {
            var spec = new ProductByIdSpecification();
            var products = await uow.Repository<Product>().ListAsync(spec);
            return Ok(mapper.Map<IReadOnlyList<ProductDto>>(products));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(string id)
        {
            var product = await uow.Repository<Product>().FindByIdAsync(id);

            if (product is null) return NotFound();

            return Ok(mapper.Map<ProductDto>(product));
        }

        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            uow.Repository<Product>().Add(product);

            var result = await uow.Complete();

            if (!result)
                return BadRequest("Kunde inte skapa produkten.");

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        [HttpPut("{id}/price")]
        public async Task<ActionResult<Product>> UpdateProductPrice(string id, [FromBody] decimal price)
        {
            var product = await uow.Repository<Product>().FindByIdAsync(id);

            if (product is null)
                return NotFound("Produkten hittades inte.");

            product.Price = price;

            uow.Repository<Product>().Update(product);

            var result = await uow.Complete();

            if (!result)
                return BadRequest("Kunde inte uppdatera priset.");

            return Ok(product);
        }

    }
}