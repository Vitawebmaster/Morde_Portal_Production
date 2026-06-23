using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO.CustomerMasterUpload
{
   public class CustomerMasterDetailsDTO
    {
        public CustomerMasterDetailsDTO()
        {

        }

        public List<CustomerMasterUploadDTO> CustomerInformation { get; set; }
        public int UserId;
        public int dealerID;
    }
}
