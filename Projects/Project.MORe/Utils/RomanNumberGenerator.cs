using System;
using System.Collections.Generic;
using System.IO;

public static class RomanGenerator
{
    private static readonly string filePath = "currentNumber.txt";
    private static readonly object fileLock = new object();
    private static string cachedRoman = null!;

    public static string GetCurrentRoman()
    {
        if (!string.IsNullOrEmpty(cachedRoman))
            return cachedRoman;

        int number;
        lock (fileLock)
        {
            number = LoadCurrentNumber();
            SaveCurrentNumber(number + 1);
        }

        cachedRoman = ToRoman(number);
        return cachedRoman;
    }

    public static void Reset()
    {
        cachedRoman = null!;
    }

    private static int LoadCurrentNumber()
    {
        if (File.Exists(filePath))
        {
            var content = File.ReadAllText(filePath);
            if (int.TryParse(content, out var val))
                return val;
        }
        return 1;
    }

    private static void SaveCurrentNumber(int number)
    {
        File.WriteAllText(filePath, number.ToString());
    }

    private static string ToRoman(int number)
    {
        var map = new Dictionary<int, string>
        {
            {1000,"M"}, {900,"CM"}, {500,"D"}, {400,"CD"},
            {100,"C"}, {90,"XC"}, {50,"L"}, {40,"XL"},
            {10,"X"}, {9,"IX"}, {5,"V"}, {4,"IV"}, {1,"I"}
        };

        var roman = string.Empty;
        foreach (var kvp in map)
        {
            while (number >= kvp.Key)
            {
                roman += kvp.Value;
                number -= kvp.Key;
            }
        }
        return roman;
    }
}

