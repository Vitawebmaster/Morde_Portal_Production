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
using System.Configuration;
using System.Data.SqlClient;
using CEMS.WebView.UserControls;

using CEMS.DataAccess;


namespace CEMS.WebView
{
    public partial class BasicPriceMaster : System.Web.UI.Page
    {
        BasicPriceDTO basicpricedto = new BasicPriceDTO();
        IBasicPricePresenter basicpricepresenter = (new Resolver()).ResolverBasicPricePresenter();
        BasicPriceDataAccess BDA = new BasicPriceDataAccess();
        //public static int ItemID;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Basic Price";
                GetStates();
                FillPriceGroup();
                fillUOM();

                if (Request.QueryString["id"] != null)
                {

                    var productId = Convert.ToInt32(Request.QueryString["id"]);
                   // txtMaterialCode.Text = Request.QueryString["id"].ToString();

                    if (productId > 0)
                        SetData();


                }
                if (Request.QueryString["CommandType"] == "View")
                {
                    var productId = Convert.ToInt32(Request.QueryString["id"]);


                    btnSubmit.Visible = false;
                    txtMaterialCode.Enabled = false;
                 //   txtPriceGroup.Enabled = false;
                    ddlState.Enabled = false;
                    ddlCity.Enabled = false;
                    txtBasicPrice.Enabled = false;
                    ddlBaseUOM.Enabled = false;
                    txtCurrency.Enabled = false;
                    txtStartDate.Enabled = false;
                    txtEndDate.Enabled = false;
                }
            }
        }

        private void FillPriceGroup()
        {

            DataSet dsvendor = BDA.GetPriceGroup();
            if (Common.IsValidDataSet(dsvendor))
            {
                ddlPriceGroup.DataSource = dsvendor;
                ddlPriceGroup.DataTextField = "Description";
                ddlPriceGroup.DataValueField = "PriceGroup";
                ddlPriceGroup.DataBind();
            }
            else
            {
                ddlPriceGroup.DataSource = null;
                ddlPriceGroup.DataBind();
            }


        }

        private void SetData()
        {
           
            basicpricedto.ID = Request.QueryString["id"].ToString();
            DataSet ds = basicpricepresenter.ViewBasicPrice(basicpricedto);
            if (Common.IsValidDataSet(ds))
            {
                txtMaterialCode.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                try
                {
                    ddlPriceGroup.SelectedValue = ds.Tables[0].Rows[0]["pricegroup"].ToString();
                }
                catch
                {

                }
                txtBasicPrice.Text = ds.Tables[0].Rows[0]["BasicPrice"].ToString();
                try
                {
                    ddlState.SelectedValue = ds.Tables[0].Rows[0]["Region_StateID"].ToString();
                }
                catch
                {
                }
                FillCity(ddlState.SelectedValue.ToString());
                try
                {
                    ddlCity.SelectedValue = ds.Tables[0].Rows[0]["City"].ToString();
                }
                catch
                {

                }

                ddlBaseUOM.SelectedValue = ds.Tables[0].Rows[0]["BaseUOMID"].ToString();

                txtCurrency.Text = ds.Tables[0].Rows[0]["Currency"].ToString();
                txtStartDate.Text =Convert.ToDateTime( ds.Tables[0].Rows[0]["StartDate"].ToString()).ToString("dd MMM yyyy");
                txtEndDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["EndDate"].ToString()).ToString("dd MMM yyyy");
            }
        }
        protected void btnBACK_Click(object sender, EventArgs e)
        {
            Response.Redirect("BasicPriceList.aspx");
        }
        private void FillGrid()
        {

            ////string ProdNo = txtSearchProd.Text;
            //DataSet ds1 = new DataSet();
            //try
            //{

            //    ds1 = basicpricepresenter.GetBasicPriceDetails();//ProdNo
            //    gvBasicPrice.DataSource = ds1;
            //    gvBasicPrice.DataBind();
            //    gvBasicPrice.UseAccessibleHeader = true;
            //    gvBasicPrice.HeaderRow.TableSection = TableRowSection.TableHeader;
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}

        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            //// ProductManager obj = new ProductManager();
            //CheckBox chkbox = new CheckBox();
            //int Rows = gvBasicPrice.Rows.Count;
            //string IDs = "";
            //Label lblID = new Label();
            //int RowIndex = 0;
            //for (int i = 0; i < Rows; i++)
            //{
            //    chkbox = (CheckBox)gvBasicPrice.Rows[i].FindControl("chkboxSelectAll");
            //    if (chkbox.Checked)
            //    {
            //        RowIndex = i;
            //        lblID = (Label)gvBasicPrice.Rows[i].FindControl("lblID");
            //        IDs += lblID.Text + ",";
            //    }
            //}
            //if (IDs != "")
            //{
            //    IDs = IDs.Remove(IDs.Length - 1, 1);
            //    basicpricedto.ID = IDs;
            //    basicpricedto.status = true;
            //    int flag = basicpricepresenter.ActivateDeactivate(basicpricedto);//ProductIDs, true
            //    if (flag == 1)
            //    {

            //        FillGrid();
            //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Activated Successfully')", true);
            //        FillGrid();

            //    }
            //}
            //else
            //{

            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            //}

        }
        protected void btnDeActivate_Click(object sender, EventArgs e)
        {
            //// ProductManager obj = new ProductManager();
            //CheckBox chkbox = new CheckBox();
            //int Rows = gvBasicPrice.Rows.Count;
            //string IDs = "";
            //Label lblID = new Label();
            //int RowIndex = 0;
            //for (int i = 0; i < Rows; i++)
            //{
            //    chkbox = (CheckBox)gvBasicPrice.Rows[i].FindControl("chkboxSelectAll");
            //    if (chkbox.Checked)
            //    {
            //        RowIndex = i;
            //        lblID = (Label)gvBasicPrice.Rows[i].FindControl("lblID");
            //        IDs += lblID.Text + ",";
            //    }
            //}
            //if (IDs != "")
            //{
            //    IDs = IDs.Remove(IDs.Length - 1, 1);
            //    basicpricedto.ID = IDs;
            //    basicpricedto.status = false;
            //    int flag = basicpricepresenter.ActivateDeactivate(basicpricedto);//ProductIDs, true
            //    if (flag == 1)
            //    {

            //        FillGrid();
            //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('dectivated Successfully')", true);
            //        FillGrid();

            //    }
            //}
            //else
            //{

            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            //}

        }

        private void fillUOM()
        {
            DataSet ds1 = new DataSet();
            ds1 = basicpricepresenter.GetUnitOfMeasure();
            ddlBaseUOM.DataSource = ds1.Tables[0];
            ddlBaseUOM.DataTextField = "UOMName";
            ddlBaseUOM.DataValueField = "UOMID";
            ddlBaseUOM.DataBind();
            //throw new NotImplementedException();
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //DealerMaster2Manager obj = new DealerMaster2Manager();
            if (btnSubmit.Text == "Submit")
            {
                //if (txtStartDate.Text == "")
                //{
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select start date!!!')", true);
                //}
                //else if (txtEndDate.Text == "")
                //{
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select end date!!!')", true);
                //}
                //else
                {
                    basicpricedto.State = ddlState.SelectedValue.ToString();
                    basicpricedto.ItemID = Convert.ToInt32(Session["ItemID"].ToString());
                    basicpricedto.BaseUOM = ddlBaseUOM.SelectedValue.ToString();
                    /* basicpricedto.City = txtCity.Text*/
                    ;
                    basicpricedto.City = ddlCity.SelectedValue.ToString();
                    basicpricedto.PriceGroup = ddlPriceGroup.SelectedValue;
                    basicpricedto.BasicPrice = txtBasicPrice.Text;
                    basicpricedto.Currency = txtCurrency.Text;
                    basicpricedto.StartDate = txtStartDate.Text;
                    basicpricedto.EndDate = txtEndDate.Text;

                    basicpricedto.StartDate = txtStartDate.Text + " " + "12:00:00 AM";
                    DateTime NewStartDate = DateTime.Parse(basicpricedto.StartDate);
                    DateTime TodayDate = DateTime.Parse(basicpricedto.StartDate);

                    basicpricedto.EndDate = txtEndDate.Text + " " + "12:00:00 AM";
                    DateTime NewEndDate = DateTime.Parse(basicpricedto.EndDate);
                    DateTime TodayEndDate = DateTime.Parse(basicpricedto.EndDate);

                    DataSet ds = basicpricepresenter.CheckData(basicpricedto);
                    if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                    {
                        string ExistingStarDate = ds.Tables[0].Rows[0]["StartDate"].ToString();
                        DateTime EXStartDate = DateTime.Parse(ExistingStarDate);

                        string ExistingEndDate = ds.Tables[0].Rows[0]["EndDate"].ToString();
                        DateTime EXEndDate = DateTime.Parse(ExistingEndDate);

                        string StateID = ds.Tables[0].Rows[0]["StateID"].ToString();
                        Session["StateID"] = StateID.ToString();

                        String ItemIDE = ds.Tables[0].Rows[0]["ItemID"].ToString();
                        Session["ItemID"] = ItemIDE.ToString();

                        if (NewStartDate <= EXStartDate)//(NewStartDate > EXStartDate)
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected START DATE is greater than the EXISTING START DATE!!!')", true);
                            uscMsgBox1.AddMessage("You selected START DATE is greater than the EXISTING START DATE!!!", uscMsgBox.enmMessageType.Attention);
                        }

                        else if (NewEndDate < EXStartDate)//NewStartDate > EXStartDate
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected End date is to lower than Start Date ')", true);
                            uscMsgBox1.AddMessage("You selected End date is to lower than Start Date", uscMsgBox.enmMessageType.Attention);
                        }

                        else if (NewStartDate > TodayEndDate)//NewStartDate >= TodayDate
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select proper date range!!!')", true);
                            uscMsgBox1.AddMessage("Please select proper date range!!!", uscMsgBox.enmMessageType.Attention);
                        }
                        else
                        {
                            Insert();
                        }

                    }
                    else
                    {
                        Insert();
                    }
                }
            }
        }

        private void Insert()
        {
            bool result = basicpricepresenter.InsertBasicPrice(basicpricedto);
            if (result == true)
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully')", true);
                uscMsgBox1.AddMessage("Record Inserted Successfully", uscMsgBox.enmMessageType.Success);
                //   ShowSuccessToast("Record Inserted Successfully");
                ClearData();
                //FillGrid();

            }
            else
            {
                //  ShowUnSuccessTost("Oops some error occured");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured')", true);
                uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Error);
                ClearData();
            }
        }
        private void ClearData()
        {
            ddlState.SelectedIndex = -1;
            txtMaterialCode.Text = ""; ;
            ddlBaseUOM.SelectedIndex = -1;
            //txtCity.Text = "";
            ddlCity.SelectedIndex = -1;
            ddlPriceGroup.SelectedIndex = -1;
            txtBasicPrice.Text = "";
            txtCurrency.Text = "";
            txtStartDate.Text = "";
            txtEndDate.Text = "";
            Session.Remove("ItemID");
        }


        private void GetStates()
        {
            //CustomerMasterManager obj = new CustomerMasterManager();
            DataSet ds = basicpricepresenter.GetStates();

            if (Common.IsValidDataSet(ds))
            {
                ddlState.DataSource = ds;
                ddlState.DataValueField = "Region_Code";
                ddlState.DataTextField = "State";
                ddlState.DataBind();
            }
            else
            {
                ddlState.DataSource = null;
                ddlState.DataBind();
            }

            ddlState.Items.Insert(0, "Select");
        }


        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetItems(string prefixText, int count)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelNoSearch_Web", parameter);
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
            DataSet dsDetails1 = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@Product", txtMaterialCode.Text.Replace("'", "''"));
            dsDetails1 = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelNoSearch_Web", parameter);//proc_CEMSRevamp_ModelNoSearch_Web
            DataTable dt = dsDetails1.Tables[0];
            if (dt.Rows.Count > 0)
            {
                Session["ItemID"] = Convert.ToInt32(dt.Rows[0]["ItemId"].ToString());
            }
        }


        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetCity(string prefixText, int count)
        //{
        //    DataSet dsDetails = new DataSet();
        //    SqlParameter[] parameter = new SqlParameter[1];
        //    parameter[0] = new SqlParameter("@prefixText", prefixText);
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_CityMaster_Web", parameter);
        //    List<string> City = new List<string>();
        //    string items;
        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {
        //        items = row["Name"].ToString();
        //        City.Add(items);
        //    }
        //    return City;
        //}

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillCity(ddlState.SelectedValue.ToString());
        }

        private void FillCity(string p)
        {

            DataSet ds1 = new DataSet();
            basicpricedto.p = Convert.ToInt32(p);
            ds1 = basicpricepresenter.FillCity(basicpricedto);
            ddlCity.DataSource = ds1;


            ddlCity.DataTextField = "Name";
            ddlCity.DataValueField = "CityCode";
            ddlCity.DataBind();
            ddlCity.Items.Insert(0, new ListItem("Select City", "0"));
        }

    }


}