using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T.A.C._7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Curso crs = new Curso();
            Aluno aln = new Aluno();

            crs.Aluno = aln;
            crs.NomeCurso = " Desenvolvimento de Sistemas ";

            aln.Nome = " Sabrina ";
            aln.Matricula =  4006;


            crs.ExibirProf();
        }
        public class Curso
        {
            public Aluno Aluno;
            public string NomeCurso;

            public void ExibirProf()
            {
                Console.WriteLine($"Curso: {NomeCurso} - Aluno(a): {Aluno.Nome} - Matricula: {Aluno.Matricula} ");
            }
        }
        public class Aluno
        {
            public string Nome;
            public int Matricula;

        }
    }
}
