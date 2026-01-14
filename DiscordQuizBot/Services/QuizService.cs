using Discord;
using Discord.WebSocket;
using DiscordQuizBot.Enums;
using DiscordQuizBot.Models;
using DiscordQuizBot.Repositories;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace DiscordQuizBot.Services
{
    public class QuizService : IQuizService
    {
        private readonly IDiscordService discordService;
        private readonly IUserRepo userRepo;
        private readonly object _quizLock = new object();
        private List<Quiz> Quizes { get; set; } = new();
        public IQuizTypeService QTS { get; }
        public IQuizFactory Factory { get; }
        public IQuestionService QuestionService { get; }
        public int TimeToAnswer = 30000;
        public int TimeBetween = 10000;

        public ulong ChannelID { get; }

        public QuizService(IConfiguration config, IDiscordService discordService, IQuizTypeService QTS, IQuizFactory factory, IQuestionService questionService, IUserRepo userRepo)
        {
            this.discordService = discordService;
            this.QTS = QTS;
            Factory = factory;
            QuestionService = questionService;
            this.userRepo = userRepo;
            TimeToAnswer = int.Parse(config["TimeToAnswer"]) * 1000;
            TimeBetween = int.Parse(config["TimeBetween"]) * 1000;
            ChannelID = ulong.Parse(config["ChannelID"]);
        }

        public Quiz? GetQuiz(ulong ChannelID)
        {
            lock (_quizLock)
            {
                return Quizes.FirstOrDefault<Quiz?>(x => x.ChannelID == ChannelID);
            }
        }

        public async Task StartBot()
        {
          DiscordSocketClient client = await discordService.GetClient();
            client.MessageReceived += async (message) => ProcessMessage(message);
            discordService.StartBot();
        }

      

        public async Task ProcessMessage(SocketMessage message)
        {
            if (message.Author.IsBot || message.Channel.Id != ChannelID) return;

            string content = message.Content.Trim();
            if (content.StartsWith("!"))
            {
                // 3. Extract the answer (removing the #)
                // We take the substring starting at index 1 to the end
                string submittedAnswer = content.Substring(1).Trim();

                // 4. Validate that they actually typed something after the #
                if (string.IsNullOrWhiteSpace(submittedAnswer)) return;

                // 5. Call your AssignAnswer method
                // We pass the clean answer, the username, their ID, and the channel ID
                await AssignAnswer(
                    submittedAnswer,
                    message.Author.GlobalName,
                    message.Author.Id,
                    message.Channel.Id,
                    message
                );
            }
        }

        public async Task NewQuiz(QuizTypeEnum QT, int QCount, ulong ChannelID, string server)
        {
            //Is there allready a Quiz?

            if (QCount > 30) QCount = 30;
            if (QCount < 1) return;

            Quiz q = GetQuiz(ChannelID);
            if (q != null)
            {
                await discordService.SendMessageToChannel(ChannelID, "a Quiz is allready in session!");
                return;
            }
            Quiz qz = new Quiz { ChannelID = ChannelID, Server = server, QuestionsTotal = QCount };
            QuizType type = QTS.GetQuizType((int)QT);
            qz.QuizType = type;
            lock (_quizLock)
            {
                Quizes.Add(qz);
            }
            //okay we are going to manage the whole quiz from here which feels weird but seems to be the best way to do it.
            //Okay we start by making a new question
            await discordService.SendMessageToChannel(ChannelID, "One answer per round! Provide an Answer with the command **!<guess>**");
            while (qz.CurrentQuestion < qz.QuestionsTotal)
            {
                //we should check if the quiz is terminated
                lock (_quizLock)
                {
                    if (qz.Terminated) return;
                }
                if(qz.CurrentQuestion>0) await Task.Delay(TimeBetween);
                await NewQuestion(qz.ChannelID);
                Question qst = qz.Question;
                while (qst.round < 5)
                {
                    lock (_quizLock)
                    {
                        if (qz.Terminated) return;
                    }
                    lock (_quizLock)
                    {
                        qz.Live = true;
                    }
                    await DoQuestionRound(qz);
                    await Task.Delay(TimeToAnswer);
                    bool correct = await CheckForAnswers(qz);
                    if (correct) break;
                }
                lock (_quizLock)
                {
                    qz.Live = false;
                }
            }
            await EndOfQuiz(qz);
            lock (_quizLock)
            {
                Quizes.Remove(qz);
                qz.Terminated = true;
            }

        }


        public async Task EndOfQuiz(Quiz q)
        {
            //we want to Order people by score
            List<UserContainer> uCon = q.UserContainers
                             .OrderByDescending(x => x.Score)
                             .ToList();
            await discordService.SendMessageToChannel(q.ChannelID, "**Quiz Complete! - Results**");
            foreach (UserContainer uc in uCon)
            {
                await discordService.SendMessageToChannel(q.ChannelID, $"{uc.User.UserName} : **{uc.Score}**");
                userRepo.UpsertUser(uc.User);
            }
          
        }

        public async Task<bool> CheckForAnswers(Quiz q)
        {
            bool Answered = false;
            string s = "";
            Question qst;
            lock (_quizLock)
            {

                qst = q.Question;
                ScoreProfile profile = ScoreProfile.scores[qst.round - 1];
                //we want to know if anyone has the right answer
                foreach (Guess g in q.Guesses)
                {
                    if (QuestionService.ValidAnswer(qst, g.GuessString))
                    {
                        Answered = true;
                        int points = profile.PointsFirst; ;
                        if (!g.First) points = profile.PointsOther;
                        s += $"**{g.User.UserName}** {points} Points!  ";
                        UserContainer uc = q.UserContainers.First<UserContainer>(x => x.User == g.User);
                        uc.Score += points;


                    }
                }

            }
            if (Answered || qst.round == 5)
            {
                await discordService.SendMessageToChannel(q.ChannelID, $"The Correct Answer was **{qst.DisplayAnswer}**");
                if (qst.AnswerImage != "" && qst.AnswerImage is not null) { await discordService.SendMessageToChannel(q.ChannelID, $"{qst.AnswerImage}"); }
                if (s != "") { await discordService.SendMessageToChannel(q.ChannelID, $"{s}"); }
            }
            return Answered;
        }

        public async Task AssignAnswer(string answer, string username, ulong userID, ulong ChannelID,SocketMessage msg)
        {
            Quiz q = GetQuiz(ChannelID);
            if (q == null) return;
            if (q.Live == false) return;
            lock (_quizLock)
            {

                if (q.Guesses.Exists(x => x.User.DiscordID == (long)userID)) { return; }//No Guessing Twice!
                                                                                  //okay is this a new player?
                UserContainer u = q.UserContainers.FirstOrDefault<UserContainer>(x => x.User.DiscordID == (long)userID);
                //if this is null its a new competitor.
                if (u is null)
                {
                    User us = userRepo.GetUserByID(userID);
                    if (us is null) us = new User((long)userID, username);
                    us.UserName = username;//so if they change there name we update it.
                    u = new UserContainer { User = us };
                    q.UserContainers.Add(u);
                }
                bool first = true;
                if (q.GotTheAnswer) first = false;
                Guess g = new Guess(u.User, answer, first);
                if (QuestionService.ValidAnswer(q.Question, g.GuessString)) q.GotTheAnswer = true;
                q.Guesses.Add(g);
                

            }
            await msg.AddReactionAsync(new Emoji("👁️"));
        }

        public async Task NewQuestion(ulong ChannelID)
        {
            Quiz q = GetQuiz(ChannelID);
            if (q == null) return;

            lock (_quizLock)
            {
                q.CurrentQuestion++;
                Question question = Factory.GetQuizClass((QuizTypeEnum)q.QuizType.QuizID).GetQuestion();
                q.reset();
                q.Question = question;
                question.round = 0;
            }
            await discordService.SendMessageToChannel(ChannelID, $"Question **{q.CurrentQuestion}**/**{q.QuestionsTotal}**");





        }

        public async Task DoQuestionRound(Quiz q)
        {
            Question qst = q.Question;

            lock (_quizLock)
            {
                q.reset();
                qst.round++;
            }
            string facts = "";
            ScoreProfile profile = ScoreProfile.scores[qst.round - 1];
         

            //okay lets generate the question string
            await discordService.SendMessageToChannel(q.ChannelID, $"**Round {qst.round} Facts** :");
            lock (_quizLock)
            {
                //rank 0 questions

                for (int i = 0; i < profile.Stage0; i++)
                {
                    string f = QuestionService.GetFact(qst, 0);
                    facts += f + " ,";
                }
                //rank 1 questions
                for (int i = 0; i < profile.Stage1; i++)
                {
                    string f = QuestionService.GetFact(qst, 1);
                    facts += f + " ,";
                }
                //rank 2 questions
                for (int i = 0; i < profile.Stage2; i++)
                {
                    string f = QuestionService.GetFact(qst, 2);
                    facts += f + " ,";
                }
                facts = facts.Substring(0, facts.Length - 2);
            }
            await discordService.SendMessageToChannel(q.ChannelID, facts);

        }

        public async void EndQuiz(ulong ChannelID)
        {
            Quiz q = GetQuiz(ChannelID);
            if (q == null)
            {
                await discordService.SendMessageToChannel(ChannelID, "Cannot End Quiz as no quiz is running");
                return;
            }

            await discordService.SendMessageToChannel(ChannelID, "Ending Quiz");
            lock (_quizLock)
            {
                Quizes.Remove(q);
                q.Terminated = true;
            }

        }
    }
}
