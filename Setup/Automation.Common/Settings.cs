using System;
using System.IO;
using System.Reflection;
using System.Xml.Serialization;

namespace Automation.Common
{
    /// <summary>
    /// Assists in loading XML configuration files into a singleton.
    /// </summary>
    /// <typeparam name="T">Configuration class to use.</typeparam>
    public abstract class Settings<T> where T : new()
    {
        /// <summary>
        /// Configuration singleton (null until Load() is called).
        /// </summary>
        public static T Config { get; private set; } = default!;

        /// <summary>
        /// Reads the configuration from the specified path or
        /// writes the default configuration.
        /// </summary>
        /// <param name="filename">The filename to read/write from  relative
        /// to the repository's root</param>
        public static void Load(string filename)
        {
            if (string.IsNullOrWhiteSpace(filename))
                throw new ArgumentException("Filename must not be null or empty.", nameof(filename));

            var path = Path.IsPathRooted(filename)
                ? filename
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename);

            Config = new T();
            var serializer = new XmlSerializer(typeof(T));

            if (File.Exists(path))
            {
                using TextReader reader = File.OpenText(path);
                if (serializer.Deserialize(reader) is T cfg)
                {
                    Config = cfg;
                }
            }
            else
            {
                // Dacă nu există fișierul, îl creăm cu valori default
                using TextWriter writer = File.CreateText(path);
                serializer.Serialize(writer, Config);
            }
        }
        /// <summary>
        /// Sets a different configuration as the active one.
        /// </summary>
        /// <param name="config">The configuration to set as the active.</param>
        public static void Load(T config)
        {
            Config = config;
        }

        /// <summary>
        /// Gets the path to the root of the repository.
        /// </summary>
        private static string GetBaseDirectory()
        {
            return Path.Combine(GetAssemblyDirectory(), "../..");
        }

        /// <summary>
        /// Gets the path to the assembly we're running from.
        /// </summary>
        /// <returns></returns>
        private static string GetAssemblyDirectory()
        {
            var location = Assembly.GetExecutingAssembly().Location;
            var path = Path.GetDirectoryName(location);
            return path ?? AppContext.BaseDirectory;
        }
    }
}
