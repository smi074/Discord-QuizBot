using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DiscordQuizBot.Models
{
    public class ScoreProfile
    {
        public static List<ScoreProfile> scores { get; set; } = new();
        public int questions { get; set; }
        public int Stage0 { get; set; }
        public int Stage1 { get; set; }
        public int Stage2 { get; set; }
        public int PointsFirst { get; set; }
        public int PointsOther { get; set; }

        public ScoreProfile(int first, int other, int questions, int stage0, int stage1, int stage2)
        {
            PointsFirst = first;
            PointsOther = other;
            this.questions = questions;
            Stage0 = stage0;
            Stage1 = stage1;
            Stage2 = stage2;
        }

        public static void SetScores()
        {
            scores.Add(new ScoreProfile(5, 4,3,3,0,0));//First Round. 3 0 or 1 facts
            scores.Add(new ScoreProfile(4, 3,2,0,2,0));//Second Round. 2 2x1 facts
            scores.Add(new ScoreProfile(3, 2,2,0,1,1));//Third Round. 3 1x1 Fact 1x2 Fact facts
            scores.Add(new ScoreProfile(2, 1,2,0,1,1));//Fourth Round. 3 1x1 Fact 1x2 or 1 facts
            scores.Add(new ScoreProfile(2, 0,2,0,1,1));//Fifth Round. 3 1x1 Fact 1x2 or 1 facts
            // 8 1 or 0 Facts and 3 2 facts minimum. minimum 11 facts

        }

    }
}
