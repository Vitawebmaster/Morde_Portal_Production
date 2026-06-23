using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
   public class AccessModuleMasterDTO
    {
       public string RoleID;
       
       public string AccessModuleID;
       
       public bool IsWeb;
       public bool IsMobile;
       public int ParentID;
    }
}
