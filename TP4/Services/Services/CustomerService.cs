using TP4.Services.ServiceContracts;
using TP4.Repositories;
using TP4.Models;

namespace TP4.Services.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly CustomerRepository _customerRepository;
        public CustomerService(CustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public Task<Customer> CreateCustomerAsync(Customer customer)
        {
            return _customerRepository.CreateAsync(customer);
        }

        public Task DeleteCustomerAsync(int id)
        {
            return _customerRepository.DeleteAsync(id);
        }

        public Task<List<Customer>> GetAllCustomersAsync()
        {
            return _customerRepository.GetAllAsync();
        }

        public Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return _customerRepository.GetByIdAsync(id);
        }

        public Task UpdateCustomerAsync(Customer customer)
        {
            return _customerRepository.UpdateAsync(customer);
        }
        public Task<bool> ExistsCustomerAsync(int id)
        {
            return _customerRepository.ExistsAsync(id);
        }    }
}
