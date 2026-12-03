using System;
using perceptron;

internal class Program
{
	private static void Main(string[] args)
	{
        Perceptron perceptron = new Perceptron(2);
		List<Dado> dados = new List<Dado>();
        dados.Add(new Dado("Kepler", [1, 1], 1));
        dados.Add(new Dado("Beethoven", [0, 1], 0));
        dados.Add(new Dado("Einstein", [1, 0], 1));
        dados.Add(new Dado("Bach", [0, 0], 0));

        bool convergiu = perceptron.Treinar(dados);

        Console.WriteLine("\n=== RESUMO DO TREINAMENTO ===");
        Console.WriteLine($"Convergiu : {(convergiu ? "Sim" : "Não")}");
        Console.WriteLine($"Épocas    : {perceptron.Epocas}");
        Console.WriteLine($"Ajustes   : {perceptron.Iteracoes}");
        Console.WriteLine($"Pesos     : Wb={perceptron.Pesos[0]}, W1={perceptron.Pesos[1]}, W2={perceptron.Pesos[2]}");

	}
}
