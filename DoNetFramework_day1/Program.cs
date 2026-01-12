// See https://aka.ms/new-console-template for more information


using ADODONET_day1;
using System.Data;
using System.Data.SqlClient;


//AdoDotNet adoDotNet = new AdoDotNet();
//adoDotNet.delete();
DapperExample dapperExample = new DapperExample();
dapperExample.read();
//Console.WriteLine("Hello, World!");
//string connectionString = "Data Source=DESKTOP-CE97PRM\\MSSQLSERVER_HMT;Initial Catalog =SQLServer;User Id=sa;Password=p@ssw0rd";
//SqlConnection connection = new SqlConnection(connectionString);
//Console.WriteLine("connectionSring"+connectionString);
//Console.WriteLine("connectionopeaning");
//connection.Open();
//Console.WriteLine("connectionOpened");

//string query = @"SELECT [BlogID]
//      ,[BlogTitle]
//      ,[BlogAuther]
//      ,[BlogContent]
//      ,[DeleteFlag]
//  FROM [dbo].[Table_Blog] where DeleteFlag = 0";

//SqlCommand cmd = new SqlCommand(query,connection);
//SqlDataAdapter adapter = new SqlDataAdapter(cmd);
//DataTable dt = new DataTable();
//adapter.Fill(dt);
//foreach (DataRow dr in dt.Rows)
//{
//    Console.WriteLine(dr["BlogID"]);
//    Console.WriteLine(dr["BlogTitle"]);
//    Console.WriteLine(dr["BlogAuther"]);
//    Console.WriteLine(dr["BlogContent"]);
//}

//Console.WriteLine("connectionClosing");
//connection.Close();
//Console.WriteLine("connectionCloseds");


