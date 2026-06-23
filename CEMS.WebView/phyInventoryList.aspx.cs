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

namespace CEMS.WebView
{
    public partial class phyInventoryList : System.Web.UI.Page
    {
        PhyInventoryListDataAccess phyInventoryListDataAccess = new PhyInventoryListDataAccess();
        PhyInventoryListDTO phyInventoryListDTO = new PhyInventoryListDTO();
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        private string FilterPINo;
        private string FilterDescription;
        private string FilterFromDate;
        private string FilterToDate;
        private string FilterWHName;
        private string FilterStatus;
       // public static int Uid;
        public static int DealerID;
        public static int ItemID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack==true)
            { 
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Physical Inventory List";
            FillWarehouseNameDD();
            FillStatusDD();
            Session["DealerID"] = DealerID.ToString();
            DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
            }
        }


        private void FillStatusDD()
        {
            DataSet ds = phyInventoryListDataAccess.FillDropDownStatus();
            if (Common.IsValidDataSet(ds))
            {
                ddlStatus.DataSource = ds;
                ddlStatus.DataTextField = "PhyStatus";
                ddlStatus.DataValueField = "PhyStatusID";
                ddlStatus.DataBind();
            }
            else
            {
                ddlStatus.DataSource = null;
                ddlStatus.DataBind();
            }
        }

        private void FillWarehouseNameDD()
        {
            DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
            phyInventoryListDTO.DealerId = DealerID.ToString();
            DataSet ds = phyInventoryListDataAccess.FillDropDownWarehouse(phyInventoryListDTO);
            if (Common.IsValidDataSet(ds))
            {
                ddlWarehouseName.DataSource = ds;
                ddlWarehouseName.DataTextField = "WHName";
                ddlWarehouseName.DataValueField = "WHID";
                ddlWarehouseName.DataBind();
            }
            else
            {
                ddlWarehouseName.DataSource = null;
                ddlWarehouseName.DataBind();
            }
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, string contextKey)
        {


            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);

            parameter[2] = new SqlParameter("@DealerId", DealerID);

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProductDescriptionForPhysicalInventory", parameter);
            List<string> Desc = new List<string>();
            string des;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                Desc.Add(des);
            }

            return Desc;
        }

        protected void txtProductionDescription_TextChanged(object sender, EventArgs e)
        {
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@Description", txtProductionDescription.Text);
            DataSet ds = DBConnection.ExecuteDataSetSPDB("Pro_CEMS_GetDescriptionForPhysicalInventory", sp);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                Session["ItemID"] = dt.Rows[0]["ItemID"].ToString();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Filltervalues();
            ClearData();
        }

        private void Filltervalues()
        {
            if (txtPINo.Text != "")
            {
                FilterPINo = "and pih.PINo='" + txtPINo.Text + "'";
            }
            else
            {
                FilterPINo = "";
            }
            if (txtProductionDescription.Text != "")
            {
                FilterDescription = "and im.Description='" + txtProductionDescription.Text + "'";
            }
            else
            {
                FilterDescription = "";
            }
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                FilterFromDate = "and convert (varchar,pih.PIDate,106) between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";

            }
            else
            {
                FilterFromDate = "";
            }
            
            if (ddlStatus.SelectedIndex > 0)
            {
                FilterStatus = "and pism.PhyStatusID='" + ddlStatus.SelectedValue + "'";
            }
            else
            {
                FilterStatus = "";
            }
            if (ddlWarehouseName.SelectedIndex > 0)
            {
                FilterWHName = "and whm.WHID='" + ddlWarehouseName.SelectedValue + "'";
            }
            else
            {
                FilterWHName = "";
            }


           

            string AllFilters = "" + FilterPINo + " " + FilterDescription + " " + FilterFromDate + " " + FilterWHName + " " + FilterStatus + "";

            string str = " select pih.PINo,im.Description,Convert(varchar,pih.PIDate,106) as [PI Date],whm.WHName, pism.PhyStatus as [Status] from PIHDR pih " +
                        " inner join PIDetails pid on pid.PIID=pih.PIID " +
                        " inner join ItemMaster im on im.ItemID=pid.ItemID " +
                        " inner join WarehouseMaster whm on whm.WHID= pih.WHID " +
                        " inner join PhysicalInventoryStatusMaster pism on pism.PhyStatusID=pih.Status " + AllFilters + " ";

            SqlDataAdapter da = new SqlDataAdapter(str, Con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
            {
                gvPhyInventory.DataSource = ds;
                gvPhyInventory.DataBind();

            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                gvPhyInventory.DataSource = null;
                gvPhyInventory.DataBind();
            }
        }

        public void ClearData()
        {
            txtPINo.Text = "";
            ddlWarehouseName.SelectedIndex = 0;
            txtProductionDescription.Text = "";
            txtFromDate.Text = "";
            txtToDate.Text = "";
            ddlStatus.SelectedIndex = 0;
        }
    }
    }
