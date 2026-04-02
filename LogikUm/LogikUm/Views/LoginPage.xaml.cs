using LogikUm.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using static Java.Util.Jar.Attributes;

namespace LogikUm.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LoginPage : ContentPage
    {
        private static DB db;
        Random rnd = new Random();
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
        public LoginPage()
        {
            InitializeComponent();
            this.BindingContext = new LoginViewModel();
        }
        private async void register(object sender, EventArgs e)
        {
            if (name_register.Text != "" && age_register.Text != "")
            {
                List<Пользователь> п = Db.GetПользовательName(name_register.Text).Result;
                if (п.Count == 0)
                {
                    Пользователь пользователь = new Пользователь
                    {
                        ID = rnd.Next(99999999),
                        Name = name_register.Text,
                        Age = age_register.Text
                    };
                    await Db.SaveПользователь(пользователь);
                    Navigation.PushAsync(new SignPage());
                    name_register.Text = "";
                    age_register.Text = "";
                }
                else
                {
                    await TextToSpeech.SpeakAsync("Введите другое имя пользователя");
                    DisplayAlert("Ошибка!", "Данное имя пользователя уже занято.", "ОK");
                }
            }
            else
            {
                await TextToSpeech.SpeakAsync("Введите имя пользователя и возраст");
                DisplayAlert("Ошибка!", "Заполните все поля.", "ОK");
            }
        }
        private async void goSignIn(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SignPage());
        }
    }
}