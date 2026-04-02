using LogikUm.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Timers;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace LogikUm.Views
{
    public partial class ItemDetailPage : ContentPage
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
        Random rnd = new Random();
        Timer timer = new Timer();
        Пользователь us;
        userBestResult uBR;
        int numStickPic1, numStickPic2, numTrue, countTrue, seconds;
        public ItemDetailPage(Пользователь п)
        {
            InitializeComponent();
            us = п;
            firstSaid();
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
        private async void firstSaid()
        {
            await TextToSpeech.SpeakAsync(us.Name + ", посчитай, сколько палочек на картинках");
        }
        private async void HelpButClick(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new HelpPage(2));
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
        private async void rightChoice()
        {
            DisplayAlert("Молодец, правильно!", "Палочки были посчитаны правильно, так держать!", "ОK");
            Random rnd = new Random();
            int n = rnd.Next(1, 5);
            if (n == 1) { await TextToSpeech.SpeakAsync("Молодец, " + us.Name); }
            if (n == 2) { await TextToSpeech.SpeakAsync(us.Name + ", так держать!"); }
            if (n == 3) { await TextToSpeech.SpeakAsync("Отлично, " + us.Name); }
            if (n == 4) { await TextToSpeech.SpeakAsync("Правильно, " + us.Name); }
            countTrue++;
            if (countTrue == 10)
            {
                DisplayAlert("Молодец!", "Задание было решено за " + seconds.ToString() + " секунд.", "ОK");
                timer.Stop();
                await TextToSpeech.SpeakAsync("Задание было решено за " + seconds.ToString() + " секунд.");
                timer = null;
                countTrue = 0;
                List<userBestResult> userBR = Db.GetTimeGameFromIdUser(2, us.ID).Result;
                if (userBR.Count == 0)
                {
                    uBR = new userBestResult
                    {
                        idGame = 2,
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
                            idGame = 2,
                            idUserInBest = us.ID,
                            time = seconds
                        };
                        Db.DelResult(2, us.ID);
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
            numStickPic1 = rnd.Next(1, 6);
            numStickPic2 = rnd.Next(1, 6);
            numTrue = rnd.Next(1, 5);
            fillPict();
        }
        private void fillPict()
        {
            string path = "LogikUm.HowManySticks.";
            int sum = numStickPic1 + numStickPic2;
            int randNum = sum, sp1 = numStickPic1, sp2 = numStickPic2;
            stickbut1.Source = ImageSource.FromResource(path + "stick" + sp1.ToString() + ".png");
            stickbut2.Source = ImageSource.FromResource(path + "stick" + sp2.ToString() + ".png");
            if (numTrue == 1) 
            { 
                numbut1.Source = ImageSource.FromResource(path + "num" + sum.ToString() + ".jpg");
                for (int i = 2; i <= 4; i++)
                {
                    randNum = sum;
                    while (randNum == sum)
                    {
                        randNum = rnd.Next(1, 11);
                    }
                    if (i == 2) { numbut2.Source = ImageSource.FromResource(path + "num" + randNum.ToString() + ".jpg"); }
                    if (i == 3) { numbut3.Source = ImageSource.FromResource(path + "num" + randNum.ToString() + ".jpg"); }
                    if (i == 4) { numbut4.Source = ImageSource.FromResource(path + "num" + randNum.ToString() + ".jpg"); }
                }
            }
            if (numTrue == 2) 
            { 
                numbut2.Source = ImageSource.FromResource(path + "num" + sum.ToString() + ".jpg");
                for (int i = 2; i <= 4; i++)
                {
                    randNum = sum;
                    while (randNum == sum)
                    {
                        randNum = rnd.Next(1, 11);
                    }
                    if (i == 2) { numbut1.Source = ImageSource.FromResource(path + "num" + randNum.ToString() + ".jpg"); }
                    if (i == 3) { numbut3.Source = ImageSource.FromResource(path + "num" + randNum.ToString() + ".jpg"); }
                    if (i == 4) { numbut4.Source = ImageSource.FromResource(path + "num" + randNum.ToString() + ".jpg"); }
                }
            }
            if (numTrue == 3) 
            { 
                numbut3.Source = ImageSource.FromResource(path + "num" + sum.ToString() + ".jpg");
                for (int i = 2; i <= 4; i++)
                {
                    randNum = sum;
                    while (randNum == sum)
                    {
                        randNum = rnd.Next(1, 11);
                    }
                    if (i == 2) { numbut2.Source = ImageSource.FromResource(path + "num" + randNum.ToString() + ".jpg"); }
                    if (i == 3) { numbut1.Source = ImageSource.FromResource(path + "num" + randNum.ToString() + ".jpg"); }
                    if (i == 4) { numbut4.Source = ImageSource.FromResource(path + "num" + randNum.ToString() + ".jpg"); }
                }
            }
            if (numTrue == 4) 
            { 
                numbut4.Source = ImageSource.FromResource(path + "num" + sum.ToString() + ".jpg");
                for (int i = 2; i <= 4; i++)
                {
                    randNum = sum;
                    while (randNum == sum)
                    {
                        randNum = rnd.Next(1, 11);
                    }
                    if (i == 2) { numbut2.Source = ImageSource.FromResource(path + "num" + randNum.ToString() + ".jpg"); }
                    if (i == 3) { numbut3.Source = ImageSource.FromResource(path + "num" + randNum.ToString() + ".jpg"); }
                    if (i == 4) { numbut1.Source = ImageSource.FromResource(path + "num" + randNum.ToString() + ".jpg"); }
                }
            }
        }
    }
}