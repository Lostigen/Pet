using System;
using System.Linq;
using System.Collections.Generic;

namespace Pet;

class Program
{
    static void Main(string[] args)
    {
        /**
        Semantisk programmering;
        Vi läser in poängset fem gånger (fem rader)
        Varje rad hamnar i en nested array. (associated blir nog fel tror jag)
        Sen när vi har fem set med processar vi. För varje rad summera resultatet, sätt in det append i varje rad. Sedan sorterar vi om arrayen efter fallande på femte värdet (slutpoäng) och tillslut skriver vi ut raden och slutpoängen.
        **/

        // Skapar en array som kan hålla fem rader (array) med tävlingsnummer och poäng
        int[][] scoreList = new int[5][];

        // Fem rader att läsa in
        for (int i = 0; i < 5; i++)
        {
            // ta bort mellanslagen i strängen
            string[] input = Console.ReadLine()!.Split(" ");

            // Konvertera till int
            int[] points = Array.ConvertAll(input, int.Parse);

            // Summera en tävlandes poäng
            int total = points[0] + points[1] + points[2] + points[3];

            // Append i lista
            scoreList[i] = new int[] { i + 1, total };
        }

        // Sortera listan efter poängen i fallande ordning, spara bara den första
        var vinnare = scoreList.OrderByDescending(x => x[1]).First();

        // Skriv ut vinnarens nummer och poäng
        Console.WriteLine($"{vinnare[0]} {vinnare[1]}");
    }
}
