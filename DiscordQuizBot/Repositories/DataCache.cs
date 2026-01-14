using DiscordQuizBot.Helpers;
using DiscordQuizBot.Models.QuizModels;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DiscordQuizBot.Repositories
{
    public class DataCache : IDataCache
    {
        private readonly IConfiguration config;
        private string MTGFilePath { get; set; }
        private string CountriesPath { get; set; }
        private string GenshinPath { get; set; }


        //This is just going to be a somewhat messy object to contain any cached data we need to load

        public DataCache(IConfiguration config)
        {

            this.config = config;
            MTGFilePath = config["MTGJSONFilePath"];
            CountriesPath = config["CountryFilePath"];
            GenshinPath = config["GenshinFilePath"];
            GetMTGCards();
            GetCountries();
            GetGenshin();

        }

        public List<MTGCard> MTGCards { get; set; }
        public List<CountryRecord> CountryRecords { get; set; } = new();
        public List<GenshinCharacter> GenshinRecords { get; set; } = new();
        public void GetGenshin()
        {
            CSVProvider csv = new CSVProvider(GenshinPath);
            csv.DropRow(0);
            foreach (row r in csv.rows)
            {
                GenshinCharacter record = new GenshinCharacter();
                record.Name = r.item[0];
                record.StarRarity = r.item[1];
                record.Region = r.item[2];
                record.Vision = r.item[3];
                record.WeaponType = r.item[4];
                record.ReleaseDate = r.item[5];
                record.ModelType = r.item[6];
                record.Constellation = r.item[7];
                record.Birthday = r.item[8];
                record.SpecialDish = r.item[9];
                record.Affiliation = r.item[10];
                record.AscensionSpecialty = r.item[11];
                record.AscensionGem = r.item[12];
                record.TalentMaterial = r.item[13];
                record.AscensionSpecialStat = r.item[14];
                GenshinRecords.Add(record);
            }
        }


        public void GetCountries()
        {
            CSVProvider csv = new CSVProvider(CountriesPath);
            csv.DropRow(0);
            foreach (row r in csv.rows)
            {
                CountryRecord record = new CountryRecord();
                record.Country = r.item[0];
                record.Location = r.item[1];
                record.MapReferences = r.item[2];
                record.TotalArea = r.item[3];
                record.Coastline = r.item[4];
                record.Climate = r.item[5];
                record.Terrain = r.item[6];
                record.PopulationTotal = r.item[7];
                record.Languages = r.item[8];
                record.Religions = r.item[9];
                record.Literacy = r.item[10];
                record.CapitalName = r.item[11];
                record.CapitalTimeDifference = r.item[12];
                record.NationalSymbols = r.item[13];
                record.RealGDPPerCapita = r.item[14];
                record.Industries = r.item[15];
                record.ImportPartners = r.item[16];
                if (r.item.Count >= 18) record.MilitaryExpenditures = r.item[17];
                if (r.item.Count >= 19) record.MajorLakes = r.item[18];
                if (r.item.Count >= 20) record.MoodyRating = r.item[19];
                if(r.item.Count>=21) record.TotalPorts = r.item[20];
                CountryRecords.Add(record);
             

            }

        }
        public void GetMTGCards()
        {
            string jsonContent = File.ReadAllText(MTGFilePath);

            var allCards = JsonSerializer.Deserialize<List<MTGCard>>(jsonContent);

            // Filter the list to only include usable single-faced cards
            MTGCards = allCards
                .Where(c => c.Layout == "normal"
                         && c.ImageUris != null
                         && !c.TypeLine.Contains("Token")
                         && !c.TypeLine.Contains("Emblem"))
                .ToList();
        }

    }
}
