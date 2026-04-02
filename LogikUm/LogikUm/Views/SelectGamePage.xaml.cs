using Android.App;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace LogikUm.Views
{
    public partial class AboutPage : ContentPage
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
        Пользователь us;
        public AboutPage(Пользователь п)
        {
            InitializeComponent();

            gamebut1.Source = ImageSource.FromResource("LogikUm.GamePicture.OneExtra.png");
            gamebut2.Source = ImageSource.FromResource("LogikUm.GamePicture.HowManySticks.jpg");
            gamebut3.Source = ImageSource.FromResource("LogikUm.GamePicture.FindAnimal.jpg");
            gamebut4.Source = ImageSource.FromResource("LogikUm.GamePicture.FindPatch.jpg");
            gamebut5.Source = ImageSource.FromResource("LogikUm.GamePicture.FindTail.jpg");
            gamebut6.Source = ImageSource.FromResource("LogikUm.GamePicture.TableShult.jpg");
            us = п;
        }
        private async void game1Start(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ItemsPage(us));
        }
        private async void game2Start(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ItemDetailPage(us));
        }
        private async void game3Start(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new NewItemPage(us)); 
        }
        private async void game4Start(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PickUpThePatch(us));
        }
        private async void game5Start(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new FindTailAnimal(us));
        }
        private async void game6Start(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new tableShultse(us));
        }
        private async void BestResultBut_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new bestResultPage(us));
        }
    }
}