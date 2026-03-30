using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD_Inicio
{
    public class AnalisadorCredito
    {
        public int Calcular(ContaBancaria conta)
        {
            int score = 1000; // Ponto de partida

            string[] estadosNordeste = { "MA", "PI", "CE", "RN", "PB", "PE", "AL", "SE", "BA" };

            if (conta.Saldo > 5000)
                score += 100;

            if (conta.Saldo < 0)
                score -= 200;

            if (conta.Titular.EstadoUF == "SE")
                score += 150;

            if (conta.Titular.Nome.Length < 5)
                score -= 50;

            if (conta.Saldo == 0)
                score -= 100;

            if (conta.Titular.EstadoUF == "RJ" || conta.Titular.EstadoUF == "SP")
                score -= 40;

            if (conta.Saldo > 100000)
                score += 300;

            if (conta.Titular.EstadoUF == "SC")
                score += 100;

            if (estadosNordeste.Contains(conta.Titular.EstadoUF))
                score += 40;

            if (conta.Saldo >= 1 && conta.Saldo <= 500)
                score += 10;

            return score;
        }
    }
}
