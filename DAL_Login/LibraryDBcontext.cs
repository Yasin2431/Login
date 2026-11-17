using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL_Login
{
    public class LibraryDBcontext : DbContext
    {
        public DbSet<Login> logins=> Set<Login>();
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string cs = "Server=.;Database=Library;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3;";
            optionsBuilder.UseSqlServer(cs);
        }
       
    }
}
