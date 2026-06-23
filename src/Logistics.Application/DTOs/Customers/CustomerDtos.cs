namespace Logistics.Application.DTOs.Customers;

public record CreateCustomerRequest(string FullName, string PhoneNumber);

public record CustomerResponse(
    Guid Id,
    string FullName,
    string PhoneNumber,
    DateTime CreatedAt);
