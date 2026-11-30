using System;
using System.Collections.Generic;
using System.Text;

namespace Bangun_Ruangs
{
    internal class Tabung
    {
        public double luas(double r, double t)
        {
            return 2 * Math.PI * r * (t + r);
        }

        public double volume(double r, double t)
        {
            return Math.PI* r * r * t;
        }
    }
}
