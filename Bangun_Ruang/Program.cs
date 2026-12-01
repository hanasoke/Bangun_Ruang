using Bangun_Ruangs;

namespace Bangun_Ruang
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Kubus kubus = new Kubus();
            Balok balok = new Balok();
            Prisma prisma = new Prisma();
            Limas_Segitiga limas_segitiga = new Limas_Segitiga();
            Limas_Segiempat limas_segiempat = new Limas_Segiempat();
            Limas_Segilima limas_segilima = new Limas_Segilima();
            Limas_Segienam limas_segienam = new Limas_Segienam();
            Tabung tabung = new Tabung();
            Kerucut kerucut = new Kerucut();
            Bola bola = new Bola();

            Console.WriteLine("==== List Bangun Ruang ====");

            Console.WriteLine("1. Kubus");
            Console.WriteLine("2. Balok");
            Console.WriteLine("3. Prisma");
            Console.WriteLine("4. Limas Segitiga");
            Console.WriteLine("5. Limas Segiempat");
            Console.WriteLine("6. Limas Segilima");
            Console.WriteLine("7. Limas Segienam");
            Console.WriteLine("8. Tabung");
            Console.WriteLine("9. Kerucut");
            Console.WriteLine("10. Bola");

            Console.Write("Pilih Bangun Ruang : ");
            double bangun_ruang = Convert.ToDouble(Console.ReadLine());

            if (bangun_ruang >= 11 )
            {
                Console.WriteLine("Silahkan pilih bangun ruang yang ada dilist");
            }
            else 
            {
                Console.Write("Mau Hitung Luas / Volume : ");
                string choose = Convert.ToString(Console.ReadLine());

                switch (bangun_ruang)
                {
                    case 1:
                        if (choose == "luas")
                        {
                            Console.Write("Masukkan ukuran rusuk kubus: ");
                            double r = Convert.ToDouble(Console.ReadLine());
                            double luas = kubus.luas_kubus(r);
                            Console.WriteLine($"Luas Kubus : {luas} cm");
                        }
                        else if (choose == "volume")
                        {
                            Console.Write("Masukkan ukuran rusuk kubus : ");
                            double r = Convert.ToDouble(Console.ReadLine());
                            double volume = kubus.volume_kubus(r);
                            Console.WriteLine($"Keliling Kubus : {volume} cm");
                        }

                        break;
                    case 2:
                        if (choose == "luas")
                        {
                            Console.Write("Masukkan ukuran panjang balok : ");
                            double p = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran lebar balok : ");
                            double l = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi balok : ");
                            double t = Convert.ToDouble(Console.ReadLine());
                            double luas = balok.luas_balok(p, l, t);
                            Console.WriteLine($"Luas Balok : {luas} cm");
                        }
                        else if (choose == "volume")
                        {
                            Console.Write("Masukkan ukuran panjang balok : ");
                            double p = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran lebar balok : ");
                            double l = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi balok : ");
                            double t = Convert.ToDouble(Console.ReadLine());
                            double volume = balok.volume_balok(p, l, t);
                            Console.WriteLine($"Volume Balok : {volume} cm");
                        }
                        break;
                    case 3:
                        if (choose == "luas")
                        {
                            Console.Write("Masukkan ukuran Luas alas prisma : ");
                            double la = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran Keliling atas prisma : ");
                            double ka = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi prisma : ");
                            double t = Convert.ToDouble(Console.ReadLine());
                            double luas = prisma.luas_prisma(la, ka, t);
                            Console.WriteLine($"Luas Prisma : {luas} cm");
                        } 
                        else if (choose == "volume")
                        {
                            Console.Write("Masukkan Ukuran Luas alas prisma : ");
                            double la = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran Tinggi prisma : ");
                            double t = Convert.ToDouble(Console.ReadLine());
                            double volume = prisma.volume_prisma(la, t);
                            Console.WriteLine($"Volume Prisma : {volume} cm");
                        }

                        break;
                    case 4:
                        if (choose == "luas")
                        {
                            Console.Write("Masukkan ukuran alas segitiga : ");
                            double a = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi segitiga : ");
                            double t = Convert.ToDouble(Console.ReadLine());
                            double luas = limas_segitiga.luas(a, t);
                            Console.WriteLine($"Luas Limas Segitiga : {luas} cm");
                        }
                        else if (choose == "volume")
                        {
                            Console.Write("Masukkan ukuran alas segitiga : ");
                            double a = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi segitiga : ");
                            double t = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi limas : ");
                            double tl = Convert.ToDouble(Console.ReadLine());
                            double volume = limas_segitiga.volume(a, t, tl);
                            Console.WriteLine($"Volume Limas Segitiga : {volume} cm");
                        }
                        break;
                    case 5:
                        if (choose == "luas")
                        {
                            Console.Write("Masukkan ukuran panjang sisi : ");
                            double ps = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran lebar sisi : ");
                            double ls = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran alas segitiga : ");
                            double a = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi segitiga : ");
                            double t = Convert.ToDouble(Console.ReadLine());
                            double luas = limas_segiempat.luas(ps, ls, a, t);
                            Console.WriteLine($"Luas Limas Segiempat : {luas} cm");
                        }
                        else if (choose == "volume")
                        {
                            Console.Write("Masukkan ukuran panjang alas : ");
                            double pa = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran lebar alas : ");
                            double la = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi lima : ");
                            double tl = Convert.ToDouble(Console.ReadLine());
                            double volume = limas_segiempat.volume(pa, la, tl);
                            Console.WriteLine($"Volume Limas Segiempat : {volume} cm");
                        }
                        break;
                    case 6:
                        if (choose == "luas")
                        {
                            Console.Write("Masukkan ukuran sisi : ");
                            double s = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran alas segitiga : ");
                            double a = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi segitiga : ");
                            double t = Convert.ToDouble(Console.ReadLine());
                            double luas = limas_segilima.luas(s, a, t);
                            Console.WriteLine($"Luas Limas Segilima : {luas} cm");
                        }
                        else if (choose == "volume")
                        {
                            Console.Write("Masukkan ukuran sisi : ");
                            double s = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi limas : ");
                            double tl = Convert.ToDouble(Console.ReadLine());
                            double volume = limas_segilima.volume(s, tl);
                            Console.WriteLine($"Volume Limas Segilima : {volume} cm");
                        }
                        break;
                    case 7:
                        if (choose == "volume")
                        {
                            Console.Write("Masukkan ukuran sisi : ");
                            double s = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi limas : ");
                            double tl = Convert.ToDouble(Console.ReadLine());
                            double volume = limas_segienam.volume(s, tl);
                            Console.WriteLine($"Volume Limas Segienam : {volume} cm");
                        }
                        else if (choose == "luas")
                        {
                            Console.Write("Masukkan ukuran sisi : ");
                            double s = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran alas segitiga : ");
                            double a = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi segitiga : ");
                            double t = Convert.ToDouble(Console.ReadLine());
                            double luas = limas_segienam.luas(s, a, t);
                            Console.WriteLine($"Luas Limas Segienam : {luas}");
                        }
                        break;
                    case 8:
                        if (choose == "luas")
                        {
                            Console.Write("Masukkan ukuran jari - jari tabung : ");
                            double r = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi tabung : ");
                            double t = Convert.ToDouble(Console.ReadLine());
                            double luas = tabung.luas(r, t);
                            Console.WriteLine($"Luas Tabung : {luas} cm");
                        }
                        else if (choose == "volume")
                        {
                            Console.Write("Masukkan ukuran jari - jari tabung : ");
                            double r = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi tabung : ");
                            double t = Convert.ToDouble(Console.ReadLine());
                            double volume = tabung.volume(r, t);
                            Console.WriteLine($"Volume Tabung : {volume} cm");
                        }
                        break;
                    case 9:
                        if (choose == "luas")
                        {
                            Console.Write("Masukkan ukuran jari - jari kerucut : ");
                            double r = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi kerucut : ");
                            double t = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran garis pelukis kerucut : ");
                            double s = Convert.ToDouble(Console.ReadLine());
                            double luas = kerucut.luas(r, t, s);
                            Console.WriteLine($"Luas Kerucut : {luas} cm");

                        }
                        else if (choose == "volume")
                        {
                            Console.Write("Masukkan ukuran jari - jari kerucut : ");
                            double r = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Masukkan ukuran tinggi kerucut : ");
                            double t = Convert.ToDouble(Console.ReadLine());
                            double volume = kerucut.volume(r, t);
                            Console.WriteLine($"Volume Kerucut : {volume} cm");
                        }
                        break;
                    case 10:
                        if (choose == "luas")
                        {
                            Console.Write("Masukkan ukuran jari - jari bola : ");
                            double r = Convert.ToDouble(Console.ReadLine());
                            double luas = bola.luas(r);
                            Console.WriteLine($"Luas Bola : {luas} cm");

                        }
                        else if (choose == "volume")
                        {
                            Console.Write("Masukkan ukuran jari - jari bola : ");
                            double r = Convert.ToDouble(Console.ReadLine());
                            double volume = bola.volume(r);
                            Console.WriteLine($"Volume Bola : {volume} cm");
                        }

                        break;
                            
                }
            }
           
        }
    }
}
