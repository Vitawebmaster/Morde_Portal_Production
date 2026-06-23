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
using CEMS.DataAccess;
using CEMS.WebView.UserControls;


namespace CEMS.WebView
{
    public partial class FreightMaster : System.Web.UI.Page
    {
        FreightDTO freightdto = new FreightDTO();
        FreightDataAccess FDA = new FreightDataAccess();
        IFreightPresenter freightpresenter = (new Resolver()).ResolverFreightPresenter();
        public static int ItemID;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Freight Master";
                GetStates();
                // FillGrid();
                FillPriceGroup();
                fillUOM();
                FillDealerDD();


                if (Request.QueryString["id"] != null)
                {

                    var productId = Convert.ToInt32(Request.QueryString["id"]);
                    //     txtMaterialCode.Text = Request.QueryString["id"].ToString();

                    if (productId > 0)
                        SetData();


                }
                if (Request.QueryString["CommandType"] == "View")
                {
                    var productId = Convert.ToInt32(Request.QueryString["id"]);


                    btnSubmit.Visible = false;
                    txtMaterialCode.Enabled = false;
                    ddlDealerName.Enabled = false;
                    // txtPriceGroup.Enabled = false;
                    ddlPriceGroup.Enabled = false;
                    ddlState.Enabled = false;
                    ddlCity.Enabled = false;
                    txtFreight.Enabled = false;
                    ddlBaseUOM.Enabled = false;
                    txtCurrency.Enabled = false;
                    txtStartDate.Enabled = false;
                    txtEndDate.Enabled = false;


                }
            }
        }

        private void FillPriceGroup()
        {

            DataSet dsvendor = FDA.GetPriceGroup();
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
            freightdto.ID = Request.QueryString["id"].ToString();
            DataSet ds = freightpresenter.ViewFreight(freightdto);
            if (Common.IsValidDataSet(ds))
            {
                txtMaterialCode.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                // ddlDealerName.SelectedValue= ds.Tables[0].Rows[0]["Description"].ToString();
                try
                {
                    ddlPriceGroup.SelectedValue = ds.Tables[0].Rows[0]["PriceGroup"].ToString();
                }
                catch
                {
                }
                try
                {
                    ddlState.SelectedItem.Text = ds.Tables[0].Rows[0]["State"].ToString();
                }
                catch
                {
                }
                try
                {
                    ddlCity.SelectedValue = ds.Tables[0].Rows[0]["City"].ToString();

                }
                catch
                {
                }
                txtFreight.Text = ds.Tables[0].Rows[0]["Freight"].ToString();
                ddlBaseUOM.SelectedValue = ds.Tables[0].Rows[0]["B_UOMID"].ToString();
                txtCurrency.Text = ds.Tables[0].Rows[0]["Currency"].ToString();
                txtStartDate.Text = ds.Tables[0].Rows[0]["start_date"].ToString();
                txtEndDate.Text = ds.Tables[0].Rows[0]["end_date"].ToString();
            }
        }



        private void fillUOM()
        {
            DataSet ds1 = new DataSet();
            ds1 = freightpresenter.GetUnitOfMeasure();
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
                if (txtStartDate.Text == "")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select start date!!!')", true);
                    uscMsgBox1.AddMessage("Please select start date!!!", uscMsgBox.enmMessageType.Attention);
                }
                else if (txtEndDate.Text == "")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select end date!!!')", true);
                    uscMsgBox1.AddMessage("Please select end date!!!", uscMsgBox.enmMessageType.Attention);
                }
                else
                {
                    freightdto.State = ddlState.SelectedValue.ToString();
                    freightdto.ItemID = Convert.ToInt32(ItemID.ToString());
                    freightdto.BaseUOM = ddlBaseUOM.SelectedValue.ToString();
                    freightdto.City = ddlCity.SelectedValue.ToString();
                    freightdto.PriceGroup =ddlPriceGroup.SelectedValue;
                    freightdto.DealerID = ddlDealerName.SelectedValue;
                    freightdto.Currency = txtCurrency.Text;
                    freightdto.Freight = txtFreight.Text;
                    freightdto.StartDate = txtStartDate.Text;
                    freightdto.EndDate = txtEndDate.Text;

                    freightdto.StartDate = txtStartDate.Text + " " + "12:00:00 AM";
                    DateTime NewStartDate = DateTime.Parse(freightdto.StartDate);
                    DateTime TodayDate = DateTime.Parse(freightdto.StartDate);

                    freightdto.EndDate = txtEndDate.Text + " " + "12:00:00 AM";
                    DateTime NewEndDate = DateTime.Parse(freightdto.EndDate);
                    DateTime TodayEndDate = DateTime.Parse(freightdto.EndDate);

                    DataSet ds = freightpresenter.CheckData(freightdto);
                    if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                    {
                        string ExistingStarDate = ds.Tables[0].Rows[0]["Start_Date"].ToString();
                        DateTime EXStartDate = DateTime.Parse(ExistingStarDate);

                        string ExistingEndDate = ds.Tables[0].Rows[0]["End_Date"].ToString();
                        DateTime EXEndDate = DateTime.Parse(ExistingEndDate);

                        string StateID = ds.Tables[0].Rows[0]["StateID"].ToString();
                        Session["StateID"] = StateID.ToString();

                        //String ItemIDE = ds.Tables[0].Rows[0]["ItemID"].ToString();
                        //Session["ItemID"] = ItemIDE.ToString();

                        if (NewStartDate <= EXStartDate)//(NewStartDate > EXStartDate)
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected START DATE is greater than the EXISTING START DATE!!!')", true);
                            uscMsgBox1.AddMessage("You selected START DATE is greater than the EXISTING START DATE!!!", uscMsgBox.enmMessageType.Attention);
                        }

                        else if (NewEndDate < EXStartDate)//NewStartDate > EXStartDate
                        {
                            ////ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You have selected End date is less against State & Item no ')", true);
                            uscMsgBox1.AddMessage("You have selected End date is less against State & Item no", uscMsgBox.enmMessageType.Attention);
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
            bool result = freightpresenter.InsertFreight(freightdto);

            if (result == true)
            {
                //   ShowSuccessToast("Record Inserted Successfully");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully')", true);
                uscMsgBox1.AddMessage("Record Inserted Successfully", uscMsgBox.enmMessageType.Success);
                ClearData();
                //  FillGrid();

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
            txtFreight.Text = "";
            txtCurrency.Text = "";
            ddlDealerName.SelectedItem.Text = "";
            txtStartDate.Text = "";
            txtEndDate.Text = "";

        }
        private void FillDealerDD()
        {
            DataSet ds = freightpresenter.GetDealerName();
            if (Common.IsValidDataSet(ds))
            {
                ddlDealerName.DataSource = ds;
                ddlDealerName.DataTextField = "DealerName";
                ddlDealerName.DataValueField = "DealerID";
                ddlDealerName.DataBind();
            }
            else
            {
                ddlDealerName.DataSource = null;
                ddlDealerName.DataBind();
            }
            ddlDealerName.Items.Insert(0, "Select");
        }
        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("FreightMasterList.aspx");
        }

        private void GetStates()
        {
            //CustomerMasterManager obj = new CustomerMasterManager();
            DataSet ds = freightpresenter.GetStates();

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
                ItemID = Convert.ToInt32(dt.Rows[0]["ItemId"].ToString());
            }
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillCity(ddlState.SelectedValue.ToString());

        }

        private void FillCity(string p)
        {

            DataSet ds1 = new DataSet();
            freightdto.p = Convert.ToInt32(p);
            ds1 = freightpresenter.FillCity(freightdto);
            ddlCity.DataSource = ds1;


            ddlCity.DataTextField = "Name";
            ddlCity.DataValueField = "CityCode";
            ddlCity.DataBind();
            ddlCity.Items.Insert(0, new ListItem("Select City", "0"));
        }
    }
}
