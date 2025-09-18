using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.C.A_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Livro lvr = new Livro();
            lvr.AbrirLivro();
        }
        public class Pagina
        {
            public void Ler()
            {
                Console.WriteLine($" -Pagina sendo lida!- ");
            }
        }
        public class Livro
        {
            public Pagina prcd;

            public Livro()
            {
                this.prcd = new Pagina();
            }
            public void AbrirLivro()
            {
                prcd.Ler();
            }
        }
    }
}
