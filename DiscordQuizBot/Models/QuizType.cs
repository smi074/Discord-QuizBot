using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscordQuizBot.Models
{

    public class QuizType
    {
        //This should contain the QuizName, the API Name, the API Config Maybe, probably an ACtive Flag. This should maybe have a repo and be in the database.
        public int QuizID { get; set; }
        public string QuizName { get; set; }
        public string APIURL { get; set; }
        public string ApiKey { get; set; }
        public string APIConfig { get; set; } // This will be a json string, so {} by default
        public bool IsActive { get; set; }
    }
}
