using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogikUm
{
    public class Пользователь
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string Name { get; set; }
        public string Age { get; set; }
    }
}
