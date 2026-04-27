using LibVLCSharp.Shared;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Lecteur_Video
{
    class Program
    {
        static async Task Main(string[] args)
        {
            using (var libVLC = new LibVLC())
            {
                var media = new Media(libVLC, "https://www.youtube.com/watch?v=dQw4w9WgXcQ", FromType.FromLocation);
                await media.Parse(MediaParseOptions.ParseNetwork);
                using (var mp = new MediaPlayer(media.SubItems.First()))
                {
                    var r = mp.Play();
                    Console.ReadKey();
                }
            }

        }
    }
}