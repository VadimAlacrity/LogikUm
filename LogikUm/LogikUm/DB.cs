using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using static Android.Resource;

namespace LogikUm
{
    public class DB
    {
        private readonly SQLiteAsyncConnection conn;
        public DB(string path)
        {
            conn = new SQLiteAsyncConnection(path);
            conn.CreateTableAsync<Пользователь>();
            conn.CreateTableAsync<userBestResult>();
        }
        /////////////////  Пользователи  ////////////////////////
        public Task<List<Пользователь>> GetПользовательName(string n)
        {
            return conn.QueryAsync<Пользователь>("SELECT * FROM Пользователь WHERE Name = '" + n + "'");
        }
        public Task<int> SaveПользователь(Пользователь п)
        {
            return conn.InsertAsync(п);
        }
        /////////////////  Рекорды  ////////////////////////
        public Task<List<userBestResult>> GetTimeGameFromIdUser(int idGame, int idUser)
        {
            return conn.QueryAsync<userBestResult>("SELECT * FROM userBestResult WHERE idGame = '" + idGame + "' and idUserInBest = '" + idUser + "'");
        }
        public Task<int> SaveResult(userBestResult us)
        {
            return conn.InsertAsync(us);
        }
        public Task<List<userBestResult>> DelResult(int idGame, int idUser)
        {
            return conn.QueryAsync<userBestResult>("DELETE FROM userBestResult WHERE idGame = '" + idGame + "' and idUserInBest = '" + idUser + "'");
        }
    }
}
