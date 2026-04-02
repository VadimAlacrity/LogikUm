using LogikUm.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Timers;
using Xamarin.Essentials;
using Xamarin.Forms;
using static Java.Util.Jar.Attributes;

namespace LogikUm.Views
{
    public partial class ItemsPage : ContentPage
    {
        private static DB db;
        public DB Db
        {
            get
            {
                if (db == null)
                {
                    db = new DB(
                        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "logikumDB.db3"));
                };
                return db;
            }
        }
        int numTrue, numTask, countTrue, seconds;
        Random rnd = new Random();
        Timer timer = new Timer();
        Пользователь us;
        userBestResult uBR;
        public ItemsPage(Пользователь п)
        {
            InitializeComponent();
            us = п;
            startSpeek();
            gameStart();
            timer.Interval = 1000;
            timer.Elapsed += timer_Elapsed;
            timer.Start();
            countTrue = 0;
        }

        private void timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            seconds++;
        }

        private async void startSpeek()
        {
            await TextToSpeech.SpeakAsync(us.Name + ", нажми на лишнюю картинку");
        }
        private void button1Click(object sender, EventArgs e)
        {
            if (numTrue == 1) { rightChoice(); }
            else { noRightChoice(); }
        }
        private void button2Click(object sender, EventArgs e)
        {
            if (numTrue == 2) { rightChoice(); }
            else { noRightChoice(); }
        }
        private void button3Click(object sender, EventArgs e)
        {
            if (numTrue == 3) { rightChoice(); }
            else { noRightChoice(); }
        }
        private void button4Click(object sender, EventArgs e)
        {
            if (numTrue == 4) { rightChoice(); }
            else { noRightChoice(); }
        }
        private void button5Click(object sender, EventArgs e)
        {
            if (numTrue == 5) { rightChoice(); }
            else { noRightChoice(); }
        }
        private void button6Click(object sender, EventArgs e)
        {
            if (numTrue == 6) { rightChoice(); }
            else { noRightChoice(); }
        }
        private async void HelpButClick(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new HelpPage(1));
        }
        private async void rightChoice()
        {
            DisplayAlert("Молодец, правильно!", "Была выбрана правильная картинка, так держать!", "ОK");
            Random rnd = new Random();
            int n = rnd.Next(1, 5);
            if (n == 1) { await TextToSpeech.SpeakAsync("Молодец, " + us.Name); }
            if (n == 2) { await TextToSpeech.SpeakAsync(us.Name + ", так держать!"); }
            if (n == 3) { await TextToSpeech.SpeakAsync("Отлично, " + us.Name); }
            if (n == 4) { await TextToSpeech.SpeakAsync("Правильно, " + us.Name); }
            countTrue++;
            if (countTrue == 10) 
            {
                DisplayAlert("Молодец!", "Задание было решено за "  + seconds.ToString() + " секунд.", "ОK");
                timer.Stop();
                await TextToSpeech.SpeakAsync("Задание было решено за " + seconds.ToString() + " секунд.");
                timer = null;
                countTrue = 0;
                List<userBestResult> userBR = Db.GetTimeGameFromIdUser(1, us.ID).Result;
                if (userBR.Count == 0)
                {
                    uBR = new userBestResult
                    {
                        idGame = 1,
                        idUserInBest = us.ID,
                        time = seconds
                    };
                    Db.SaveResult(uBR);
                }
                else
                {
                    if (userBR[0].time > seconds)
                    {
                        uBR = new userBestResult
                        {
                            idGame = 1,
                            idUserInBest = us.ID,
                            time = seconds
                        };
                        Db.DelResult(1, us.ID);
                        Db.SaveResult(uBR);
                    }
                }
                await Navigation.PushAsync(new AboutPage(us));
            }
            gameStart();
        }
        private async void noRightChoice()
        {
            DisplayAlert("Не правильно", "Посмотри внимательно и попробуй ещё раз", "ОK");
            await TextToSpeech.SpeakAsync("Нет, " + us.Name + ", не правильно, попробуй ещё раз");
        }

        private void gameStart()
        {
            numTask = rnd.Next(1, 11);
            numTrue = rnd.Next(1, 7);
            fillImage();
        }
        private void fillImage()
        {
            string path = "LogikUm.OneExtra.Task" + numTask.ToString() + ".";
            if (numTrue == 1)
            {
                gamebut1.Source = ImageSource.FromResource(path + "2.jpg");
                gamebut2.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut3.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut4.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut5.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut6.Source = ImageSource.FromResource(path + "1.jpg");
            }
            if (numTrue == 2)
            {
                gamebut1.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut2.Source = ImageSource.FromResource(path + "2.jpg");
                gamebut3.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut4.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut5.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut6.Source = ImageSource.FromResource(path + "1.jpg");
            }
            if (numTrue == 3)
            {
                gamebut1.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut2.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut3.Source = ImageSource.FromResource(path + "2.jpg");
                gamebut4.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut5.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut6.Source = ImageSource.FromResource(path + "1.jpg");
            }
            if (numTrue == 4)
            {
                gamebut1.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut2.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut3.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut4.Source = ImageSource.FromResource(path + "2.jpg");
                gamebut5.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut6.Source = ImageSource.FromResource(path + "1.jpg");
            }
            if (numTrue == 5)
            {
                gamebut1.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut2.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut3.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut4.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut5.Source = ImageSource.FromResource(path + "2.jpg");
                gamebut6.Source = ImageSource.FromResource(path + "1.jpg");
            }
            if (numTrue == 6)
            {
                gamebut1.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut2.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut3.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut4.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut5.Source = ImageSource.FromResource(path + "1.jpg");
                gamebut6.Source = ImageSource.FromResource(path + "2.jpg");
            }
        }
    }
}