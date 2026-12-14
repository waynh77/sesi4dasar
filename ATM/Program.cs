decimal saldo = 1_000_000m;
while (true)
{
    TampilkanMenu();
    string? menu = Console.ReadLine()?.Trim();
    if (menu == "0") break;
    ProsesPilihan(menu, ref saldo);
}

static void TampilkanMenu() =>
    Console.Write("\n[1] Cek Saldo  [2] Setor  [3] Tarik  [0] Keluar\nPilih: ");

static void ProsesPilihan(string? menu, ref decimal saldo)
{
    switch (menu)
    {
        case "1": Console.WriteLine($"Saldo Anda: Rp{saldo:N0}"); break;
        case "2": if (BacaNominal(out var s)) { saldo += s; CetakResi("SETOR", s, saldo); } break;
        case "3":
            if (BacaNominal(out var t) && Tarik(ref saldo, t, out var msg)) CetakResi("TARIK", t, saldo);
            else Console.WriteLine("Transaksi gagal / saldo tidak cukup."); break;
        default: Console.WriteLine("Menu tidak valid."); break;
    }
}
static bool BacaNominal(out decimal nilai) { 
    Console.Write("Nominal: "); 
    return decimal.TryParse(Console.ReadLine(), out nilai) && nilai > 0; }

static bool Tarik(ref decimal s, decimal n, out string p) 
{ 
    if (n > s) 
    { 
        p = "Kurang"; 
        return false; 
    } 
    s -= n; 
    p = "OK"; 
    return true; 
}
static void CetakResi(string jenis, decimal nom, decimal sisa, string bank = "NET-BANK") =>
    Console.WriteLine($"[{bank}] {jenis}: Rp{nom:N0} | Sisa Saldo: Rp{sisa:N0}");
