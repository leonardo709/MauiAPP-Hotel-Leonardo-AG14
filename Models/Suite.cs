namespace MauiAppHotel.Models;

public sealed class Suite
{
    public Suite(string nome, decimal valorDiariaAdulto, decimal valorDiariaCrianca)
    {
        Nome = nome;
        ValorDiariaAdulto = valorDiariaAdulto;
        ValorDiariaCrianca = valorDiariaCrianca;
    }

    public string Nome { get; }

    public decimal ValorDiariaAdulto { get; }

    public decimal ValorDiariaCrianca { get; }
}

