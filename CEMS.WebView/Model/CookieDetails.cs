using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.WebView.Model
{
    public class CookieDetails
    {
        public CookieDetails(int userId,string name,int roleId,string roleName,int dealerId,string dealerCity,int dealerStateID,int priceGroup)
        {
            UserId = userId;
            Name = name;
            RoleId = roleId;
            RoleName = RoleName;
            DealerId = dealerId;
            DealerCity = dealerCity;
            DealerStateID = dealerStateID;
            PriceGroup = priceGroup;
        }
        public int UserId { get; set; }
        public string Name { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public int DealerId { get; set; }
        public string DealerCity { get; set; }
        public int DealerStateID { get; set; }
        public int PriceGroup { get; set; }
    }
}
