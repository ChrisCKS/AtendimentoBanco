using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendimentoBanco
{
    public class Banco
    {
        private Fila filaNormal = new Fila();
        private Fila filaPreferencial = new Fila();

        private int contador = 0;       //quantos clientes normais foram atendidos


        public Cliente CriarCliente() //cria o cliente pela entrada de dados
        {
            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Idade: ");
            int idade = int.Parse(Console.ReadLine());

            bool ehPreferencial = idade >= 60;

            return new Cliente(nome, idade, ehPreferencial);
        }


        public void AtenderCliente()
        {
            if (filaNormal.FilaVazia() && filaPreferencial.FilaVazia())
            {
                Console.WriteLine("Nenhum cliente para atender.");
                return;
            }

            Cliente atendido = null;


          
            if(this.contador == 2)
            {
                if (filaPreferencial.FilaVazia()){
                    if (filaNormal.FilaVazia())
                    {
                        Console.WriteLine("As duas filas estão vazias");
                    }
                    else
                    {
                        filaNormal.Desenfileirar();
                        contador ++;
                    }
                }
                else
                {
                    filaPreferencial.Desenfileirar();
                    contador = 0;
                }
            }
            else
            {
                if (filaNormal.FilaVazia())
                {
                    if (filaPreferencial.FilaVazia())
                    {
                        Console.WriteLine("As duas filas estão vazias");
                    }
                    else
                    {
                        filaPreferencial.Desenfileirar();
                        contador = 0;
                    }
                }
                else
                {
                    filaNormal.Desenfileirar();
                    contador++;
                }
            }
        }

        public void MostrarFilas()
        {
            Console.WriteLine("\nFila Normal: ");
            filaNormal.MostrarFila();

            Console.WriteLine("\nFila Preferencial: ");
            filaPreferencial.MostrarFila();
        }
        public void AdicionarCliente(Cliente c)
        {
            if (c.EhPreferencial)
                filaPreferencial.Enfileirar(c);
            else
                filaNormal.Enfileirar(c);
        }
    }
}
