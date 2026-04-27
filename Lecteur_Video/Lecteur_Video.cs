using LibVLCSharp.Shared;
using System;
using System.IO;
using System.Threading.Tasks;


namespace Lecteur_Video
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Core.Initialize();

            using var libvlc = new LibVLC(enableDebugLogs: true);
            string path = "C:\\Users\\styve\\Videos\\ClipsMomentsdeAug07202qqqq4.mp4";
            PA
            using var media = new Media(libvlc, path, FromType.FromPath);
            using var mediaPlayer = new MediaPlayer(media);

            
            
            mediaPlayer.SetMarqueeInt(VideoMarqueeOption.Size, 32);
            mediaPlayer.Play(media);

            Console.WriteLine("Lecture en cours. Appuyez sur une touche pour arrêter.");
            Console.ReadKey();

            mediaPlayer.Stop();
        }
    }
}