using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EF_Demo_Assignment_1.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_Demo_Assignment_1.Contexts
{
    internal class CompanyDbContext : DbContext
    {

        public CompanyDbContext(): base()
        {

        }

        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer("server=.; database=CompanyDpG01; trusted_connection=true; TrustServerCertificate=true;");

        }

        public DbSet<Employee> Employees { get; set; }

    }
}
