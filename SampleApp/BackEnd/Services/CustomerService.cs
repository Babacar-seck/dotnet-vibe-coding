using System.ComponentModel.DataAnnotations;
using SampleApp.BackEnd.Models;
using ValidationException = SampleApp.BackEnd.Exceptions.ValidationException;

namespace SampleApp.BackEnd.Services;

/// <summary>
/// Implementation of customer service
/// </summary>
public class CustomerService : ICustomerService
{
    private readonly List<Customer> _customers = new();
    
    public IEnumerable<Customer> GetAll() => _customers;

    public Customer? GetById(int id) => _customers.FirstOrDefault(c => c.Id == id);

    public void Create(Customer customer)
    {
        ValidateCustomer(customer);

        if (_customers.Any(c => c.Id == customer.Id))
            throw new ValidationException("Customer with this ID already exists");

        _customers.Add(customer);
    }

    public bool Update(Customer customer)
    {
        ValidateCustomer(customer);

        var index = _customers.FindIndex(c => c.Id == customer.Id);
        if (index == -1)
            return false;

        _customers[index] = customer;
        return true;
    }

    public bool Delete(int id)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);
        if (customer == null)
            return false;

        return _customers.Remove(customer);
    }

    public bool Exists(int id) => _customers.Any(c => c.Id == id);

    private static void ValidateCustomer(Customer customer)
    {
        var validationContext = new ValidationContext(customer);
        var validationResults = new List<ValidationResult>();

        if (!Validator.TryValidateObject(customer, validationContext, validationResults, true))
        {
            var errors = validationResults.Select(r => r.ErrorMessage);
            throw new ValidationException(string.Join(", ", errors));
        }

        if (!customer.IsValidEmail())
            throw new ValidationException("Invalid email format");
    }
}
