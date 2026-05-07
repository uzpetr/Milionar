using Milionar.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Milionar.Services
{
    public class OtazkaService
    {
        private Random rnd = new Random();

        public List<T> NactiOtazky<T>(string soubor)
        {
            string cesta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", soubor);

            string json = File.ReadAllText(cesta);

            var options = new JsonSerializerOptions();
            options.Converters.Add(new JsonStringEnumConverter());

            var data = JsonSerializer.Deserialize<List<T>>(json, options);

            return data.OrderBy(x => rnd.Next()).ToList();
        }
    }
}

   
