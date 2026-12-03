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
    }
}