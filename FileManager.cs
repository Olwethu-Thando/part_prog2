using System.IO;

namespace part_2
{
    public class FileManager
    {
        public void EnsureFile(string filename)
        {
            if (!File.Exists(filename))
            {
                File.AppendAllText(filename, "auto_create\n");
            }
        }

        public void Append(string filename, string data)
        {
            File.AppendAllText(filename, data + "\n");
        }

        public string[] ReadAll(string filename)
        {
            if (!File.Exists(filename))
                return new string[0];

            return File.ReadAllLines(filename);
        }
    }
}