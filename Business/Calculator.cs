using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public class Calculator
    {
        decimal _getal1;
        decimal _getal2;
        public Calculator()
        {

        }
        public decimal Getal1
        {
            get { return _getal1; }
            set { _getal1 = value; }
        }
        public decimal Getal2
        {
            get { return _getal2; }
            set { _getal2 = value; }
        }

        public decimal Add()
        {
            return Getal1 + Getal2;
        }
        public decimal Subtract()
        {
            return Getal1 - Getal2;
        }
        public decimal Multiply()
        {
            return Getal1 * Getal2;
        }
        public decimal? Divide()
        {
            if(Getal2 != 0)
            {
                return Getal1 / Getal2;
            }
            else
            {
                return null;
            }
        }
    }
}
