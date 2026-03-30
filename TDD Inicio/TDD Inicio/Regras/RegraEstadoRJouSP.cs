using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD_Inicio.Regras
{
    public class RegraEstadoRJouSP : IRegraScore
    {
        public int Calcular(ContaBancaria conta)
        {
            if (conta.Titular.EstadoUF == "RJ" || conta.Titular.EstadoUF == "SP")
            {
                return -40;
            }

            return 0;
        }
    }
}
