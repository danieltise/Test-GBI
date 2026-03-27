using Newtonsoft.Json;
using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json.Linq;
using CsvHelper.TypeConversion;
using Automation.Common;
using Google.Protobuf.WellKnownTypes;

namespace Project.MORe.Models
{
    public class JsonExtractor
    {
        public static void ExtractCustomerDataFromJson(string jsonFilePath, CustomerDataModel customerData)
        {
            string jsonContent = File.ReadAllText(jsonFilePath);
            var auxData = JsonConvert.DeserializeObject<CustomerDataModel>(jsonContent);
            //JsonConvert.PopulateObject(jsonContent, customerData);

            foreach (var property in typeof(CustomerDataModel).GetProperties())
            {
                var jsonValue = property.GetValue(auxData)?.ToString();

                if (!string.IsNullOrEmpty(jsonValue))
                {
                    property.SetValue(customerData, jsonValue);
                }
            }
        }

        public static string GetJsonFilePath(string jsonName)
        {
            var dllDir = Path.GetDirectoryName(typeof(CustomerDataModel).Assembly.Location)
                         ?? throw new InvalidOperationException("Assembly directory could not be determined.");

            var currentDir = new DirectoryInfo(dllDir);
            while (currentDir != null && !string.Equals(currentDir.Name, "Project.MORe", StringComparison.OrdinalIgnoreCase))
            {
                currentDir = currentDir.Parent;
            }

            if (currentDir == null)
            {
                throw new InvalidOperationException("Project directory Project.MORe could not be determined.");
            }

            string initialPath = Path.Combine(currentDir.FullName, "RobotJson", jsonName);
            return Path.GetFullPath(initialPath);
        }
    }
}

