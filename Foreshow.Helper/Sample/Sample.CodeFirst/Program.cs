using System.Collections.Generic;
using System.Data.Entity;

namespace Sample.CodeFirst
{
    internal class Program
    {
        private static void Main(string[] args)
        {
        }

        public class Blog
        {
            public int BlogId { get; set; }

            public string Name { get; set; }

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

        public class BloggingContext : DbContext
        {
            public DbSet<Blog> Blogs { get; set; }

            public DbSet<Post> Posts { get; set; }
        }
    }
}