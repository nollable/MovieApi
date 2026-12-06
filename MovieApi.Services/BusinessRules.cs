using MovieApi.Core.Entities;

namespace MovieApi.Services;

// Alla gränsvärden för affärsreglerna samlade på ett ställe.
// Ska en gräns ändras behöver man bara ändra här, inte leta i varje service.
internal static class BusinessRules
{
    public const int MaxReviews = 10;
    public const int MaxReviewsOldMovie = 5;
    public const int OldMovieAgeYears = 20;

    public const string DocumentaryGenre = "Documentary";
    public const int MaxDocumentaryActors = 10;
    public const decimal MaxDocumentaryBudget = 1_000_000m;

    // Regel 1 och 4: äldre filmer än 20 år får färre recensioner
    public static bool IsOldMovie(int movieYear) =>
        DateTime.Now.Year - movieYear > OldMovieAgeYears;

    public static int MaxReviewsFor(int movieYear) =>
        IsOldMovie(movieYear) ? MaxReviewsOldMovie : MaxReviews;

    // Regel 5: en film räknas som dokumentär om en av dess genrer är Documentary
    public static bool IsDocumentary(IEnumerable<Genre> genres) =>
        genres.Any(g => g.Name == DocumentaryGenre);
}
