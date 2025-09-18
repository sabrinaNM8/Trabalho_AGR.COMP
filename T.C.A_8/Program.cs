using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.C.A_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Restaurante rtrn = new Restaurante();
            rtrn.ServirCliente();
        }
        public class Cozinha
        {
            public void PrepararComida()
            {
                Console.WriteLine($" -Comida sendo preparada!- ");
            }
        }
        public class Restaurante
        {
            public Cozinha czn;

            public Restaurante()
            {
                this.czn = new Cozinha();
            }
            public void ServirCliente()
            {
                czn.PrepararComida();
            }
        }
    }
}
