using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.IDataAccess;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class ClaimSettlement : System.Web.UI.Page
    {

        ClaimSettlementDTO claimsettlementDTO = new ClaimSettlementDTO();
        IClaimSettlementDataAccess claimSettlementDataAccess = new ClaimSettlementDataAccess();
        DataTable dtPart = new DataTable();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                FillGrid();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Push To Process";
            }
        }
        private void FillGrid()
        {
            DataSet ds1 = new DataSet();
            try
            {
                ds1 = claimSettlementDataAccess.GetClaimSettlementGrid();
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    gvClaimsSettlement.DataSource = ds1;
                    gvClaimsSettlement.DataBind();
                    gvClaimsSettlement.UseAccessibleHeader = true;
                    gvClaimsSettlement.HeaderRow.TableSection = TableRowSection.TableHeader;

                }
                else
                {
                    gvClaimsSettlement.DataSource = null;
                    gvClaimsSettlement.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {


            int result1 = 0, result = 0;
            DataSet ds = new DataSet();

            int counter = 0;
            hfchkEdit.Value = "1";
            CheckBox chkbox = new CheckBox();
            Label lblClaimsID = new Label();
            string ClaimsIDs = "";
            int Rows = gvClaimsSettlement.Rows.Count;
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvClaimsSettlement.Rows[i].FindControl("chboxGrid");

                if (chkbox.Checked)
                {
                    RowIndex = i;

                    counter++;
                    lblClaimsID = (Label)gvClaimsSettlement.Rows[i].FindControl("lblClaimsID");
                    ClaimsIDs += lblClaimsID.Text + ",";
                }
            }
            SqlParameter[] parameterParts = new SqlParameter[2];
            //   parameterParts[0] = new SqlParameter("@Status", "Settled");
            parameterParts[0] = new SqlParameter("@DocumentType", "401");
            parameterParts[1] = new SqlParameter("@dealerID", "1");

            //  parameterParts[2] = new SqlParameter("@ClaimSettelmentID", result);
            //  parameterParts[3] = new SqlParameter("@ClaimID", dtparts1.Rows[i]["ClaimID"].ToString());

            ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMS_ClaimSettlement", parameterParts);

            if (Common.IsValidDataSet(ds))
            {
                //   result1 = Convert.ToInt32(ds.Tables[0].Rows[0]["ClaimSettelmentID"].ToString());

                claimsettlementDTO.claimSettlement = ds.Tables[0].Rows[0]["SettlementNo"].ToString();
            }
            if (ClaimsIDs != "")
            {
                ClaimsIDs = ClaimsIDs.Remove(ClaimsIDs.Length - 1, 1);
                //      claimsettlementDTO.ReasonID = ClaimsIDs;
                //    claimsettlementDTO.status = true;


                SqlParameter[] parameterPart = new SqlParameter[3];
                parameterPart[0] = new SqlParameter("@status", "InProgress");
                parameterPart[1] = new SqlParameter("@ClaimID", ClaimsIDs);
                parameterPart[2] = new SqlParameter("@ClaimSettelmentID", claimsettlementDTO.claimSettlement);


                result = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMS_ClaimsSettlementtemp", parameterPart);
                // int flag = claimSettlementDataAccess.ActivateDeactivate(ClaimsIDs, );//ProductIDs, true
                if (result > 0 && result == counter)
                {
                    //FillGrid();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Settled Successfully, Settlement No: " + claimsettlementDTO.claimSettlement + "')", true);
                    //FillGrid();
                    //DisplayMeassges("Claim Created Successfully with ClaimNo " + claimsettlementDTO.claimSettlement, "SuccessMessage");
                    uscMsgBox1.AddMessage("Claim Created Successfully with ClaimNo " + claimsettlementDTO.claimSettlement , uscMsgBox.enmMessageType.Success);
                    FillGrid();
                    //  Mp1.Show();
                }
            }
            else
            {
                //DisplayMeassges("No Record Selected ","");
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
                // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {


            //    //string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            //    // sopaymentdto.dealerID = DealerID;
            //    // sopaymentdto.Instrumentno = txtInstrumentNo.Text;
            //    //dealerpopaymentDTO.InvoiceNo = txtInvoiceAmount.Text;
            //    int result = 0, count = 0, result1 = 0;
            //    DataSet ds;
            //    //if (gvTempClaimSettlement.Rows.Count > 0 && Session["SelectedRecords2"] != null)
            //    //{
            //    DataTable dtparts1 = (DataTable)Session["SelectedRecords2"];


            //    try
            //    {

            //        SqlParameter[] parameterPart = new SqlParameter[2];

            //        //    parameterPart[0] = new SqlParameter("@SettlementAmount", txtSettlementAmount.Text);
            //        //    parameterPart[0] = new SqlParameter("@Status",  ddlStatus.Text);
            //        parameterPart[0] = new SqlParameter("@dealerID", "1");
            //        parameterPart[1] = new SqlParameter("@DocumentType", "401");
            //        //      parameterPart[4] = new SqlParameter("@Note",txtNote.Text);

            //        // result = SqlHelper.ExecuteDataset(CommandType.StoredProcedure, "proc_CEMS_ClaimSettlement", parameterPart);

            //        ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMS_ClaimSettlement", parameterPart);
            //        if (Common.IsValidDataSet(ds))
            //        {
            //            result = Convert.ToInt32(ds.Tables[0].Rows[0]["ClaimSettelmentID"].ToString());
            //        }
            //    }
            //    catch
            //    {
            //        throw;
            //    }





            //    for (int i = 0; i < dtparts1.Rows.Count; i++)
            //    {
            //        string EXPRPTID = dtparts1.Rows[i]["ID"].ToString();
            //        SqlParameter[] parameterParts = new SqlParameter[9];


            //        parameterParts[0] = new SqlParameter("@SettlementAmount", dtparts1.Rows[i]["SettlementAmount"].ToString());
            //        parameterParts[1] = new SqlParameter("@BillNo", dtparts1.Rows[i]["BillNo"].ToString());
            //        parameterParts[2] = new SqlParameter("@SONo", dtparts1.Rows[i]["SONo"].ToString());
            //        parameterParts[3] = new SqlParameter("@BillAmount", dtparts1.Rows[i]["BillAmount"].ToString());
            //        parameterParts[4] = new SqlParameter("@SettlementDate", dtparts1.Rows[i]["SettlementDate"].ToString());
            //        parameterParts[5] = new SqlParameter("@Note", dtparts1.Rows[i]["Note"].ToString());
            //        parameterParts[6] = new SqlParameter("@Status", dtparts1.Rows[i]["Status"].ToString());
            //        //parameterParts[7] = new SqlParameter("@DocumentType", "401");

            //        parameterParts[7] = new SqlParameter("@ClaimSettelmentID", result);
            //        parameterParts[8] = new SqlParameter("@ClaimID", dtparts1.Rows[i]["ClaimID"].ToString());





            //        result1 = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMS_ClaimsSettlementtemp", parameterParts);

            //        if (result1 > 0)
            //        {
            //            count++;
            //        }
            //    }


            //    if (count > 0)
            //    {
            //        Session["SelectedRecords2"] = null;
            //        // Session["CustomerID"] = null;


            //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Settled!!!')", true);

            //        count = 0;
            //        //   gvTempClaimSettlement.DataSource = null;
            //        //  gvTempClaimSettlement.DataBind();

            //        FillGrid();
            //    }
        }

        protected void btnok_Click(object sender, EventArgs e)
        {
            Response.Redirect("ClaimSettlement.aspx");
        }
    }
}
