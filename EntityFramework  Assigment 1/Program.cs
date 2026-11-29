using EntityFramework_Session01.DBcontext;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework__Assigment_1
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
           using ReadMoreDbContext DbContext=new ReadMoreDbContext();
            bool canConnect = DbContext.Database.CanConnect();
            Console.WriteLine(canConnect
                ? "ReadMoreBooksDb is created and connected successfully."
                : "Failed to connect to ReadMoreBooksDb.");

        }
    }
}
