using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.A.C._9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Filme flm = new Filme();
            Diretor drt = new Diretor();

            flm.Diretor = drt;
            flm.Titulo = " Ainda Estou Aqui ";

            drt.Nome = " Walter Salles ";
            drt.Nacionalidade = " brasileiro ";


            flm.ExibirProf();
        }
        public class Filme
        {
            public Diretor Diretor;
            public string Titulo;

            public void ExibirProf()
            {
                Console.WriteLine($"Titulo: {Titulo} - Diretor(a): {Diretor.Nome} - Nacionalidade: {Diretor.Nacionalidade} ");
            }
        }
        public class Diretor
        {
            public string Nome;
            public string Nacionalidade;

        }
    }
}
