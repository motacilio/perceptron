using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace perceptron
{
    public class Dado
    {
        public const int COMPOSITOR = 0;
        public const int CIENTISTA = 1;

        public string Nome {get;set;}
        public int[] Entradas = new int[2];
        public int SaidaEsperada;


        public Dado(string nome, int[] entradas, int SaidaEsperada)
        {
            this.Nome = nome;
            this.Entradas = entradas;
            this.SaidaEsperada = SaidaEsperada;
        }
        
    }
}