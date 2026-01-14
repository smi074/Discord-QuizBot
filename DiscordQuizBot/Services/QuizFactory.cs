using DiscordQuizBot.Enums;
using DiscordQuizBot.QuizConnections;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscordQuizBot.Services
{
    public class QuizFactory : IQuizFactory
    {
        private readonly IServiceProvider service;

        public QuizFactory(IServiceProvider service)
        {
            this.service = service;
        }

        public IQuizConnection GetQuizClass(QuizTypeEnum QT)
        {
            return QT switch
            {
                QuizTypeEnum.Magic => service.GetRequiredService<MTGQuizConnection>(),
                QuizTypeEnum.Countries => service.GetRequiredService<CountriesConnection>(),
                QuizTypeEnum.Genshin => service.GetRequiredService<GenshinConnection>(),
                QuizTypeEnum.Pokemon => service.GetRequiredService<PokemonQuizConnection>(),
                _ => throw new ArgumentException("Unknown Category")
            };

        }
    }
}
