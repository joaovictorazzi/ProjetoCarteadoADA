using System;

namespace Blackjack21
{
    public class Carta
    {
        public Naipe Naipe { get; }
        public string ValorNome { get; }
        public int Pontos { get; }

        public Carta(Naipe naipe, string valorNome, int pontos)
        {
            Naipe = naipe;
            ValorNome = valorNome;
            Pontos = pontos;
        }

        public override string ToString()
        {
            return $"{ValorNome} de {Naipe}";
        }
    }
}