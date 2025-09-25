using MySql.Data.MySqlClient;
using SocketGameProtocol;

namespace WebServer.DAO
{
    /// <summary>
    /// 用户信息类
    /// </summary>
    internal class UserData
    {
        public UserData()
        {
            
        }
        /// <summary>
        /// 注册函数
        /// </summary>
        /// <param name="pack"></param>
        /// <returns></returns>
        public bool Logon(MainPack pack,MySqlConnection sqlConnection)
        {
            string userName = pack.LoginPack.UserName;
            string password = pack.LoginPack.Password;
            //查询数据
            string sql = "select * from sys.userdata where username=@userName";
            MySqlCommand queryCMd = new MySqlCommand(sql, sqlConnection);
            queryCMd.Parameters.AddWithValue("@userName", userName);
            using(var reader=queryCMd.ExecuteReader())
            {
                if (reader.HasRows)
                    return false;
            }
            //插入数据
            sql= "insert into sys.userdata (username,password) values (@userName,@password)";
            MySqlCommand cmd = new MySqlCommand(sql, sqlConnection);
            cmd.Parameters.AddWithValue("@userName", userName);
            cmd.Parameters.AddWithValue("@password", password);
            try
            {
                cmd.ExecuteNonQuery();
                return true;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        /// <summary>
        /// 登录函数
        /// </summary>
        /// <param name="pack"></param>
        /// <param name="sqlConnection"></param>
        /// <returns></returns>
        public bool Login(MainPack pack,MySqlConnection sqlConnection)
        {
            string userName = pack.LoginPack.UserName;
            string password = pack.LoginPack.Password;
            //查询数据
            string sql = "select * from sys.userdata where username=@userName and password=@password";
            MySqlCommand queryCMd = new MySqlCommand(sql, sqlConnection);
            queryCMd.Parameters.AddWithValue("@userName", userName);
            queryCMd.Parameters.AddWithValue("@password", password);
            using(var reader=queryCMd.ExecuteReader())
            {
                if (reader.HasRows)
                    return true;
                else
                    return false;
            }
        }
    }
}
