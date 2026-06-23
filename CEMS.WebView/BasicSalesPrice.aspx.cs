using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DataAccess;
using System.Data.SqlClient;
using CEMS.WebView.UserControls;
namespace CEMS.WebView
{
    public partial class BasicSalesPrice : System.Web.UI.Page
    {
        IBasicSalesPricePresenter basicSalesPricePresenter = (new Resolver()).ResolverBasicSalesPricePresenter();
        BasicSalesPriceDTO basicSalesPriceDTO = new BasicSalesPriceDTO();
        BasicSalesPriceDataAccess basicSalesPriceDataAccess = new BasicSalesPriceDataAccess();
        //public static int ItemID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                FillStateDD();
                //  FillCityDD();
                //  FillData();
                FillPriceGroupDD();
                FillBaseUOMDD();

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Basic Sales Price";
                if (Request.QueryString["id"] != null && Convert.ToInt32(Request.QueryString["id"]) > 0)
                {
                    var Id = Convert.ToInt32(Request.QueryString["id"]);


                    txtID.Text = Request.QueryString["id"].ToString();
                    if (Id > 0)
                    {
                        SetBasicSalesPriceData(Id);



                        //divContact.Visible = true;
                    }

                }
            }
        }
        private void FillBaseUOMDD()
        {
            DataSet ds = basicSalesPricePresenter.FillDropDownBaseUOM();
            if (Common.IsValidDataSet(ds))
            {
                ddlBaseUOM.DataSource = ds;
                ddlBaseUOM.DataTextField = "UOMName";
                ddlBaseUOM.DataValueField = "UOMID";
                ddlBaseUOM.DataBind();
            }
            else
            {
                ddlBaseUOM.DataSource = null;
                ddlBaseUOM.DataBind();
            }
            // ddlBaseUOM.Items.Insert(0, "Select");
        }

        private void FillPriceGroupDD()
        {
            DataSet ds = basicSalesPricePresenter.FillDropDownPriceGroup();
            if (Common.IsValidDataSet(ds))
            {
                ddlPriceGroup.DataSource = ds;
                ddlPriceGroup.DataTextField = "Description";
                ddlPriceGroup.DataValueField = "PriceGroupID";
                ddlPriceGroup.DataBind();
            }
            else
            {
                ddlPriceGroup.DataSource = null;
                ddlPriceGroup.DataBind();
            }
            //    ddlPriceGroup.Items.Insert(0, "Select");
        }

        private void FillData()
        {
            DataSet ds = basicSalesPricePresenter.BasicSalesPriceDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvBasicSalesPrice.DataSource = ds;
                gvBasicSalesPrice.DataBind();
                gvBasicSalesPrice.UseAccessibleHeader = true;
                gvBasicSalesPrice.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvBasicSalesPrice.DataSource = null;
                gvBasicSalesPrice.DataBind();
            }
        }

        private void FillCityDD()
        {

            DataSet ds = basicSalesPricePresenter.FillDropDownCity();
            if (Common.IsValidDataSet(ds))
            {
                ddlCity.DataSource = ds;
                ddlCity.DataTextField = "Name";
                ddlCity.DataValueField = "Id";
                ddlCity.DataBind();
            }
            else
            {
                ddlCity.DataSource = null;
                ddlCity.DataBind();
            }


        }

        private void FillStateDD()
        {

            DataSet ds = basicSalesPricePresenter.FillDropDownState();
            if (Common.IsValidDataSet(ds))
            {
                ddlState.DataSource = ds;
                ddlState.DataTextField = "State";
                ddlState.DataValueField = "StateID";
                ddlState.DataBind();
            }
            else
            {
                ddlState.DataSource = null;
                ddlState.DataBind();
            }


        }

        //protected void btnSubmit_Click(object sender, EventArgs e)
        //{
        //    //DealerMaster2Manager obj = new DealerMaster2Manager();
        //    if (btnSubmit.Text == "Submit")
        //    {
        //        basicSalesPriceDTO.State = ddlState.SelectedValue.ToString();
        //        basicSalesPriceDTO.City = ddlCity.SelectedValue.ToString();
        //        //  bas.ItemID = Convert.ToInt32(ItemID.ToString());
        //        // basicpricedto.BaseUOM = ddlBaseUOM.SelectedValue.ToString();
        //     //   basicSalesPriceDTO.MaterialCode = txtMaterialCode.Text;
        //        basicSalesPriceDTO.MaterialCode = Session["ItemID"].ToString();
        //       //  basicSalesPriceDTO.Description = txtDescription.Text;
        //       basicSalesPriceDTO.PriceGroup = ddlPriceGroup.SelectedValue.ToString();
        //        basicSalesPriceDTO.BasicSalesPrice = txtBasicSalesPrice.Text;
        //        basicSalesPriceDTO.BaseUOM = ddlBaseUOM.SelectedValue.ToString();
        //        basicSalesPriceDTO.Currency = txtCurrency.Text;
        //        basicSalesPriceDTO.StartDate = txtStartDate.Text;
        //        basicSalesPriceDTO.EndDate = txtEndDate.Text;

        //        bool result = basicSalesPricePresenter.InsertBasicSalesPrice(basicSalesPriceDTO);

        //        if (result == true)
        //        {
        //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully')", true);
        //            //   ShowSuccessToast("Record Inserted Successfully");
        //            ClearData();
        //            FillData();

        //        }
        //        else
        //        {
        //            //  ShowUnSuccessTost("Oops some error occured");
        //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured')", true);
        //            ClearData();
        //            FillData();
        //        }
        //    }
        //    else
        //    {
        //        basicSalesPriceDTO.State = ddlState.SelectedValue.ToString();

        //        basicSalesPriceDTO.City = ddlCity.SelectedValue.ToString();
        //        basicSalesPriceDTO.MaterialCode = hfBasicSalesId.Value;
        //        // basicSalesPriceDTO.Description = txtDescription.Text;
        //        basicSalesPriceDTO.PriceGroup = ddlPriceGroup.SelectedValue.ToString();
        //        basicSalesPriceDTO.BasicSalesPrice = txtBasicSalesPrice.Text;
        //        basicSalesPriceDTO.BaseUOM = ddlBaseUOM.SelectedValue.ToString();
        //        basicSalesPriceDTO.Currency = txtCurrency.Text;
        //        basicSalesPriceDTO.StartDate = txtStartDate.Text;
        //        basicSalesPriceDTO.EndDate = txtEndDate.Text;
        //        basicSalesPriceDTO.ID = hfBasicSalesId.Value;
        //        //bool result = obj.UpdateUOM(hfUOMId.Value, txtUOMName.Text, txtUOMDescription.Text);
        //        bool result = basicSalesPricePresenter.UpdateBasicSalesPrice(basicSalesPriceDTO);
        //        if (result == true)
        //        {
        //            ClearData();
        //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
        //            FillData();

        //            //upRM.Update();
        //        }
        //        else
        //        {
        //            ClearData();
        //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
        //            FillData();


        //        }
        //    }
        //}

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            NewBasicSales();
            Response.Redirect("BasicSalesPriceList.aspx");
        }

        public void ClearData()
        {
            txtMaterialCode.Text = "";
            //  txtDescription.Text = "";
            ddlPriceGroup.SelectedIndex = -1;
            ddlState.SelectedIndex = -1;
            ddlCity.SelectedIndex = -1;
            txtBasicSalesPrice.Text = "";
            ddlBaseUOM.SelectedIndex = -1;
            txtCurrency.Text = "";
            txtStartDate.Text = "";
            txtEndDate.Text = "";

            //chkboxSelectAll.Checked = false;

        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";
            CheckBox chkbox = new CheckBox();
            int Rows = gvBasicSalesPrice.Rows.Count;
            string BasicSalesId = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvBasicSalesPrice.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvBasicSalesPrice.Rows[i].FindControl("lblID");
                    BasicSalesId += lblID.Text + ",";

                }
            }

            if (BasicSalesId != "")
            {
                BasicSalesId = BasicSalesId.Remove(BasicSalesId.Length - 1, 1);
                basicSalesPriceDTO.ID = BasicSalesId;
                basicSalesPriceDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = basicSalesPricePresenter.ActivateDeactivate(basicSalesPriceDTO);//TransportID, false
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
            int Rows = gvBasicSalesPrice.Rows.Count;
            string BasicSaleId = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvBasicSalesPrice.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvBasicSalesPrice.Rows[i].FindControl("lblID");
                    BasicSaleId += lblID.Text + ",";

                }
            }

            if (BasicSaleId != "")
            {
                BasicSaleId = BasicSaleId.Remove(BasicSaleId.Length - 1, 1);
                basicSalesPriceDTO.ID = BasicSaleId;
                basicSalesPriceDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = basicSalesPricePresenter.ActivateDeactivate(basicSalesPriceDTO);//TransportID, false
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

        protected void gvBasicSalesPrice_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvBasicSalesPrice.PageSize;
                int pageIndex = gvBasicSalesPrice.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvBasicSalesPrice.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvBasicSalesPrice.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblID = (Label)gvBasicSalesPrice.Rows[RowIndex].FindControl("lblID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblItemID = (Label)gvBasicSalesPrice.Rows[RowIndex].FindControl("lblItemID");
                Label lblDescription = (Label)gvBasicSalesPrice.Rows[RowIndex].FindControl("lblDescription");
                Label lblState = (Label)gvBasicSalesPrice.Rows[RowIndex].FindControl("lblStateID");
                Label lblCity = (Label)gvBasicSalesPrice.Rows[RowIndex].FindControl("lblCity");
                Label lblBasicSalesPrice = (Label)gvBasicSalesPrice.Rows[RowIndex].FindControl("lblBasicSalesPrice");
                Label lblBaseUOM = (Label)gvBasicSalesPrice.Rows[RowIndex].FindControl("lblBaseUOM");
                Label lblPriceGroup = (Label)gvBasicSalesPrice.Rows[RowIndex].FindControl("lblPriceGroup");
                Label lblStartDate = (Label)gvBasicSalesPrice.Rows[RowIndex].FindControl("lblStartDate");
                Label lblENDDate = (Label)gvBasicSalesPrice.Rows[RowIndex].FindControl("lblENDDate");
                Label lblCurrency = (Label)gvBasicSalesPrice.Rows[RowIndex].FindControl("lblCurrency");


                hfBasicSalesId.Value = lblID.Text;
                txtMaterialCode.Text = lblItemID.Text;
                txtBasicSalesPrice.Text = lblBasicSalesPrice.Text;
                try
                {
                    ddlPriceGroup.SelectedItem.Text = lblPriceGroup.Text;
                }
                catch
                {
                }
                try
                {
                    ddlState.SelectedValue = lblState.Text;
                    int StateID = Convert.ToInt32(ddlState.SelectedValue);
                    basicSalesPriceDTO.StateID = StateID;
                    DataSet ds = basicSalesPriceDataAccess.FillDropDownStateCity(basicSalesPriceDTO);
                    if (Common.IsValidDataSet(ds))
                    {
                        ddlCity.DataSource = ds;
                        ddlCity.DataTextField = "Name";
                        ddlCity.DataValueField = "CityCode";
                        ddlCity.DataBind();
                        ddlCity.Items.Insert(0, "Select");
                        //ddlCity.Items.Insert(0, new ListItem("Select City", "0"));
                    }
                    else
                    {
                        ddlCity.DataSource = null;
                        ddlCity.DataBind();


                    }
                }
                catch
                {
                }
                try
                {
                    ddlCity.SelectedValue = lblCity.Text;
                }
                catch
                {
                }
                try
                {
                    ddlBaseUOM.SelectedItem.Text = lblBaseUOM.Text;
                }
                catch
                {
                }




                txtCurrency.Text = lblCurrency.Text;
                txtStartDate.Text = lblStartDate.Text;
                txtEndDate.Text = lblENDDate.Text;


                btnSubmit.Text = "Update";
            }
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfchkEdit.Value = "1";
            int StateID = Convert.ToInt32(ddlState.SelectedValue);
            basicSalesPriceDTO.StateID = StateID;
            DataSet ds = basicSalesPriceDataAccess.FillDropDownStateCity(basicSalesPriceDTO);
            if (Common.IsValidDataSet(ds))
            {
                ddlCity.DataSource = ds;
                ddlCity.DataTextField = "Name";
                ddlCity.DataValueField = "CityCode";
                ddlCity.DataBind();
                ddlCity.Items.Insert(0, "Select");
                //ddlCity.Items.Insert(0, new ListItem("Select City", "0"));
            }
            else
            {
                ddlCity.DataSource = null;
                ddlCity.DataBind();


            }
        }
        protected void gvBasicPrice_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvBasicSalesPrice.PageIndex = e.NewPageIndex;
            FillData();
        }


        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetItems(string prefixText, int count)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_MaterialCodeSearch_Web", parameter);
            List<string> ItemCodes = new List<string>();
            string items;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                items = row["ItemNo"].ToString();

                ItemCodes.Add(items);
            }

            return ItemCodes;
        }

        protected void txtMaterialCode_TextChanged(object sender, EventArgs e)
        {
            hfchkEdit.Value = "1";
            DataSet dsDetails1 = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@Product", txtMaterialCode.Text.Replace("'", "''"));
            dsDetails1 = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_MaterialCodeSearch_Web", parameter);//proc_CEMSRevamp_ModelNoSearch_Web
            DataTable dt = dsDetails1.Tables[0];
            if (dt.Rows.Count > 0)
            {
                Session["ItemID"] = Convert.ToInt32(dt.Rows[0]["ItemId"].ToString());
            }
        }

        protected void gvBasicSalesPrice_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvBasicSalesPrice.PageIndex = e.NewPageIndex;
            FillData();
        }
        private void NewBasicSales()
        {
            //    //DealerMaster2Manager obj = new DealerMaster2Manager();
            if (btnSubmit.Text == "Submit")
            {
                basicSalesPriceDTO.State = ddlState.SelectedValue.ToString();
                basicSalesPriceDTO.City = ddlCity.SelectedValue.ToString();
                //  bas.ItemID = Convert.ToInt32(ItemID.ToString());
                // basicpricedto.BaseUOM = ddlBaseUOM.SelectedValue.ToString();
                //   basicSalesPriceDTO.MaterialCode = txtMaterialCode.Text;
                basicSalesPriceDTO.MaterialCode = Session["ItemID"].ToString();
                //  basicSalesPriceDTO.Description = txtDescription.Text;
                basicSalesPriceDTO.PriceGroup = ddlPriceGroup.SelectedValue.ToString();
                basicSalesPriceDTO.BasicSalesPrice = txtBasicSalesPrice.Text;
                basicSalesPriceDTO.BaseUOM = ddlBaseUOM.SelectedValue.ToString();
                basicSalesPriceDTO.Currency = txtCurrency.Text;
                basicSalesPriceDTO.StartDate = txtStartDate.Text;
                basicSalesPriceDTO.EndDate = txtEndDate.Text;

                bool result = basicSalesPricePresenter.InsertBasicSalesPrice(basicSalesPriceDTO);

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
            else
            {
                basicSalesPriceDTO.State = ddlState.SelectedValue.ToString();

                basicSalesPriceDTO.City = ddlCity.SelectedValue.ToString();
                basicSalesPriceDTO.MaterialCode = Session["ItemID"].ToString();
                // basicSalesPriceDTO.Description = txtDescription.Text;
                basicSalesPriceDTO.PriceGroup = ddlPriceGroup.SelectedValue.ToString();
                basicSalesPriceDTO.BasicSalesPrice = txtBasicSalesPrice.Text;
                basicSalesPriceDTO.BaseUOM = ddlBaseUOM.SelectedValue.ToString();
                basicSalesPriceDTO.Currency = txtCurrency.Text;
                basicSalesPriceDTO.StartDate = txtStartDate.Text;
                basicSalesPriceDTO.EndDate = txtEndDate.Text;
                basicSalesPriceDTO.ID = txtID.Text;

                bool result = basicSalesPricePresenter.UpdateBasicSalesPrice(basicSalesPriceDTO);
                if (result == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();
                    Session.Remove("ItemID");
                    //upRM.Update();
                }
                else
                {
                    ClearData();
                    ////ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FillData();


                }

            }
        }

        private void FillData(int id)
        {
            DataSet ds = basicSalesPricePresenter.BasicSalesPriceDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvBasicSalesPrice.DataSource = ds;
                gvBasicSalesPrice.DataBind();
                //gvBasicSalesPrice.UseAccessibleHeader = true;
                //gvBasicSalesPrice.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvBasicSalesPrice.DataSource = null;
                gvBasicSalesPrice.DataBind();
            }
        }
        private void SetBasicSalesPriceData(int id)
        {



            var Id1 = Convert.ToInt32(Request.QueryString["id"]);
            txtID.Text = Request.QueryString["id"].ToString();
            if (Id1 > 0)
            {
                FillData(Id1);
            }
            DataSet ds = basicSalesPriceDataAccess.GetBasicSalesPriceDetailsById(id);

            if (ds.Tables[0].Rows.Count > 0)
            {
                txtID.Text = ds.Tables[0].Rows[0]["ID"].ToString();

                txtMaterialCode.Text = ds.Tables[0].Rows[0]["ItemNo"].ToString();
                txtBasicSalesPrice.Text = ds.Tables[0].Rows[0]["BasicSalesPrice"].ToString();
                Session["ItemID"] = ds.Tables[0].Rows[0]["ItemID"].ToString();
                ddlPriceGroup.SelectedValue = ds.Tables[0].Rows[0]["PriceGroup"].ToString();
                ddlState.SelectedValue = ds.Tables[0].Rows[0]["Region_StateID"].ToString();
                ddlCity.SelectedValue = ds.Tables[0].Rows[0]["City"].ToString();

                txtCurrency.Text = ds.Tables[0].Rows[0]["Currency"].ToString();


                txtStartDate.Text = ds.Tables[0].Rows[0]["StartDate"].ToString();
                txtEndDate.Text = ds.Tables[0].Rows[0]["EndDate"].ToString();
            }
        }
    }
}
