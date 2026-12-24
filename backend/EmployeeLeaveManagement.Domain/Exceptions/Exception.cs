namespace EmployeeLeaveManagement.Domain.Exception;

/// <summary>The request breaks a business rule (HTTP 400).</summary>
public class BusinessRuleException(string message) : System.Exception(message);

/// <summary>The request clashes with existing data (HTTP 409).</summary>
public class ConflictException(string message) : System.Exception(message);
