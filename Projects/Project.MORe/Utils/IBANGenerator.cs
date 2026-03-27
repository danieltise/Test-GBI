using System;
using System.Linq;
using System.Numerics;

public class IBANGenerator
{
    private static Random random = new Random();

    public static string CreateIBAN(string countryCode)
    {
        string blz;
        string accountNumber;
        if (countryCode == "DE")
        {
            blz = "50010517";  // BLZ DE
            accountNumber = GenerateAccountNumber();
        }
        else if (countryCode == "NL")
        {
            blz = "INGB";  // NL
            accountNumber = GenerateAccountNumber();
        }
        else
        {
            throw new ArgumentException("Country unknown");
        }

        string ibanWithoutCheckDigits = countryCode + "00" + blz + accountNumber;
        string checkDigits = CalculateCheckDigits(ibanWithoutCheckDigits);
        return countryCode + checkDigits + blz + accountNumber;
    }

    private static string GenerateAccountNumber()
    {
        long accountNumber = (long)(random.NextDouble() * 9999999999);
        return accountNumber.ToString("D10");
    }


    private static string CalculateCheckDigits(string iban)
    {
        string rearrangedIban = iban.Substring(4) + iban.Substring(0, 4);
        string numericIban = ConvertToNumericString(rearrangedIban);
        BigInteger ibanAsNumber = BigInteger.Parse(numericIban);
        BigInteger remainder = ibanAsNumber % 97;
        int checkDigits = 98 - (int)remainder;
        return checkDigits.ToString("D2");
    }

    private static string ConvertToNumericString(string input)
    {
        return string.Concat(input.Select(c => Char.IsLetter(c) ? ((int)Char.ToUpper(c) - 55).ToString() : c.ToString()));
    }

    public static string GetNewIBAN()
    {
        return IBANGenerator.CreateIBAN("DE");
    }

    public static string GetNewNLIBAN()
    {
        return IBANGenerator.CreateIBAN("NL");
    }
}
