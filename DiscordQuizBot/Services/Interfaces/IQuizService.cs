using Discord.WebSocket;
using DiscordQuizBot.Enums;
using DiscordQuizBot.Models;

namespace DiscordQuizBot.Services
{
    public interface IQuizService
    {
        IQuizFactory Factory { get; }
        IQuizTypeService QTS { get; }
        IQuestionService QuestionService { get; }

        Task AssignAnswer(string answer, string username, ulong userID, ulong ChannelID,SocketMessage msg);
        Task<bool> CheckForAnswers(Quiz q);
        Task DoQuestionRound(Quiz q);
        void EndQuiz(ulong ChannelID);
        Quiz? GetQuiz(ulong ChannelID);
        Task NewQuestion(ulong ChannelID);
        Task NewQuiz(QuizTypeEnum QT, int QCount, ulong ChannelID, string server);
        Task StartBot();
    }
}