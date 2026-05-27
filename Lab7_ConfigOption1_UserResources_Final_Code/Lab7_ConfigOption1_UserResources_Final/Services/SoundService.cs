using System;
using System.Media;
using System.Windows;
using System.Windows.Resources;

namespace SimpleCalculatorConfigOption1.Services
{
    /// <summary>
    /// Сервис воспроизведения звуковых ресурсов приложения.
    /// Звуки находятся в папке Resources/Sounds и компилируются вместе с приложением.
    /// </summary>
    public class SoundService
    {
        public void PlayButtonClickSound()
        {
            PlayResourceSound("Resources/Sounds/button_click.wav");
        }

        public void PlaySuccessSound()
        {
            PlayResourceSound("Resources/Sounds/success.wav");
        }

        private void PlayResourceSound(string relativePath)
        {
            try
            {
                Uri uri = new Uri(relativePath, UriKind.Relative);
                StreamResourceInfo resourceInfo = Application.GetResourceStream(uri);

                if (resourceInfo == null)
                {
                    return;
                }

                SoundPlayer player = new SoundPlayer(resourceInfo.Stream);
                player.Load();
                player.Play();
            }
            catch
            {
                // Звук является дополнительным ресурсом, поэтому ошибка воспроизведения не должна останавливать приложение.
            }
        }
    }
}
