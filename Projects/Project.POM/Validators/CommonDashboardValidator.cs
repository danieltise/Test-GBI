using System;
using System.IO;
using System.Threading;
using Project.POM.Selectors;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using Automation.Common;

namespace Project.POM.Validators
{
    public class CommonDashboardValidator : Validator<CommonDashboardSelectors>
    {
        public bool IsFileDownloaded(string fileName)
        {
            bool exists = false;
            string downloadsPath = Environment.GetEnvironmentVariable("USERPROFILE") + "\\Downloads\\";
            string filePath = Path.Combine(downloadsPath, fileName);

            int attempts = 1;
            while (!exists && attempts <= 5)
            {
                if (File.Exists(filePath))
                {
                    exists = true;
                    File.Delete(filePath);
                }
                else
                {
                    Thread.Sleep(1000);
                    attempts++;
                }
            }

            return exists;
        }

        public void ValidateDownloadedFile(string fileName, string fileNameAlt)
        {
            ClassicAssert.IsTrue(IsFileDownloaded(fileName) | IsFileDownloaded(fileNameAlt), "The Excel file was not downloaded! Expected: {0}", fileName);
        }
    }
}
