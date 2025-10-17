using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendimentoBanco
{
    public class Cliente
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public bool EhPreferencial { get; set; }

        public Cliente Proximo { get; set; } //**

        public Cliente(string nome, int idade, bool ehPreferencial) //Construtor **
        {
            Nome = nome;
            Idade = idade;
            EhPreferencial = ehPreferencial;
            Proximo = null;
        }
    }
}
