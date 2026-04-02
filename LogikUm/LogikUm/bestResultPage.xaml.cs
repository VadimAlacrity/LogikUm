using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace LogikUm
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class bestResultPage : ContentPage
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
        public bestResultPage(Пользователь п)
        {
            InitializeComponent();
            us = п;
            List<userBestResult> userBR1 = Db.GetTimeGameFromIdUser(1, us.ID).Result;
            if (userBR1.Count != 0) { ng1.Text = "Найди лишнее - " + userBR1[0].time + " секунд"; }
            else { ng1.Text = "Найди лишнее - нет записи"; }
            List<userBestResult> userBR2 = Db.GetTimeGameFromIdUser(2, us.ID).Result;
            if (userBR2.Count != 0) { ng2.Text = "Посчитай палочки - " + userBR2[0].time + " секунд"; }
            else { ng2.Text = "Посчитай палочки - нет записи"; }
            List<userBestResult> userBR3 = Db.GetTimeGameFromIdUser(3, us.ID).Result;
            if (userBR3.Count != 0) { ng3.Text = "Найди животное - " + userBR3[0].time + " секунд"; }
            else { ng3.Text = "Найди животное - нет записи"; }
            List<userBestResult> userBR4 = Db.GetTimeGameFromIdUser(4, us.ID).Result;
            if (userBR4.Count != 0) { ng4.Text = "Найди заплатку - " + userBR4[0].time + " секунд"; }
            else { ng4.Text = "Найди заплатку - нет записи"; }
            List<userBestResult> userBR5 = Db.GetTimeGameFromIdUser(5, us.ID).Result;
            if (userBR5.Count != 0) { ng5.Text = "Найди хвост - " + userBR5[0].time + " секунд"; }
            else { ng5.Text = "Найди хвост - нет записи"; }
            List<userBestResult> userBR6 = Db.GetTimeGameFromIdUser(6, us.ID).Result;
            if (userBR6.Count != 0) { ng6.Text = "Таблица Шульце - " + userBR6[0].time + " секунд"; }
            else { ng6.Text = "Таблица Шульце - нет записи"; }
        }
    }
}