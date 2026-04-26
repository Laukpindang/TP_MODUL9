using TP_MODUL9_103022400053;

CovidConfig covidConfig = new CovidConfig();

Console.WriteLine("==================== INPUT PERTAMA ====================");

Console.Write($"Berapa suhu badan anda saat ini? Dalam nilai {covidConfig.config.satuan_suhu}: ");
double suhu = double.Parse(Console.ReadLine());

Console.Write("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala demam? ");
int hariDemam = int.Parse(Console.ReadLine());

bool kondisiAman = false;

if (covidConfig.config.satuan_suhu == "celcius")
{
    if (suhu >= 36.5 && suhu <= 37.5)
    {
        kondisiAman = true;
    }
}
else if (covidConfig.config.satuan_suhu == "fahrenheit")
{
    if (suhu >= 97.7 && suhu <= 99.5)
    {
        kondisiAman = true;
    }
}

bool kondisiHariAman = hariDemam < covidConfig.config.batas_hari_deman;

Console.WriteLine("\n==================== HASIL ====================");
if (kondisiAman && kondisiHariAman)
{
    Console.WriteLine(covidConfig.config.pesan_diterima);
}
else
{
    Console.WriteLine(covidConfig.config.pesan_ditolak);
}

Console.WriteLine("\n==================== GANTI SATUAN ====================");
Console.WriteLine($"Satuan suhu awal: {covidConfig.config.satuan_suhu}");

covidConfig.UbahSatuan();

Console.WriteLine($"Satuan suhu setelah diubah: {covidConfig.config.satuan_suhu}");

Console.WriteLine("\n==================== INPUT KEDUA ====================");

Console.Write($"Berapa suhu badan anda saat ini? Dalam nilai {covidConfig.config.satuan_suhu}: ");
suhu = double.Parse(Console.ReadLine());

Console.Write("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala demam? ");
hariDemam = int.Parse(Console.ReadLine());

kondisiAman = false;

if (covidConfig.config.satuan_suhu == "celcius")
{
    if (suhu >= 36.5 && suhu <= 37.5)
    {
        kondisiAman = true;
    }
}
else if (covidConfig.config.satuan_suhu == "fahrenheit")
{
    if (suhu >= 97.7 && suhu <= 99.5)
    {
        kondisiAman = true;
    }
}

kondisiAman = hariDemam < covidConfig.config.batas_hari_deman;

Console.WriteLine("\n==================== HASIL SETELAH GANTI SATUAN ====================");
if (kondisiAman && kondisiHariAman)
{
    Console.WriteLine(covidConfig.config.pesan_diterima);
}
else
{
    Console.WriteLine(covidConfig.config.pesan_ditolak);
}