using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.C.A_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro crr = new Carro();
            crr.Dirigir();
        }
        public class Motor
        {
            public void Ligar()
            {
                Console.WriteLine($" -Motor ligado!- ");
            }
        }
        public class Carro
        {
            public Motor mtr;

            public Carro()
            {
                this.mtr = new Motor();
            }
            public void Dirigir()
            {
                mtr.Ligar();
            }
        }
    }
}
