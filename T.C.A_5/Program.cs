using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.C.A_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Telefone tlf = new Telefone();
            tlf.Ligar();
        }
        public class Chip
        {
            public void Ativar()
            {
                Console.WriteLine($" -Chip ativado!- ");
            }
        }
        public class Telefone
        {
            public Chip chp;

            public Telefone()
            {
                this.chp = new Chip();
            }
            public void Ligar()
            {
                chp.Ativar();
            }
        }
    }
}
