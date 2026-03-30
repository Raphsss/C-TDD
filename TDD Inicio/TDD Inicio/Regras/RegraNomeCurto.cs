using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD_Inicio.Regras
{
    public class RegraNomeCurto : IRegraScore
    {
        public int Calcular(ContaBancaria conta)
        {
            if (conta.Titular.Nome.Length < 5)
            {
                return -50;
            }

            return 0;
        }
    }
}
