using DiscordQuizBot.Models;
using DiscordQuizBot.Models.QuizModels;
using DiscordQuizBot.Repositories;
using DiscordQuizBot.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DiscordQuizBot.QuizConnections
{
    public class MTGQuizConnection : IQuizConnection
    {
        public MTGQuizConnection(IDataCache dc)
        {
            Dc = dc;
        }

        public IDataCache Dc { get; }

        public Question GetQuestion()
        {
            MTGCard c = Dc.MTGCards[Random.Shared.Next(Dc.MTGCards.Count)];
            List<Fact> facts = new();

            if (c.SetName == "Unknown Event")
            {
                c = Dc.MTGCards[Random.Shared.Next(Dc.MTGCards.Count)];
            }

            if (c.TypeLine.Contains("Planeswalker"))
            {
                facts.Add(new Fact { FactText = $"The card is a Planeswalker.", Gamestage = 0 });
                facts.Add(new Fact { FactText = $"The card has a printed Loyalty value of {c.Loyalty}.", Gamestage = 1 });
            }
            else
            {
                string[] parts = c.TypeLine.Split(" — ", StringSplitOptions.TrimEntries);
                facts.Add(new Fact { FactText = $"The card's main type(s) are: {parts[0]}.", Gamestage = 0 });
                if (parts.Length > 1)
                {
                    facts.Add(new Fact { FactText = $"The card's subtype(s) are: {parts[1]}.", Gamestage = 1 });
                }
            }


            if (!string.IsNullOrEmpty(c.Power) && !string.IsNullOrEmpty(c.Toughness))
            {
                facts.Add(new Fact { FactText = $"The card's Power is {c.Power}.", Gamestage = 1 });
                facts.Add(new Fact { FactText = $"The card's Toughness is {c.Toughness}.", Gamestage = 1 });
            }

            if (!string.IsNullOrEmpty(c.OracleText))
            {
                string o = GetMaskedOracleText(c.Name, c.OracleText);
                string[] parts = o.Split("\n", StringSplitOptions.TrimEntries);
                if (parts.Length > 0)
                {
                    foreach (string part in parts)
                    {
                        facts.Add(new Fact { FactText = $"The card has the ability: {part}.", Gamestage = 1 });
                    }
                }
                else
                {
                    facts.Add(new Fact { FactText = $"This card has no abilities.", Gamestage = 1 });
                }
            }

            if (!string.IsNullOrEmpty(c.FlavorText))
            {
                facts.Add(new Fact { FactText = $"The card's flavour text is:\n\"*{c.FlavorText}*\"\n", Gamestage = 2 });
            }

            if (c.Prices.Eur != null && c.Prices.Usd != null)
            {
                facts.Add(new Fact { FactText = $"The card's market prices are: {c.Prices.Eur} EUR, {c.Prices.Usd} USD", Gamestage = 1 });
            }

            if (c.EdhrecRank != null)
            {
                facts.Add(new Fact { FactText = $"The card is ranked {c.EdhrecRank} on EDHRec.", Gamestage = 1 });
            }

            string colors = ColorToStringHelper(c.Colors);
            facts.Add(new Fact { FactText = $"The card's colour(s) are: {colors}.", Gamestage = 1 });

            string maskedName = GetMaskedName(c.Name);
            facts.Add(new Fact { FactText = $"Hangman structure of the Name:\n``{maskedName}``\n", Gamestage = 2 });

            string[] words = c.Name.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            int wordCount = words.Length;
            facts.Add(new Fact { FactText = $"The card's Name consists of {wordCount} words total.", Gamestage = 1 });


            if (wordCount > 2) // more than 3 words
            {
                facts.Add(new Fact { FactText = $"The name is more than 3 words long. Its first word is: **{words[0]}**.", Gamestage = 2 });
                facts.Add(new Fact { FactText = $"The name is more than 3 words long. Its last word is: **{words.Last()}**.", Gamestage = 2 });
            }
            else
            {
                facts.Add(new Fact { FactText = $"The name is less than 3 words long. Its 3 first letters are: **{(c.Name.Length >= 3 ? c.Name.Substring(0, 3) : c.Name)}**.", Gamestage = 2 });
                facts.Add(new Fact { FactText = $"The name is less than 3 words long. Its final 3 letters are: **{(c.Name.Length >= 3 ? c.Name.Substring(c.Name.Length - 3) : c.Name)}**.", Gamestage = 2 });
            }

            facts.Add(new Fact { FactText = $"The card's CMC is {c.Cmc}.", Gamestage = 0 });
            facts.Add(new Fact { FactText = $"The card's mana cost is {c.ManaCost}.", Gamestage = 1 });
            facts.Add(new Fact { FactText = $"The card was most recently printed in {c.SetName}.", Gamestage = 1 });
            facts.Add(new Fact { FactText = $"The card's Rarity is {c.Rarity}.", Gamestage = 1 });
            facts.Add(new Fact { FactText = $"Art crop of the card's art: {c.ImageUris.ArtCrop} ", Gamestage = 2 });
            facts.Add(new Fact { FactText = $"The card's Name starts with: {c.Name[0]}.", Gamestage = 1 });

            facts.Add(new Fact { FactText = $"The card's legality is as follows:\n" +
                $"{"Standard:".PadRight(12)} {GetLegalityEmoji(c.Legalities.Standard)}    {"Modern:".PadRight(12)} {GetLegalityEmoji(c.Legalities.Modern)}\n" +
                $"{"Commander:".PadRight(12)} {GetLegalityEmoji(c.Legalities.Commander)} {"Legacy:".PadRight(12)} {GetLegalityEmoji(c.Legalities.Legacy)}\n",
                Gamestage = 1 });


            Question q = new Question
            {
                DisplayAnswer = c.Name,
                Answer = [c.Name.ToLower()],
                AnswerImage = c.ImageUris.Png,
                Facts = facts,
            };

            return q;
        }

        public string GetLegalityEmoji(string status)
        {
            return status switch
            {
                "legal" => "✅",
                "restricted" => "⚠️", // Restricted in Vintage
                _ => "❌"            // Covers "not_legal", "banned", or null
            };
        }

        public string ColorToStringHelper(List<string> colors)
        {
            if (colors == null || colors.Count == 0)
                return "Colorless";

            // Map the single character codes to full names
            var colorMap = new Dictionary<string, string>
    {
        { "W", "White" },
        { "U", "Blue" },
        { "B", "Black" },
        { "R", "Red" },
        { "G", "Green" }
    };

            // 1. Convert codes to names: ["W", "U"] -> ["White", "Blue"]
            // 2. Join them: "White, Blue"
            return string.Join(", ", colors.Select(c => colorMap.ContainsKey(c) ? colorMap[c] : "Unknown"));
        }

        public string GetMaskedName(string name)
        {
            if (string.IsNullOrEmpty(name)) return string.Empty;

            StringBuilder masked = new StringBuilder();

            foreach (char c in name)
            {
                // Keep spaces, hyphens, and commas visible as "structure" clues
                if (char.IsWhiteSpace(c) || char.IsPunctuation(c))
                {
                    masked.Append(c);
                }
                else
                {
                    // Replace letters and numbers with an underscore
                    masked.Append('_');
                }
            }

            return masked.ToString();
        }

        public string GetMaskedOracleText(string fullName, string oracleText)
        {
            if (string.IsNullOrEmpty(oracleText)) return "";

            // 1. Split name into parts
            var parts = fullName.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string firstName = parts[0];

            // 2. Fix for "The": If the first word is "The", "A", or "An", 
            // we use the second word as the "First Name" (if it exists).
            string[] articles = { "the", "a", "an" };
            if (articles.Contains(firstName.ToLower()) && parts.Length > 1)
            {
                firstName = parts[1];
            }

            // 3. Create our list of names to mask (Full Name and our filtered First Name)
            var nameParts = new List<string> { fullName };

            // Only add the first name if it's not a common article 
            // (This handles cards named just "The ...")
            if (!articles.Contains(firstName.ToLower()))
            {
                nameParts.Add(firstName);
            }

            var sortedNames = nameParts.Distinct().OrderByDescending(n => n.Length);

            string processedText = oracleText;

            foreach (var name in sortedNames)
            {
                // Matches the name plus optional possessive
                string pattern = $@"\b{Regex.Escape(name)}(?:'s|’s)?\b";
                processedText = Regex.Replace(processedText, pattern, "XXX", RegexOptions.IgnoreCase);
            }

            return processedText;
        }
    }
}
