/**
 *@author: Kamil Franek
 *@date: 23.09.2026
 *@brief: Checks Github for new versions
 *@file: GithubAPI.cs
 */

using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Newtonsoft.Json.Linq;
using System;
using System.Drawing.Printing;
using System.Net.Http;
using System.Threading.Tasks;

namespace HashTester
{
    internal class GithubAPI
    {

        /// <summary>
        /// Gets version from Github API
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetVersion()
        {
            string url = "https://api.github.com/repos/Kokorotko/HashTester/releases/latest";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("User-Agent", "HashTester"); // GitHub requires a User-Agent
                client.Timeout = TimeSpan.FromSeconds(10); //Do not wait long when the network is down

                string json = await client.GetStringAsync(url); //get API
                JObject release = JObject.Parse(json); //convert API
                string latestRelease = release["tag_name"]?.ToString();
                if (string.IsNullOrEmpty(latestRelease)) return null; //No tag ==> nothing to compare
                if (latestRelease[0] == 'v')
                {
                    latestRelease = latestRelease.Substring(1); //remove the version (v1.0.0 ==> 1.0.0)
                }
                return latestRelease;
            }
        }


        /// <summary>
        /// Checks if the program should check version from Github or not
        /// </summary>
        /// <returns></returns>
        public static bool CheckGithubAPITime()
        {
            DateTime temp = Settings.GithubRequestAPI;
            Console.WriteLine($"Last Github API request: {temp}");
            if (temp.AddHours(24) <= DateTime.Now) return true; //You can set up whatever time you want
            else return false;
        }
    }
}
