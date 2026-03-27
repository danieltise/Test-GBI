using System;
using System.Collections.Generic;
using System.Linq;

namespace Project.MORe
{
    public class TaxIDGenerator
    {
        public static string CreateTaxId()
        {
            Random random = new Random();
            List<int> digits = new List<int>();

            // Generate 8 unique numbers
            while (digits.Count < 8)
            {
                int digit = random.Next(1, 10);
                if (!digits.Contains(digit))
                {
                    digits.Add(digit);
                }
            }

            // Add two duplicate numbers
            int duplicateDigit = random.Next(1, 10);
            digits.Add(duplicateDigit);
            digits.Add(duplicateDigit);

            bool isValid = false;
            while (!isValid)
            {
                // Shuffle numbers
                digits = digits.OrderBy(q => random.Next()).ToList();

                isValid = true;

                for (int i = 0; i < digits.Count - 2; i++)
                {
                    if (digits[i] == digits[i + 1] && digits[i + 1] == digits[i + 2])
                    {
                        isValid = false;
                        break;
                    }
                }
            }

            // Stock numbers
            int c1 = digits[0];
            int c2 = digits[1];
            int c3 = digits[2];
            int c4 = digits[3];
            int c5 = digits[4];
            int c6 = digits[5];
            int c7 = digits[6];
            int c8 = digits[7];
            int c9 = digits[8];
            int c10 = digits[9];

            //Calculate CheckDigit
            int result1 = c1 % 10;
            if (result1 == 0) { result1 = 10; }
            else { result1 = c1 % 10; }

            int result2 = result1 * 2;
            int x = result2 % 11;

            int result3 = (c2 + x) % 10;
            if (result3 == 0) { result3 = 10; }
            else { result3 = (c2 + x) % 10; }

            int result4 = result3 * 2;
            int y = result4 % 11;

            int result5 = (c3 + y) % 10;
            if (result5 == 0)
            { result5 = 10; }
            else { result5 = (c3 + y) % 10; }

            int result6 = result5 * 2;
            int z = result6 % 11;

            int result7 = (c4 + z) % 10;
            if (result7 == 0) { result7 = 10; }
            else { result7 = (c4 + z) % 10; }

            int result8 = result7 * 2;
            int a = result8 % 11;

            int result9 = (c5 + a) % 10;
            if (result9 == 0) { result9 = 10; }
            else { result9 = (c5 + a) % 10; }

            int result10 = result9 * 2;
            int b = result10 % 11;

            int result11 = (c6 + b) % 10;
            if (result11 == 0) { result11 = 10; }
            else { result11 = (c6 + b) % 10; }

            int result12 = result11 * 2;
            int c = result12 % 11;

            int result13 = (c7 + c) % 10;
            if (result13 == 0) { result13 = 10; }
            else { result13 = (c7 + c) % 10; }

            int result14 = result13 * 2;
            int d = result14 % 11;

            int result15 = (c8 + d) % 10;
            if (result15 == 0) { result15 = 10; }
            else { result15 = (c8 + d) % 10; }

            int result16 = result15 * 2;
            int e = result16 % 11;

            int result17 = (c9 + e) % 10;
            if (result17 == 0) { result17 = 10; }
            else { result17 = (c9 + e) % 10; }

            int result18 = result17 * 2;
            int f = result18 % 11;

            int result19 = (c10 + f) % 10;
            if (result19 == 0) { result19 = 10; }
            else { result19 = (c10 + f) % 10; }

            int result20 = result19 * 2;
            int g = result20 % 11;

            //TaxID
            int checkDigit = 11 - g;
            if (checkDigit == 10) { checkDigit = 0; }
            else { checkDigit = 11 - g; }
            Console.WriteLine("TaxID Generated:" + string.Join("", digits) + checkDigit.ToString());
            return string.Join("", digits) + checkDigit.ToString();
        }

        public static string GetNewTAXID()
        {
            return TaxIDGenerator.CreateTaxId();
        }

        public static bool IsValidBsn(int bsn)
        {
            string bsnStr = bsn.ToString();
            if (bsnStr.Length != 9)
            {
                return false;
            }

            int total = 0;
            for (int i = 0; i < bsnStr.Length; i++)
            {
                int digit = int.Parse(bsnStr[i].ToString());
                int factor = 9 - i;
                total += digit * (factor > 1 ? factor : -1);
            }

            return total % 11 == 0;
        }

        public static int GenerateBsn(HashSet<int> existingBsns)
        {
            Random random = new Random();
            int bsn;
            do
            {
                bsn = random.Next(100000000, 1000000000);
            }
            while (!IsValidBsn(bsn) || existingBsns.Contains(bsn));

            existingBsns.Add(bsn);
            return bsn;
        }

        public static string CreateBsn()
        {
            HashSet<int> existingBsns = new HashSet<int>();
            int bsn = GenerateBsn(existingBsns);
            Console.WriteLine("BSN Generated: " + bsn);
            return bsn.ToString();
        }

        public static string GetNewBsn()
        {
            return CreateBsn();
        }

        public static string GetNewNLTAXID()
        {
            return TaxIDGenerator.CreateBsn();
        }
    }
}


