using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace perceptron
{
    public class Perceptron
    {
        public int QuantidadeEntradas {get;set;}
        public double[] Pesos {get;set;}
        public int Bias {get;set;}

        public double TaxaAprendizagem;
        public int Epocas;
        public int Iteracoes;

        public Perceptron(int quantidade_entradas, double TaxaAprendizagem = 1.0)
        {
            this.QuantidadeEntradas = quantidade_entradas;
            Pesos = new double[QuantidadeEntradas + 1];
            this.TaxaAprendizagem = TaxaAprendizagem;
            this.Bias = 1;
            this.Epocas = 0;
        }



        public double CalcularSomatorio(int[] entradas)
        {
            
            double acumulado = Pesos[0] * Bias;
            for(int i = 0; i < entradas.Length ; i++)
            {
                acumulado += entradas[i] * Pesos[i + 1];
            }

            return acumulado;
        }

        public int Prever(int[] entradas)
        {
            double resultado = CalcularSomatorio(entradas);

            if(resultado > 0)
            {
                return 1; //cientista
            }

            return 0; // compositor
        }

        public bool Treinar(List<Dado> dados, int maxEpocas = 100, bool exibirLog = true)
        {
            bool houveErro = true;
            int saidaGerada;
            double somatorio = 0;
            int erro;
            

            if (exibirLog)
            {
                Console.WriteLine($"{"Época",-6} | {"Nome",-10} | {"Soma",-5} | {"Esp",-3} | {"Ger",-3} | {"Erro",-4} | Pesos (Wb, W1, W2)");
                Console.WriteLine(new string('-', 68));
            }

            while(houveErro && Epocas < maxEpocas)
            {
                Epocas++;
                houveErro = false;

                foreach(Dado pessoa in dados)
                {

                    saidaGerada = Prever(pessoa.Entradas);
                    erro = pessoa.SaidaEsperada - saidaGerada;
                    somatorio = CalcularSomatorio(pessoa.Entradas);

                    if(erro != 0)
                    {
                        houveErro = true;
                        Iteracoes++;

                        Pesos[0] = Pesos[0] + (erro * TaxaAprendizagem * Bias);

                        for(int i = 0; i < pessoa.Entradas.Length; i++)
                        {
                            Pesos[i + 1] = Pesos[i + 1] + (erro * TaxaAprendizagem * pessoa.Entradas[i]);
                        }
                    }

                    if (exibirLog)
                    {
                        Console.WriteLine($"{Epocas,-6} | {pessoa.Nome,-10} | {somatorio,-5} | {pessoa.SaidaEsperada,-3} | {saidaGerada,-3} | {erro,4} | Wb={Pesos[0],2}, W1={Pesos[1],2}, W2={Pesos[2],2}");
                    }
                }


            }

            return !houveErro;
        }
    }
}