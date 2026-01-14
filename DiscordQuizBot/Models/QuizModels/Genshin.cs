using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace DiscordQuizBot.Models.QuizModels
{

    public class GenshinCharacter
    {
        // Basic Info
        public string Name { get; set; }
        public string StarRarity { get; set; }
        public string Region { get; set; }
        public string Vision { get; set; }
        public string WeaponType { get; set; }

        // Lore/Details
        public string ReleaseDate { get; set; }
        public string ModelType { get; set; } // Renamed from 'model' to avoid keyword conflict
        public string Constellation { get; set; }
        public string Birthday { get; set; } // Stored as string since years aren't fixed
        public string SpecialDish { get; set; }
        public string Affiliation { get; set; }

        // Progression/Materials
        public string AscensionSpecialty { get; set; }
        public string AscensionGem { get; set; } // Mapping from 'ascension_gem_0-1'
        public string TalentMaterial { get; set; } // Mapping from 'talent_material_1-2'
        public string AscensionSpecialStat { get; set; }
    }
}
