using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class DealerE1Margin : System.Web.UI.Page
    {
        //public static string CustomerID;
        //public static string CustomerName;
        string DealerID;
        //public static string DealerId;
        IDealerE1MarginPresenter dealerE1MarginPresenter = (new Resolver()).ResolverDealerE1MarginPresenter();
        DealerE1MarginDTO dealerE1MarginDTO = new DealerE1MarginDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                var dealerId = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Dealer E1 Margin";
                autoDealerName.ContextKey = dealerId;
                FillData();
            }
        }

        private void FillData()
        {
            DataSet ds = dealerE1MarginPresenter.DealerE1MarginDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvDealerE1Margin.DataSource = ds;
                gvDealerE1Margin.DataBind();
                gvDealerE1Margin.UseAccessibleHeader = true;
                gvDealerE1Margin.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvDealerE1Margin.DataSource = null;
                gvDealerE1Margin.DataBind();
            }
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetName(string prefixText, int count)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetDealerDetails", parameter);
            List<string> Vendor = new List<string>();
            string Name;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                Name = row["DealerName"].ToString();
                Vendor.Add(Name);
            }

            return Vendor;
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            //DataSet dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "Proc_CEMSRevamp_GetCustomersForSO");
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);

            List<string> customers = new List<string>();

            string CName;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                CName = row["CustomerName"].ToString();
                customers.Add(CName);
            }

            return customers;
        }

        protected void txtDealerName_TextChanged(object sender, EventArgs e)
        {
            hfchkEdit.Value = "1";
            //  DataSet dsDetails = AutoComplete.FetchAutoComplete(null, txtDealerName.Text.Replace("'", "''"), "proc_CEMSRevamp_DML_DealerE1MarginCustomerName_Web");
            SqlParameter[] sp = new SqlParameter[2];
            sp[0] = new SqlParameter("@DealerName", txtDealerName.Text);
            sp[1] = new SqlParameter("@Operation", "GetCustomerName");
            //DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetDealerDetails", sp);
            DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetDealersCuatomerName", sp);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                Session["DealerID"] = dt.Rows[0]["DealerID"].ToString();
                DealerID = Session["DealerID"].ToString();

                autoCustomerName.ContextKey = Session["DealerID"].ToString();
                //AutoCompleteExtender1.ContextKey = DealerId;
                //FilllCustomerName(DealerID);
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                //if (txtDealerName.Text == "")
                //{
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter dealername!!!')", true);
                //}
                //else if (txtE1MarginPercentage.Text == "")
                //{
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter E1 Margin %!!!')", true);
                //}
                //else if (txtStartDate.Text == "")
                //{
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select Start Date!!!')", true);
                //}
                //else if (txtEndDate.Text == "")
                //{
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select End Date!!!')", true);
                //}
                //else
                {
                    dealerE1MarginDTO.CustomerName = Session["CustomerName"].ToString();///////////
                    //basicSalesPriceDTO.City = ddlCity.SelectedValue.ToString();
                    //  bas.ItemID = Convert.ToInt32(ItemID.ToString());
                    // basicpricedto.BaseUOM = ddlBaseUOM.SelectedValue.ToString();
                    dealerE1MarginDTO.DealerID = Convert.ToInt32(Session["DealerID"]);
                    dealerE1MarginDTO.DealerName = txtDealerName.Text;
                    //dealerReplenishmentDTO.ItemCode = ddlPriceGroup.SelectedValue.ToString();
                    dealerE1MarginDTO.CustomerId = Session["CustomerID"].ToString();///////////
                    dealerE1MarginDTO.E1Margin = txtE1MarginPercentage.Text;
                    dealerE1MarginDTO.StartDate = txtStartDate.Text;
                    dealerE1MarginDTO.EndDate = txtEndDate.Text;
                    //dealerReplenishmentDTO.MaxStock = txtMaxStock.Text;
                    //dealerReplenishmentDTO.ReOrderPoint = txtReOrderPoint.Text;

                    bool result = dealerE1MarginPresenter.InsertDealerE1Margin(dealerE1MarginDTO);

                    if (result == true)
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully')", true);
                        uscMsgBox1.AddMessage("Record Inserted Successfully", uscMsgBox.enmMessageType.Success);
                        //   ShowSuccessToast("Record Inserted Successfully");
                        ClearData();
                        FillData();
                    }
                    else
                    {
                        //  ShowUnSuccessTost("Oops some error occured");
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured')", true);
                        uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Error);
                        ClearData();
                        FillData();
                    }
                }
            }
            else
            {
                //dealerE1MarginDTO.CustomerName = ddlCustomerName.SelectedValue.ToString();///////////
                //basicSalesPriceDTO.City = ddlCity.SelectedValue.ToString();
                dealerE1MarginDTO.Id = hfId.Value;
                dealerE1MarginDTO.DealerID = Convert.ToInt32(Session["DealerID"]);
                //dealerE1MarginDTO.DealerName = txtDealerName.Text;
                //dealerE1MarginDTO.CustomerId = CustomerID;
                //dealerE1MarginDTO.E1Margin = txtE1MarginPercentage.Text;
                //dealerE1MarginDTO.StartDate = txtStartDate.Text;
                dealerE1MarginDTO.EndDate = txtEndDate.Text;
                // dealerReplenishmentDTO.MaxStock = txtMaxStock.Text;
                //dealerReplenishmentDTO.ReOrderPoint = txtReOrderPoint.Text;
                // dealerReplenishmentDTO.DealerReplenishmentID = hfDealerReplID.Value;
                //bool result = obj.UpdateUOM(hfUOMId.Value, txtUOMName.Text, txtUOMDescription.Text);

                bool result = dealerE1MarginPresenter.UpdateDealerE1Margin(dealerE1MarginDTO);
                if (result == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    btnSubmit.Text = "Submit";
                    EnableTrueControls();
                    FillData();
                }
                else
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    EnableTrueControls();
                    FillData();
                }
            }
        }
        public void ClearData()
        {
            txtDealerName.Text = "";
            txtE1MarginPercentage.Text = "";
            //ddlCustomerName.SelectedIndex = -1;///////////
            txtCustomerName.Text = "";
            // ddlState.SelectedIndex = 0;
            // ddlCity.SelectedIndex = 0;
            txtStartDate.Text = "";
            txtEndDate.Text = "";
            // ddlBaseUOM.SelectedIndex = 0;


            //chkboxSelectAll.Checked = false;

        }

        //private void FilllCustomerName(string DealerID)
        //{

        //    dealerE1MarginDTO.DealerID = Convert.ToInt32(DealerID);
        //    DataSet ds = dealerE1MarginPresenter.FillDropCustomerName(dealerE1MarginDTO);

        //    DataTable dt = ds.Tables[0];

        //    if (dt.Rows.Count > 0)
        //    {
        //        Session["CustomerID"] = dt.Rows[0]["CustomerID"].ToString();

        //        ddlCustomerName.DataSource = dt;
        //        ddlCustomerName.DataTextField = "CustomerName";
        //        ddlCustomerName.DataValueField = "CustomerID";
        //        ddlCustomerName.DataBind();
        //    }
        //    else
        //    {
        //        ddlCustomerName.DataSource = null;
        //        ddlCustomerName.DataBind();
        //    }
        //}

        protected void ddlCustomerName_TextChanged(object sender, EventArgs e)
        {
            hfchkEdit.Value = "1";
            //DataSet ds = new DataSet();
            //string strQuery = "proc_CEMSRevamp_DML_CustomerDetails";
            //SqlParameter[] param = new SqlParameter[1];
            //param[0] = new SqlParameter("@CustomerID", ddlCustomerName.SelectedValue);
            //try
            //{
            //    ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            //    CustomerID = ds.Tables[0].Rows[0]["CustomerID"].ToString();
            //}
            //catch (Exception)
            //{
            //    throw;
            //}
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";
            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerE1Margin.Rows.Count;
            string DealerE1M = "";
            Label lblId = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerE1Margin.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblId = (Label)gvDealerE1Margin.Rows[i].FindControl("lblId");
                    DealerE1M += lblId.Text + ",";

                }
            }

            if (DealerE1M != "")
            {
                DealerE1M = DealerE1M.Remove(DealerE1M.Length - 1, 1);
                dealerE1MarginDTO.Id = DealerE1M;
                dealerE1MarginDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = dealerE1MarginPresenter.ActivateDeactivate(dealerE1MarginDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();

                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }


        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";
            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerE1Margin.Rows.Count;
            string DealerE1M = "";
            Label lblId = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerE1Margin.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblId = (Label)gvDealerE1Margin.Rows[i].FindControl("lblId");
                    DealerE1M += lblId.Text + ",";

                }
            }

            if (DealerE1M != "")
            {
                DealerE1M = DealerE1M.Remove(DealerE1M.Length - 1, 1);
                dealerE1MarginDTO.Id = DealerE1M;
                dealerE1MarginDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = dealerE1MarginPresenter.ActivateDeactivate(dealerE1MarginDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();

                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }


        }

        protected void gvDealerE1Margin_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            txtCustomerName.Enabled = false;
            txtDealerName.Enabled = false;
            txtE1MarginPercentage.Enabled = false;
            txtStartDate.Enabled = false;
            EnableFalseControls();
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvDealerE1Margin.PageSize;
                int pageIndex = gvDealerE1Margin.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvDealerE1Margin.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvDealerE1Margin.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblId = (Label)gvDealerE1Margin.Rows[RowIndex].FindControl("lblId");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblDealerName = (Label)gvDealerE1Margin.Rows[RowIndex].FindControl("lblDealerName");
                Label lblCustomerName = (Label)gvDealerE1Margin.Rows[RowIndex].FindControl("lblCustomerName");
                Label lblE1Margin = (Label)gvDealerE1Margin.Rows[RowIndex].FindControl("lblE1Margin");
                Label lblStartdate = (Label)gvDealerE1Margin.Rows[RowIndex].FindControl("lblStartdate");
                Label lblEndDate = (Label)gvDealerE1Margin.Rows[RowIndex].FindControl("lblEndDate");
                hfId.Value = lblId.Text;
                txtDealerName.Text = lblDealerName.Text;
                txtCustomerName.Text = lblCustomerName.Text;
                //ddlCustomerName.SelectedValue = hfId.Value;/////////
                txtE1MarginPercentage.Text = lblE1Margin.Text;
                txtStartDate.Text = lblStartdate.Text;
                txtEndDate.Text = lblEndDate.Text;
                btnSubmit.Text = "Update";
            }
        }

        private void EnableFalseControls()
        {
            txtDealerName.Enabled = false;
            txtCustomerName.Enabled = false;
            txtE1MarginPercentage.Enabled = false;
            txtStartDate.Enabled = false;
        }

        private void EnableTrueControls()
        {
            txtDealerName.Enabled = true;
            txtCustomerName.Enabled = true;
            txtE1MarginPercentage.Enabled = true;
            txtStartDate.Enabled = true;
        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            hfchkEdit.Value = "1";
            DataSet dsDetails = new DataSet();
            string contextKey = Session["DealerID"].ToString();


            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@selectDetails", txtCustomerName.Text.Replace("'", "''"));
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersName", parameter);

            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {
                Session["CustomerID"] = dt.Rows[0]["CustomerID"].ToString();
                //CustomerID = Session["CustomerID"].ToString();
                Session["CustomerName"] = dt.Rows[0]["CustomerName"].ToString();
//CustomerName = Session["CustomerName"].ToString();
            }
        }
    }
}
