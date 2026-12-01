using System;
using System.Collections.Generic;
using System.Text;

namespace Bangun_Ruang
{
    internal class Bola
    {
        public double luas(double r)
        {
            return 4 * Math.PI * r * r;
        }

        public double volume(double r)
        {
            return (4.0 / 3.0) * Math.PI * r * r * r;
        }
    }
}
