using System.Configuration;
using System.Data;
using System.Windows;

namespace PhilateCollect.Client.Wpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static Internals.EventHelper EventHelper { get; private set; }
        public static Internals.AppShare AppShare { get; private set; }
        public static Internals.DataShare DataShare { get; private set; }
        public static Internals.DialogHelper DialogHelper{ get; private set; }
        public static Internals.ToolsHelper ToolsHelper { get; private set; }
        public App()
        {
            EventHelper = new();
            AppShare = new();
            DataShare = new();
            DialogHelper = new();
            ToolsHelper = new();
        }
    }

}
