namespace PawConnect.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class AddShelterIdToAdoptionRequest : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AdoptionRequests", "ShelterId", c => c.Int(nullable: false));
            CreateIndex("dbo.AdoptionRequests", "ShelterId");
            AddForeignKey("dbo.AdoptionRequests", "ShelterId", "dbo.Users", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.AdoptionRequests", "ShelterId", "dbo.Users");
            DropIndex("dbo.AdoptionRequests", "ShelterId");
            DropColumn("dbo.AdoptionRequests", "ShelterId");
        }
    }
}