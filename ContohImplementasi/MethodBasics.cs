using System;
using System.Collections.Generic;
using System.Text;

namespace ContohImplementasi
{
    public class MethodBasics
    {
        // 1. Method standar dengan blok tubuh
        public static decimal HitungPajak(decimal harga, decimal tarif)
        {
            return harga * tarif;
        }
        // 2. Expression-bodied member (=>) untuk logika ringkas satu baris
        public static decimal HitungTotal(decimal harga) =>
        harga + HitungPajak(harga, 0.11m);
        // 3. Method void (tanpa return value)
        public static void CetakGaris(int panjang) =>
        Console.WriteLine(new string('=', panjang));
    }
}
