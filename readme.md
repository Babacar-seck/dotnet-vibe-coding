# GitHub Codespaces ♥️ .NET

Want to try out the latest performance improvements coming with .NET for web development? 

This repo builds a Weather API, OpenAPI integration to test with [Scalar](https://learn.microsoft.com/aspnet/core/fundamentals/openapi/using-openapi-documents?view=aspnetcore-9.0#use-scalar-for-interactive-api-documentation), and displays the data in a web application using Blazor with .NET. 

We've given you both a frontend and backend to play around with and where you go from here is up to you!

## Application Workflow

```
┌───────────────┐          HTTP         ┌───────────────┐
│   Browser     │                       │  Blazor App   │
│              ◄┈┈┈┈┈Weather Data┈┈┈┈┈┈┤   Frontend    │
└───────┬───────┘                      └───────┬───────┘
        │                                      │
        │         1. User visits              │
        └┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈┈►│
                                             │
                                             │ 2. Request
                                             │    Forecast
                                             ▼
                                    ┌───────────────┐
                                    │  Backend API  │
                                    │              │
                                    │ ┌─────────┐  │
                                    │ │Generate │  │
                                    │ │Weather  │  │
                                    │ │Forecast │  │
                                    │ └─────────┘  │
                                    └───────────────┘
```

### How It Works
1. User accesses the Blazor frontend in their browser
2. Frontend requests weather data from the Backend API
3. Backend processes the request:
   - Generates a 5-day forecast
   - Creates random temperatures (-20°C to 55°C)
   - Assigns weather descriptions
4. Data flows back through the application:
   - API returns JSON forecast data
   - Frontend formats and displays the weather
   - User sees the weather forecast in their browser

Everything you do here is contained within this one codespace. There is no repository on GitHub yet. If and when you’re ready you can click "Publish Branch" and we’ll create your repository and push up your project. If you were just exploring then and have no further need for this code then you can simply delete your codespace and it's gone forever.

### Run Options

[![Open in GitHub Codespaces](https://img.shields.io/static/v1?style=for-the-badge&label=GitHub+Codespaces&message=Open&color=lightgrey&logo=github)](https://codespaces.new/github/dotnet-codespaces)
[![Open in Dev Container](https://img.shields.io/static/v1?style=for-the-badge&label=Dev+Container&message=Open&color=blue&logo=visualstudiocode)](https://vscode.dev/redirect?url=vscode://ms-vscode-remote.remote-containers/cloneInVolume?url=https://github.com/github/dotnet-codespaces)

You can also run this repository locally by following these instructions: 
1. Clone the repo to your local machine `git clone https://github.com/github/dotnet-codespaces`
1. Open repo in VS Code

## Getting started

1. **📤 One-click setup**: [Open a new Codespace](https://codespaces.new/github/dotnet-codespaces), giving you a fully configured cloud developer environment.
2. **▶️ Run all, one-click again**: Use VS Code's built-in *Run* command and open the forwarded ports *8080* and *8081* in your browser. 

![Debug menu in VS Code showing Run All](images/RunAll.png)

3. The Blazor web app and Scalar can be open by heading to **/scalar** in your browser. On Scalar, head to the backend API and click "Test Request" to call and test the API. 

![A website showing weather](images/BlazorApp.png)

!["UI showing testing an API"](images/scalar.png)


4. **🔄 Iterate quickly:** Codespaces updates the server on each save, and VS Code's debugger lets you dig into the code execution.

5. To stop running, return to VS Code, and click Stop twice in the debug toolbar. 

![VS Code stop debuggin on both backend and frontend](images/StopRun.png)

## Project Structure and Implementation Details

### 1. API Architecture and Design

#### Customer Management
- **Controller**: `CustomerController` implements RESTful endpoints for CRUD operations
- **Service Layer**: `ICustomerService` and `CustomerService` handle business logic
- **Endpoints**:
  - `GET /api/customer` - Retrieve all customers
  - `GET /api/customer/{id}` - Retrieve a specific customer
  - `POST /api/customer` - Create a new customer
  - `PUT /api/customer/{id}` - Update an existing customer
  - `DELETE /api/customer/{id}` - Delete a customer

#### Weather Forecast
- **Controller**: `WeatherForecastController` provides weather data
- **Service Layer**: `IWeatherForecastService` and `WeatherForecastService`
- **Endpoints**:
  - `GET /api/weatherforecast` - Get general weather forecast
  - `GET /api/weatherforecast/{city}` - Get forecast for specific city

### 2. Dependency Injection
```csharp
// Service registration in Program.cs
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IWeatherForecastService, WeatherForecastService>();
```

### 3. CORS Configuration
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        builder => builder
            .WithOrigins("https://localhost:5001")
            .AllowAnyMethod()
            .AllowAnyHeader());
});
```

### 4. Data Models

#### Customer Model
```csharp
public class Customer
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    
    public bool IsValidEmail()
    {
        // Email validation logic
    }
}
```

#### Weather Models
```csharp
public record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

public record WeatherForecastByCity(string City, DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
```

### 5. Testing Infrastructure

#### Service Tests
- Unit tests for customer service operations
- Validation of email format
- CRUD operations verification
- Error handling scenarios

#### Controller Tests
- Mock service layer using Moq
- Test HTTP responses
- Verify correct status codes
- Validate error scenarios

Example test:
```csharp
[Fact]
public void CreateCustomer_ReturnsBadRequest_WhenEmailIsInvalid()
{
    // Arrange
    var customer = new Customer { Id = 1, Name = "Test", Email = "invalid" };
    _mockService.Setup(s => s.CreateCustomer(customer))
        .Throws(new ArgumentException("Invalid email format"));

    // Act
    var result = _controller.CreateCustomer(customer);

    // Assert
    var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
    Assert.Equal("Invalid email format", badRequestResult.Value);
}
```

### 6. Error Handling
- Custom exception handling in services
- HTTP status codes:
  - 200: Successful operations
  - 201: Resource created
  - 400: Bad request (validation errors)
  - 404: Resource not found
  - 500: Server errors

### 7. API Documentation
- Swagger/OpenAPI integration via Scalar
- XML documentation for all endpoints
- Response type documentation
- Error response documentation

## Contributing

This project welcomes contributions and suggestions.  Most contributions require you to agree to a
Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us
the rights to use your contribution. For details, visit https://cla.opensource.microsoft.com.

When you submit a pull request, a CLA bot will automatically determine whether you need to provide
a CLA and decorate the PR appropriately (e.g., status check, comment). Simply follow the instructions
provided by the bot. You will only need to do this once across all repos using our CLA.

This project has adopted the [Microsoft Open Source Code of Conduct](https://opensource.microsoft.com/codeofconduct/).
For more information see the [Code of Conduct FAQ](https://opensource.microsoft.com/codeofconduct/faq/) or
contact [opencode@microsoft.com](mailto:opencode@microsoft.com) with any additional questions or comments.

## Trademarks

This project may contain trademarks or logos for projects, products, or services. Authorized use of Microsoft 
trademarks or logos is subject to and must follow 
[Microsoft's Trademark & Brand Guidelines](https://www.microsoft.com/en-us/legal/intellectualproperty/trademarks/usage/general).
Use of Microsoft trademarks or logos in modified versions of this project must not cause confusion or imply Microsoft sponsorship.
Any use of third-party trademarks or logos are subject to those third-party's policies.
