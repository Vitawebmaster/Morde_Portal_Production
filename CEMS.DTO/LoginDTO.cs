using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class LoginDTO
    {
        public string UserName;
        public string Password;
        public string Email;
        public string UserID;
        public string RoleID;
        public string DealerID;
        public string RegionIDs;
        public string ZoneIDs;
        public string NodeIDs;
        public bool IsManufacturer;
        public string MobileNumber { get; set; }
        public object IPAddress { get; set; }

        public string UserMACAddress;
        public string AdminMACAddress;
        public string sMacAddress;
        public DateTime logintime;
        public object City;
        public object Country;
        public int id;
    }
}
