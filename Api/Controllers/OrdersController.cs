
using Api.DTOs.Orders;
using AutoMapper;
using Core.Entites;
using Core.Interfaces;
using Core.Specification;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{

    public class OrdersController(IUnitOfWork uow, IMapper mapper) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetOrders()
        {
            var spec = new OrderCustomerProductSpecification();

            var orders = await uow.Repository<Order>().ListAsync(spec);

            return Ok(mapper.Map<IReadOnlyList<OrderDto>>(orders));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrder(string id)
        {
            var spec = new OrderCustomerProductSpecification(id);

            var order = await uow.Repository<Order>().FindAsync(spec);

            if (order is null) return NotFound();

            return Ok(mapper.Map<OrderDto>(order));
        }

        [HttpGet("search")]
        public async Task<ActionResult<IReadOnlyList<OrderDto>>> SearchOrders(
            [FromQuery] string? orderNumber,
            [FromQuery] DateTime? orderDate)
        {
            var spec = new OrderSearchSpecification(orderNumber, orderDate);

            var orders = await uow.Repository<Order>().ListAsync(spec);

            return Ok(mapper.Map<IReadOnlyList<OrderDto>>(orders));
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder(CreateOrderDto dto)
        {
            var customer = await uow.Repository<Customer>().FindByIdAsync(dto.CustomerId);

            if (customer is null) return BadRequest("Kunden finns inte.");

            var order = new Order
            {
                CustomerId = dto.CustomerId,
                OrderDate = DateTime.Now,
                OrderNumber = $"ORD-{Guid.NewGuid().ToString()[..8].ToUpper()}",
                OrderItems = []
            };

            foreach (var item in dto.OrderItems)
            {
                var product = await uow.Repository<Product>().FindByIdAsync(item.ProductId);

                if (product is null)
                    return BadRequest($"Produkten med id {item.ProductId} finns inte.");

                var orderItem = new OrderItems
                {
                    ProductId = product.Id,
                    Amount = item.Amount,
                    Price = product.Price,
                    TotalPrice = product.Price * item.Amount
                };

                order.OrderItems.Add(orderItem);
            }

            uow.Repository<Order>().Add(order);

            var result = await uow.Complete();

            if (!result) return BadRequest("Kunde inte skapa beställningen.");

            var spec = new OrderCustomerProductSpecification(order.Id);
            var createdOrder = await uow.Repository<Order>().FindAsync(spec);

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, mapper.Map<OrderDto>(createdOrder));
        }

    }
}