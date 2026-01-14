using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace DiscordQuizBot.Models.QuizModels
{
    public class MTGCard
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        // This is the key to identifying single-faced cards
        [JsonPropertyName("layout")]
        public string Layout { get; set; }

        [JsonPropertyName("oracle_text")]
        public string OracleText { get; set; }

        [JsonPropertyName("power")]
        public string Power { get; set; }

        [JsonPropertyName("toughness")]
        public string Toughness { get; set; }

        [JsonPropertyName("loyalty")]
        public string Loyalty { get; set; }

        [JsonPropertyName("colors")]
        public List<string> Colors { get; set; }

        [JsonPropertyName("mana_cost")]
        public string ManaCost { get; set; }

        [JsonPropertyName("cmc")]
        public double Cmc { get; set; }

        [JsonPropertyName("type_line")]
        public string TypeLine { get; set; }

        [JsonPropertyName("set_name")]
        public string SetName { get; set; }

        [JsonPropertyName("rarity")]
        public string Rarity { get; set; }

        [JsonPropertyName("flavor_text")]
        public string FlavorText { get; set; }

        [JsonPropertyName("released_at")]
        public string ReleasedAt { get; set; }

        [JsonPropertyName("edhrec_rank")]
        public int? EdhrecRank { get; set; }

        [JsonPropertyName("image_uris")]
        public ImageUris ImageUris { get; set; }

        [JsonPropertyName("prices")]
        public Prices Prices { get; set; }

        [JsonPropertyName("legalities")]
        public Legalities Legalities { get; set; }
    }

    public class ImageUris
    {
        [JsonPropertyName("png")]
        public string Png { get; set; }

        [JsonPropertyName("art_crop")]
        public string ArtCrop { get; set; }
    }

    public class Prices
    {
        [JsonPropertyName("usd")]
        public string Usd { get; set; }

        [JsonPropertyName("eur")]
        public string Eur { get; set; }
    }

    public class Legalities
    {
        [JsonPropertyName("standard")]
        public string Standard { get; set; }

        [JsonPropertyName("modern")]
        public string Modern { get; set; }

        [JsonPropertyName("legacy")]
        public string Legacy { get; set; }

        [JsonPropertyName("commander")]
        public string Commander { get; set; }
    }
}
