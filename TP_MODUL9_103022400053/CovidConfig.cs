using System.Text.Json;

namespace TP_MODUL9_103022400053
{
    internal class CovidConfig
    {
        public class CovidConfigData
        {
            public string satuan_suhu { get; set; }
            public int batas_hari_deman { get; set; }
            public string pesan_ditolak { get; set; }
            public string pesan_diterima { get; set; }
        }
        public CovidConfigData config;
        private const string filePath = "covid_config.json";
        public CovidConfig()
        {
            try
            {
                ReadConfigFile();
            }
            catch (Exception)
            {
                SetDefault();
                WriteConfigFile();
            }
        }
        private void ReadConfigFile()
        {
            string configJsonData = File.ReadAllText(filePath);
            config = JsonSerializer.Deserialize<CovidConfigData>(configJsonData);
        }
        private void SetDefault()
        {
            config = new CovidConfigData()
            {
                satuan_suhu = "celcius",
                batas_hari_deman = 14,
                pesan_ditolak = "Anda tidak diperbolehkan masuk ke dalam gedung ini",
                pesan_diterima = "Anda dipersilahkan untuk masuk ke dalam gedung ini"
            };
        }
        private void WriteConfigFile()
        {
            JsonSerializerOptions options = new JsonSerializerOptions()
            {
                WriteIndented = true
            };
            string jsonString = JsonSerializer.Serialize(config, options);
            File.WriteAllText(filePath, jsonString);
        }
        public void UbahSatuan()
        {
            if (config.satuan_suhu == "celcius")
            {
                config.satuan_suhu = "fahrenheit";
            }
            else if (config.satuan_suhu == "fahrenheit")
            {
                config.satuan_suhu = "celcius";
            }
            WriteConfigFile();
        }
    }
}
