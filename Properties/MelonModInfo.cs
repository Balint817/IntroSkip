using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace IntroSkip.Properties
{
    [Obfuscation(Exclude = true, ApplyToMembers = true, Feature = "all")]
    internal static class MelonModInfo
    {
        public const string Name = "IntroSkip";

        public const string Description = "Skips past opening scene by speeding the game up.\n" +
            "You can configure the speed and whether to skip past the animated illustration.";

        public const string Author = "PBalint817";

        public const string Version = "4.1.0";

        public const string DownloadLink = "";

        public const int Priority = 0;
    }
}
