using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using System.Data.SqlClient;
using System.Data;
using ADODONET_day1.Models;

namespace ADODONET_day1
{
    public class DapperExample
    {
        private readonly string _connectionString = "Data Source=DESKTOP-CE97PRM\\MSSQLSERVER_HMT;Initial Catalog =SQLServer;User Id=sa;Password=p@ssw0rd";
        public void read()
        {
            using(IDbConnection db = new SqlConnection(_connectionString))
            {
                string query = "select * from Table_Blog where DeleteFlag =0;";
                var list = db.Query<BlogDataModels>(query).ToList();
                foreach (var item in list)
                {
                    Console.WriteLine(item.BlogID);
                    Console.WriteLine(item.BlogTitle);
                    Console.WriteLine(item.BlogAuther);
                    Console.WriteLine(item.BlogContent);
                }
            }
        }
         


        public void create()
        {
            Console.WriteLine("BlogTitle");
            string title = Console.ReadLine();
            Console.WriteLine("BlogAuther");
            string auther = Console.ReadLine();
            Console.WriteLine("BlogContent");
            string content = Console.ReadLine();
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO [dbo].[Table_Blog]
           ([BlogTitle]
           ,[BlogAuther]
           ,[BlogContent]
           ,[DeleteFlag])
            VALUES
           (@BlogTitle
           ,@BlogAuther
           ,@BlogContent
           ,0);";
                var parameters = new
                {
                    BlogTitle = title,
                    BlogAuther = auther,
                    BlogContent = content
                };
                int rowsAffected = db.Execute(query, parameters);
                Console.WriteLine($"{rowsAffected} row(s) inserted.");
            }
        }

        //public void edit(int id)
        //{
        //    using (IDbConnection db = new SqlConnection(_connectionString))
        //    {
        //        string query = "select * from tbl_blog where deleteflag =0 and Blogid=@BlogID";
        //        var item = db.Query<BlogDataModels>(query, new BlogDataModels
        //        {
        //            Blogid = id
        //        }).FirstOrdefault();
        //        if (item != null)
        //        {
        //            Console.WriteLine("not data found");
        //        }
        //        Console.WriteLine(item.blogid);
        //        Console.WriteLine(item.blogtitle);
        //        Console.WriteLine(item.blogauthour);
        //        Console.WriteLine(item.blogcontent);

        //    }
    }
}
