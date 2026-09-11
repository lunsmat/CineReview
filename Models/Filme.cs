namespace CineReview.Models;

class Filme: Midia
{
    public required int AnoLancamento { get; set; }
    
    public override string ToString()
    {
        var resultado = string.Empty;
        resultado += $"{this.Id} - {this.Titulo}\n";
        resultado += $"Ano: {this.AnoLancamento}";
        return resultado;
    }
}
