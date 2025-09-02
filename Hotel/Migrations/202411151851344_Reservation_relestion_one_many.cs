namespace Hotel.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Reservation_relestion_one_many : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Reservationsses", "roomid", c => c.Int(nullable: false));
            CreateIndex("dbo.Reservationsses", "roomid");
            AddForeignKey("dbo.Reservationsses", "roomid", "dbo.Rooms", "id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Reservationsses", "roomid", "dbo.Rooms");
            DropIndex("dbo.Reservationsses", new[] { "roomid" });
            DropColumn("dbo.Reservationsses", "roomid");
        }
    }
}
