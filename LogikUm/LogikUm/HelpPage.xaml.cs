using LogikUm.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace LogikUm
{
    public partial class HelpPage : ContentPage
    {
        string path = "LogikUm.Help.helpGame";
        int ng;
        public HelpPage(int numGame)
        {
            InitializeComponent();
            ng = numGame;
            helpImage.Source = ImageSource.FromResource(path + numGame.ToString() + ".jpg");
            switch (ng)
            {
                case 1:
                    helpText.Text = "Нужно нажать на картинку, которая не похожа на остальные.";
                    break;
                case 2:
                    helpText.Text = "Нужно посчитать палочки и выбрать правильную цифру.";
                    break;
                case 3:
                    helpText.Text = "Нужно нажатьна картинку с нужным животным.";
                    break;
                case 4:
                    helpText.Text = "Нужно нажать на заплатку, которая подходит к ковру.";
                    break;
                case 5:
                    helpText.Text = "Нужно нажать на картинку с подходящим хвостом животного.";
                    break;
                case 6:
                    helpText.Text = "Нужно нажимать на цифры по возрастанию.";
                    break;
            }
            Said(helpText.Text);
        }
        private async void Said(string text)
        {
            await TextToSpeech.SpeakAsync(text);
        }
    }
}