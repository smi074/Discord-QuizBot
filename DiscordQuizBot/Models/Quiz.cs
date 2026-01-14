using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace DiscordQuizBot.Models
{
    public class Quiz
    {
        // This represents an ongoing quiz. it needs details oh which server its running in, which channel its running, which topic the quiz is on (which api) how many questions, which question it is on.
        //this should contain a list of guesses, it should also contain a list of user containers.
        public string Server{ get; set; }
        public ulong ChannelID { get; set; }
        public QuizType QuizType { get; set; }
        public int QuestionsTotal { get; set; } = 5;
        public int CurrentQuestion { get; set; } = 0;
        public List<Guess> Guesses { get; set; } = new List<Guess>();
        public List<UserContainer> UserContainers { get; set; } = new List<UserContainer>();
        public bool Terminated { get; set; } = false;
        public Question Question { get; set; }
        public bool Live { get; set; } = false;
        public bool GotTheAnswer { get; set; } = false;


        public void reset()
        {
            Guesses.Clear();
            GotTheAnswer = false;
        }
    }

    public class UserContainer
    {
        //This has the User Class but also there current score
        public User User { get; set; }
        public int Score { get; set; } = 0;
    }

    public class Guess
    {
        //this should contain the username and the guess
        public User User { get; set; }
        public string GuessString { get; set; }
        public bool First { get; set; } = false;

        public Guess(User u, string g,bool first)
        {
            First=first;
            User = u;
            GuessString = g.ToLower().Replace(" ", "");
        }
    }
}
