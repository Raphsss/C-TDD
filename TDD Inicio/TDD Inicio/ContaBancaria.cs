using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD_Inicio
{
    public class ContaBancaria
    {
        public decimal Saldo { get; private set; }
        public Cliente Titular { get; set; }
        public void Depositar(decimal valor)
        {
            if (valor <= 0)
            {
                throw new ArgumentException("O valor do depósito deve ser positivo.");
            }
            Saldo += valor;
        }
        
    }
}
