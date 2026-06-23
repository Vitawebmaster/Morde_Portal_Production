using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DataAccess
{
   public class SOInstrumentAmountDataAccess
    {

       public DataSet GetAllInstrumentGrid()
       {

           DataSet ds = new DataSet();
           string CommandString = "Proc_MFPL_GridInstrumentBalanceSO";

           try
           {
               ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
           }
           catch (Exception)
           {
               throw;
           }
           return ds;

       }
    }
}
