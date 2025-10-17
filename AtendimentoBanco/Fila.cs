using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendimentoBanco
{
    public class Fila
    {
        private Cliente Head;
        private Cliente Tail;


        public void Enfileirar(Cliente c)
        {
            if (FilaVazia())
            { Head = c;     //se so tiver um cliente, o primeiro também é o ultimo
              Tail = c; 
            } 
            else 
            {
                Tail.Proximo = c; //o ultimo aponta para o novo
                Tail = c;           //o novo vira o ultimo
            }
        }

        public Cliente Desenfileirar()
        {
            if (FilaVazia())
            {
                Console.WriteLine("Fila vazia!");
                return null;
            }

            Cliente removido = Head;        // guarda o cliente que vai sair
            Head = Head.Proximo;          // move o início da fila

            if (Head == null)             // se a fila ficou vazia
                Tail = null;

            removido.Proximo = null;         // quebra o vínculo com a fila
            return removido;              // devolve o cliente atendido
        }


        public bool FilaVazia()
        {
            return Head == null; 
        }

        public void MostrarFila()
        {
            if (FilaVazia())
            {
                Console.WriteLine("Fila vazia!");
                return;
            }

            Cliente atual = Head;
            Console.WriteLine("Clientes na fila:");

            while (atual != null)
            {
                Console.WriteLine($"- {atual.Nome}"); 
                atual = atual.Proximo;
            }   
        }
    }
}
