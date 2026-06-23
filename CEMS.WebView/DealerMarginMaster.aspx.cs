using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Configuration;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class DealerMarginMaster : System.Web.UI.Page
    {
        IDealerMarginMasterPresenter dealerMarginMasterPresenter = (new Resolver()).ResolverDealerMarginMasterPresenter();
        DealerMarginMasterDTO dealerMarginMasterDTO = new DealerMarginMasterDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack == true)
            {
                FillDataInDealerDD();
               // FillDataInMaterialDD();
                FillDataInGridView();

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Dealer Margin";
            }
        }

        private void FillDataInGridView()
        {
            DataSet ds = dealerMarginMasterPresenter.FillGVDealerMarginMaster();
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvDealerMarginMaster.DataSource = ds.Tables[0];
                gvDealerMarginMaster.DataBind();
            }
        }

        private void FillDataInMaterialDD(string DealerID)
        {
            DataSet ds = dealerMarginMasterPresenter.FillDataInMaterialDD(DealerID);
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlMaterial.DataSource = ds.Tables[0];
                ddlMaterial.DataTextField = "Description";
                ddlMaterial.DataValueField = "ItemID";
                ddlMaterial.DataBind();
            }
        }

        private void FillDataInDealerDD()
        {
            DataSet ds = dealerMarginMasterPresenter.FillDataInDealerDD();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlDealer.DataSource = ds.Tables[0];
                ddlDealer.DataTextField = "DealerName";
                ddlDealer.DataValueField = "DealerID";
                ddlDealer.DataBind();
            }

        }

        protected void txtEndDate_TextChanged(object sender, EventArgs e)
        {
            //if (txtMargineInPercentage.Text != "")
            //{
            //    string TotalNoOfDays;

            //    IFormatProvider theCultureInfo = new System.Globalization.CultureInfo("en-GB", true);
            //    DateTime StartDate = DateTime.ParseExact(txtStartDate.Text, "dd/MM/yyyy", theCultureInfo);
            //    DateTime EndDate = DateTime.ParseExact(txtEndDate.Text, "dd/MM/yyyy", theCultureInfo);
            //    TotalNoOfDays = ((EndDate - StartDate).TotalDays).ToString();

            //    //if (Convert.ToDecimal(TotalNoOfDays) == 0)
            //    //{
            //    //    decimal Counter = 0;
            //    //    Counter = Convert.ToDecimal(TotalNoOfDays);
            //    //    Counter = Counter + 1;
            //    //}
            //    if (Convert.ToDecimal(TotalNoOfDays) < 0)
            //    {
            //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Proper Date Range!!!')", true);
            //        txtStartDate.Text = "";
            //        txtEndDate.Text = "";
            //    }
            //}

            //else
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Enter Margine In Percentage(%)')", true);
            //}
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
   
            try
            {

                dealerMarginMasterDTO.DealerID = ddlDealer.SelectedValue;

                dealerMarginMasterDTO.ItemNo = ddlMaterial.SelectedValue;
                dealerMarginMasterDTO.Margine = txtMargineInPercentage.Text;
                dealerMarginMasterDTO.StartDate = txtStartDate.Text;
                dealerMarginMasterDTO.EndDate = txtEndDate.Text;

                dealerMarginMasterDTO.StartDate = txtStartDate.Text + " " + "12:00:00 AM";
                DateTime NewStartDate = DateTime.Parse(dealerMarginMasterDTO.StartDate);
                DateTime TodayDate = DateTime.Parse(dealerMarginMasterDTO.StartDate);

                dealerMarginMasterDTO.EndDate = txtEndDate.Text + " " + "12:00:00 AM";
                DateTime NewEndDate = DateTime.Parse(dealerMarginMasterDTO.EndDate);
                DateTime TodayEndDate = DateTime.Parse(dealerMarginMasterDTO.EndDate);

                DataSet ds = dealerMarginMasterPresenter.CheckData(dealerMarginMasterDTO);
                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    string ExistingStarDate = ds.Tables[0].Rows[0]["Start_Date"].ToString();
                    DateTime EXStartDate = DateTime.Parse(ExistingStarDate);

                    string ExistingEndDate = ds.Tables[0].Rows[0]["End_Date"].ToString();
                    DateTime EXEndDate = DateTime.Parse(ExistingEndDate);

                    string StateID = ds.Tables[0].Rows[0]["DealerID"].ToString();
                    Session["DealerID"] = StateID.ToString();

                    String ItemIDE = ds.Tables[0].Rows[0]["ItemID"].ToString();
                    Session["ItemID"] = ItemIDE.ToString();

                    if (NewStartDate <= EXStartDate)//(NewStartDate > EXStartDate)
                    {
                        uscMsgBox1.AddMessage("You selected START DATE is greater than the EXISTING START DATE!!!", uscMsgBox.enmMessageType.Attention);
                        // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected START DATE is greater than the EXISTING START DATE!!!')", true);
                    }

                    else if (NewEndDate < EXStartDate)//NewStartDate > EXStartDate
                    {
                        uscMsgBox1.AddMessage("You have selected End date is less against State & Item no", uscMsgBox.enmMessageType.Attention);
                      //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You have selected End date is less against State & Item no ')", true);
                    }

                    else if (NewStartDate > TodayEndDate)//NewStartDate >= TodayDate
                    {
                        uscMsgBox1.AddMessage("Please select proper date range", uscMsgBox.enmMessageType.Attention);
                        // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select proper date range!!!')", true);
                    }
                    else
                    {
                        Insert();
                    }
                }
                else
                {
                    if (NewStartDate > TodayEndDate)//NewStartDate >= TodayDate
                    {
                        uscMsgBox1.AddMessage("Please select proper date range!!!", uscMsgBox.enmMessageType.Attention);
                       // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select proper date range!!!')", true);
                    }
                    else
                    {
                        Insert();
                    }
                }
            
          


            }
            catch (Exception)
            {
                throw;
            }
        }

        private void Insert()
        {
            bool result = dealerMarginMasterPresenter.InsertDealerMargine(dealerMarginMasterDTO);

            if (result == true)
            {
                uscMsgBox1.AddMessage("Data submitted successfully!!!", uscMsgBox.enmMessageType.Success);
              //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Data submitted successfully!!!')", true);
                Clearfields();
                FillDataInGridView();
            }
            else
            {
                uscMsgBox1.AddMessage("Ooops Some Issue Occured!!!", uscMsgBox.enmMessageType.Error);
                //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Ooops Some Issue Occured!!!')", true);
            }
        }

        private void Clearfields()
        {
            ddlDealer.SelectedIndex = -1;
            ddlMaterial.Items.Clear();
            txtMargineInPercentage.Text = "";
            txtStartDate.Text = "";
            txtEndDate.Text = "";
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";
            //AddRolesManager objRegionManager = new AddRolesManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerMarginMaster.Rows.Count;
            string DealerMarginMasterID = "";
            Label lblDealerMarginMasterID = new Label();
            int RowIndex = 0;

            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerMarginMaster.Rows[i].FindControl("chboxGrid");

                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDealerMarginMasterID = (Label)gvDealerMarginMaster.Rows[i].FindControl("lblDealerMarginMasterID");
                    DealerMarginMasterID += lblDealerMarginMasterID.Text + ",";
                }
            }
            if (DealerMarginMasterID != "")
            {
                DealerMarginMasterID = DealerMarginMasterID.Remove(DealerMarginMasterID.Length - 1, 1);

                dealerMarginMasterDTO.DealerMarginMasterID = DealerMarginMasterID;
                dealerMarginMasterDTO.Status = true;
                bool flag = dealerMarginMasterPresenter.ActivateDeactivate(dealerMarginMasterDTO);//RoleIds, true
                if (flag == true)
                {
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);

               //     ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    FillDataInGridView();
                    Clearfields();

                }
            }
            else
            {
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
                //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }
            FillDataInGridView();
        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";
            //AddRolesManager objRegionManager = new AddRolesManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerMarginMaster.Rows.Count;
            string DealerMarginMasterID = "";
            Label lblDealerMarginMasterID = new Label();
            int RowIndex = 0;

            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerMarginMaster.Rows[i].FindControl("chboxGrid");

                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDealerMarginMasterID = (Label)gvDealerMarginMaster.Rows[i].FindControl("lblDealerMarginMasterID");
                    DealerMarginMasterID += lblDealerMarginMasterID.Text + ",";
                }
            }
            if (DealerMarginMasterID != "")
            {
                DealerMarginMasterID = DealerMarginMasterID.Remove(DealerMarginMasterID.Length - 1, 1);

                dealerMarginMasterDTO.DealerMarginMasterID = DealerMarginMasterID;
                dealerMarginMasterDTO.Status = false;
                bool flag = dealerMarginMasterPresenter.ActivateDeactivate(dealerMarginMasterDTO);//RoleIds, true
                if (flag == true)
                {
                    uscMsgBox1.AddMessage("Records Deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                  //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    FillDataInGridView();
                    Clearfields();

                }
            }
            else
            {
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
              //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }
            FillDataInGridView();
        }

        protected void ddlDealer_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDataInMaterialDD(ddlDealer.SelectedValue);
        }
    }
}