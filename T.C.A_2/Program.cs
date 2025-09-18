using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.C.A_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Casa cs = new Casa();
            cs.EntrarNaCasa();
        }
        public class Porta
        {
            public void Abrir()
            {
                Console.WriteLine($" -A porta foi aberta!- ");
            }
        }
        public class Casa
        {
            public Porta prt;

            public Casa()
            {
                this.prt = new Porta();
            }
            public void EntrarNaCasa()
            {
                prt.Abrir();
            }
        }
    }
}
