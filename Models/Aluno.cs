namespace Notas.Models;

public class Aluno
{
    private const int QuantidadeDeProvas = 5;
    private const int QuantidadeDeCreditos = 2;

    public string Nome { get; private set ;}

    // Isso protege o array original
    // Se eu usasse somente 'public int[] notas' o array ainda permaneceria mutável
    // Isso significa que ele poderia ser mudado por fora da classe
    // Com o uso do IReadOnlyList: sempre que alguém tentar resgatar as notas
    // o retorno será uma lista somente de leitura, impedindo a escrita
    public IReadOnlyList<int> Notas => _notas;
    private int[] _notas;

    public double MediaProvas => Math.Round(_notas.Take(QuantidadeDeProvas).Average(), 1);

    // Creditos valem somente 10% da nota de prova normal
    // O que significa que mesmo se o estudante tiver 100 de créditos
    // Isso somará somente 10 a nota do aluno
    public IReadOnlyList<int> Creditos => _creditos;
    public int[] _creditos;

    public double MediaCreditos => Math.Round(_creditos.Average(), 1);
    // Quanto pontos os créditos somarão na média final
    public double ImpactoCreditos => 
        Math.Round(_creditos.Sum() * 0.10 / QuantidadeDeProvas, 2); 

    public double MediaFinal => Math.Round(MediaProvas + ImpactoCreditos);

    public Aluno(string nome, int quantidadeDeNotas)
    {
        Nome = nome;
        _notas = GerarNotasAleatorias(quantidadeDeNotas);
        _creditos = GerarNotasAleatorias(QuantidadeDeCreditos);
    }

    // Serve pra mudar notas caso seja necessário
    public void DefinirNota(int nota, int posicao)
    {
        if(posicao < 0 || posicao >= _notas.Length)
            throw new ArgumentOutOfRangeException(nameof(posicao));

        if(nota < 0 || nota > 100)
            throw new ArgumentOutOfRangeException(nameof(nota));

        _notas[posicao] = nota; 
    }  

    // Define notas aleatórias para cada aluno
    public static int[] GerarNotasAleatorias(int quantidadeDeNotas)
    {
        int[] notas = new int[quantidadeDeNotas];
        
        for(int i = 0; i < quantidadeDeNotas; i++)
        {
            notas[i] = Random.Shared.Next(0,101);
        }

        return notas;   
    }

    // Que código feio
    public string GerarScore() =>
    MediaFinal switch
    {
        >= 97 => "A+",
        >= 93 => "A",
        >= 90 => "A-",
        >= 87 => "B+",
        >= 83 => "B",
        >= 80 => "B-",
        >= 77 => "C+",
        >= 73 => "C",
        >= 70 => "C-",
        >= 67 => "D+",
        >= 63 => "D",
        >= 60 => "D-",
        _ => "F"    
    };
}