using System;
using System.Collections.Generic;

namespace Blackjack21
{
    public class Baralho
    {
        private Stack<Carta> _pilha;
        private static readonly Random Rng = new Random();
        public int CartasRestantes => _pilha.Count;

        public Baralho(int quantidadeBaralhos = 1)
        {
            var cartas = new List<Carta>();
            string[] nomes = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "Valete", "Dama", "Rei", "Ás" };
            int[] pontos = { 2, 3, 4, 5, 6, 7, 8, 9, 10, 10, 10, 10, 11 };

            for (int q = 0; q < quantidadeBaralhos; q++)
            {
                foreach (Naipe n in (Naipe[])Enum.GetValues(typeof(Naipe)))
                {
                    for (int i = 0; i < nomes.Length; i++)
                    {
                        cartas.Add(new Carta(n, nomes[i], pontos[i]));
                    }
                }
            }
            Embaralhar(cartas);
        }

        private void Embaralhar(List<Carta> cartas)
        {
            for (int i = cartas.Count - 1; i > 0; i--)
            {
                int j = Rng.Next(i + 1);
                (cartas[i], cartas[j]) = (cartas[j], cartas[i]);
            }
            _pilha = new Stack<Carta>(cartas);
        }

        public Carta Comprar()
        {
            if (_pilha.Count == 0)
                throw new InvalidOperationException("O baralho acabou.");
            return _pilha.Pop();
        }
    }
}