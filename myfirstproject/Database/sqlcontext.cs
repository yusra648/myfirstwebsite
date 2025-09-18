using Microsoft.EntityFrameworkCore;
using myfirstproject.Models;

namespace myfirstproject.Database
{

    public class sqlcontext : DbContext
    {
        public sqlcontext(DbContextOptions<sqlcontext> options) : base(options) { 
        }

        public DbSet<UserModel> Users { get; set; }
        public DbSet<ProfileModel> Profiles { get; set; }

        public DbSet<ContactModel> Contacts { get; set; }
        public DbSet<MessageModel> Messages { get; set; }
        public DbSet<MyModel> Testimonials { get; set; }

        public DbSet<FriendModel> tblfriends { get; set; }
        public DbSet<ServiceModel> tblService { get; set; }
    }

    } 
