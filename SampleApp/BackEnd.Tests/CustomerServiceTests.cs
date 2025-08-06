using SampleApp.BackEnd.Services;
using SampleApp.BackEnd.Models;
using SampleApp.BackEnd.Exceptions;

namespace BackEnd.Tests;

public class CustomerServiceTests
{
    private readonly CustomerService _service;

    public CustomerServiceTests()
    {
        _service = new CustomerService();
    }

    [Fact]
    public void GetAll_ReturnsEmptyList_WhenNoCustomersExist()
    {
        // Act
        var result = _service.GetAll();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void Create_ThrowsValidationException_WhenEmailIsInvalid()
    {
        // Arrange
        var customer = new Customer { Id = 1, Name = "Test", Email = "invalid-email" };

        // Act & Assert
        var exception = Assert.Throws<ValidationException>(() => _service.Create(customer));
        Assert.Equal("Invalid email format", exception.Message);
    }

    [Fact]
    public void Create_AddsCustomer_WhenValidCustomerProvided()
    {
        // Arrange
        var customer = new Customer { Id = 1, Name = "Test", Email = "test@example.com" };

        // Act
        _service.Create(customer);

        // Assert
        var result = _service.GetById(1);
        Assert.NotNull(result);
        Assert.Equal(customer.Name, result.Name);
        Assert.Equal(customer.Email, result.Email);
    }

    [Fact]
    public void Update_ReturnsFalse_WhenCustomerDoesNotExist()
    {
        // Arrange
        var customer = new Customer { Id = 1, Name = "Test", Email = "test@example.com" };

        // Act
        var result = _service.Update(customer);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Delete_ReturnsFalse_WhenCustomerDoesNotExist()
    {
        // Act
        var result = _service.Delete(1);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Delete_ReturnsTrue_WhenCustomerExists()
    {
        // Arrange
        var customer = new Customer { Id = 1, Name = "Test", Email = "test@example.com" };
        _service.Create(customer);

        // Act
        var result = _service.Delete(1);

        // Assert
        Assert.True(result);
        Assert.Null(_service.GetById(1));
    }
}
