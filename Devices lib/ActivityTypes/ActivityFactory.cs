using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Devices_lib.ActivityTypes
{
    using global::ComputerSystem;
    using System;

    namespace ComputerSystem.Activities
    {
        public static class ActivityFactory
        {
            public static Activity CreateWorkActivity(string documentName)
            {
                return new WorkActivity($"Work on {documentName}");
            }

            public static Activity CreateGameActivity(string gameName, bool isOnline = false)
            {
                return new GameActivity($"Play {gameName}", isOnline);
            }

            public static Activity CreateChatActivity(string contactName)
            {
                return new ChatActivity($"Chat with {contactName}");
            }

            public static Activity CreateMusicActivity(string songName)
            {
                return new MusicActivity($"Listen to {songName}");
            }

            public static Activity CreateVideoActivity(string videoName, bool isStreaming = false)
            {
                return new VideoActivity($"Watch {videoName}", isStreaming);
            }

            public static Activity CreatePrintActivity(string documentName)
            {
                return new PrintActivity($"Print {documentName}");
            }

            
            public static Activity CreateActivity(ActivityType type, string name, params object[] parameters)
            {
                return type switch
                {
                    ActivityType.Work => new WorkActivity(name),
                    ActivityType.Game => new GameActivity(name, parameters.Length > 0 ? (bool)parameters[0] : false),
                    ActivityType.Chat => new ChatActivity(name),
                    ActivityType.Music => new MusicActivity(name),
                    ActivityType.Video => new VideoActivity(name, parameters.Length > 0 ? (bool)parameters[0] : false),
                    ActivityType.Print => new PrintActivity(name),
                    _ => throw new ArgumentException($"Unknown activity type: {type}")
                };
            }
        }
    }
}
