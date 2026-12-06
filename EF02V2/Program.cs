using EF02V2.Data;
using Microsoft.EntityFrameworkCore;
namespace EF02V2
{
    internal class Program
    {
        #region runtime code
        static void Main(string[] args)
        {

            using (EventHubContext context = new EventHubContext())
            {
                context.Database.Migrate();

                Console.WriteLine("EventHub Database Created Successfully!");
            }
        }
        #endregion
    }
}
