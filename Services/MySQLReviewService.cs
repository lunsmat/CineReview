using CineReview.Models;

namespace CineReview.Services;

class MySQLReviewService: IReviewService
{
    private readonly string Host = "";
    private readonly string User = "";
    private readonly string Password = "";
    private readonly string DatabaseName = "";

    public Review AvaliarMidia(Midia midia, int nota, string desc) => throw new NotImplementedException();
    
    public List<Review> PegarReviewsDaMidia(Midia midia) => throw new NotImplementedException();
}
