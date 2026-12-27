namespace EmployeeLeaveManagement.Application.Common;

public class UnauthorizedException(string message) : Exception(message);

public class ForbiddenException(string message = "You do not have permission to do this.") : Exception(message);

public class NotFoundException(string entity) : Exception($"{entity} was not found.");
