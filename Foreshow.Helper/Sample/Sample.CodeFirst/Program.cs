using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;

namespace Sample.CodeFirst
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            using (var db = new BloggingContext())
            {
                Console.Write("Enter a name for a new Blog: ");
                var name = Console.ReadLine();

                var blog = new Blog { Name = name };
                db.Blogs.Add(blog);
                db.SaveChanges();

                //Display all Blogs from the database.
                var query = from b in db.Blogs
                            orderby b.Name
                            select b;
                Console.WriteLine("All Blogs in the Database: ");
                foreach (var item in query)
                {
                    Console.WriteLine(item.Name);
                }
                Console.WriteLine("Press any key to exit....");
                Console.ReadKey();
            }
        }

        public class Blog
        {
            public int BlogId { get; set; }

            public string Name { get; set; }

            public string Url { get; set; }

            //virtual. This enables the Lazy Loading feature of Entity Framework. Lazy Loading means that the contents of these properties will be automatically loaded from the database when you try to access them.
            public virtual List<Post> Posts { get; set; }
        }

        public class Post
        {
            public int PostId { get; set; }

            public string Title { get; set; }

            public string Content { get; set; }

            public int BlogId { get; set; }

            public virtual Blog Blog { get; set; }
        }

        public class User
        {
            [Key]
            public string Username { get; set; }

            public string DisplayName { get; set; }
        }

        public class BloggingContext : DbContext
        {


            //http://www.codeproject.com/Articles/753510/SocialClub-A-Sample-application-using-Csharp-NET-E

            public BloggingContext()
                : base("Blogging.DbConnection")
            {
                //http://stackoverflow.com/questions/6570901/entity-framework-not-creating-database/6591278#6591278
                Database.SetInitializer<BloggingContext>(new CreateDatabaseIfNotExists<BloggingContext>());
                Configuration.ProxyCreationEnabled = false;
            }
            public DbSet<Blog> Blogs { get; set; }

            public DbSet<Post> Posts { get; set; }

            public DbSet<User> Users { get; set; }

            protected override void OnModelCreating(DbModelBuilder modelBuilder)
            {
                modelBuilder.Entity<User>()
                    .Property(u => u.DisplayName)
                    .HasColumnName("display_name");
            }
        }
    }
}