using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.C.A_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Escola escl = new Escola();
            escl.IniciarAula();
        }
        public class SalaDeAula
        {
            public void AbrirSala()
            {
                Console.WriteLine($" -Sala de aula aberta!- ");
            }
        }
        public class Escola
        {
            public SalaDeAula sda;

            public Escola()
            {
                this.sda = new SalaDeAula();
            }
            public void IniciarAula()
            {
                sda.AbrirSala();
            }
        }
    }
}
