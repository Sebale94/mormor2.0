

using Api.DTOs.Customers;
using AutoMapper;
using Core.Entites;
using Core.Interfaces;
using Core.Specification;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{

    public class CustomerController(IUnitOfWork uow, IMapper mapper) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetCustomers()
        {
            var spec = new CustomerSpecification();

            var customers = await uow.Repository<Customer>().ListAsync(spec);
            
            return Ok(mapper.Map<IReadOnlyList<CustomerDto>>(customers));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDto>> GetCustomer(string id)
        {
            var spec = new CustomerSpecification(id);

            var customer = await uow.Repository<Customer>().FindAsync(spec);

            if (customer is null) return NotFound();

            return Ok(mapper.Map<CustomerDto>(customer));
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDto>> CreateCustomer(CreateCustomerDto dto)
        {
            var customer = mapper.Map<Customer>(dto);

            uow.Repository<Customer>().Add(customer);

            var result = await uow.Complete();

            if (!result) return BadRequest("Kunde inte skapa kunden.");

            return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, mapper.Map<CustomerDto>(customer));
        }

        [HttpPut("{id}/contactperson")]
        public async Task<ActionResult<CustomerDto>> UpdateContactPerson(string id, UpdateContactPersonDto dto)
        {
            var customer = await uow.Repository<Customer>().FindByIdAsync(id);

            if (customer is null) return NotFound();

            customer.ContactPerson = dto.ContactPerson;

            uow.Repository<Customer>().Update(customer);

            var result = await uow.Complete();

            if (!result) return BadRequest("Kunde inte uppdatera kontaktpersonen.");

            return Ok(mapper.Map<CustomerDto>(customer));
        }
    }
}