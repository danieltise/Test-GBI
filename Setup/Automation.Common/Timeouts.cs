using System;

namespace Automation.Common
{
    /// <summary>
    /// All the magic with timeouts.
    /// </summary>
    public static class Timeouts
    {
        /// <summary>
        /// Processes a time out and returns the default if none is specified.
        /// </summary>
        /// <param name="timeout">The timeout to process.</param>
        /// <returns>The specified timeout or the default if none was specified.</returns>
        public static TimeSpan Process(TimeSpan? timeout)
        {
            return timeout.HasValue ? timeout.Value : TimeSpan.FromSeconds(60);
        }
    }
}
