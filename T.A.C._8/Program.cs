using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.A.C._8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro crr = new Carro();
            Motorista mtrst = new Motorista();

            crr.Motorista = mtrst;
            crr.Modelo = " gol ";

            mtrst.Nome = " André ";
            mtrst.CNH = " Aprovado ";


            crr.ExibirDados();
        }
        public class Carro
        {
            public Motorista Motorista;
            public string Modelo;

            public void ExibirDados()
            {
                Console.WriteLine($"Modelo: {Modelo} - Motorista: {Motorista.Nome} - CNH: {Motorista.CNH} ");
            }
        }
        public class Motorista
        {
            public string Nome;
            public string CNH;

        }
    }
}
