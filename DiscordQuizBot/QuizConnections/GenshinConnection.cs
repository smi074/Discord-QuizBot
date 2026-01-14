using DiscordQuizBot.Models;
using DiscordQuizBot.Models.QuizModels;
using DiscordQuizBot.Repositories;
using DiscordQuizBot.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscordQuizBot.QuizConnections
{
    public class GenshinConnection : IQuizConnection
    {
        private readonly IDataCache dataCache;
        private Random random;

        public GenshinConnection(IDataCache dataCache)
        {
            this.dataCache = dataCache;
            random = new Random();
        }

        public Question GetQuestion()
        {
            GenshinCharacter c = dataCache.GenshinRecords[random.Next(dataCache.CountryRecords.Count)];
            Question question = new Question();
            question.Answer.Add(c.Name.ToLower().Trim());
            question.DisplayAnswer = c.Name;
            List<Fact> facts = new();
            question.Facts = facts;
            if (!string.IsNullOrEmpty(c.StarRarity)) facts.Add(new Fact($"**Star Rarity:** {c.StarRarity}", 0));
            if (!string.IsNullOrEmpty(c.Region)) facts.Add(new Fact($"**Region:** {c.Region}", 1));
            if (!string.IsNullOrEmpty(c.Vision)) facts.Add(new Fact($"**Vision:** {c.Vision}", 2));
            if (!string.IsNullOrEmpty(c.WeaponType)) facts.Add(new Fact($"**Weapon Type:** {c.WeaponType}", 1));
            if (!string.IsNullOrEmpty(c.ModelType)) facts.Add(new Fact($"**Model Type:** {c.ModelType}", 2));
            if (!string.IsNullOrEmpty(c.AscensionSpecialStat)) facts.Add(new Fact($"**Ascension Stat:** {c.AscensionSpecialStat}", 1));
            if (!string.IsNullOrEmpty(c.AscensionGem)) facts.Add(new Fact($"**Ascension Gem:** {c.AscensionGem}", 1));
            if (!string.IsNullOrEmpty(c.TalentMaterial)) facts.Add(new Fact($"**Talent Material:** {c.TalentMaterial}", 1));
            if (!string.IsNullOrEmpty(c.Affiliation)) facts.Add(new Fact($"**Affiliation:** {c.Affiliation}", 1));
            if (!string.IsNullOrEmpty(c.Birthday)) facts.Add(new Fact($"**Birthday:** {c.Birthday}", 1));
            if (!string.IsNullOrEmpty(c.ReleaseDate)) facts.Add(new Fact($"**Release Date:** {c.ReleaseDate}", 1));
            if (!string.IsNullOrEmpty(c.Constellation)) facts.Add(new Fact($"**Constellation:** {c.Constellation}", 2));
            if (!string.IsNullOrEmpty(c.SpecialDish)) facts.Add(new Fact($"**Special Dish:** {c.SpecialDish}", 1));
            if (!string.IsNullOrEmpty(c.AscensionSpecialty)) facts.Add(new Fact($"**Local Specialty:** {c.AscensionSpecialty}", 1));
            return question;
        }
    }
}
