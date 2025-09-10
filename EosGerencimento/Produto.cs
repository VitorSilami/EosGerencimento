using System;

public abstract class Produto
{
    public string Nome { get; set; }
    public int Quantidade { get; set; }
    public decimal Valor { get; set; }

    protected Produto(string nome, int quantidade, decimal valor)
    {
        Nome = nome;
        Quantidade = quantidade;
        Valor = valor;
    }
}

public class Entrada : Produto
{
    public DateTime DataHora { get; set; }

    public Entrada(string nomeProduto, int quantidade)
        : base(nomeProduto, quantidade, 0)
    {
        DataHora = DateTime.Now;
    }
}

public class Saida : Produto
{
    public DateTime DataHora { get; set; }

    public Saida(string nomeProduto, int quantidade, decimal valor)
        : base(nomeProduto, quantidade, valor)
    {
        DataHora = DateTime.Now;
    }
}
