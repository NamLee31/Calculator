using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Diagnostics;



namespace App1.Models 
{
    class MainModels : ObservableObject
    {
        public string GetTime()
        {
            return DateTime.Now.ToString("HH:mm:ss");
        }





    }
}
