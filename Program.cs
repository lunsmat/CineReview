using System;
using CineReview.Models;

namespace CineReview;

class Program 
{
    public static void Main()
    {
        var matrix = new Filme()
        {
            Id = 1,
            Titulo = "Matrix",
            AnoLancamento = 1999,
        };
        Console.WriteLine(matrix);

        var you = new Serie()
        {
            Id = 2,
            QuantidadeTemporadas = 5,
            Titulo = "You"
        };
        Console.WriteLine(you);
    }
}
