// ST10443431 Carl Hugo Liebenberg
using System;
using System.IO;
using System.Media;

namespace CyberSense
{
    /// <summary>
    /// Handles audio playback for the chatbot's voice greeting.
    /// </summary>
    internal class AudioPlayer
    {
        public void PlayGreeting()
        {
            try
            {
                string[] candidates =
                {
                    "greeting.wav",
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "greeting.wav")
                };

                foreach (var path in candidates)
                {
                    if (File.Exists(path))
                    {
                        var player = new SoundPlayer(path);
                        player.Play();
                        return;
                    }
                }
                // File not found moves on
            }
            catch (Exception)
            {
                // Audio errors are non fatal
            }
        }
    }
}