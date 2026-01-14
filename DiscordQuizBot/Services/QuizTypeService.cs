using DiscordQuizBot.Models;
using DiscordQuizBot.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscordQuizBot.Services
{
    public class QuizTypeService : IQuizTypeService
    {
        private List<QuizType> QuizTypes { get; set; } = new();
        public QuizTypeService(IQuizTypeRepo qtRepo)
        {
            QuizTypes = qtRepo.GetAllQuizTypes();
            int i = 0;
        }

        public QuizType GetQuizType(int ID)
        {
            return QuizTypes.FirstOrDefault(x => x.QuizID == ID);
        }
    }
}
