using LogikUm.Models;
using LogikUm.ViewModels;
using Org.Apache.Http.Cookies;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Timers;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace LogikUm.Views
{
    public partial class NewItemPage : ContentPage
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
        int numTrue, numPict, countTrue, seconds;
        Random rnd = new Random();
        Timer timer = new Timer();
        Пользователь us;
        userBestResult uBR;
        string[] nameAnimals =
            {
                "Волк", "Жираф", "Зебра", "Корова", "Кошка",
                "Лев", "Лиса", "Лошадь", "Лягушка", "Медведь",
                "Мышь", "Обезьяна", "Овца", "Свинья", "Собака"
            };
        public NewItemPage(Пользователь п)
        {
            InitializeComponent();
            us = п;
            gameStart();
            timer.Interval = 1000;
            timer.Elapsed += timer_Elapsed;
            timer.Start();
            countTrue = 0;
        }
        private async void HelpButClick(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new HelpPage(3));
        }
        private void timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            seconds++;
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
                DisplayAlert("Молодец!", "Задание было решено за " + seconds.ToString() + " секунд.", "ОK");
                timer.Stop();
                await TextToSpeech.SpeakAsync("Задание было решено за " + seconds.ToString() + " секунд.");
                timer = null;
                countTrue = 0;
                List<userBestResult> userBR = Db.GetTimeGameFromIdUser(3, us.ID).Result;
                if (userBR.Count == 0)
                {
                    uBR = new userBestResult
                    {
                        idGame = 3,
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
                            idGame = 3,
                            idUserInBest = us.ID,
                            time = seconds
                        };
                        Db.DelResult(3, us.ID);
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
        private async void gameStart()
        {
            Random rnd = new Random();
            numPict = rnd.Next(nameAnimals.Length);
            animals.Text = nameAnimals[numPict];
            numTrue = rnd.Next(1, 6);
            drawImage();
            await TextToSpeech.SpeakAsync(us.Name + ", покажи, где " + nameAnimals[numPict]);
        }
        private void drawImage()
        {
            Random rnd = new System.Random();
            int randNum = numPict;
            string path = "LogikUm.FindAnimal.";
            if (numTrue == 1)
            {
                numbut1.Source = ImageSource.FromResource(path + animals.Text.Trim() + ".jpg");
                for (int i = 2; i <= 6; i++)
                {
                    randNum = numPict;
                    while (randNum == numPict)
                    {
                        randNum = rnd.Next(nameAnimals.Length);
                    }
                    if (i == 2) { numbut2.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 3) { numbut3.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 4) { numbut4.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 5) { numbut5.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 6) { numbut6.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                }
            }
            if (numTrue == 2)
            {
                numbut2.Source = ImageSource.FromResource(path + animals.Text.Trim() + ".jpg");
                for (int i = 2; i <= 6; i++)
                {
                    randNum = numPict;
                    while (randNum == numPict)
                    {
                        randNum = rnd.Next(nameAnimals.Length);
                    }
                    if (i == 2) { numbut1.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 3) { numbut3.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 4) { numbut4.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 5) { numbut5.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 6) { numbut6.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                }
            }
            if (numTrue == 3)
            {
                numbut3.Source = ImageSource.FromResource(path + animals.Text.Trim() + ".jpg");
                for (int i = 2; i <= 6; i++)
                {
                    randNum = numPict;
                    while (randNum == numPict)
                    {
                        randNum = rnd.Next(nameAnimals.Length);
                    }
                    if (i == 2) { numbut2.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 3) { numbut1.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 4) { numbut4.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 5) { numbut5.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 6) { numbut6.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                }
            }
            if (numTrue == 4)
            {
                numbut4.Source = ImageSource.FromResource(path + animals.Text.Trim() + ".jpg");
                for (int i = 2; i <= 6; i++)
                {
                    randNum = numPict;
                    while (randNum == numPict)
                    {
                        randNum = rnd.Next(nameAnimals.Length);
                    }
                    if (i == 2) { numbut2.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 3) { numbut3.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 4) { numbut1.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 5) { numbut5.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 6) { numbut6.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                }
            }
            if (numTrue == 5)
            {
                numbut5.Source = ImageSource.FromResource(path + animals.Text.Trim() + ".jpg");
                for (int i = 2; i <= 6; i++)
                {
                    randNum = numPict;
                    while (randNum == numPict)
                    {
                        randNum = rnd.Next(nameAnimals.Length);
                    }
                    if (i == 2) { numbut2.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 3) { numbut3.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 4) { numbut4.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 5) { numbut1.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 6) { numbut6.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                }
            }
            if (numTrue == 6)
            {
                numbut6.Source = ImageSource.FromResource(path + animals.Text.Trim() + ".jpg");
                for (int i = 2; i <= 6; i++)
                {
                    randNum = numPict;
                    while (randNum == numPict)
                    {
                        randNum = rnd.Next(nameAnimals.Length);
                    }
                    if (i == 2) { numbut2.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 3) { numbut3.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 4) { numbut4.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 5) { numbut5.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                    if (i == 6) { numbut1.Source = ImageSource.FromResource(path + nameAnimals[randNum] + ".jpg"); }
                }
            }
        }
    }
}