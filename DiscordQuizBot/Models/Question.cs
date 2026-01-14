using Discord;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscordQuizBot.Models
{
    public class Question
    {
        //should include an answer, an answer image if available and a list of Facts.
        public List<string> Answer { get; set; } = new();
        public string DisplayAnswer { get; set; }
        public string? AnswerImage { get; set; }
        public List<Fact> Facts { get; set; } = new();
        public int round { get; set; } = 0;
    }

    public class Fact
    {
        //Facts should have a name and answer and a gamestage.
        //gamestage can be 1 2 or 3 and represent how early a fact can be given. the most obviousl Facts should be 3 with intermediate ones being 2.
        public string FactText { get; set; }
        public int Gamestage {  get; set; } // 0 always first round // 1 normal fact // 2 easy fact (so more likely to cause the person to get the answer)
        public bool used { get; set; } = false;

        public Fact()
        {
            
        }
        public Fact(string text,int stage)
        {
            FactText = text;
            Gamestage = stage;
        }

    }


}
