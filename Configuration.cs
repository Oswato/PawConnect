namespace PawConnect.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<PawConnect.Data.PawConnectContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(PawConnect.Data.PawConnectContext context)
        {
            // Seed data here if needed
        }
    }
}