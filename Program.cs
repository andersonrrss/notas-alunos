using Notas.Models;

namespace Notas;

public class Program
{
    public static void Main()
    { 
        Aluno[] alunos =
        {
            new( "Aluno 1", 5 ),
            new( "Aluno 2", 5 ),
            new( "Aluno 3", 5 ),
            new( "Aluno 4", 5 )
        };
        PrintTable(
            new[] {"Aluno", "Média", "Créditos", "Média Final"},
            alunos.Select(a => new[]
            {
                a.Nome,
                a.MediaProvas.ToString(),
                $"{a.MediaCreditos} ({a.ImpactoCreditos} pts)",
                $"{a.MediaFinal} {a.GerarScore()}",
            })
        );
    }
    static void PrintTable(string[] headers, IEnumerable<string[]> rows)
    {   
        // Descobre a largura ideal pra cada coluna
        // O código compara a largura do header/título com o valor mais longo daquela coluna
        int[] widths = headers.Select((h, i) =>
            Math.Max(h.Length, 
                rows.Max(r => r[i].Length)
                ))
        .ToArray();

        void PrintRow(string[] row)
        {
            for(int i = 0; i < row.Length; i++)
                Console.Write(row[i].PadRight(widths[i] + 2));

            Console.WriteLine();
        }

        PrintRow(headers);
        Console.WriteLine(string.Join("", widths.Select(w => new string('-', w+2))));

        foreach(var row in rows)
            PrintRow(row);
    }
}