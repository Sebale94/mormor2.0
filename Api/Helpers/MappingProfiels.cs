using Api.DTOs.Customers;
using Api.DTOs.Orders;
using Api.DTOs.Products;
using AutoMapper;
using Core.Entites;

namespace Api.Helpers

{
    public class MappingProfiels : Profile
    {
        public MappingProfiels()
        {

            CreateMap<Product, ProductDto>();

            CreateMap<CreateProductDto, Product>();



            CreateMap<Customer, CustomerDto>();

            CreateMap<CreateCustomerDto, Customer>();

            CreateMap<Customer, CustomerForOrderDto>();


            CreateMap<Order, OrderDto>();

            CreateMap<CreateOrderDto, Order>();



            CreateMap<OrderItems, OrderItemDto>();

            CreateMap<CreateOrderItemDto, OrderItems>();
        }
    }
}