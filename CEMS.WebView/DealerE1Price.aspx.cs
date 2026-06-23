using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DataAccess;
using CEMS.DTO;
using System.Data;
using System.Data.SqlClient;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;
using CEMS.WebView;
using CEMS.WebView.ExtensionMethod;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class DealerE1Price : System.Web.UI.Page
    {
        DealerE1PriceDataAccess dealerE1PriceDataAccess = new DealerE1PriceDataAccess();
        DealerE1PriceDTO dealerE1PriceDTO = new DealerE1PriceDTO();
        //public static int Uid;
        //public static int DealerID;
        //public static int CustomerID;
        //public static int ItemID;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Dealer E1 Price";
                //FillData();
                // FillE1Price();
                SetData();
                PasrtsAutoFill.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
                var customerId = Convert.ToInt32(Request.QueryString["id"]);
                //  txtCustomerId.Text = Request.QueryString["id"].ToString();
                if (customerId > 0)
                {
                    SetCustomerData(customerId);
                    //   btnSubmit.Text = "Update";
                }

            }
        }

        public void SetCustomerData(int customerId)
        {
            var customerId1 = Convert.ToInt32(Request.QueryString["id"]);
            txtCustomerId.Text = Request.QueryString["id"].ToString();
            if (customerId1 > 0)
            {
                dealerE1PriceDTO.CustomerID = txtCustomerId.Text;
                DataSet ds = dealerE1PriceDataAccess.GetDealerE1PriceEdit(dealerE1PriceDTO);
                txtCustomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();

                gvDealerE1Price.DataSource = ds;
                gvDealerE1Price.DataBind();
                FillE1Price();


                //foreach (GridViewRow gv in gvDealerE1Price.Rows)
                //{
                //    Label lblItemID = (Label)gv.FindControl("lblItemID");
                //    TextBox txtE1Price = (TextBox)gv.FindControl("txtE1Price");
                //    TextBox txtStartDate = (TextBox)gv.FindControl("txtStartdate");
                //    TextBox txtEndDate = (TextBox)gv.FindControl("txtEndDate");

                //    txtE1Price.Enabled = false;
                //    //txtStartDate.Enabled = true;
                //    //txtEndDate.Enabled = true;





                //}
            }
        }


        private void FillE1Price()
        {
            var dealerID = CookieInformationExtesionMethod.GetCookieInfo().DealerId;
            dealerE1PriceDTO.DealerId = dealerID.ToString();
            DataSet ds = dealerE1PriceDataAccess.E1PriceDetail(dealerE1PriceDTO);
            if (Common.IsValidDataSet(ds))
            {
                gvDealerE1Price.DataSource = ds;
                gvDealerE1Price.DataBind();
                //gvDealerE1Price.UseAccessibleHeader = true;
                //gvDealerE1Price.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvDealerE1Price.DataSource = null;
                gvDealerE1Price.DataBind();
            }
        }

        protected void lnkDelete_Click(object sender, EventArgs e)
        {
            LinkButton ctrl = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;

            Label lblItemID = (Label)grdvw.FindControl("lblItemID");


            dealerE1PriceDTO.CustomerID = txtCustomerId.Text;

            dealerE1PriceDTO.DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];

            dealerE1PriceDTO.ItemID = lblItemID.Text;


            DataSet ds = dealerE1PriceDataAccess.RemoveEntry(dealerE1PriceDTO);

            FillProductGrid();

        }


        private void SetData()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Dealer E1 Price";
        }
        public void ClearData()
        {
            txtCustomerName.Text = "";

            txtE1Price.Text = "";


            gvDealerE1Price.DataSource = null;
            gvDealerE1Price.DataBind();
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);

            List<string> customers = new List<string>();

            //   string CName;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());
                //CName = row["CustomerName"].ToString();
                customers.Add(item);
            }

            return customers;
        }

        //protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        //{
        //    dealerE1PriceDTO.CustomerName = txtCustomerName.Text;
        //    DataSet ds = dealerE1PriceDataAccess.GetCustomerID(dealerE1PriceDTO);
        //    if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
        //    {
        //        int UserId = Convert.ToInt32(ds.Tables[0].Rows[0]["CustomerID"].ToString());
        //        Session["CustomerID"] = UserId;
        //        Uid = UserId;
        //    }
        //}

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {


            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            //parameter[1] = new SqlParameter("@Product", null);

            parameter[1] = new SqlParameter("@DealerId", contextKey);

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProductDescriptionForDealerE1Price", parameter);
            List<string> Desc = new List<string>();
            string des;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                Desc.Add(des);
            }

            return Desc;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            int counter = 0;
            int count = 0;
            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerE1Price.Rows.Count;
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerE1Price.Rows[i].FindControl("chboxGrid");

                if (chkbox.Checked)
                {
                    RowIndex = i;
                    counter++;
                    TextBox txtE1Price = (TextBox)gvDealerE1Price.FindControl("txtE1Price");

                }
            }
            if (counter < 1)
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Checkbox')", true);
                uscMsgBox1.AddMessage("Please Select Checkbox", uscMsgBox.enmMessageType.Attention);
            }






            else
            {
                dealerE1PriceDTO.CustomerID = txtCustomerId.Text;
                dealerE1PriceDTO.CustomerName = txtCustomerName.Text;
                dealerE1PriceDTO.DealerId = CookieInformationExtesionMethod.GetCookieInfo().DealerId.ToString();
                foreach (GridViewRow gv in gvDealerE1Price.Rows)
                {
                    CheckBox ck = (CheckBox)gv.FindControl("chboxGrid");

                    if (ck.Checked == true)
                    {

                        Label lblItemID = (Label)gv.FindControl("lblItemID");
                        TextBox txtE1Price = (TextBox)gv.FindControl("txtE1Price");
                        //TextBox txtStartDate = (TextBox)gv.FindControl("txtStartdate");
                        //TextBox txtEndDate = (TextBox)gv.FindControl("txtEndDate");


                        dealerE1PriceDTO.ItemID = lblItemID.Text;
                        dealerE1PriceDTO.E1Price = txtE1Price.Text;


                        dealerE1PriceDTO.CreatedBy = CookieInformationExtesionMethod.GetCookieInfo().DealerId.ToString();





                        {
                            DataSet result = dealerE1PriceDataAccess.InsertDealerE1Price(dealerE1PriceDTO);
                            count++;


                        }


                    }
                }
                if (count != 0)
                {
                    uscMsgBox1.AddMessage("Delaer E1 Price Created  Successfully", uscMsgBox.enmMessageType.Success);
                    FillProductGrid();
                }


            }

        }
        protected void btnclear_Click(object sender, EventArgs e)
        {
            ClearData();
        }



        private void DisplayMeassges(string Message, String Messagetype)
        {
            //construct the message
            if (Messagetype == "SuccessMessage")
            {
                ConstructSuccessMessage(Message);
            }
            else
            {
                ConstructFailiureMessage(Message);
            }

            // Mp1.Show();
        }


        private void DisplayMeassges(string description)
        {
            var desc = description;
            ConstructFailiureMessage(desc);
        }

        private void ConstructFailiureMessage(string desc)
        {
            var strMessage = new System.Text.StringBuilder();
            strMessage.Append("<div>");
            strMessage.Append("<strong>");
            strMessage.Append(desc + "" + " Alredy Exist");
            strMessage.Append("</strong>");
            strMessage.Append("</div>");

            //   lblFailureMessage.Text = strMessage.ToString();
            //  panelfailure.Visible = true;


        }
        private void ConstructSuccessMessage(string Message)
        {
            var strMessage = new System.Text.StringBuilder();
            strMessage.Append("<div>");
            strMessage.Append("<strong>");
            strMessage.Append(Message);
            strMessage.Append("</strong>");
            strMessage.Append("</div>");

            // lblSuccessMessage.Text = strMessage.ToString();
            // panelSuccess.Visible = true;

        }
        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            DataSet dsDetails = new DataSet();
            string CustId = hfCustomerId.Value;
            string contextKey = Session["DealerID"].ToString();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@selectDetails", CustId);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);


            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {

                txtCustomerName.Text = dt.Rows[0]["CustomerName"].ToString();
                Session["CustomerID"] = dt.Rows[0]["CustomerID"].ToString();
                txtCustomerId.Text = dt.Rows[0]["CustomerID"].ToString();
            }

        }
        protected void txtProductDescription_TextChanged(object sender, EventArgs e)
        {
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@Description", txtProductDescription.Text);
            DataSet ds = DBConnection.ExecuteDataSetSPDB("Pro_CEMS_GetDescriptionForDealerE1Price", sp);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                Session["ItemID"] = dt.Rows[0]["ItemID"].ToString();
            }
        }

        protected void gvDealerE1Price_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvDealerE1Price.PageSize;
                int pageIndex = gvDealerE1Price.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvDealerE1Price.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvDealerE1Price.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblID = (Label)gvDealerE1Price.Rows[RowIndex].FindControl("lblID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblCustomerName = (Label)gvDealerE1Price.Rows[RowIndex].FindControl("lblCustomerName");
                Label lblDescription = (Label)gvDealerE1Price.Rows[RowIndex].FindControl("lblDescription");
                Label lblE1Price = (Label)gvDealerE1Price.Rows[RowIndex].FindControl("lblE1Price");
                Label lblStartdate = (Label)gvDealerE1Price.Rows[RowIndex].FindControl("lblStartdate");
                Label lblEndDate = (Label)gvDealerE1Price.Rows[RowIndex].FindControl("lblEndDate");
                Label lblCustomerID = (Label)gvDealerE1Price.Rows[RowIndex].FindControl("lblCustomerID");
                Label lblItemID = (Label)gvDealerE1Price.Rows[RowIndex].FindControl("lblItemID");
                //Session["CustomerID"] = lblCustomerID.ToString();
                Session["CustomerID"] = lblCustomerID.ToString();
                // CustomerID = Convert.ToInt32(lblCustomerID.Text);
                Session["ItemID"] = Convert.ToInt32(lblItemID.Text);
                hfId.Value = lblID.Text;
                txtCustomerName.Text = lblCustomerName.Text;
                txtProductDescription.Text = lblDescription.Text;
                //ddlCustomerName.SelectedValue = hfId.Value;/////////
                txtE1Price.Text = lblE1Price.Text;
                txtStartDate.Text = lblStartdate.Text;
                txtEndDate.Text = lblEndDate.Text;

                //  btnSubmit.Text = "Update";
            }
        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            //hfchkEdit.Value = "0";
            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerE1Price.Rows.Count;
            string DealerE1Price = "";
            Label lblId = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerE1Price.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblId = (Label)gvDealerE1Price.Rows[i].FindControl("lblID");
                    DealerE1Price += lblId.Text + ",";

                }
            }

            if (DealerE1Price != "")
            {
                DealerE1Price = DealerE1Price.Remove(DealerE1Price.Length - 1, 1);
                dealerE1PriceDTO.Id = DealerE1Price;
                dealerE1PriceDTO.Status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = dealerE1PriceDataAccess.ActivateDeactivate(dealerE1PriceDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    //FillData();

                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            //hfchkEdit.Value = "0";
            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerE1Price.Rows.Count;
            string DealerE1Price = "";
            Label lblId = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerE1Price.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblId = (Label)gvDealerE1Price.Rows[i].FindControl("lblID");
                    DealerE1Price += lblId.Text + ",";

                }
            }

            if (DealerE1Price != "")
            {
                DealerE1Price = DealerE1Price.Remove(DealerE1Price.Length - 1, 1);
                dealerE1PriceDTO.Id = DealerE1Price;
                dealerE1PriceDTO.Status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = dealerE1PriceDataAccess.ActivateDeactivate(dealerE1PriceDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    //FillData();

                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }


        }

        protected void btnok_Click(object sender, EventArgs e)
        {
            txtCustomerName.Text = "";
            Response.Redirect("DealerE1PriceList.aspx?id=" + Request.QueryString["id"]);
        }

        protected void gvDealerE1Price_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkbox = (CheckBox)e.Row.FindControl("chboxGrid");
                Label lblItemID = (Label)e.Row.FindControl("lblItemID");
                TextBox txtE1Price = (TextBox)e.Row.FindControl("txtE1Price");
                //TextBox txtStartDate = (TextBox)e.Row.FindControl("txtStartdate");
                //TextBox txtEndDate = (TextBox)e.Row.FindControl("txtEndDate");
                Label lblID = (Label)e.Row.FindControl("lblID");
                LinkButton lnkDelete = (LinkButton)e.Row.FindControl("lnkDelete");
                dealerE1PriceDTO.ItemID = lblItemID.Text;
                dealerE1PriceDTO.CustomerID = txtCustomerId.Text;
                dealerE1PriceDTO.Id = lblID.Text;

                DataSet ds1 = dealerE1PriceDataAccess.GetEditDealerE1Price(dealerE1PriceDTO);




                if (ds1.Tables[0].Rows.Count > 0)
                {

                    decimal E1Price = Convert.ToDecimal(ds1.Tables[0].Rows[0]["E1Price"]);
                    var StartDate = ds1.Tables[0].Rows[0]["StartDate"].ToString();
                    var EndDate = ds1.Tables[0].Rows[0]["EndDate"].ToString();
                    var ID = ds1.Tables[1].Rows[0]["ID"].ToString();


                    txtE1Price.Text = E1Price.ToString("#,##0.##");

                    lblID.Text = ID.ToString();

                    if (txtE1Price.Text != "")
                    {
                        txtE1Price.Enabled = false;
                        chkbox.Enabled = false;
                        lnkDelete.Visible = true;

                    }





                }



            }
        }


        //  else


        //foreach (GridViewRow gv in gvDealerE1Price.Rows)
        //{
        //    if (Convert.ToInt32(txtCustomerId.Text) > 0)
        //    {
        //        TextBox txtE1Price = (TextBox)gv.FindControl("txtE1Price");
        //        TextBox txtStartDate = (TextBox)gv.FindControl("txtStartdate");
        //        TextBox txtEndDate = (TextBox)gv.FindControl("txtEndDate");
        //        var customerId = Convert.ToInt32(txtCustomerId.Text);
        //        DataSet ds1 = dealerE1PriceDataAccess.GetDealerE1Price(customerId);
        //        if (ds1.Tables[0] != null)
        //        {
        //            txtCustomerName.Text = ds1.Tables[0].Rows[0]["CustomerName"].ToString();
        //            var ItemID = ds1.Tables[0].Rows[0]["ItemID"].ToString();
        //            var CustomerID = ds1.Tables[0].Rows[0]["CustomerID"].ToString();

        //            dealerE1PriceDTO.DealerId = CookieInformationExtesionMethod.GetCookieInfo().DealerId.ToString();
        //            DataSet ds = dealerE1PriceDataAccess.E1PriceDetail(dealerE1PriceDTO);
        //            var MatchItemID = ds.Tables[0].Rows[0]["ItemID"].ToString();
        //            var MatchCustomerID = ds.Tables[0].Rows[0]["CustomerID"].ToString();
        //            if(ItemID== MatchItemID && CustomerID==MatchItemID)
        //            {
        //                txtE1Price.Enabled = false;
        //                txtStartDate.Enabled = false;
        //                txtEndDate.Enabled = false;
        //            }
        //        }
        //        else
        //        {
        //            FillE1Price();
        //        }


        //    }
        //}



        //foreach (GridViewRow gv in gvDealerE1Price.Rows)
        //{
        //    Label lblID = (Label)gv.FindControl("lblID");
        //    Label lblItemID = (Label)gv.FindControl("lblItemID");
        //    dealerE1PriceDTO.CustomerID = txtCustomerId.Text;
        //    dealerE1PriceDTO.Id = lblID.Text;
        //    DataSet ds1 = dealerE1PriceDataAccess.GetEditDealerE1Price(dealerE1PriceDTO);

        //    // Fill in DataRow

        //}

        //var customerId1 = Convert.ToInt32(Request.QueryString["id"]);
        //txtCustomerId.Text = Request.QueryString["id"].ToString();
        //if (customerId1 > 0)
        //{
        //    DataSet ds = dealerE1PriceDataAccess.GetDealerE1Price(customerId1);
        //    Label lblItemID = (Label)gvDealerE1Price.FindControl("lblItemID");
        //    TextBox txtE1Price = (TextBox)gvDealerE1Price.FindControl("txtE1Price");
        //    TextBox txtStartDate = (TextBox)gvDealerE1Price.FindControl("txtStartdate");
        //    TextBox txtEndDate = (TextBox)gvDealerE1Price.FindControl("txtEndDate");

        //    txtE1Price.Text = ds.Tables[0].Rows[0]["E1Price"].ToString();
        //    txtStartDate.Text = ds.Tables[0].Rows[0]["StartDate"].ToString();
        //    txtEndDate.Text = ds.Tables[0].Rows[0]["EndDate"].ToString();
        //    lblItemID.Text = ds.Tables[0].Rows[0]["ItemID"].ToString();
        //}
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    var customerId1 = Convert.ToInt32(Request.QueryString["id"]);
        //    txtCustomerId.Text = Request.QueryString["id"].ToString();
        //    try
        //    {
        //        //Find Grid Lable
        //        Label lblItemID = (Label)e.Row.FindControl("lblItemID");
        //        TextBox txtE1Price = (TextBox)e.Row.FindControl("txtE1Price");
        //        TextBox txtStartDate = (TextBox)e.Row.FindControl("txtStartdate");
        //        TextBox txtEndDate = (TextBox)e.Row.FindControl("txtEndDate");
        //        //DataSet ds = dealerE1PriceDataAccess.GetDealerE1Price(customerId1);
        //        dealerE1PriceDTO.CustomerID = customerId1.ToString();
        //        dealerE1PriceDTO.ItemID = lblItemID.Text;
        //        DataSet ds = dealerE1PriceDataAccess.GetEditDealerE1Price(dealerE1PriceDTO);


        //        // Fill in DataRow
        //        if (ds.Tables[0].Rows.Count > 0)
        //        {
        //            DataRow DrEditE1 = ds.Tables[0].Rows[0];
        //           var E1Price = DrEditE1["E1Price"].ToString();
        //            var StartDate = DrEditE1["StartDate"].ToString();
        //            var EndDate = DrEditE1["EndDate"].ToString();
        //            //var ItemID = DrEditE1["ItemID"].ToString();

        //            //add in textbox
        //            txtE1Price.Text = E1Price.ToString();
        //            txtStartDate.Text = StartDate.ToString();
        //            txtEndDate.Text = EndDate.ToString();
        //            lblItemID.Text = ItemID.ToString();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        // }


        protected void Button1_Click(object sender, EventArgs e)
        {
            FillProductGrid();


        }
        private void FillProductGrid()
        {
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            dealerE1PriceDTO.DealerId = DealerID;


            DataSet ds = dealerE1PriceDataAccess.GetDealerE1Price(dealerE1PriceDTO);
            if (Common.IsValidDataSet(ds))
            {
                gvDealerE1Price.DataSource = ds;
                gvDealerE1Price.DataBind();
                gvDealerE1Price.UseAccessibleHeader = true;
                gvDealerE1Price.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvDealerE1Price.DataSource = null;
                gvDealerE1Price.DataBind();
            }

            ds = null;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {

            Response.Redirect("DealerE1PriceList.aspx");

        }
        //protected void txtProductDescription_TextChanged(object sender, EventArgs e)
        //{
        //    dealerE1PriceDTO.CustomerName = txtCustomerName.Text;
        //    DataSet ds = dealerE1PriceDataAccess.GetItemID(dealerE1PriceDTO);
        //    if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
        //    {
        //        int UserId = Convert.ToInt32(ds.Tables[0].Rows[0]["CustomerID"].ToString());
        //        Session["ItemID"] = UserId;
        //        Uid = UserId;
        //    }
        //}
    }
}