
using DiscordQuizBot.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;

using HttpMethod = System.Net.Http.HttpMethod;

namespace DiscordQuizBot.Helpers
{
    public class APIHelper
    {
        public class ApiHelper : IApiHelper
        {

            public HttpClient client;



            public ApiHelper()
            {

                client = new();

            }

            public void SetBaseHeader(string baseURL)
            {
                client.BaseAddress = new Uri(baseURL);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            }







            public void SetHeader(string type, string value)
            {

                client.DefaultRequestHeaders.Add(type, value);

            }

            public void BlankClientHeaders()
            {
                client.DefaultRequestHeaders.Clear();
            }



            public HttpResponseMessage PostData<T>(T input, string endpoint)
            {

                StringContent content = new StringContent(JsonSerializer.Serialize(input), Encoding.UTF8, "application/json");
                var response = client.PostAsync(endpoint, content).Result;
                var responseContent = response.Content.ReadAsStringAsync().Result;
                return response;
            }



            public HttpResponseMessage PostDataString(string input, string endpoint)
            {

                StringContent content = new StringContent(input);
                var response = client.PostAsync(endpoint, content).Result;
                var responseContent = response.Content.ReadAsStringAsync().Result;
                return response;
            }

            public HttpResponseMessage PutData<T>(T input, string endpoint)
            {

                StringContent content = new StringContent(JsonSerializer.Serialize(input), Encoding.UTF8, "application/json");
                var response = client.PutAsync(endpoint, content).Result;
                var responseContent = response.Content.ReadAsStringAsync().Result;
                return response;
            }

            public HttpResponseMessage GetData(string endpoint)
            {

                var response = client.GetAsync(endpoint).Result;
                var responseContent = response.Content.ReadAsStringAsync().Result;
                return response;
            }



            public HttpResponseMessage DeleteData(string endpoint)
            {

                var response = client.DeleteAsync(endpoint).Result;
                var responseContent = response.Content.ReadAsStringAsync().Result;
                return response;
            }
        }

    }

    }
