namespace Hotel.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class tablse : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Rooms",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        number_rooms = c.Int(nullable: false),
                        type_room = c.String(),
                        prise_room = c.Int(nullable: false),
                        size_room = c.Int(nullable: false),
                        number_floor = c.Int(nullable: false),
                        stetes = c.String(),
                    })
                .PrimaryKey(t => t.id);
            
            DropTable("dbo.users");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.users",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        user_name = c.String(nullable: false),
                        password = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.id);
            
            DropTable("dbo.Rooms");
        }
    }
}
