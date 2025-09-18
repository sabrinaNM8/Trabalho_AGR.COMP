using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.A.C._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pedido pdd = new Pedido();
            Cliente clt = new Cliente();

            pdd.Cliente = clt;
            pdd.NumeroPedido = 3627;

            clt.Nome = " Ana Laura Garcia Diogo ";
            clt.CPF = 1234567892;


            pdd.ExibirDados();
        }
        public class Pedido
        {
            public Cliente Cliente;
            public int NumeroPedido;

            public void ExibirDados()
            {
                Console.WriteLine($"Pedido: {NumeroPedido} - Cliente: {Cliente.Nome} - CPF: {Cliente.CPF} ");
            }
        }
        public class Cliente
        {
            public string Nome;
            public int CPF;

        }
    }
}
