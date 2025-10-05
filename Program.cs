using System;
using System.Text;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        bool firstImage = true;
        while (true)
        {
            string line = Console.ReadLine();
            if (line == null) return;
            line = line.Trim();
            if (line.Length == 0) continue;
            
            int n = int.Parse(line);
            if (n == 0) return;

            if (!firstImage) Console.WriteLine(); // blank line between images
            firstImage = false;

            var decodedLines = new List<string>();
            bool error = false;
            int? width = null;

            for (int i = 0; i < n; i++)
            {
                string scan = Console.ReadLine();
                if (scan == null) scan = "";
                scan = scan.Trim();
                if (scan.Length == 0)
                {
                    // no tokens -> empty output line
                    decodedLines.Add("");
                    if (width == null) width = 0;
                    else if (width != 0) error = true;
                    continue;
                }

                string[] tokens = scan.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                // first token is '.' or '#'
                char cur = tokens[0][0];
                var sb = new StringBuilder();

                for (int t = 1; t < tokens.Length; t++)
                {
                    int cnt = int.Parse(tokens[t]);
                    if (cnt > 0)
                    {
                        sb.Append(new string(cur, cnt));
                    }
                    // alternate pixel value
                    cur = (cur == '.') ? '#' : '.';
                }

                string decoded = sb.ToString();
                decodedLines.Add(decoded);

                if (width == null)
                {
                    width = decoded.Length;
                }
                else if (width != decoded.Length) 
                { 
                    error = true; 
                }
            }

            // print decoded image
            foreach (var s in decodedLines)
                Console.WriteLine(s);

            if (error)
            {
                Console.WriteLine("Error decoding image");
            }
        }
    }
}