using DiscordQuizBot.Helpers;
using DiscordQuizBot.Models;

namespace DiscordQuizBot.Repositories
{
    public interface IUserRepo
    {
        ISQLHelper Sql { get; }

        User GetUserByID(ulong DiscordID);
        void UpsertUser(User u);
    }
}