using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;


namespace ADODONET_day1
{
    public class AdoDotNet
    {
        private readonly string _connectionString = "Data Source=DESKTOP-CE97PRM\\MSSQLSERVER_HMT;Initial Catalog =SQLServer;User Id=sa;Password=p@ssw0rd";
        public void read()
        {
            // Console.WriteLine("Hello, World!");
            SqlConnection connection = new SqlConnection(_connectionString);
            Console.WriteLine("connectionSring" + _connectionString);
            Console.WriteLine("connectionopeaning");
            connection.Open();
            Console.WriteLine("connectionOpened");

            string query = @"SELECT [BlogID]
                                   ,[BlogTitle]
                                   ,[BlogAuther]
                                   ,[BlogContent]
                                   ,[DeleteFlag]
                                     FROM [dbo].[Table_Blog] where DeleteFlag = 0";

            SqlCommand cmd = new SqlCommand(query, connection);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                Console.WriteLine(dr["BlogID"]);
                Console.WriteLine(dr["BlogTitle"]);
                Console.WriteLine(dr["BlogAuther"]);
                Console.WriteLine(dr["BlogContent"]);
            }

            Console.WriteLine("connectionClosing");
            connection.Close();
            Console.WriteLine("connectionCloseds");
        }

        public void create()
        {
            Console.WriteLine("BlogTitle");
            string title = Console.ReadLine();
            Console.WriteLine("BlogAuther");
            string auther = Console.ReadLine();
            Console.WriteLine("BlogContent");
            string content = Console.ReadLine();
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            string query = @"INSERT INTO [dbo].[Table_Blog]
           ([BlogTitle]
           ,[BlogAuther]
           ,[BlogContent]
           ,[DeleteFlag])
            VALUES
           (@BlogTitle
           ,@BlogAuther
           ,@BlogContent
           ,0)";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@BlogTitle", title);
            cmd.Parameters.AddWithValue("BlogAuther", auther);
            cmd.Parameters.AddWithValue("@BlogContent", content);
            //cmd.ExecuteNonQuery();
            int result = cmd.ExecuteNonQuery();
            Console.WriteLine(result == 1 ? "successfully" : "Saving Failed");
            connection.Close();
        }
        public void edit()
        {
            Console.WriteLine("BlogID");
            string id = Console.ReadLine();
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            string query = @"SELECT [BlogID]
                                  ,[BlogTitle]
                                  ,[BlogAuther]
                                  ,[BlogContent]
                                  ,[DeleteFlag]
                                  FROM [dbo].[Table_Blog] where BlogID = @BlogID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@BlogID", id);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            if(dt.Rows.Count == 0)
            {
                Console.WriteLine("Blog not found");
                return;
            }
            DataRow dr = dt.Rows[0];
            Console.WriteLine(dr["BlogID"]);
            Console.WriteLine(dr["BlogTitle"]);
            Console.WriteLine(dr["BlogAuther"]);
            Console.WriteLine(dr["BlogContent"]);

            connection.Close();

        }
        public void update()
        {
            Console.WriteLine("BlogID");
            string id = Console.ReadLine();
            Console.WriteLine("BlogTitle");
            string title = Console.ReadLine();
            Console.WriteLine("BlogAuther");
            string auther = Console.ReadLine();
            Console.WriteLine("BlogContent");
            string content = Console.ReadLine();
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
    
            string query = @"UPDATE [dbo].[Table_Blog]
                           SET [BlogTitle] = @BlogTitle
                             ,[BlogAuther] = @BlogAuther
                            ,[BlogContent] = @BlogContent
                             ,[DeleteFlag] = 0
                              WHERE BlogID = @BlogID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@BlogID", id); 
            cmd.Parameters.AddWithValue("@BlogTitle", title);
            cmd.Parameters.AddWithValue("BlogAuther", auther);
            cmd.Parameters.AddWithValue("@BlogContent", content);
            int result = cmd.ExecuteNonQuery();
            Console.WriteLine(result == 1 ? " updated successfully" : "updated Failed");
            connection.Close();
        }
        public void delete()
        {
            Console.WriteLine("DeleteID");
            string id = Console.ReadLine();
            Console.WriteLine(id);
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            string query = @"DELETE FROM [dbo].[Table_Blog]
                     WHERE BlogID = @BlogID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@BlogID", id);
            int result = cmd.ExecuteNonQuery();
            Console.WriteLine(result == 1 ? " deleted successfully" : "deletion Failed");
            connection.Close();

        }
    }
}
