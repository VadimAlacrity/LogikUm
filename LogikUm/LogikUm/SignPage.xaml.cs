using LogikUm.Views;
using Plugin.TextToSpeech;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using static Android.Provider.ContactsContract.CommonDataKinds;

namespace LogikUm
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SignPage : ContentPage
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
        public SignPage()
        {
            InitializeComponent();
            SpeakNowDefaultSettings();
        }
        private async void SignIn(object sender, EventArgs e)
        {
            List<Пользователь> п = Db.GetПользовательName(name.Text).Result;
            if (п.Count > 0)
            {
                Пользователь user = new Пользователь
                {
                    ID = п[0].ID,
                    Name = п[0].Name,
                    Age = п[0].Age
                };
                await Navigation.PushAsync(new AboutPage(user));
            }
            if (name.Text == "" || name.Text == null)
            {
                await TextToSpeech.SpeakAsync("Введите имя пользователя для входа");
                DisplayAlert("Ошибка!", "Имя пользователя не введено.", "ОK");
            }
            if (п.Count == 0)
            {
                await TextToSpeech.SpeakAsync("Пользователя с таким именем нет, проверьте верность введённых данных");
                DisplayAlert("Ошибка!", "Пользователя с таким именем нет, проверьте верность введённых данных.", "ОK");
            }
        }
        public async Task SpeakNowDefaultSettings()
        {
            await TextToSpeech.SpeakAsync("Привет, введи своё имя для входа");
        }
        private async void SignUp(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new LoginPage());
        }
    }
}