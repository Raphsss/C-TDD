using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD_Inicio.Regras
{
    public class RegraEstadoNordeste : IRegraScore
    {
        public int Calcular(ContaBancaria conta)
        {
            string[] estadosNordeste = { "BA", "PE", "AL", "MA", "PI", "CE", "RN", "PB", "SE" };

            if (estadosNordeste.Contains(conta.Titular.EstadoUF))
            {
                return 40;
            }

            return 0;
        }
    }
}
