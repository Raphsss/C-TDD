using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD_Inicio.Regras
{
    public class RegraEstadoSC : IRegraScore
    {
        public int Calcular(ContaBancaria conta)
        {
            if (conta.Titular.EstadoUF == "SC")
            {
                return 100;
            }

            return 0;
        }
    }
}
