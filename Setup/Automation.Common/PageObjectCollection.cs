using OpenQA.Selenium;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Automation.Common
{
    public class Table<K, V> : List<KeyValuePair<K, V>> { }

    public class PageObjectCollection
    {
        public Table<string, IWebElement> TwoColumnTable(ReadOnlyCollection<IWebElement> column1, ReadOnlyCollection<IWebElement> column2)
        {
            int tableRowCount = column1.Count;
            var result = new Table<string, IWebElement>();

            for(int i = 0; i < tableRowCount; i++)
            {
                var column1Value = column1[i].Text;
                var column2Value = column2[i];

                var value = new KeyValuePair<string, IWebElement>(column1Value, column2Value);
                result.Add(value);
            }

            return result;
        }

        public Table<string, string> TwoColumnTableString(ReadOnlyCollection<IWebElement> column1, ReadOnlyCollection<IWebElement> column2)
        {
            var pairs = this.TwoColumnTable(column1, column2);
            var result = new Table<string, string>();

            foreach(var pair in pairs)
            {
                var stringPair = new KeyValuePair<string, string>(pair.Key, pair.Value.Text);
                result.Add(stringPair);
            }

            return result;
        }
    }
}
