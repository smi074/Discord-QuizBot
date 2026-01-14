using DiscordQuizBot.Models.QuizModels;

namespace DiscordQuizBot.Repositories
{
    public interface IDataCache
    {
        List<MTGCard> MTGCards { get; set; }
        List<CountryRecord> CountryRecords { get; set; }
        List<GenshinCharacter> GenshinRecords { get; set; }

        void GetMTGCards();
    }
}