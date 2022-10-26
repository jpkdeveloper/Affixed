//using Newtonsoft.Json;


//public class SubstringData
//{
//    public string Substring { get; set; }
//    public int AnswerCount { get; set; }
//    public List<string> Answers { get; set; }
//}

//public class Program
//{
//    public static void Main()
//    {
//        int minAnswerCount = 150;
//        Random random = new();
//        string jsonString = File.ReadAllText("substrings_3.json");
//        List<SubstringData> substringDataList  = JsonConvert.DeserializeObject<List<SubstringData>>(jsonString);

//        for (int i=0; i<substringDataList.Count; ++i)
//        {
//            if (substringDataList[i].AnswerCount < minAnswerCount)
//            {
//                substringDataList.RemoveRange(i, substringDataList.Count - i);
//                break;
//            }
//        }

//        SubstringData substringData = substringDataList[random.Next(substringDataList.Count)];
//        Console.WriteLine("Input words containing: '{0}'", substringData.Substring);
//        Console.WriteLine("Possible answers: '{0}'", substringData.AnswerCount);

//        HashSet<string> answers = new();
//        while (answers.Count < substringData.AnswerCount)
//        {
//            Console.Write("Anwer: ");
//            string input = Console.ReadLine().Trim();

//            if (input.Length == 0)
//            {
//                break;
//            }

//            if (answers.Contains(input))
//            {
//                Console.WriteLine("DUPLICATE");
//            } else if (substringData.Answers.Contains(input))
//            {
//                Console.WriteLine("YES");
//                answers.Add(input);
//            } else
//            {
//                Console.WriteLine("NO");
//            }
//        }

//        int points = 0;
//        foreach (string answer in answers)
//        {
//            points += answer.Length;
//        }

//        Console.WriteLine("\nCorrect answers: {0}/{1}", answers.Count, substringData.AnswerCount);
//        Console.WriteLine("Points: {0}", answers.Count, points);
//    }
//}
