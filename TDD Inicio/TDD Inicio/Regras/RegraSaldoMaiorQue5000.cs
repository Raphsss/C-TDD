using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD_Inicio.Regras
{
    public class RegraSaldoMaiorQue5000 : IRegraScore
    {
        public int Calcular(ContaBancaria conta)
        {
            if (conta.Saldo > 5000)
            {
                return 100;
            }

            return 0;
        }
    }
}
