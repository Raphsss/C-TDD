using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD_Inicio.Regras
{
    public class RegraSaldoEntre1e500 : IRegraScore
    {
        public int Calcular(ContaBancaria conta)
        {
            if (conta.Saldo >= 1 && conta.Saldo <= 500)
            {
                return 10;
            }

            return 0;
        }
    }
}
