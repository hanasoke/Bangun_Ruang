using System;
using System.Collections.Generic;
using System.Text;

namespace Bangun_Ruang
{
    internal class Limas_Segienam
    {
        public double luas(double s, double a, double tl)
        {
            return (2.598 * s * s) + (6 * (0.5 * a * tl));
        }

        public double volume(double s, double tl)
        {
            return (1.0 / 3.0) * (2.598 * s * s) * tl;
        }
    }
}
