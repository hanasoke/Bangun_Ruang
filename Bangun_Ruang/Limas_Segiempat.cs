using System;
using System.Collections.Generic;
using System.Text;

namespace Bangun_Ruang
{
    internal class Limas_Segiempat
    {
        public double luas(double pa, double la, double a, double t)
        {
            return (pa * la) + (4 * (0.5 * a * t));
        }

        public double volume(double pa, double la, double tl)
        {
            return 0.33 * pa * la * tl;
        }
    }
}
