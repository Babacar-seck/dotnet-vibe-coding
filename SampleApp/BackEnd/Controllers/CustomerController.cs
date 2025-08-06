using Microsoft.AspNetCore.Mvc;
using SampleApp.BackEnd.Services;
using SampleApp.BackEnd.Models;

namespace SampleApp.BackEnd.Controllers;

/// <summary>
/// Controller for managing customer-related operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    /// <summary>
    /// Gets all customers
    /// </summary>
    /// <returns>List of all customers</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Customer>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Customer>> GetCustomers()
    {
        return Ok(_customerService.GetAll());
    }

    /// <summary>
    /// Gets a specific customer by ID
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <returns>Customer if found, NotFound otherwise</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Customer), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Customer> GetCustomer(int id)
    {
        var customer = _customerService.GetById(id);
        if (customer == null)
            return NotFound();

        return Ok(customer);
    }

    /// <summary>
    /// Creates a new customer
    /// </summary>
    /// <param name="customer">Customer data</param>
    /// <returns>Created customer with location header</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Customer), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Customer> CreateCustomer(Customer customer)
    {
        try
        {
            _customerService.Create(customer);
            return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, customer);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Updates an existing customer
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <param name="customer">Updated customer data</param>
    /// <returns>No content if successful</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult UpdateCustomer(int id, Customer customer)
    {
        if (id != customer.Id)
            return BadRequest();

        try
        {
            if (_customerService.Update(customer))
                return NoContent();
            else
                return NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a customer
    /// </summary>
    /// <param name="id">Customer ID to delete</param>
    /// <returns>No content if successful</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteCustomer(int id)
    {
        if (_customerService.Delete(id))
            return NoContent();
        else
            return NotFound();
    }
    
}
