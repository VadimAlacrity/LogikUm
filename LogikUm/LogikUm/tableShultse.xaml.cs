using LogikUm.Views;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace LogikUm
{
	public partial class tableShultse : ContentPage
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
        int numNext = 1, seconds;
        int[] mas = new int[9];

		public tableShultse(Пользователь п)
        {
            InitializeComponent();
            us = п;
            startSpeek();
            gameStart();
            timer.Interval = 1000;
            timer.Elapsed += timer_Elapsed;
            timer.Start();
        }

        private void timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            seconds++;
        }
        private async void startSpeek()
        {
            await TextToSpeech.SpeakAsync(us.Name + ", нажимай на цифры по возрастанию");
        }
        private async void HelpButClick(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new HelpPage(6));
        }
        private void button1Click(object sender, EventArgs e)
        {
            if (mas[0] == numNext)
            {
                rightChoice();
            }
            else { noRightChoice(); }
        }
        private void button2Click(object sender, EventArgs e)
        {
            if (mas[1] == numNext)
            {
                rightChoice();
            }
            else { noRightChoice(); }
        }
        private void button3Click(object sender, EventArgs e)
        {
            if (mas[2] == numNext)
            {
                rightChoice();
            }
            else { noRightChoice(); }
        }
        private void button4Click(object sender, EventArgs e)
        {
            if (mas[3] == numNext)
            {
                rightChoice();
            }
            else { noRightChoice(); }
        }
        private void button5Click(object sender, EventArgs e)
        {
            if (mas[4] == numNext)
            {
                rightChoice();
            }
            else { noRightChoice(); }
        }
        private void button6Click(object sender, EventArgs e)
        {
            if (mas[5] == numNext)
            {
                rightChoice();
            }
            else { noRightChoice(); }
        }
        private void button7Click(object sender, EventArgs e)
        {
            if (mas[6] == numNext)
            {
                rightChoice();
            }
            else { noRightChoice(); }
        }
        private void button8Click(object sender, EventArgs e)
        {
            if (mas[7] == numNext)
            {
                rightChoice();
            }
            else { noRightChoice(); }
        }
        private void button9Click(object sender, EventArgs e)
        {
            if (mas[8] == numNext) 
            { 
                rightChoice();
            }
            else { noRightChoice(); }
        }
        private async void rightChoice()
        {
            numNext++;
            Random rnd = new Random();
            int n = rnd.Next(1, 5);
            if (n == 1) { await TextToSpeech.SpeakAsync("Молодец, " + us.Name); }
            if (n == 2) { await TextToSpeech.SpeakAsync(us.Name + ", так держать!"); }
            if (n == 3) { await TextToSpeech.SpeakAsync("Отлично, " + us.Name); }
            if (n == 4) { await TextToSpeech.SpeakAsync("Правильно, " + us.Name); }
            if (numNext == 10)
            {
                DisplayAlert("Молодец!", "Задание было решено за " + seconds.ToString() + " секунд.", "ОK");
                timer.Stop();
                await TextToSpeech.SpeakAsync("Задание было решено за " + seconds.ToString() + " секунд.");
                timer = null;
                List<userBestResult> userBR = Db.GetTimeGameFromIdUser(6, us.ID).Result;
                if (userBR.Count == 0)
                {
                    uBR = new userBestResult
                    {
                        idGame = 6,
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
                            idGame = 6,
                            idUserInBest = us.ID,
                            time = seconds
                        };
                        Db.DelResult(6, us.ID);
                        Db.SaveResult(uBR);
                    }
                }
                numNext = 1;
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
            int c, r;
            Random rnd = new Random();
            for (int i = 0; i < 9; i++)
            {
                mas[i] = i + 1;
            }
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    r = rnd.Next(9);
                    c = mas[j];
                    mas[j] = mas[r];
                    mas[r] = c;
                }
            }
            fillImage();
        }
        private void fillImage()
        {
            string path = "LogikUm.HowManySticks.num";
            numbut1.Source = ImageSource.FromResource(path + mas[0] + ".jpg");
            numbut2.Source = ImageSource.FromResource(path + mas[1] + ".jpg");
            numbut3.Source = ImageSource.FromResource(path + mas[2] + ".jpg");
            numbut4.Source = ImageSource.FromResource(path + mas[3] + ".jpg");
            numbut5.Source = ImageSource.FromResource(path + mas[4] + ".jpg");
            numbut6.Source = ImageSource.FromResource(path + mas[5] + ".jpg");
            numbut7.Source = ImageSource.FromResource(path + mas[6] + ".jpg");
            numbut8.Source = ImageSource.FromResource(path + mas[7] + ".jpg");
            numbut9.Source = ImageSource.FromResource(path + mas[8] + ".jpg");
        }
    }
}