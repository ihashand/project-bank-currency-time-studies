using System.Collections.Generic;

namespace zad2
{
    public partial class Bank
    {
        public class Kantor
        {
            List<decimal> euroList = new List<decimal>()
            {
                4.43m, 4.42m, 4.61m, 4.51m, 4.61m,
                4.42m, 4.41m, 4.61m, 4.54m, 4.62m,
                4.41m, 4.45m, 4.62m, 4.56m, 4.62m,
                4.47m, 4.45m, 4.60m, 4.58m, 4.65m,
                4.43m, 4.46m, 4.64m, 4.59m, 4.65m,
                4.48m, 4.45m, 4.69m, 4.50m, 4.66m,
                4.66m
            };

            List<decimal> dolarList = new List<decimal>()
            {
                3.43m, 3.42m, 3.61m, 3.51m, 3.61m,
                3.42m, 3.41m, 3.61m, 3.54m, 3.62m,
                3.41m, 3.45m, 3.62m, 3.56m, 3.62m,
                3.47m, 3.45m, 3.60m, 3.58m, 3.65m,
                3.43m, 3.46m, 3.64m, 3.59m, 3.65m,
                3.48m, 3.45m, 3.69m, 3.50m, 3.66m,
                3.66m
            };

            List<decimal> funtList = new List<decimal>()
            {
                5.43m, 5.42m, 5.61m, 5.51m, 5.61m,
                5.42m, 5.41m, 5.61m, 5.54m, 5.62m,
                5.41m, 5.45m, 5.62m, 5.56m, 5.62m,
                5.47m, 5.45m, 5.60m, 5.58m, 5.65m,
                5.43m, 5.46m, 5.64m, 5.59m, 5.65m,
                5.48m, 5.45m, 5.69m, 5.50m, 5.66m,
                5.66m
            };

            virtual public decimal getEuro(int dayOfMonth)
            {
                return euroList[dayOfMonth];
            }

            virtual public decimal getDolar(int dayOfMonth)
            {
                return dolarList[dayOfMonth];
            }

            virtual public decimal getFunt(int dayOfMonth)
            {
                return funtList[dayOfMonth];
            }
        }
    }
}
