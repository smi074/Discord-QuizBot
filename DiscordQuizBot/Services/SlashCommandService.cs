using Discord.Interactions;
using DiscordQuizBot.Enums;
using DiscordQuizBot.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscordQuizBot.Services
{
    public class SlashCommandService : InteractionModuleBase<SocketInteractionContext>
    {
        private readonly IQuizService quizService;
        private ulong ChannelID { get; set; }
        public SlashCommandService(IConfiguration config,IQuizService quizService)
        {
            ChannelID = ulong.Parse(config["ChannelID"]);
            this.quizService = quizService;
        }
        [SlashCommand("startquiz", "Begins a new quiz session")]
        public async Task StartQuiz(
    [Summary("type", "The category of the quiz")] QuizTypeEnum QT,
    [Summary("questions", "The number of questions to ask")] int questionCount)
        {
            await RespondAsync("Processing Request");
            if (!ValidChannel(Context.Channel.Id)) return;
            // Implementation logic here

             await quizService.NewQuiz(QT, questionCount, Context.Channel.Id, Context.Guild.Name);
            //we would want to launch the first Question now
        }

        [SlashCommand("endquiz", "Stops the current quiz")]
        public async Task EndQuiz()
        {
            await RespondAsync("Processing Request");
            if (!ValidChannel(Context.Channel.Id)) return;
             quizService.EndQuiz(Context.Channel.Id);

        }

        [SlashCommand("stats", "Shows your quiz performance history")]
        public async Task ShowStats()
        {
            if (!ValidChannel(Context.Channel.Id)) return;
            await RespondAsync("Fetching your stats...");
        }


        private bool ValidChannel(ulong CID)
        {
            return ChannelID == CID;
        }
    }
}
