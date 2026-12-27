namespace EmployeeLeaveManagement.Domain.Exceptions;

/// <summary>The request breaks a business rule (HTTP 400).</summary>
public class BusinessRuleException(string message) : Exception(message);

/// <summary>The request clashes with existing data (HTTP 409).</summary>
public class ConflictException(string message) : Exception(message);