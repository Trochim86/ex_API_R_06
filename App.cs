#region Namespaces
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Media.Imaging;
using System.Drawing.Imaging;
using System.Windows.Media;
using System.IO;

#endregion

namespace ex_API_R_03
{
    class App : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication a)
        {
            string tabName = "BimGym";
            string tabNameNext = "NextBimGym";
            string paneName= "BimGym";
            string paneNameN= "NextBimGym";

            //create the image icon
            BitmapImage batn1Image = new BitmapImage(new Uri("pack://application:,,,/ex_API_R_03;component/Resources/EX_API_R_I1-01.png"));
            BitmapImage batn2Image = new BitmapImage(new Uri("pack://application:,,,/ex_API_R_03;component/Resources/EX_API_R_I1-02.png"));
            BitmapImage batn3Image = new BitmapImage(new Uri("pack://application:,,,/ex_API_R_03;component/Resources/EX_API_R_I1-01.png"));

            //first step crete tab
            a.CreateRibbonTab(tabName);

            //secend step cterate panel
            var _gymBim = a.CreateRibbonPanel(tabName, paneName);
             
            String assembleName = Assembly.GetExecutingAssembly().Location;
            string path = System.IO.Path.GetDirectoryName(assembleName);
            //a.CreateRibbonPanel(tabNameNext, paneNameN);

            //create button
            var btn1 = new PushButtonData("New Button1","NBtn1", assembleName, "ex_API_R_03.command");
            btn1.ToolTip = "Empty Conteiter";
            btn1.LongDescription = "In future her show description about btn1 actions";
            btn1.LargeImage = batn1Image;

            var btn1ribbon = _gymBim.AddItem(btn1) as PulldownButton;

            //thierd step create stacked buttons
            var btn2 = new PushButtonData("New Button2", "NBtn2", assembleName, "ex_API_R_03.command");
            btn2.ToolTip = "Empty Conteiter";
            btn2.LongDescription = "In future her show description about btn2 actions";
            btn2.Image = batn2Image;

            var btn3 = new PushButtonData("New Button3", "NBtn3", assembleName, "ex_API_R_03.command");
            btn3.ToolTip = "Empty Conteiter";
            btn3.LongDescription = "In future her show description about btn3 actions";
            btn3.Image = batn3Image;
            _gymBim.AddSeparator();
            _gymBim.AddStackedItems(btn2, btn3);
            _gymBim.AddSeparator();
            SplitButtonData sbdata = new SplitButtonData("Split Date Button", "New split");
            SplitButton sb = _gymBim.AddItem(sbdata) as SplitButton;

            sb.AddPushButton(btn1);
            sb.AddPushButton(btn2);
            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication a)
        {
            return Result.Succeeded;
        }
    }
}
