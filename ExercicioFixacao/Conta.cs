using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioFixacao
{
    public class Conta
    {
        public string Cliente { get; private set; }
        public double Saldo { get; private set; }

        public Conta(string cliente, double saldoInicial = 10.00)
        {
            Cliente = cliente;
            Saldo = saldoInicial;
        }
    }
}
