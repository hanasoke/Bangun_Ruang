using System;
using System.Collections.Generic;
using System.Text;

namespace Bangun_Ruang
{
    internal class Limas_Segilima
    {
        public double luas(double s, double a, double t)
        {
            return (1.72 * s * s) + (5 * (0.5 * a * t));
        }

        public double volume(double s, double tl)
        {
            return (1.0 / 3.0) * (1.72 * s * s) * tl;
        }
    }
}
