using System.Collections.Generic;

namespace ManagedDoom
{
    /// <summary>
    /// Replaces managed-doom's own ConfigUtilities, which stores everything next to the running
    /// executable: here that would be the Timberborn install folder.
    /// </summary>
    public static class ConfigUtilities
    {
        /// <summary>Where BOOM keeps its own config and saves. Set before the engine starts.</summary>
        public static string DataDirectory = ".";

        public static string GetExeDirectory() => DataDirectory;

        public static string GetConfigPath() => System.IO.Path.Combine(DataDirectory, "boom.cfg");

        public static bool IsIwad(string path) => true;

        public static string[] GetWadPaths(CommandLineArgs args)
        {
            var paths = new List<string> { args.iwad.Value };
            if (args.file.Present)
            {
                paths.AddRange(args.file.Value);
            }
            return paths.ToArray();
        }
    }
}
