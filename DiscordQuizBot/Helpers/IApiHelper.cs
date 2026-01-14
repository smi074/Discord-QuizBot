using System.Net.Http;

namespace DiscordQuizBot.Helpers
{
    public interface IApiHelper
    {
        void BlankClientHeaders();
        HttpResponseMessage DeleteData(string endpoint);
        HttpResponseMessage GetData(string endpoint);
        HttpResponseMessage PostData<T>(T input, string endpoint);
        HttpResponseMessage PostDataString(string input, string endpoint);
        HttpResponseMessage PutData<T>(T input, string endpoint);
        void SetBaseHeader(string baseURL);
        void SetHeader(string type, string value);
    }
}