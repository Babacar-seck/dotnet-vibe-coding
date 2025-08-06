using Microsoft.AspNetCore.Mvc;
using Moq;
using SampleApp.BackEnd.Models;
using SampleApp.BackEnd.Controllers;
using SampleApp.BackEnd.Services;

namespace BackEnd.Tests;

public class CustomerControllerTests
{
    private readonly Mock<ICustomerService> _mockService;
    private readonly CustomerController _controller;

    public CustomerControllerTests()
    {
        _mockService = new Mock<ICustomerService>();
        _controller = new CustomerController(_mockService.Object);
    }

    [Fact]
    public void GetCustomers_ReturnsOkResult_WithCustomers()
    {
        // Arrange
        var customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Test", Email = "test@example.com" }
        };
        _mockService.Setup(s => s.GetAll()).Returns(customers);

        // Act
        var result = _controller.GetCustomers();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedCustomers = Assert.IsAssignableFrom<IEnumerable<Customer>>(okResult.Value);
        Assert.Single(returnedCustomers);
    }

    [Fact]
    public void GetCustomer_ReturnsNotFound_WhenCustomerDoesNotExist()
    {
        // Arrange
        _mockService.Setup(s => s.GetById(1)).Returns((Customer)null);
        

        // Act
    var result = _controller.GetCustomer(1);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void GetCustomer_ReturnsOkResult_WhenCustomerExists()
    {
        // Arrange
        var customer = new Customer { Id = 1, Name = "Test", Email = "test@example.com" };
        _mockService.Setup(s => s.GetById(1)).Returns(customer);

        // Act
        var result = _controller.GetCustomer(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedCustomer = Assert.IsType<Customer>(okResult.Value);
        Assert.Equal(customer.Id, returnedCustomer.Id);
    }

    [Fact]
    public void CreateCustomer_ReturnsBadRequest_WhenServiceThrowsArgumentException()
    {
        // Arrange
        var customer = new Customer { Id = 1, Name = "Test", Email = "invalid" };
        _mockService.Setup(s => s.Create(customer))
            .Throws(new ArgumentException("Invalid email format"));

        // Act
        var result = _controller.CreateCustomer(customer);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Invalid email format", badRequestResult.Value);
    }

    [Fact]
    public void CreateCustomer_ReturnsCreatedAtAction_WhenCustomerIsValid()
    {
        // Arrange
        var customer = new Customer { Id = 1, Name = "Test", Email = "test@example.com" };

        // Act
        var result = _controller.CreateCustomer(customer);

        // Assert
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal("GetCustomer", createdAtActionResult.ActionName);
        var returnedCustomer = Assert.IsType<Customer>(createdAtActionResult.Value);
        Assert.Equal(customer.Id, returnedCustomer.Id);
    }
}
