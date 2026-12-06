namespace MovieApi.Core.Exceptions;

// Basklassen. Alla fel vi själva kastar ärver härifrån.
// Middlewaren känner igen dem och vet vilken statuskod de ska ha.
public abstract class AppException(string title, string message, int statusCode) : Exception(message)
{
    public string Title { get; } = title;
    public int StatusCode { get; } = statusCode;
}

// Generella sorter
public class NotFoundException(string message) : AppException("Hittades inte", message, 404);
public class BadRequestException(string message) : AppException("Ogiltig förfrågan", message, 400);
public class ConflictException(string message) : AppException("Konflikt", message, 409);

// 422 Unprocessable Entity: förfrågan är korrekt formulerad men bryter mot en affärsregel
public class BusinessRuleException(string message) : AppException("Affärsregel bröts", message, 422);

// Specifika, så att meddelandet bara skrivs på ett ställe
public class MovieNotFoundException(int id) : NotFoundException($"Film med id {id} finns inte.");
public class ActorNotFoundException(int id) : NotFoundException($"Skådespelare med id {id} finns inte.");
public class ReviewNotFoundException(int id) : NotFoundException($"Recension med id {id} finns inte.");