using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.C.A_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Televisao tv = new Televisao();
            tv.Assistir();
        }
        public class ControleRemoto
        {
            public void Ligar()
            {
                Console.WriteLine($" -A TV foi ligada!- ");
            }
        }
        public class Televisao
        {
            public ControleRemoto ctrm;

            public Televisao()
            {
                this.ctrm = new ControleRemoto();
            }
            public void Assistir()
            {
                ctrm.Ligar();
            }
        }
    }
}
