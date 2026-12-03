using System;
using perceptron;

internal class Program
{
	private static void Main(string[] args)
	{
        Perceptron perceptron = new Perceptron(2);
		List<Dado> dados = new List<Dado>();
        dados.Add(new Dado("Bach", [0, 0], 0));
        dados.Add(new Dado("Beethoven", [0, 1], 0));
        dados.Add(new Dado("Einstein", [1, 0], 1));
        dados.Add(new Dado("Kepler", [1, 1], 1));

        foreach(Dado pessoa in dados)
        {
            Console.WriteLine(perceptron.Prever(pessoa.Entradas));
        }

	}
}
