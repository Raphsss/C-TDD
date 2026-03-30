using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDD_Inicio.Regras;

namespace TDD_Inicio
{
    public class AnalisadorCredito
    {
        private readonly List<IRegraScore> _regras;
        public AnalisadorCredito()
        {
            _regras = new List<IRegraScore>();

            _regras.Add(new RegraSaldoMaiorQue5000());
            _regras.Add(new RegraSaldoNegativo());
            _regras.Add(new RegraEstadoSE());
            _regras.Add(new RegraNomeCurto());
            _regras.Add(new RegraSaldoZero());
            _regras.Add(new RegraEstadoRJouSP());
            _regras.Add(new RegraSaldoMaiorQue100_000());
            _regras.Add(new RegraEstadoSC());
            _regras.Add(new RegraEstadoNordeste());
            _regras.Add(new RegraSaldoEntre1e500());
        }

        public int Calcular(ContaBancaria conta)
        {
            int score = 1000;

            foreach (IRegraScore regra in _regras)
            {
                score += regra.Calcular(conta);
            }

            return score;
        }
    }
}
