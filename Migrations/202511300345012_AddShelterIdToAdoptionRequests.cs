namespace PawConnect.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddShelterIdToAdoptionRequests : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AdminMessages",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        UserName = c.String(),
                        UserEmail = c.String(),
                        Subject = c.String(),
                        Message = c.String(),
                        Category = c.String(),
                        Status = c.String(),
                        DateSent = c.DateTime(nullable: false),
                        DateResponded = c.DateTime(),
                        AdminResponse = c.String(),
                        IsRead = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AdoptionRequests",
                c => new
                    {
                        RequestId = c.Int(nullable: false, identity: true),
                        AnimalId = c.Int(nullable: false),
                        AdopterId = c.Int(nullable: false),
                        ShelterId = c.Int(nullable: false),
                        Message = c.String(nullable: false, maxLength: 500),
                        Status = c.String(nullable: false, maxLength: 20),
                        RequestDate = c.DateTime(nullable: false),
                        ResponseDate = c.DateTime(),
                        ShelterResponse = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.RequestId)
                .ForeignKey("dbo.Users", t => t.AdopterId, cascadeDelete: true)
                .ForeignKey("dbo.Pets", t => t.AnimalId, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.ShelterId, cascadeDelete: true)
                .Index(t => t.AnimalId)
                .Index(t => t.AdopterId)
                .Index(t => t.ShelterId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Email = c.String(),
                        UserName = c.String(),
                        FullName = c.String(),
                        Password = c.String(),
                        Role = c.String(),
                        CreatedDate = c.DateTime(nullable: false),
                        ResetToken = c.String(),
                        ResetTokenExpiry = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Pets",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        PetName = c.String(),
                        PetType = c.String(),
                        Breed = c.String(),
                        Age = c.Int(nullable: false),
                        Description = c.String(),
                        Location = c.String(),
                        ImageUrl = c.String(),
                        DatePosted = c.DateTime(nullable: false),
                        IsAdopted = c.Boolean(nullable: false),
                        Status = c.String(),
                        AvailableCount = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Articles",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(),
                        Content = c.String(),
                        Category = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.LostPets",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        PetName = c.String(),
                        PetType = c.String(),
                        Breed = c.String(),
                        Description = c.String(),
                        LastSeenLocation = c.String(),
                        DateLost = c.DateTime(nullable: false),
                        DatePosted = c.DateTime(nullable: false),
                        ImageUrl = c.String(),
                        Status = c.String(),
                        FounderName = c.String(),
                        FounderEmail = c.String(),
                        FounderPhone = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Notifications",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        Message = c.String(),
                        IsRead = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AdoptionRequests", "ShelterId", "dbo.Users");
            DropForeignKey("dbo.AdoptionRequests", "AnimalId", "dbo.Pets");
            DropForeignKey("dbo.AdoptionRequests", "AdopterId", "dbo.Users");
            DropIndex("dbo.AdoptionRequests", new[] { "ShelterId" });
            DropIndex("dbo.AdoptionRequests", new[] { "AdopterId" });
            DropIndex("dbo.AdoptionRequests", new[] { "AnimalId" });
            DropTable("dbo.Notifications");
            DropTable("dbo.LostPets");
            DropTable("dbo.Articles");
            DropTable("dbo.Pets");
            DropTable("dbo.Users");
            DropTable("dbo.AdoptionRequests");
            DropTable("dbo.AdminMessages");
        }
    }
}
