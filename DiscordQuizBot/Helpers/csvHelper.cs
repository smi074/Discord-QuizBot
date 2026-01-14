using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscordQuizBot.Helpers
{
    public class row
    {
        public List<string> item = new List<string>();
        public row()
        {

        }

        public int Count()
        {
            return item.Count;
        }

        public void add(string text)
        {
            item.Add(text);
        }

        public string GetString(string delimiter, bool addquotes)
        {
            string output = "";
            for (int i = 0; i < item.Count; i++)
            {
                output += prepField(item[i]);
                if (i < item.Count - 1) { output += delimiter; }
            }


            return output;
        }

        private string prepField(string s)
        {
            s = s.Replace("\"", "\"\"");
            if (s.Contains(",") == true || s.Contains("\"") == true) { s = "\"" + s + "\""; }
            return s;
        }
    }


    class CSVProvider
    {
        public List<row> rows = new List<row>();
        private bool newrow = true;
        public string delimeter { get; set; } = ",";
        public bool addQuotes { get; set; } = true;

        public CSVProvider()
        {

        }
        public CSVProvider(string filePath)
        {
            this.Import(filePath);
        }


        public void Add(string text)
        {
            if (newrow == true)
            {
                rows.Add(new row());
                newrow = false;
            }

            rows.Last().add(text);
        }

        public void Append(int row, string text)
        {
            rows[row].add(text);
        }

        public void AddLast(string text)
        {
            this.Add(text);
            newrow = true;
        }
        public void NewRow()
        {
            newrow = true;
        }

        public int Count()
        {
            return rows.Count;
        }

        public void Replace(string find, string replace)
        {
            foreach (row r in rows)
            {
                for (int i = 0; i < r.item.Count(); i++)
                {
                    r.item[i] = r.item[i].Replace(find, replace);
                }
            }
        }

        public void Sort(int column)
        {
            rows.Sort((row x, row y) => x.item[column].CompareTo(y.item[column]));
        }


        public void Export(string filepath)
        {
            using (System.IO.StreamWriter file = new System.IO.StreamWriter(filepath))
            {
                foreach (row r in rows)
                {
                    file.WriteLine(r.GetString(delimeter, addQuotes));
                }
            }
        }

        public void DropRow(int rowNum)
        {
            rows.RemoveAt(rowNum);
        }

        public void Import(string filepath)
        {
            using (System.IO.StreamReader file = new System.IO.StreamReader(filepath, Encoding.UTF8))
            {
                string line = "";
                while ((line = file.ReadLine()) != null)
                {
                    newrow = true;
                    bool quoteToggle = false;
                    string output = "";
                    for (int i = 0; i < line.Length; i++)
                    {

                        if ((line[i] == '\"' && i == (line.Length - 1)) || (line[i] == '\"' && i < (line.Length - 1) && line[i + 1] != '\"'))
                        { quoteToggle = !quoteToggle; continue; }

                        if (line[i] == '\"' && i < (line.Length - 1) && line[i + 1] == '\"')
                        {
                            output += "\""; i++;
                            if (i == line.Length - 1 && quoteToggle == true && file.EndOfStream == false)
                            { output += Environment.NewLine; line += file.ReadLine(); }
                            continue;
                        }

                        if (line[i] == delimeter[0] && quoteToggle == false)
                        { Add(output); output = ""; continue; }

                        output += line[i];

                        //Has there been a sneaky return within our string?
                        if (i == line.Length - 1 && quoteToggle == true && file.EndOfStream == false)
                        { output += Environment.NewLine; line += file.ReadLine(); }
                    }

                    if (output != "") { Add(output); }
                    if (line.Length == 0) { Add(""); }
                }
            }
        }
    }
}
