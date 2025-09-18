using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.A.C._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Time time = new Time();
            Jogador jgd = new Jogador();

            time.Jogador = jgd;
            time.NomeTime = " Corinthians ";

            jgd.Nome = " Vitinho ";
            jgd.Posicao = " Atacante ";


            time.ExibirInfo();
        }
        public class Time
        {
            public Jogador Jogador;
            public string NomeTime;

            public void ExibirInfo()
            {
                Console.WriteLine($"Time: {NomeTime} - Jogador(a): {Jogador.Nome} - Posição: {Jogador.Posicao} ");
            }
        }
        public class Jogador
        {
            public string Nome;
            public string Posicao;

        }
    }
}
