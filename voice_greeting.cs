using System;
using System.IO;
using System.Media;
using System.Reflection;
using System.Windows;

namespace AiSecurityChatBot_pt2
{
    public class voice_greeting
    {
        public void greet()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();

            // Adjust this if you put makhosi.wav in a folder (e.g., Assets)
            string resourceName = "AiSecurityChatBot_pt2.makhosi.wav";

            using (Stream? stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                {
                    // Debug helper: list all embedded resources if not found
                    string[] resources = assembly.GetManifestResourceNames();
                    string allResources = string.Join("\n", resources);

                    MessageBox.Show(
                        "Embedded sound resource not found.\n\n" +
                        "Expected: " + resourceName + "\n\n" +
                        "Available resources:\n" + allResources,
                        "Resource Debugger"
                    );
                    return;
                }

                SoundPlayer greetMe = new SoundPlayer(stream);
                greetMe.Play();
            }
        }
    }
}
