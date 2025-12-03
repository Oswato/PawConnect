using System.Data.Entity;
using PawConnect.Models;

namespace PawConnect.Data
{
    public class PawConnectContext : DbContext
    {
        public PawConnectContext() : base("DefaultConnection")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Pet> Pets { get; set; }

        public DbSet<LostPet> LostPets { get; set; }
        public DbSet<AdminMessage> AdminMessages { get; set; }
        public DbSet<AdoptionRequest> AdoptionRequests { get; set; }

        public DbSet<Article> Articles { get; set; }

        public DbSet<Notification> Notifications { get; set; }
    }
}