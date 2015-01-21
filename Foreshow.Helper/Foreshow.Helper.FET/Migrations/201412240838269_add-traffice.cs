namespace Foreshow.Helper.FET.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addtraffice : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.TrafficNodeDatas",
                c => new
                    {
                        NetworkNodeId = c.String(nullable: false, maxLength: 128),
                        Time = c.DateTime(nullable: false),
                        InterfaceInboundPPS = c.Double(nullable: false),
                        InterfaceOutboundPPS = c.Double(nullable: false),
                        UniversalInboundErrorPDU = c.Double(nullable: false),
                        UniversalOutboundErrorPDU = c.Double(nullable: false),
                        UniversalThroughputInboundBPS = c.Double(nullable: false),
                        UniversalThroughputOutboundBPS = c.Double(nullable: false),
                        TrafficNode_NetworkNodeId = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.NetworkNodeId)
                .ForeignKey("dbo.TrafficNodes", t => t.TrafficNode_NetworkNodeId)
                .Index(t => t.TrafficNode_NetworkNodeId);
            
            CreateTable(
                "dbo.TrafficNodes",
                c => new
                    {
                        NetworkNodeId = c.String(nullable: false, maxLength: 128),
                        Group = c.String(),
                        ResourceAPIfSpeed = c.Double(nullable: false),
                        ResourceAPIfStatus = c.String(),
                        ResourceAPIfType = c.String(),
                        ResourceSysName = c.String(),
                        ResourceAPIfName = c.String(),
                        ResourceName = c.String(),
                        ResourceLabel = c.String(),
                        Time = c.DateTime(nullable: false),
                        InterfaceInboundPPS = c.Double(nullable: false),
                        InterfaceOutboundPPS = c.Double(nullable: false),
                        UniversalInboundErrorPDU = c.Double(nullable: false),
                        UniversalOutboundErrorPDU = c.Double(nullable: false),
                        UniversalThroughputInboundBPS = c.Double(nullable: false),
                        UniversalThroughputOutboundBPS = c.Double(nullable: false),
                        RetrievalDateTime = c.DateTime(nullable: false),
                        ReadyToDelete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.NetworkNodeId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TrafficNodeDatas", "TrafficNode_NetworkNodeId", "dbo.TrafficNodes");
            DropIndex("dbo.TrafficNodeDatas", new[] { "TrafficNode_NetworkNodeId" });
            DropTable("dbo.TrafficNodes");
            DropTable("dbo.TrafficNodeDatas");
        }
    }
}
