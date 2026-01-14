using Discord;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace DiscordQuizBot.Models.QuizModels
{
    public class CountryRecord
    {

        public string Country { get; set; }

        // Geography (Indices 1-6, 19)
        public string Location { get; set; }
        public string MapReferences { get; set; }
        public string TotalArea { get; set; }
        public string Coastline { get; set; }
        public string Climate { get; set; }
        public string Terrain { get; set; }
        public string MajorLakes { get; set; }

        // People and Society (Indices 7-10)
        public string PopulationTotal { get; set; }
        public string Languages { get; set; }
        public string Religions { get; set; }
        public string Literacy { get; set; }

        // Government (Indices 12-14)
        public string CapitalName { get; set; }
        public string CapitalTimeDifference { get; set; }
        public string NationalSymbols { get; set; }

        // Economy (Indices 15-17, 20)
        public string RealGDPPerCapita { get; set; }
        public string Industries { get; set; }
        public string ImportPartners { get; set; }
        public string MoodyRating { get; set; }

        // Misc (Indices 11, 18, 21)

        public string MilitaryExpenditures { get; set; }
        public string TotalPorts { get; set; }


    }
}
