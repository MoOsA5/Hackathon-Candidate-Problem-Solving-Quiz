using System;
using System.Collections.Generic;

namespace HackathonQuiz
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> frames = new List<int> { 1, 2, 3, 5, 6, 10, 11, 16 };
            var result = DetectMissingFrames(frames);

            Console.WriteLine("Gaps:");
            foreach (var gap in result.Gaps)
            {
                Console.WriteLine($"[{gap[0]}, {gap[1]}]");
            }

            Console.WriteLine("Longest Gap: " + $"[{result.LongestGap[0]}, {result.LongestGap[1]}]");
            Console.WriteLine("Missing Count: " + result.MissingCount);
        }
        public static Result DetectMissingFrames(List<int> frames)
    {
        Result result = new Result();

        if (frames.Count == 0)
            return result;

        int maxFrame = 0;
        foreach (int f in frames)
        {
            if (f > maxFrame)
                maxFrame = f;
        }

        bool[] present = new bool[maxFrame + 1];
        foreach (int f in frames)
        {
            present[f] = true;
        }

        int missingCount = 0;
        int i = 1;
        while (i <= maxFrame)
        {
            if (!present[i]) 
            {
                int start = i;
                while (i <= maxFrame && !present[i])
                {
                    i++;
                    missingCount++;
                }
                int end = i - 1;
                result.Gaps.Add(new int[] { start, end });
            }
            i++;
        }

        int maxLength = 0;
        foreach (var gap in result.Gaps)
        {
            int length = gap[1] - gap[0] + 1;
            if (length > maxLength)
            {
                maxLength = length;
                result.LongestGap = gap;
            }
        }

        result.MissingCount = missingCount;
        return result;
    }
    }
    public class Result
    {
        public List<int[]> Gaps { get; set; } = new List<int[]>();
        public int[] LongestGap { get; set; } = new int[2];
        public int MissingCount { get; set; }
    }

    
}
