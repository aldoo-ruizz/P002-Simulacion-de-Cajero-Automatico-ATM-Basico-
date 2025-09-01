using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructores
{
    class Acciones
    {
        private double saldo = 0;

        public double Saldo()
        {
            return saldo;
        }

        public void Depositar(double dep)
        {
            saldo+=dep;
        }

        public void Retirar(double ret)
        {
            if (saldo>ret)
                saldo-=ret;
            else
                Console.WriteLine("No se puede retirar");
        }
    }
}
