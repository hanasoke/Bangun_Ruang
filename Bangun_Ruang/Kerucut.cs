using System;
using System.Collections.Generic;
using System.Text;

namespace Bangun_Ruang
{
    internal class Kerucut
    {
        public double luas(double r, double t, double s)
        {
            return Math.PI * r * (r + s);
        }

        public double volume(double r, double t)
        {
            return (1.0 / 3.0 ) * Math.PI * r * r * t;
        }
    }
}
