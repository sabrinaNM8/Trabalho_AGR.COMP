using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.A.C._10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Musica msc = new Musica();
            Cantor cnt = new Cantor();

            msc.Cantor = cnt;
            msc.Titulo = " Bad Romance ";

            cnt.Nome = " Lady Gaga ";
            cnt.EstiloMusical = " Pop, Dance, Eletrônico, Rock, Jazz, Country, etc...a  ";


            msc.ExibirDados();
        }
        public class Musica
        {
            public Cantor Cantor;
            public string Titulo;

            public void ExibirDados()
            {
                Console.WriteLine($"Titulo: {Titulo} - Cantor(a): {Cantor.Nome} - Estilo Musical: {Cantor.EstiloMusical} ");
            }
        }
        public class Cantor
        {
            public string Nome;
            public string EstiloMusical;

        }
    }
}
