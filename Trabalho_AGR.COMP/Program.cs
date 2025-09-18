using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho_AGR.COMP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Livro livro = new Livro();
            Autor autor = new Autor();

            livro.Autor = autor;
            livro.Titulo = " Crepúsculo";

            autor.Nome = " Stephenie Meyer ";
            autor.Nacionalidade = " americana ";


            livro.ExibirLivro();
        }
        public class Livro
        {
            public Autor Autor;
            public string Titulo;

            public void ExibirLivro()
            {
                Console.WriteLine($"Livro: {Titulo} - Autor(a): {Autor.Nome} - Nacionalidade: {Autor.Nacionalidade} ");
            }
        }
        public class Autor
        {
            public string Nome;
            public string Nacionalidade;

        }
    }
}
