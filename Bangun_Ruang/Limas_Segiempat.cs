using System;
using System.Collections.Generic;
using System.Text;

namespace Bangun_Ruang
{
    internal class Limas_Segiempat
    {
        public double luas(double ps, double ls, double a, double t)
        {
            return (ps * ls) + (4 * (0.5 * a * t));
        }

        public double volume(double pa, double la, double tl)
        {
            return (1.0 / 3.0 ) * pa * la * tl;
        }
    }
}
