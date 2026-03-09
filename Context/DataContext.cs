using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogApiPrev.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogApiPrev.Context
{
    public class DataContext : DbContext
    {
        public DbSet<UserModel> Users {get; set;}
        public DbSet<BlogModel> Blogs {get; set;}

        public DataContext(DbContextOptions options) : base (options){}
    }
}