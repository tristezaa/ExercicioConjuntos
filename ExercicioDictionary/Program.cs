Console.Write("Enter file full path:");
string path = Console.ReadLine();

try
{
    using (StreamReader sr = File.OpenText(path))
    {
        Dictionary<string, int> set = new Dictionary<string, int>();
        while (!sr.EndOfStream)
        {
            string[] votingRecord = sr.ReadLine().Split(',');
            string candidate = votingRecord[0];
            int votes = int.Parse(votingRecord[1]);
            if (set.ContainsKey(candidate))
                set[candidate] += votes;
            else
                set[candidate] = votes;
        }
        foreach (var item in set)
        {
            Console.WriteLine(item.Key + ": " + item.Value);
        }

    }
}

catch (IOException e)
{
    Console.WriteLine(e.Message);
}
