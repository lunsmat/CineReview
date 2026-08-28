namespace CineReview.Models;

class Filme 
{
    private int Id;
    private string Titulo;
    private int AnoLancamento;

    public Filme(int id, string titulo, int ano)
    {
        this.Id = id;
        this.Titulo = titulo;
        this.AnoLancamento = ano;
    }
    
    public override string ToString()
    {
        var resultado = string.Empty;
        resultado += $"{this.Id} - {this.Titulo}\n";
        resultado += $"Ano: {this.AnoLancamento}";
        return resultado;
    }
}
