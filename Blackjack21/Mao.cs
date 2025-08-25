using System.Collections.Generic;
using System.Linq;

namespace Blackjack21
{
    public class Mao
    {
        private readonly List<Carta> _cartas = new List<Carta>();
        public IReadOnlyList<Carta> Cartas => _cartas;

        public void Adicionar(Carta c) => _cartas.Add(c);

        public int Valor
        {
            get
            {
                int soma = _cartas.Sum(c => c.Pontos);
                int ases = _cartas.Count(c => c.ValorNome == "Ás");
                while (soma > 21 && ases > 0)
                {
                    soma -= 10;
                    ases--;
                }
                return soma;
            }
        }

        public bool Estourou => Valor > 21;
        public bool Blackjack => _cartas.Count == 2 && Valor == 21;

        public override string ToString()
        {
            return string.Join(", ", _cartas) + $" (Total: {Valor})";
        }
    }
}