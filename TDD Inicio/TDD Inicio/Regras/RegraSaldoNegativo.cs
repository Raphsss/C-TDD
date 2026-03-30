using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD_Inicio.Regras
{
    public class RegraSaldoNegativo : IRegraScore
    {
        public int Calcular(ContaBancaria conta)
        {
            if (conta.Saldo < 0)
            {
                return -200;
            }

            return 0;
        }
    }
}
