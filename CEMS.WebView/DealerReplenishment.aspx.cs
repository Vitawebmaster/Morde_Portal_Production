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

namespace CEMS.WebView
{
    public partial class DealerReplenishment : System.Web.UI.Page
    {
        public int Dealerid;
        IDealerReplenishmentPresenter dealerReplenishmentPresenter = (new Resolver()).ResolverDealerReplenishmentPresenter();
        DealerReplenishmentDTO dealerReplenishmentDTO = new DealerReplenishmentDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Dealer Replinishment";

                string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                Session["DealerID"] = DealerID.ToString();
                //txtDealerID.Text = Session["DealerID"].ToString();

                Session["DealerStateId"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
            //    autofillDesc.ContextKey = Session["DealerStateId"].ToString();
                FillWareHouseDD(ddlWarehouseName, Dealerid);
                //GetDealerName();
                FillData();


                autofillDesc.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];


            }

        }

        private void FillData()
        {
            DataSet ds = dealerReplenishmentPresenter.DealerReplenishmentDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvDealerReplenishment.DataSource = ds;
                gvDealerReplenishment.DataBind();
                gvDealerReplenishment.UseAccessibleHeader = true;
                gvDealerReplenishment.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvDealerReplenishment.DataSource = null;
                gvDealerReplenishment.DataBind();
            }
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetName(string prefixText, int count)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[1];
            //parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[0] = new SqlParameter("@Operation", "GetItemCode");
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_DealerReplenishmentItemCode_Web", parameter);
            List<string> Vendor = new List<string>();
            string Name;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                Name = row["ItemNo"].ToString();
                Vendor.Add(Name);
            }

            return Vendor;
        }

        //private void GetDealerName()
        //{
        //    dealerReplenishmentDTO.DealerID = txtDealerID.Text;
        //    DataSet ds = dealerReplenishmentPresenter.GetDealerName(dealerReplenishmentDTO);
        //    if (Common.IsValidDataSet(ds))
        //    {
        //        //txtDealerID.Text = ds.Tables[0].Rows[0]["DealerID"].ToString();
        //        txtDealerName.Text = ds.Tables[0].Rows[0]["DealerName"].ToString();
        //    }

        //}

        private void FillWareHouseDD(DropDownList ddl, int Dealerid)
        {
            Session["DealerID"] = Convert.ToInt32(Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]));
            dealerReplenishmentDTO.Dealereid = Convert.ToInt32(Session["DealerID"]);

            DataSet ds = dealerReplenishmentPresenter.FillDropDownWarehouse(dealerReplenishmentDTO);

            if (Common.IsValidDataSet(ds))
            {
                ddlWarehouseName.DataSource = ds;
                ddlWarehouseName.DataTextField = "WarehouseName";
                ddlWarehouseName.DataValueField = "WHID";
                ddlWarehouseName.DataBind();
            }
            else
            {
                ddlWarehouseName.DataSource = null;
                ddlWarehouseName.DataBind();
            }
            ddlWarehouseName.Items.Insert(0, "Select");
        }

        //protected void txtItemCode_TextChanged(object sender, EventArgs e)
        //{
        //    txtDescription.Text = "";
        //    DataSet dsDetails = AutoComplete.FetchAutoComplete(null, txtItemCode.Text.Replace("'", "''"), "Proc_CEMSRevamp_GetItemsForPO");
        //    DataTable dt = dsDetails.Tables[0];
        //    if (dt.Rows.Count > 0)
        //    {
        //        Session[" ModelID"] = dt.Rows[0]["ModelID"].ToString();
        //        txtDescription.Text = dt.Rows[0]["ProductDescription"].ToString();
        //        txtBaseUOM.Text = dt.Rows[0]["UOMName"].ToString();


        //    }
        //    }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                dealerReplenishmentDTO.WarehouseName = ddlWarehouseName.SelectedValue.ToString();
                //basicSalesPriceDTO.City = ddlCity.SelectedValue.ToString();
                dealerReplenishmentDTO.ItemID = Convert.ToInt32(Session["ItemID"].ToString());
                // basicpricedto.BaseUOM = ddlBaseUOM.SelectedValue.ToString();
                //dealerReplenishmentDTO.DealerID = txtDealerID.Text;
                //dealerReplenishmentDTO.DealerName = txtDealerName.Text;
                //dealerReplenishmentDTO.ItemCode = ddlPriceGroup.SelectedValue.ToString();
                // dealerReplenishmentDTO.ItemCode = txtItemCode.Text;
                dealerReplenishmentDTO.Description = txtDescription.Text;
                // dealerReplenishmentDTO.BaseUOM = txtBaseUOM.Text;   
                dealerReplenishmentDTO.BaseUOM = Session["UOMID"].ToString();

                dealerReplenishmentDTO.MinStock = txtMinStock.Text;
                dealerReplenishmentDTO.MaxStock = txtMaxStock.Text;
                dealerReplenishmentDTO.ReOrderPoint = txtReOrderPoint.Text;

                bool result = dealerReplenishmentPresenter.InsertDealerReplenishment(dealerReplenishmentDTO);

                if (result == true)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully')", true);
                    //   ShowSuccessToast("Record Inserted Successfully");
                    ClearData();
                    FillData();

                }
                else
                {
                    //  ShowUnSuccessTost("Oops some error occured");
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured')", true);
                    ClearData();
                    FillData();
                }
            }
            else
            {
                dealerReplenishmentDTO.WarehouseName = ddlWarehouseName.SelectedValue.ToString();
                // basicSalesPriceDTO.City = ddlCity.SelectedValue.ToString();
                dealerReplenishmentDTO.DealerID = hfDealerReplID.Value;
                // basicSalesPriceDTO.Description = txtDescription.Text;
                //dealerReplenishmentDTO.DealerName = txtDealerName.Text;
                // dealerReplenishmentDTO.ItemCode = txtItemCode.Text;
                dealerReplenishmentDTO.Description = txtDescription.Text;
                dealerReplenishmentDTO.BaseUOM = txtBaseUOM.Text;
                dealerReplenishmentDTO.MinStock = txtMinStock.Text;
                dealerReplenishmentDTO.MaxStock = txtMaxStock.Text;
                dealerReplenishmentDTO.ReOrderPoint = txtReOrderPoint.Text;
                dealerReplenishmentDTO.DealerReplenishmentID = hdnDealerRelishmentid.Value;

                bool result = dealerReplenishmentPresenter.UpdateDealerReplenishment(dealerReplenishmentDTO);
                if (result == true)
                {
                    ClearData();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    FillData();

                }
                else
                {
                    ClearData();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    FillData();


                }


            }
        }

        public void ClearData()
        {
            // txtDealerID.Text = "";
            // txtDealerName.Text = "";
            ddlWarehouseName.SelectedIndex = 0;
            // ddlState.SelectedIndex = 0;
            // ddlCity.SelectedIndex = 0;
            //txtItemCode.Text = "";
            // ddlBaseUOM.SelectedIndex = 0;
            txtDescription.Text = "";
            txtBaseUOM.Text = "";
            txtMinStock.Text = "";
            txtMaxStock.Text = "";
            txtReOrderPoint.Text = "";

            //chkboxSelectAll.Checked = false;

        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerReplenishment.Rows.Count;
            string DealerReplID = "";
            Label lblDealerReplenishmentID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerReplenishment.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDealerReplenishmentID = (Label)gvDealerReplenishment.Rows[i].FindControl("lblDealerReplenishmentID");
                    DealerReplID += lblDealerReplenishmentID.Text + ",";

                }
            }

            if (DealerReplID != "")
            {
                DealerReplID = DealerReplID.Remove(DealerReplID.Length - 1, 1);
                dealerReplenishmentDTO.DealerReplenishmentID = DealerReplID;
                dealerReplenishmentDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = dealerReplenishmentPresenter.ActivateDeactivate(dealerReplenishmentDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    FillData();

                }
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }


        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerReplenishment.Rows.Count;
            string DealerReplID = "";
            Label lblDealerReplenishmentID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerReplenishment.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDealerReplenishmentID = (Label)gvDealerReplenishment.Rows[i].FindControl("lblDealerReplenishmentID");
                    DealerReplID += lblDealerReplenishmentID.Text + ",";

                }
            }

            if (DealerReplID != "")
            {
                DealerReplID = DealerReplID.Remove(DealerReplID.Length - 1, 1);
                dealerReplenishmentDTO.DealerReplenishmentID = DealerReplID;
                dealerReplenishmentDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = dealerReplenishmentPresenter.ActivateDeactivate(dealerReplenishmentDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    FillData();

                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }

        }

        protected void gvDealerReplenishment_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvDealerReplenishment.PageSize;
                int pageIndex = gvDealerReplenishment.PageIndex;
                int pageAdder = pageSize * pageIndex;

                

                CheckBox chkbox = new CheckBox();
                int Rows = gvDealerReplenishment.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvDealerReplenishment.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblDealerReplenishmentID = (Label)gvDealerReplenishment.Rows[RowIndex].FindControl("lblDealerReplenishmentID");

                Label lblDealerID = (Label)gvDealerReplenishment.Rows[RowIndex].FindControl("lblDealerID");
                Label lblDealerName = (Label)gvDealerReplenishment.Rows[RowIndex].FindControl("lblDealerName");
                Label lblItemCode = (Label)gvDealerReplenishment.Rows[RowIndex].FindControl("lblItemCode");
                Label lblDescription = (Label)gvDealerReplenishment.Rows[RowIndex].FindControl("lblDescription");
                Label lblWarehouseName = (Label)gvDealerReplenishment.Rows[RowIndex].FindControl("lblWarehouseName");
                Label lblWHID = (Label)gvDealerReplenishment.Rows[RowIndex].FindControl("lblWHID");
                Label lblBaseUOM = (Label)gvDealerReplenishment.Rows[RowIndex].FindControl("lblBaseUOM");
                Label lblMinStock = (Label)gvDealerReplenishment.Rows[RowIndex].FindControl("lblMinStock");
                Label lblMaxStock = (Label)gvDealerReplenishment.Rows[RowIndex].FindControl("lblMaxStock");
                Label lblReOrderPoint = (Label)gvDealerReplenishment.Rows[RowIndex].FindControl("lblReOrderPoint");
                hfDealerReplID.Value = lblDealerReplenishmentID.Text;


                ddlWarehouseName.SelectedValue = lblWHID.Text;

                //txtItemCode.Text = lblItemCode.Text;
                txtDescription.Text = lblDescription.Text;
                txtBaseUOM.Text = lblBaseUOM.Text;

                txtMinStock.Text = lblMinStock.Text;
                txtMaxStock.Text = lblMaxStock.Text;
                txtReOrderPoint.Text = lblReOrderPoint.Text;
                hdnDealerRelishmentid.Value = lblDealerReplenishmentID.Text;
                btnSubmit.Text = "Update";
            }
        }


        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {

            //DataSet dsDetails = new DataSet();
            //SqlParameter[] parameter = new SqlParameter[3];

            //parameter[0] = new SqlParameter("@prefixText", prefixText);
            //parameter[1] = new SqlParameter("@Product", null);
            //if (contextKey == "6")
            //{
            //    parameter[2] = new SqlParameter("@DealerState", contextKey);
            //}
            //else
            //{
            //    parameter[2] = new SqlParameter("@DealerState", "99");
            //}
            //dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_DealerReplinishDesc", parameter);
            //List<string> Desc = new List<string>();
            //string des;
            //foreach (DataRow row in dsDetails.Tables[0].Rows)
            //{
            //    des = row["Description"].ToString();
            //    Desc.Add(des);
            //}

            //return Desc;



            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);

            parameter[2] = new SqlParameter("@DealerId", contextKey);

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProductsForDealer", parameter);
            List<string> Desc = new List<string>();
            string des;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                Desc.Add(des);
            }

            return Desc;
        }

        protected void txtDescription_TextChanged(object sender, EventArgs e)
        {
            DataSet dsDetails = new DataSet();
            dsDetails = AutoComplete.FetchAutoComplete(null, txtDescription.Text.Replace("'", "''"), "Proc_CEMSRevamp_GetUOMName");
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {
                try
                {

                    Session["ItemID"] = dt.Rows[0]["ItemID"].ToString();
                    txtBaseUOM.Text = dt.Rows[0]["UOMName"].ToString();
                    Session["UOMID"] = dt.Rows[0]["UOMID"].ToString();

                }
                catch
                {

                }
            }
        }
    }

}
