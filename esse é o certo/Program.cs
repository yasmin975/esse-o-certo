using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace esse_é_o_certo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computador c = new Computador();

            Processador p = new Processador();
            p.Iniciar();

            Porta po = new Porta();

            Casa ca = new Casa();

            Operacoes o = new Operacoes();
            o.Multiplicar(2, 3);
            o.Multiplicar(2, 3, 4);
            o.Multiplicar(2, 3, 4, 5);

            Professor prof = new Professor();
            prof.Trabalhar();

            Engenheiro en = new Engenheiro();
            en.Trabalhar();

        }
        public class Processador
        {
            public void Iniciar()
            {
                Console.WriteLine("Processador Iniciado!");
            }
        }
        public class Computador : Processador
        {
            public string processador;
        }

        public class Porta
        {
            public void Abrir()
            { Console.WriteLine("A porta foi aberta !"); }
        }
        public class Casa
        {
            private Porta porta;

            public Casa()
            {
                porta = new Porta();
            }
        }

        public class Operacoes
        {
            public void Multiplicar(int a, int b)
            {

                Console.WriteLine($"{a * b}");
            }
            public void Multiplicar(int a, int b, int c)
            {

                Console.WriteLine($"{a * b * c}");
            }
            public void Multiplicar(int a, int b, int c, int d)
            {

                Console.WriteLine($"{a * b * c * d}");
            }
        }

        public class Funcionarios
        {
            public virtual void Trabalhar()
            {

            }
        }
        public class Professor : Funcionarios
        {
            public override void Trabalhar()
            {
                Console.WriteLine("O professor ensina pessoas!");
            }
        }
        public class Engenheiro : Funcionarios
        {
            public override void Trabalhar()
            {
                Console.WriteLine("O Engenheiro constroi casas!");
            }
        }

    }
}

