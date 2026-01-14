using Discord.WebSocket;
using Microsoft.Extensions.Configuration;

namespace DiscordQuizBot.Services
{
    public interface IDiscordService
    {
        IConfiguration Config { get; }

        Task<DiscordSocketClient> GetClient();
        Task SendMessageToChannel(ulong channelId, string message);
        void StartBot();
    }
}