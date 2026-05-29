using System.Collections.Generic;
using System.IO;

namespace part_2
{
    public class InterestManager
    {
        private string filename = "interested_topic.txt";

        public void SaveInterest(string username, HashSet<string> interests)
        {
            string finalList = string.Join(", ", interests);

            File.AppendAllText(filename,
            username + " interested in: " + finalList + "\n");
        }

        public string GetUserInterests(string username)
        {
            if (!File.Exists(filename))
                return "";

            string[] lines = File.ReadAllLines(filename);

            foreach (string line in lines)
            {
                if (line.StartsWith(username))
                {
                    int index = line.IndexOf("interested in:");
                    if (index >= 0)
                        return line.Substring(index + 14).Trim();
                }
            }

            return "";
        }
    }
}
