using System;
using System.Collections.Generic;
using System.Text;

namespace Bangun_Ruang
{
    internal class Limas_Segienam
    {
        public double luas(double s, double a, double t)
        {
            return (2.598 * s * s) + (6 * (0.5 * a * t));
        }

        public double volume(double s, double t)
        {
            return 0.33 * (2.598 * s * s) * t;
        }
    }
}
