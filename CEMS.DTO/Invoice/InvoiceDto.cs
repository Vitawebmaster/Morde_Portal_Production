using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CEMS.DTO.Invoice
{
    public class InvoiceDto 
    {
        public InvoiceDto()
        {

        } 
               
        public  List<InvoiceHeaderDto> InvoiceInformation { get; set; }


        public int UserId;
        public DateTime datetime;
        public string erromessage;
        public string type;

    }
}
