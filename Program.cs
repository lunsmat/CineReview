using CineReview.Services;  

namespace CineReview;

class Program 
{
    public static void Main()
    {
        IMidiaService midiaService = new MemoryMidiaService();
        IReviewService reviewService = new MemoryReviewService();

        var app = new Application(midiaService, reviewService);
        app.Run();
    }
}
