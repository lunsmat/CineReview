namespace CineReview.Models;

abstract class Midia
{
    public required int Id { get; init; }
    public required string Titulo { get; set; }

    public override string ToString()
    {
        return $"{Id} - {Titulo}";
    }
}
