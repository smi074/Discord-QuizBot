using DiscordQuizBot.Helpers;
using DiscordQuizBot.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscordQuizBot.Repositories
{
    public class UserRepo : IUserRepo
    {
        public UserRepo(ISQLHelper sql)
        {
            Sql = sql;
        }

        public ISQLHelper Sql { get; }


        //GetUserByID
        public User? GetUserByID(ulong DiscordID)
        {
            return Sql.GetRow<User?>("dbo.[User]", "DiscordID", DiscordID.ToString(), false);
        }

        //UpsertUser 
        public void UpsertUser(User u)
        {
            Sql.SaveData<User>("dbo.UpsertUser", u);
        }
    }
}
