using System;
using CineReview.Models;

namespace CineReview;

class Program 
{
    public static void Main()
    {
        var matrix = new Filme(1, "Matrix", 1999);
        Console.WriteLine(matrix);
    }
}
