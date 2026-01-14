using DiscordQuizBot.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DiscordQuizBot.Services
{
    public interface IQuizConnection
    {    
        public Question GetQuestion();
    }
}
