using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Spor_Turnuva_Yönetim_Sistemi.Models
{
    internal class UserSession
    {
        public static User? CurrentUser { get; set; }

        public static void Clear()
        {
            CurrentUser = null;
        }

        public static bool IsLoggedIn()
        {
            return CurrentUser != null;
        }
    }
}
