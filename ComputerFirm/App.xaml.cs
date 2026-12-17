using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;


namespace ComputerFirm
{
    public partial class App : Application
    {
        public static user57_dbEntities Context { get; set; } = new user57_dbEntities();
        public static KP_Users CurrentUser { get; set; }
    }
}