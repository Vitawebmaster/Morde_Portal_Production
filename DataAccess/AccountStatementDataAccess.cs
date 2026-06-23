using CEMS.DTO;
using CEMS.IDataAccess;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO.AccountStatement;
using System.Configuration;


using System.IO;
namespace CEMS.DataAccess
{

    public class AccountStatementDataAccess
    {
        public void SaveCloseAccountStatement(List<AccountStatementForCloseItemDTo> accountstatementDto, int userId,string FileName)
        {


            foreach (var itemclose in accountstatementDto)
            {
                try
                {
                    SqlParameter[] parameter = new SqlParameter[19];
                    parameter[0] = new SqlParameter("@CustomerAccount", itemclose.CustomerAccount);
                    parameter[1] = new SqlParameter("@DocNumber", itemclose.DocNumber);
                    parameter[2] = new SqlParameter("@PortalNo", itemclose.PortalNo);
                    parameter[3] = new SqlParameter("@DocType", itemclose.DocType);
                    parameter[4] = new SqlParameter("@DocName", itemclose.DocName);
                    parameter[5] = new SqlParameter("@DocumentDate", itemclose.DocumentDate);
                    parameter[6] = new SqlParameter("@NetDueDate", itemclose.NetDueDate);
                    parameter[7] = new SqlParameter("@TermsofPayment", itemclose.TermsofPayment);
                    parameter[8] = new SqlParameter("@ArrearsDays", itemclose.ArrearsDays);
                    parameter[9] = new SqlParameter("@SpecailGL", itemclose.SpecailGL);
                    parameter[10] = new SqlParameter("@AmountInLocalCurr", itemclose.AmountInLocalCurr);
                    parameter[11] = new SqlParameter("@LocalCurrency", itemclose.LocalCurrency);
                    parameter[12] = new SqlParameter("@Text", itemclose.Text);
                    parameter[13] = new SqlParameter("@Invoiceref", itemclose.Invoiceref);
                    parameter[14] = new SqlParameter("@ClearingDoc", itemclose.ClearingDoc);
                    parameter[15] = new SqlParameter("@CreatedOn", DateTime.Now);
                    parameter[16] = new SqlParameter("@CreatedBy", userId);

                    parameter[17] = new SqlParameter("@EntryDate", itemclose.EntryDate);
                    parameter[18] = new SqlParameter("@Username", itemclose.UserName);


                    DataSet ds = DBConnection.ExecuteDataSetSPDB("InsertAccountStatement", parameter);
                }
                catch (Exception ex)
                {

                    SaveErrorLog(userId, ex.Message, ExcelUploadType.ClosedAccount, FileName);
                    throw;
                }


            }

        }


        public void SaveOpenAccountStatement(List<AccountStatementForOpenItemDto> accountstatementDto, int userId, string FileName)
        {

            //try
            //{

            foreach (var itemopen in accountstatementDto)
            {
                try
                {
                    SqlParameter[] parameter = new SqlParameter[18];
                    parameter[0] = new SqlParameter("@CustomerAccount", itemopen.CustomerAccount);
                    parameter[1] = new SqlParameter("@DocNumber", itemopen.DocNumber);
                    parameter[2] = new SqlParameter("@PortalNo", itemopen.PortalNo);
                    parameter[3] = new SqlParameter("@DocType", itemopen.DocType);
                    parameter[4] = new SqlParameter("@DocName", itemopen.DocName);
                    parameter[5] = new SqlParameter("@DocumentDate", itemopen.DocumentDate);
                    parameter[6] = new SqlParameter("@NetDueDate", itemopen.NetDueDate);
                    parameter[7] = new SqlParameter("@TermsofPayment", itemopen.TermsofPayment);
                    parameter[8] = new SqlParameter("@ArrearsDays", itemopen.ArrearsDays);
                    parameter[9] = new SqlParameter("@SpecailGL", itemopen.SpecailGL);
                    parameter[10] = new SqlParameter("@AmountInLocalCurr", itemopen.AmountInLocalCurr);
                    parameter[11] = new SqlParameter("@LocalCurrency", itemopen.LocalCurrency);
                    parameter[12] = new SqlParameter("@Text", itemopen.Text);
                    parameter[13] = new SqlParameter("@Invoiceref", itemopen.Invoiceref);
                    parameter[14] = new SqlParameter("@ClearingDoc", itemopen.ClearingDoc);
                    parameter[15] = new SqlParameter("@DealerID", "0");
                    parameter[16] = new SqlParameter("@UserID", userId);
                    parameter[17] = new SqlParameter("@Assignment", itemopen.Assignment);
                    DataSet ds = DBConnection.ExecuteDataSetSPDB("InsertAccountStatementForOpenItem", parameter);
                }


                catch (Exception ex)
                {

                    SaveErrorLog(userId, ex.Message, ExcelUploadType.OpenAccount, FileName);
                    //throw;
                }

            }

            //}

            //catch (Exception ex)
            //{

            //    SaveErrorLog(userId, "Main Catch Exception - " + ex.Message, ExcelUploadType.OpenAccount, "AccountStatementForOpenItem1.xlsx");
            //    throw;
            //}
        }


        public void SaveErrorLog(int userId, string errormessage, string type, string filename)
        {

            string sp_name = "ErrorInsert";

            try
            {
                SqlParameter[] parameter = new SqlParameter[4];

                parameter[0] = new SqlParameter("@userid", userId);
                parameter[1] = new SqlParameter("@errormsg", errormessage);
                parameter[2] = new SqlParameter("@type", type);
                parameter[3] = new SqlParameter("@filename", filename);

                SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }


    }
}
