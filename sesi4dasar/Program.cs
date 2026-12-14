using sesi4dasar;

//// ref: Memodifikasi variabel saldo secara langsung
//static void TambahBonus(ref decimal saldo, decimal bonus)
//{
//    saldo += bonus;
//}

//static decimal HitungBonus(decimal saldo, decimal bonus)
//{
//    return saldo + bonus;
//}
//// out: Mengembalikan status + output nilai
//static bool CobaProsesTarik(
//    decimal saldo, decimal nominal, out string pesan)
//{
//    if (nominal <= 0)
//    {
//        pesan = "Nominal harus lebih dari 0"; 
//        return false;
//    }
//    if (nominal > saldo)
//    {
//        pesan = "Saldo tidak mencukupi"; 
//        return false;
//    }
//    pesan = "Transaksi berhasil"; return true;
//}

//decimal saldoSaya = 100_000m;
//Console.Write("Masukan Saldo:");
//saldoSaya = decimal.Parse(Console.ReadLine());
//decimal bonus = 25_000m;
//Console.Write("Masukan Bonus:");
//bonus = decimal.Parse(Console.ReadLine());

//decimal saldoBaru = HitungBonus(saldoSaya, bonus);

//TambahBonus(ref saldoSaya, bonus);


//Console.WriteLine("Saldo Anda: {0}", saldoSaya);
//Console.WriteLine("Bonus Anda: {0:N0}", bonus);
//Console.WriteLine("Saldo Baru: {0:N0}", saldoBaru);
//Console.Write("Masukan Nominal Tarik:");
//decimal nominalTarik = decimal.Parse(Console.ReadLine());

//bool ok = CobaProsesTarik(saldoSaya, nominalTarik,out string info);
//if (ok)
//{
//    saldoSaya -= nominalTarik;
//    Console.WriteLine(info);
//    Console.WriteLine("Saldo Anda: {0:N0}", saldoSaya);
//}
//else
//{
//    Console.WriteLine(info);
//}



TransferDana.Transfer("123456", 250000m);
TransferDana.Transfer("123456", 250000m, "Bayar Kost");
TransferDana.Transfer(014, "987654", 500000m); // Memanggil Overload 3 yang sebelumnya belum terpakai

