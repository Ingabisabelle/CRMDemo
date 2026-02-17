using Application.DTO;
using Application.Interfaces;
using Domain.Entities;


namespace Application.Interfaces
{
    public interface ICustomer
    {
        public List<Customer> GetAllCustomers();

        public Customer GetCustomerById(int id);

        void CreateCustomer(CustomerCreateDTO customerCreateDTO);
        void UpdateCustomer(int id,CustomerUpdateDTO customerUpdateDTO);
    }
}