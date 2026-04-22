using System;
using System.Collections.Generic;
using System.Text;

namespace Ex01
{
    internal class Moeda
    {
        double valor;

        public Moeda()
        {
            valor = 1;
        }

        public bool setValor(double valorEmReais)
        {
            if (valorEmReais == 1 || valorEmReais == 0.5 || valorEmReais == 0.25 || valorEmReais == 0.1 || valorEmReais == 0.05 || valorEmReais == 0.01)
            {
                valor = valorEmReais;
                return true;
            }
            else
            {
                return false;
            }
        }

        public double getValor()
        {
            return valor;
        }


    }
}
