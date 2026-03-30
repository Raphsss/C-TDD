using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD_Inicio.Regras
{
    public class RegraSaldoMaiorQue100_000 : IRegraScore
    {
        public int Calcular(ContaBancaria conta)
        {
            if (conta.Saldo > 100000)
            {
                return 300;
            }

            return 0;
        }
    }
}
