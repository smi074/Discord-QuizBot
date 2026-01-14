using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DiscordQuizBot.Services
{
    public class DiscordService : IDiscordService
    {
        public DiscordService(IConfiguration config, IServiceProvider services)
        {
            Config = config;
            this.services = services;
            this.quizService = quizService;
            BotToken = config["BotToken"];
            ChannelID = ulong.Parse(config["ChannelID"]);
        }

        public IConfiguration Config { get; }
        private string BotToken { get; set; }
        private DiscordSocketClient client { get; set; }
        private ulong ChannelID { get; set; }
        private InteractionService _interactionService;
        private readonly IServiceProvider services;
        private readonly IQuizService quizService;

        public async Task<DiscordSocketClient> GetClient()
        {
            var config = new DiscordSocketConfig { GatewayIntents = GatewayIntents.AllUnprivileged | GatewayIntents.MessageContent };
            client = new DiscordSocketClient(config);

            _interactionService = new InteractionService(client.Rest);

            client.Ready += OnReadyAsync;
            client.InteractionCreated += OnInteractionCreated;
            return client;
        }

        public async void StartBot()
        {
            await client.LoginAsync(TokenType.Bot, BotToken);
            await client.StartAsync();
        }

        private async Task OnReadyAsync()
        {
            // 3. Load your command modules (classes inheriting from InteractionModuleBase)
            await _interactionService.AddModulesAsync(Assembly.GetEntryAssembly(), services);

            // 4. Register commands to your specific channel/server for instant testing
            // You can get the Guild ID from your config or a message
            // await _interactionService.RegisterCommandsToGuildAsync(TARGET_GUILD_ID); 

            // Or register globally (takes ~1 hour to update)
            await _interactionService.RegisterCommandsGloballyAsync();
        }

        private async Task OnInteractionCreated(SocketInteraction interaction)
        {
            // 5. Execute the command when someone uses it
            var context = new SocketInteractionContext(client, interaction);
            await _interactionService.ExecuteCommandAsync(context, services);
        }



        public async Task SendMessageToChannel(ulong channelId, string message)
        {
            // 1. Fetch the channel from the bot's cache
            var channel = client.GetChannel(channelId);

            // 2. Check if the channel exists and is a messageable channel
            if (channel is IMessageChannel textChannel)
            {
                await textChannel.SendMessageAsync(message);
            }
            else
            {
                // Optional: Log an error if the channel wasn't found or isn't a text channel
                Console.WriteLine($"Could not find text channel with ID {channelId}");
            }
        }



    }
}
