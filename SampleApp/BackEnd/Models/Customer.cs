namespace SampleApp.BackEnd.Models;

public class Customer
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }

    public bool IsValidEmail()
    {
        // Improved email validation using Regex
        if (string.IsNullOrWhiteSpace(Email)) return false;
        var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return System.Text.RegularExpressions.Regex.IsMatch(Email, pattern);
    }
}