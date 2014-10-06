using Foreshow.Helper;
using MM.Monitor.Client;

namespace Foreshow.Pulseway.Plugin.SCOM
{
    public class PulsewayFuncDemo : ClientPlugin
    {
        private string stringInputValue = "string value";
        private int numericInputValue = 24;
        private Date dateInputValue = new Date(2010, 10, 4);
        private Time timeInputValue = new Time(10, 21);
        private MM.Monitor.Client.DateTime dateTimeInputValue = new MM.Monitor.Client.DateTime(2011, 10, 11, 12, 13);
        private PickListItem pickListInputValue = pickListItem2;

        private static PickListItem pickListItem1 = new PickListItem(1, "Item 1", "First item");
        private static PickListItem pickListItem2 = new PickListItem(2, "Item 2", "Second item");
        private static PickListItem pickListItem3 = new PickListItem(3, "Item 3", "Third item");

        private static PickListItem[] AllPickListItems = new PickListItem[] { pickListItem1, pickListItem2, pickListItem3 };


        public override Groups GetAdditionalComputerDetails()
        {
            Groups groups = new Groups();

            Group simpleItemDemo = new Group("All About Simple Items ");

            simpleItemDemo.Items.Add(
                new SimpleItem("This is Simple Item Title"));
            simpleItemDemo.Items.Add(new SimpleItem("This is Simple Item Title ", "This is SubTitle"));
            simpleItemDemo.Items.Add(new SimpleItem("This is Simple Item Title With Style Error ", "This is SubTitle", SimpleItemStyle.ERROR));
            simpleItemDemo.Items.Add(new SimpleItem("This is Simple Item Title With Style Warning ", "This is SubTitle", SimpleItemStyle.WARNING));
            simpleItemDemo.Items.Add(new SimpleItem("This is Simple Item Title With Style Information ", "This is SubTitle", SimpleItemStyle.INFORMATION));

            simpleItemDemo.Items.Add(new SimpleItem("This is Simple Item With url  Click me: http://www.foreshow.com.tw ", "This is SubTitle  http://www.foreshow.com.tw "));
            simpleItemDemo.Items.Add(new SimpleItem("http://www.foreshow.com.tw ", "http://www.foreshow.com.tw "));
            simpleItemDemo.Items.Add(new SimpleItem("Very ".Repeat(100) + "long \n".Repeat(100)+"Title"));
            simpleItemDemo.Items.Add(new SimpleItem("Long SubTitle","Very ".Repeat(100) + "long \n".Repeat(100)+"SubTitle"));

            groups.Add(simpleItemDemo);

            Group pageItemDemo = new Group("All About Page Items");

            pageItemDemo.Items.Add(
                new PageItem(1, "Page Title 1")
                );
            pageItemDemo.Items.Add(
                new PageItem(2, "Page Title 2", "Page Subtitle 2")
                );
            pageItemDemo.Items.Add(
                new PageItem(3, "Page 3: Click me: http://www.foreshow.com.tw", "http://www.foreshow.com.tw")

                );

            groups.Add(pageItemDemo);

            Group pluginInputDemo = new Group("All About Input Control");

            pluginInputDemo.Items.Add(new TextInputItem("StringInputOnPage", "String", "Please enter a string value: "));
            pluginInputDemo.Items.Add(new NumberInputItem("NumberInputOnPage", "Number", "Please enter a number"));
            pluginInputDemo.Items.Add(new DateInputItem("DateInputOnPage", "Date", "Please enter a date"));
            pluginInputDemo.Items.Add(new TimeInputItem("TimeInputOnPage", "Time", "Please enter a time"));
            pluginInputDemo.Items.Add(new DateTimeInputItem("DateTimeInputOnPage", "DateTime", "Please enter a date and time"));

            PickListItems items = new PickListItems();
            items.Add(new PickListItem(1, "Item 1 with a very very very very very very very very very very very very very very... looooooooooong text"));
            items.Add(new PickListItem(2, "Item 2", "With description."));
            items.Add(new PickListItem(3, "Item 3"));
            pluginInputDemo.Items.Add(new PickListInputItem("PickListOnPage", "Pick", "Please select an item", items));

            groups.Add(pluginInputDemo);
            /*
            Group commandItemDemo = new Group("All About Command");

            commandItemDemo.Items.Add(
                new CommandItem(1, "Command Title 1")
                );
            commandItemDemo.Items.Add(
                new CommandItem(2, "Command Title 2", "Command Subtitle")
                );
            commandItemDemo.Items.Add(
                new CommandItem(3, "Command Title 3 Click me: http://www.foreshow.com.tw", "http://www.foreshow.com.tw")
                );
  
            groups.Add(commandItemDemo);

            Group notificationDemo = new Group("All About Notification");
            notificationDemo.Items.Add(
                new CommandItem(10, "Send Notification Critical")
                );

            groups.Add(notificationDemo);
             * 
             * */
            return groups;
        }

        public override void CommandReceived(int commandId)
        {
            if (commandId < 10)
            {
                
            }
            base.CommandReceived(commandId);
        }

        public override Groups GetPageDetails(int pageId)
        {
            Groups groups = new Groups();

            Group pageDetailDemo = new Group("All About Page Details");

            pageDetailDemo.Items.Add(
                new SimpleItem("My ID is " + pageId)
                );
            groups.Add(pageDetailDemo);

            return groups;
        }

        public override string GetPluginName()
        {
            return "Pluseway Group Demo";
        }

        public override string GetPluginDescription()
        {
            return "Shows Pulseway Plugin Groups Item";
        }
    }
}