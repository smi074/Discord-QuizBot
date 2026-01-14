using Discord;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscordQuizBot.Models.QuizModels
{
    public class Pokemon
    {
        public int id { get; set; }
        public string name { get; set; }
        public int height { get; set; } //given in decimeters
        public int weight { get; set; } //given in hectograms
        public List<PokemonAbility> abilities { get; set; }
        public List<PokemonHeldItem> held_items { get; set; }
        public List<PokemonMove> moves { get; set; }
        public PokemonSprites sprites { get; set; }
        public List<PokemonStat> stats { get; set; }
        public List<PokemonType> types { get; set; }

    }
    public class PokemonSpecies
    {
        public int id { get; set; }
        public string name { get; set; }
        public int gender_rate { get; set; } // chance of the pokemon being female, given in eights (x/8 chance). -1 for genderless
        public int capture_rate { get; set; } // 1-255, higher number = easier to catch
        public bool is_baby { get; set; }
        public bool is_legendary { get; set; }
        public bool is_mythical { get; set; }
        public bool has_gender_differences { get; set; } // Visual gender differences
        public bool forms_switchable { get; set; } // if it has multiple forms and can switch between them
        public List<NamedAPIResource> egg_groups { get; set; }
        public NamedAPIResource color { get; set; } // Color according to pokedex searching
        public NamedAPIResource shape { get; set; }
        public NamedAPIResource evolves_from_species { get; set; }
        public NamedAPIResource habitat {  get; set; }
        public NamedAPIResource generation { get; set; } // gen it was introduced in
        public List<Name> names { get; set; } // this pokemons name in different languages
        public List<PalParkEncounterArea> pal_park_encounters { get; set; }
        public List<FlavorText> flavor_text_entries { get; set; }
        public List<Genus> genera {  get; set; } // ex Celfairy = The Fairy Pokemon, in different languages
        public List<PokemonSpeciesVariety> varieties {  get; set; }

    }
    public class LocationAreaEncounter
    {
        public NamedAPIResource location_area { get; set; }
        public List<VersionEncounterDetail> version_details { get; set; }
    }


    public class NamedAPIResource
    {
        public string name { get; set; }
        public string url { get; set; }
    }
    public class PokemonAbility
    {
        public bool is_hidden { get; set; }
        public int slot { get; set; }
        public NamedAPIResource ability { get; set; }

    }
    public class PokemonHeldItem
    {
        public NamedAPIResource item { get; set; }
        public List<PokemonHeldItemVersion> version_details { get; set; }
    }
    public class PokemonHeldItemVersion
    {
        public NamedAPIResource version { get; set; }
        public int rarity { get; set; }
    }
    public class PokemonMove
    {
        public NamedAPIResource move { get; set; }
        public List<PokemonMoveVersion> version_group_details { get; set; }
    }
    public class PokemonMoveVersion
    {
        public NamedAPIResource move_learn_method { get; set; }
        public NamedAPIResource version_group { get; set; }
        public int level_learned_at { get; set; }
        public int? order {  get; set; }
    }
    public class PokemonSprites
    {
        public string front_default {  get; set; }
    }
    public class PokemonStat
    {
        public NamedAPIResource stat { get; set; }
        public int effort { get; set; } // EV
        public int base_stat { get; set; } // Base value of the stat
    }
    public class PokemonType
    {
        public int slot { get; set; }
        public NamedAPIResource type { get; set; }
    }
    public class Name
    {
        public string name { get; set; }
        public NamedAPIResource language { get; set; }
    }
    public class PalParkEncounterArea
    {
        public int base_score { get; set; } // score it's worth when caught
        public int rate { get; set; } // base rate for encountering
        public NamedAPIResource area { get; set; } // name of pal park area
    }
    public class FlavorText
    {
        public string flavor_text { get; set; }
        public NamedAPIResource language { get; set; }
        public NamedAPIResource version { get; set; }
    }
    public class Genus
    {
        public string genus { get; set; } // ex The Fairy Pokemon
        public NamedAPIResource language { get; set; }
    }
    public class PokemonSpeciesVariety
    {
        public bool is_default { get; set; }
        public NamedAPIResource pokemon { get; set; }
    }
    public class VersionEncounterDetail
    {
        public NamedAPIResource version { get; set; }
        public List<Encounter> encounter_details { get; set; }
    }
    public class Encounter
    {
        public int min_level { get; set; }
        public int max_level { get; set; }
        public List<NamedAPIResource> condition_values { get; set; }
        public int chance { get; set; }
        public NamedAPIResource method { get; set; }
    }
}
