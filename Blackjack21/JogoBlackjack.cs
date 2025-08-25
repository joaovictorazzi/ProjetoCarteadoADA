using System;

namespace Blackjack21
{
    public class JogoBlackjack
    {
        private Baralho _baralho;
        private Mao _maoJogador;
        private Mao _maoDealer;

        public JogoBlackjack(int quantidadeBaralhos = 1)
        {
            _baralho = new Baralho(quantidadeBaralhos);
        }

        public void Rodar()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            while (true)
            {
                Console.Clear();
                IniciarMao();
                if (TurnoJogador())
                {
                    TurnoDealer();
                }
                DeterminarResultado();

                Console.Write("\nJogar novamente? (S/N): ");
                var resp = Console.ReadLine()?.Trim().ToUpperInvariant();
                if (resp != "S") break;
            }
        }

        private void IniciarMao()
        {
            _maoJogador = new Mao();
            _maoDealer = new Mao();
            _maoJogador.Adicionar(_baralho.Comprar());
            _maoDealer.Adicionar(_baralho.Comprar());
            _maoJogador.Adicionar(_baralho.Comprar());
            _maoDealer.Adicionar(_baralho.Comprar());

            Console.WriteLine("=== BLACKJACK 21 ===\n");
            Console.WriteLine($"Dealer: {_maoDealer.Cartas[0]} e [CARTA VIRADA]");
            Console.WriteLine($"Você:   {_maoJogador}");
            if (_maoJogador.Blackjack)
            {
                Console.WriteLine("\nBlackjack! Vamos ver o dealer...");
            }
        }

        private bool TurnoJogador()
        {
            if (_maoJogador.Blackjack) return true;

            while (true)
            {
                Console.Write("(H)it para comprar, (S)tand para parar: ");
                var acao = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
                if (acao.StartsWith("H"))
                {
                    var carta = _baralho.Comprar();
                    _maoJogador.Adicionar(carta);
                    Console.WriteLine($"Você comprou: {carta}");
                    Console.WriteLine($"Sua mão: {_maoJogador}");
                    if (_maoJogador.Estourou)
                    {
                        Console.WriteLine("\nVocê estourou!");
                        return false;
                    }
                }
                else if (acao.StartsWith("S"))
                {
                    return true;
                }
                else
                {
                    Console.WriteLine("Entrada inválida. Digite H ou S.\n");
                }
            }
        }

        private void TurnoDealer()
        {
            Console.WriteLine("\n--- Turno do Dealer ---");
            Console.WriteLine($"Dealer revela mão: {_maoDealer}");
            while (_maoDealer.Valor < 17)
            {
                var carta = _baralho.Comprar();
                _maoDealer.Adicionar(carta);
                Console.WriteLine($"Dealer compra: {carta}");
                Console.WriteLine($"Mão do Dealer: {_maoDealer}");
            }
            if (_maoDealer.Estourou)
            {
                Console.WriteLine("Dealer estourou!");
            }
        }

        private void DeterminarResultado()
        {
            Console.WriteLine("\n=== Resultado ===");
            Console.WriteLine($"Sua mão:    {_maoJogador}");
            Console.WriteLine($"Mão Dealer: {_maoDealer}");

            if (_maoJogador.Blackjack && _maoDealer.Blackjack)
            {
                Console.WriteLine("Empate (ambos com Blackjack).\n");
                return;
            }
            if (_maoJogador.Blackjack)
            {
                Console.WriteLine("Você venceu com Blackjack!\n");
                return;
            }
            if (_maoDealer.Blackjack)
            {
                Console.WriteLine("Dealer tem Blackjack. Você perdeu.\n");
                return;
            }

            if (_maoJogador.Estourou)
            {
                Console.WriteLine("Você perdeu.\n");
            }
            else if (_maoDealer.Estourou)
            {
                Console.WriteLine("Você venceu! Dealer estourou.\n");
            }
            else
            {
                if (_maoJogador.Valor > _maoDealer.Valor)
                    Console.WriteLine("Você venceu!\n");
                else if (_maoJogador.Valor < _maoDealer.Valor)
                    Console.WriteLine("Você perdeu.\n");
                else
                    Console.WriteLine("Empate (push).\n");
            }
        }
    }
}