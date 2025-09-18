using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace T.C.A
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Computador pc = new Computador();
           pc.LigarPc();
        }
        public class Processador
        {
            public void iniciar()
            {
                Console.WriteLine($" -O processador foi iniciado!- ");
            }
        }
        public class Computador
        {
            public Processador prcd;

            public Computador()
            {
                this.prcd = new Processador();
            }
            public void LigarPc()
            {
                prcd.iniciar();
            }
        }
    }
}
