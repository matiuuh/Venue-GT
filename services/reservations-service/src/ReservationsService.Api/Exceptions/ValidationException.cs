namespace ReservationsService.Api.Exceptions;

public class ValidationException(string message) : AppException(message, StatusCodes.Status400BadRequest);
