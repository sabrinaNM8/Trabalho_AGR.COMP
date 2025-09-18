using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.C.A_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Impressora imps = new Impressora();
            imps.imprimirDocumento();
        }
        public class Cartucho
        {
            public void Usar()
            {
                Console.WriteLine($" -Pagina sendo lida!- ");
            }
        }
        public class Impressora
        {
            public Cartucho crtc;

            public Impressora()
            {
                this.crtc = new Cartucho();
            }
            public void imprimirDocumento()
            {
                crtc.Usar();
            }
        }
    }
}
