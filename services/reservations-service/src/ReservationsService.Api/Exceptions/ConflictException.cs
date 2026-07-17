namespace ReservationsService.Api.Exceptions;

public class ConflictException(string message) : AppException(message, StatusCodes.Status409Conflict);
