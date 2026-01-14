using DiscordQuizBot.Helpers;
using DiscordQuizBot.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscordQuizBot.Repositories
{
    public class QuizTypeRepo : IQuizTypeRepo
    {
        public QuizTypeRepo(ISQLHelper sql)
        {
            Sql = sql;
        }

        public ISQLHelper Sql { get; }


        //Get All
        public List<QuizType> GetAllQuizTypes()
        {
            return Sql.GetTable<QuizType>("dbo.QuizType", "QuizID");
        }

        //Get one
    }
}
