using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD_Inicio.Regras
{
    public class RegraEstadoSE : IRegraScore
    {
        public int Calcular(ContaBancaria conta)
        {
            if (conta.Titular.EstadoUF == "SE")
            {
                return 150;
            }

            return 0;
        }
    }
}
