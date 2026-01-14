using DiscordQuizBot.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Animation;

namespace DiscordQuizBot.Services
{
    public class QuestionService : IQuestionService
    {
        Random rnd;

        public ITextService Text { get; }

        public QuestionService(ITextService text)
        {
            rnd = new Random();
            Text = text;
        }

        public bool ValidAnswer(Question q,string answer)
        {
            foreach(string a in q.Answer)
            {
                //We would impliment Levinshtein here.
                int dif=Text.GetLevenshteinDistance(answer, a.ToLower().Replace(" ", "").Trim());
                int allowed= (a.ToLower().Replace(" ", "").Trim().Count())/5;
                if (dif <= allowed) return true;

               
            }
            return false;
        }

        public string GetFact(Question q, int Type)
        {

            if (Type != 0) q.Facts.ForEach(x => { if (x.Gamestage == 0) x.Gamestage = 1; });
            int count = 0;
            //we want to check if the fact is valid
            int num = q.Facts.Count(x => x.used == false && x.Gamestage == Type);
            if (num == 0 && Type == 0) Type = 1;
            if (num == 0 && Type == 2) Type = 1;

            while (true)
            {
                count++;
                if (count > 10000) throw new Exception("No Availabile Facts, the Question must be misformed");
                Fact f = q.Facts[rnd.Next(q.Facts.Count)];
                if (f.used == false && Type == f.Gamestage) { f.used = true; return f.FactText; }

            }
        }
    }
}
