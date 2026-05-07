using Milionar.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Milionar.Managers
{
    public static class SkoreManager
    {
        private static readonly string slozka =
           Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

        private static readonly string cesta = Path.Combine(slozka, "skore.json");

        public static List<VysledekHry> NactiSkore()
        {
            if (!File.Exists(cesta))
                return new List<VysledekHry>();

            string json = File.ReadAllText(cesta);

            if (string.IsNullOrWhiteSpace(json))
                return new List<VysledekHry>();

            return JsonSerializer.Deserialize<List<VysledekHry>>(json)
                   ?? new List<VysledekHry>();
        }

        public static void UlozSkore(List<VysledekHry> skore)
        {
            if (!Directory.Exists(slozka))
                Directory.CreateDirectory(slozka);

            string json = JsonSerializer.Serialize(skore, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(cesta, json);
        }

        public static void PridatVysledek(VysledekHry vysledek)
        {
            var skore = NactiSkore();
            skore.Add(vysledek);
            UlozSkore(skore);
        }

        public static int ZiskejHighScore()
        {
            var skore = NactiSkore();
            if (skore.Count == 0) return 0;

            return skore.Max(v => v.Castka);
        }
    }
}
