using CineReview.Models;

namespace CineReview.Services;

class MySQLMidiaService: IMidiaService
{
    private readonly string Host = "";
    private readonly string User = "";
    private readonly string Password = "";
    private readonly string DatabaseName = "";

    public void CriarMidia(string titulo, int anoLancamento, out Filme filme) => throw new NotImplementedException();

    public void CriarMidia(string titulo, int qtTemporadas, out Serie Serie) => throw new NotImplementedException();

    public void CriarMidia(string titulo, string autor, out Livro Serie) => throw new NotImplementedException();

    public Midia? BuscarPorId(int id) => throw new NotImplementedException();

    public List<Midia> ListarTodas(IReviewService reviewService) => throw new NotImplementedException();
    
    public List<Midia> ObterTopMidias(IReviewService reviewService, int quantidade = 10) => throw new NotImplementedException();

    public void MostrarMidias() => throw new NotImplementedException();

    public void CarregarReviews(IReviewService reviewService, Midia midia) => throw new NotImplementedException();
}
