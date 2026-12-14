using System;
using System.Collections.Generic;
using System.Text;

namespace sesi4dasar
{
    public static class TransferDana
    {
        // Overload 1: Transfer standar tanpa berita
        public static void Transfer(string tujuan, decimal nominal)
        {
            Console.WriteLine($"Transfer Rp{nominal:N0} ke {tujuan}");
        }

        // Overload 2: Transfer dengan catatan transaksi
        public static void Transfer(string tujuan, decimal nominal, string berita)
        {
            Console.WriteLine($"Transfer Rp{nominal:N0} ke {tujuan} [{berita}]");
        }

        // Overload 3: Transfer dengan kode bank berbeda
        public static void Transfer(int kodeBank, string rekening, decimal nominal)
        {
            Console.WriteLine($"Antar-Bank ({kodeBank}) {rekening}: Rp{nominal:N0}");
        }
    }
}
