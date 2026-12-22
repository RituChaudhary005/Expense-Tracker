namespace ExpenseTracker.Core;

// Services throw these; the API turns them into 404, 409 and 401 responses.
public class NotFoundException(string message) : Exception(message);
public class ConflictException(string message) : Exception(message);
public class InvalidLoginException() : Exception("Email or password is incorrect.");
