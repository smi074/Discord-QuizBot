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
    public class CountriesConnection : IQuizConnection
    {
        private readonly IDataCache dataCache;
        private Random random;

        public CountriesConnection(IDataCache dataCache)
        {
            this.dataCache = dataCache;
            random = new Random();
        }
        public Question GetQuestion()
        {
            CountryRecord c = dataCache.CountryRecords[random.Next(dataCache.CountryRecords.Count)];
            Question question = new Question();
            question.Answer.Add(c.Country.ToLower().Trim());
            question.DisplayAnswer = c.Country;
            List<Fact> facts = new();
            question.Facts = facts;
            if(c.Location!="")facts.Add(new Fact($"**Location :** {c.Location}",2));
            if (c.MapReferences != "") facts.Add(new Fact($"**Region :** {c.MapReferences}", 0));
            if (c.TotalArea != "") facts.Add(new Fact($"**Area :** {c.TotalArea}", 0));
            if (c.Coastline != "") facts.Add(new Fact($"**Coast Line :** {c.Coastline}", 1));
            if (c.Climate != "") facts.Add(new Fact($"**Climate :** {c.Climate}", 1));
            if (c.Terrain != "") facts.Add(new Fact($"**Terrain :** {c.Terrain}", 1));
            if (c.MajorLakes != "") facts.Add(new Fact($"**Major Lakes :** {c.MajorLakes}", 1));
            if (c.PopulationTotal != "") facts.Add(new Fact($"**Population :** {c.PopulationTotal}", 1));
            if (c.Languages != "") facts.Add(new Fact($"**Languages :** {c.Languages}", 2));
            if (c.Religions != "") facts.Add(new Fact($"**Religions :** {c.Religions}", 1));
            if (c.Literacy != "") facts.Add(new Fact($"**Literacy :** {c.Literacy}", 1));
            if (c.CapitalName != "") facts.Add(new Fact($"**CapitalName :** {c.CapitalName}", 2));
            if (c.CapitalTimeDifference != "") facts.Add(new Fact($"**Time Difference(Capital) :** {c.CapitalTimeDifference}", 1));
            if (c.NationalSymbols != "") facts.Add(new Fact($"**National Symbols :** {c.NationalSymbols}", 1));
            if (c.RealGDPPerCapita != "") facts.Add(new Fact($"**GDP per Capita :** {c.RealGDPPerCapita}", 1));
            if (c.Industries != "") facts.Add(new Fact($"**Industries :** {c.Industries}", 1));
            if (c.ImportPartners != "") facts.Add(new Fact($"**Import Partners :** {c.ImportPartners}", 1));
            if (c.MoodyRating != "") facts.Add(new Fact($"**Moody Rating :** {c.MoodyRating}", 1));
            if (c.MilitaryExpenditures != "") facts.Add(new Fact($"**Military Expendature :** {c.MilitaryExpenditures}", 1));
            if (c.TotalPorts != "") facts.Add(new Fact($"**Ports :** {c.TotalPorts}", 1));
            return question;
        }
    }
}
