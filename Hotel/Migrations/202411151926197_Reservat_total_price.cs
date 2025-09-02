namespace Hotel.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Reservat_total_price : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Reservationsses", "total_price", c => c.Double(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Reservationsses", "total_price");
        }
    }
}
