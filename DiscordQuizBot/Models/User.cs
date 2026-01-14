using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscordQuizBot.Models
{
    public class User
    {
        //This class should contain the users Discord Name/ID 
        //This class can also contain some statistics, for example quizes won
        //This should be a Repo
        public long DiscordID { get; set; }
        public string UserName { get; set; }
        public int QuizzesWon { get; set; } = 0;
        public int QuestionsWon { get; set; } = 0;
        public double AverageScore { get; set; } = 0;

        public User()
        {
            
        }

        public User(long discordID,string username)
        {
            DiscordID = discordID; ; UserName = username;
        }
    }
}
