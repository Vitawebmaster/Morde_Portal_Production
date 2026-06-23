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

namespace CEMS.WebView
{
    public partial class MRPMaster : System.Web.UI.Page
    {
        MRPDTO mrpdto = new MRPDTO();
        IMRPPresenter mrppresenter = (new Resolver()).ResolverMRPPresenter();
        public static int ItemID, hfUOMID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "MRP Master";
                GetStates();
                // fillUOM();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            if (btnSubmit.Text == "Submit")
            {
                if (txtStartDate.Text == "")
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select start date!!!')", true);
                }
                else if (txtEndDate.Text == "")
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select end date!!!')", true);
                }
                else
                {
                    mrpdto.State = ddlState.SelectedValue.ToString();
                    mrpdto.MaterialCode = ItemID.ToString();
                    mrpdto.BaseUOM = hfUOMID.ToString();/*ddlBaseUOM.SelectedValue.ToString();*/
                    mrpdto.MRP = txtMRP.Text;
                    mrpdto.Currency = txtINR.Text;
                    //mrpdto.StartDate = txtStartDate.Text;
                    //mrpdto.EndDate = txtEndDate.Text;

                    mrpdto.StartDate = txtStartDate.Text + " " + "12:00:00 AM";
                    DateTime NewStartDate = DateTime.Parse(mrpdto.StartDate);
                    DateTime TodayDate = DateTime.Parse(mrpdto.StartDate);

                    mrpdto.EndDate = txtEndDate.Text + " " + "12:00:00 AM";
                    DateTime NewEndDate = DateTime.Parse(mrpdto.EndDate);
                    DateTime TodayEndDate = DateTime.Parse(mrpdto.EndDate);

                    DataSet ds = mrppresenter.CheckData(mrpdto);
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
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected START DATE is greater than the EXISTING START DATE!!!')", true);
                        }

                        else if (NewEndDate < EXStartDate)//NewStartDate > EXStartDate
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You have selected End date is less against State & Item no ')", true);
                        }

                        else if (NewStartDate > TodayEndDate)//NewStartDate >= TodayDate
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select proper date range!!!')", true);
                        }
                        else
                        {
                            bool result = mrppresenter.InsertMRP(mrpdto);
                            if (result == true)
                            {
                                ClearData();
                                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('MRP Inserted Sucssessfully')", true);
                                Response.Redirect("MRPList.aspx");
                                //  FillGrid();
                            }
                            else
                            {
                                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured')", true);
                                ClearData();
                            }
                        }
                    }
                    else
                    {
                        bool result = mrppresenter.InsertMRP(mrpdto);
                        if (result == true)
                        {
                            ClearData();
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('MRP Inserted Sucssessfully')", true);
                            Response.Redirect("MRPList.aspx");
                            //  FillGrid();
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured')", true);
                            ClearData();
                        }
                    }
                }
            }
        }

        protected void btnBACK_Click(object sender, EventArgs e)
        {
            Response.Redirect("MRPList.aspx");
        }


        private void ClearData()
        {
            ddlState.SelectedIndex = -1;
            //  txtMaterialCode.Text = ""; ;
            //ddlBaseUOM.SelectedIndex = -1;
            //txtMRP.Text = "";
            //txtCurrency.Text = "";
            //txtStartDate.Text = "";
            //txtEndDate.Text = "";
        }


        private void GetStates()
        {
            //CustomerMasterManager obj = new CustomerMasterManager();
            DataSet ds = mrppresenter.GetStates();

            if (Common.IsValidDataSet(ds))
            {
                ddlState.DataSource = ds;
                ddlState.DataValueField = "StateID";
                ddlState.DataTextField = "State";
                ddlState.DataBind();
            }
            else
            {
                ddlState.DataSource = null;
                ddlState.DataBind();
            }

            //ddlState.Items.Insert(0, "Select");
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

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> Getdescription(string prefixText, int count)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            List<string> Desc = new List<string>();
            string des;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                Desc.Add(des);
            }

            return Desc;
        }

        protected void txtDiscription_TextChanged(object sender, EventArgs e)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@Product", txtDescription.Text.Replace("'", "''"));
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0 && dt.Rows.Count <= 1)
            {
                ViewState["ItemId"] = dt.Rows[0]["ItemId"].ToString();
                txtItemCode.Text = dt.Rows[0]["ItemNo"].ToString();
                //txtUnitPrice.Text = dt.Rows[0]["basicPrice"].ToString();

                txtUOM.Text = dt.Rows[0]["UOMID"].ToString();



                if (dt.Rows[0]["UOMID"].ToString() != "")
                {
                    hfUOMID = Convert.ToInt32(dt.Rows[0]["UOMID"].ToString());
                }
                else
                {
                    //ddlUOM.SelectedValue = "0";

                }
                //ddlUOM.SelectedValue = hfUONID.Value;
            }



        }


        protected void txtSearchProd_TextChanged(object sender, EventArgs e)
        {
            //txtBasePrice.Text = "";
            //txtItemPrice.Text = "";
            DataSet dsDetails1 = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@Product", txtItemCode.Text.Replace("'", "''"));
            dsDetails1 = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelNoSearch_Web", parameter);//proc_CEMSRevamp_ModelNoSearch_Web
            DataTable dt = dsDetails1.Tables[0];
            if (dt.Rows.Count > 0)
            {
                ItemID = Convert.ToInt32(dt.Rows[0]["ItemId"].ToString());
                txtDescription.Text = dt.Rows[0]["Description"].ToString();

                txtUOM.Text = dt.Rows[0]["UOMID"].ToString();
                //HiddenField hfUOMID = new HiddenField();


                if (dt.Rows[0]["UOMID"].ToString() != "")
                {
                    hfUOMID = Convert.ToInt32(dt.Rows[0]["UOMID"].ToString());
                    txtUOM.Text = dt.Rows[0]["UOMName"].ToString();
                }
                else
                {
                    //ddlUOM.SelectedValue = "0";

                }
                //ddlUOM.SelectedValue = hfUONID.Value;

                // Session["TaxCodes"] = dsDetails.Tables[2];

            }
        }

    }


}

