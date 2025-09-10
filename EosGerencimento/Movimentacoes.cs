using System;

namespace EosGerencimento
{
    // Representa um registro de entrada no estoque
    public class Entrada
    {
        public string Nome { get; }
        public int Quantidade { get; }
        public DateTime DataHora { get; }

        public Entrada(string nome, int quantidade)
        {
            Nome = nome;
            Quantidade = quantidade;
            DataHora = DateTime.Now;
        }
    }

    // Representa um registro de saída do estoque
    public class Saida
    {
        public string Nome { get; }
        public int Quantidade { get; }
        public decimal Valor { get; }
        public DateTime DataHora { get; }

        public Saida(string nome, int quantidade, decimal valor)
        {
            Nome = nome;
            Quantidade = quantidade;
            Valor = valor;
            DataHora = DateTime.Now;
        }
    }
}
