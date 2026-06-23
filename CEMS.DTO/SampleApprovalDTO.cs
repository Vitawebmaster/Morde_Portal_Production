using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
   public class SampleApprovalDTO
    {
       public string status;
       public string ApproveComment;
       public int ItemID;
       public int SampleRequestID;
       public string DealerID;
       public int NoOfSample;
       public string sampleSize;
       public string SampleQty;
       public String UserId { get; set; }
    }
}
