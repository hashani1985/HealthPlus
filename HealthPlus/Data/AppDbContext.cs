using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data;
using Microsoft.Extensions.Options;


namespace HealthPlus.Data
{
    public class AppDbContext:DbContext
    {
        //public AppDbContext((DbContextOptions options):base(options)
        //    {
        //    // Assuming you have a DbContextOptionsBuilder configured somewhere, you should create a DbContextOptions instance like this:

        //    var options = new DbContextOptionsBuilder<AppDbContext>()
        //        .UseSqlServer("Data Source = localhost; Initial Catalog = Health; Integrated Security = True; ")
        //        .Options;

        //    // Then, you can instantiate your DbContext using the options:



        //}

        ////var dbContext = new AppDbContext(options);
        //public DbSet<Health> Health { get; set; }

    }
}
