# Project Guidelines

## Project Overview

The GitHub Codespaces ❤️ .NET project demonstrates a modern web application architecture using .NET 9.0. This project follows strict coding standards and best practices defined in:
- `.github/instructions/quality-code.instructions.md` for general code quality
- `.github/instructions/frontendstyling.instructions.md` for frontend specific rules

The application consists of:

1. **BackEnd API** (`/SampleApp/BackEnd/`)
   - Weather and Customer data APIs using ASP.NET Core
   - OpenAPI/Swagger documentation with Scalar integration
   - Service-based architecture with clean separation of concerns

2. **FrontEnd** (`/SampleApp/FrontEnd/`)
   - Blazor Server application consuming the BackEnd APIs
   - Responsive Bootstrap-based UI
   - Type-safe HTTP client communication

## Key Architecture Patterns

### Service Layer Architecture
- Base service interface pattern in `IBaseService<T>` for common CRUD operations
- Service implementations must validate entities before persistence
- Custom exception types for domain-specific errors (see `Exceptions/`)

Example from `Services/IBaseService.cs`:
```csharp
public interface IBaseService<T> where T : class
{
    IEnumerable<T> GetAll();
    T? GetById(int id);
    void Create(T entity);
    bool Update(T entity);
    bool Delete(int id);
    bool Exists(int id);
}
```

### API Communication
- HTTP client configuration in `FrontEnd/Program.cs`
- Environment-based service URLs via `WEATHER_URL` configuration
- Strongly-typed client classes in `FrontEnd/Data/`

### Error Handling
- Custom exception types for domain validation
- Global exception handling middleware
- Environment-specific error pages
- Client-side error UI components

## Development Workflow

### Running the Application
1. Start both services (use VS Code's "Run All" command)
2. Access the Blazor app at port 8080
3. Access Scalar API documentation at /scalar

### Required Environment Variables
- `WEATHER_URL`: Backend API base URL (e.g., "http://localhost:8081")

### Testing
- Unit tests follow AAA pattern (Arrange, Act, Assert)
- Tests located in `BackEnd.Tests/` project
- Run tests with `dotnet test`
- Mock dependencies for isolation

## Common Tasks

### Adding a New API Endpoint
1. Create model in `BackEnd/Models/`
2. Implement `IBaseService<T>` for the model
3. Add controller inheriting from `ControllerBase`
4. Update OpenAPI documentation

### Adding a New Frontend Feature
1. Add component in `FrontEnd/Pages/`
2. Add route in `App.razor` if needed
3. Add navigation in `NavMenu.razor`
4. Create service client if consuming API

## Style Guidelines

### Backend
- Use records for DTOs and immutable models
- Validate entities in service layer
- Use custom exceptions for domain errors
- Document public APIs with XML comments

### Frontend
- Component structure:
  - Pages in `/Pages`
  - Reusable components in `/Shared`
  - Data services in `/Data`
- Use code-behind (`@code` blocks) for complex logic
- Follow Bootstrap class naming conventions

### Frontend Specific Rules
- Use C# 12 features where appropriate
  ```csharp
  // Use primary constructors
  public class WeatherForecastClient(HttpClient httpClient, ILogger<WeatherForecastClient> logger)
  {
      // Use raw string literals for complex strings
      private const string ApiPath = """
          /WeatherForecast?startDate={date}
          """;
  }
  ```

- Follow BEM naming convention for CSS
  ```css
  .weather-card { }
  .weather-card__title { }
  .weather-card__content--highlighted { }
  ```

- Ensure accessibility compliance
  ```html
  <!-- Use semantic HTML -->
  <main role="main">
    <h1>Weather Forecast</h1>
    <!-- Add ARIA labels where needed -->
    <button aria-label="Refresh forecast">
      <span class="oi oi-reload"></span>
    </button>
  </main>
  ```

- Keep components focused and small
  ```csharp
  // Break down complex components
  @page "/weather"
  
  <WeatherHeader Title="@title" />
  <WeatherFilters @bind-Filters="@filters" />
  <WeatherGrid Data="@forecasts" />
  ```

## Testing Guidelines
- Test all service layer validations
- Test both success and error paths
- Use meaningful test names describing scenario
- Example pattern: `MethodName_Scenario_ExpectedResult`

## Configuration
- Environment-specific settings in `appsettings.{Environment}.json`
- Use strongly-typed configuration where possible
- Secrets should use user secrets or environment variables

## Code Quality Requirements

### Clean Code Principles
- Replace magic numbers with named constants
  ```csharp
  // Instead of:
  if (temperature > 30) // Magic number
  
  // Use:
  private const int HighTemperatureThreshold = 30;
  if (temperature > HighTemperatureThreshold)
  ```

- Use meaningful names that reveal intent
  ```csharp
  // Instead of:
  public async Task<bool> Process()
  
  // Use:
  public async Task<bool> ValidateCustomerOrder()
  ```

- Write self-documenting code with smart comments
  ```csharp
  // Instead of commenting what the code does:
  // Check if temperature is valid
  if (temperature > min && temperature < max)
  
  // Explain why when necessary:
  // Meteorological standards require temperature between -50°C and +50°C
  if (IsTemperatureWithinMeteorologyStandards(temperature))
  ```

### Code Structure
- Follow Single Responsibility Principle
  - Each service class should focus on one domain concept
  - Break down complex methods into smaller, focused ones
  - Example: Separate validation logic into dedicated validators

- Apply DRY (Don't Repeat Yourself)
  - Use base service interface for common CRUD operations
  - Share validation logic through validator classes
  - Extract common UI patterns into shared components

### Testing Requirements
- Write tests before fixing bugs
- Include both positive and negative test cases
- Test edge cases and error conditions
- Follow AAA pattern (Arrange, Act, Assert)

## Deployment

### Containerization
- Use Docker for containerized deployments
- Follow multi-stage build patterns for optimized images
- Keep container images small and secure

### Cloud Hosting
- Deploy to Azure App Service or Azure Container Apps
- Use infrastructure as code for environment setup
- Implement proper logging and monitoring

### Regles
- avant d'executer une tache, tu vas me lister les regles ou instructions que tu vas suivre. Et tu vas me demander si je suis d'accord avec ces regles.
