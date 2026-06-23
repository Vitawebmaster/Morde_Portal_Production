using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.ExtensionMethod;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class ShipToMaster : System.Web.UI.Page
    {
        ShiptoDTO shipttoDTO = new ShiptoDTO();
        ShipToDataAccess shiptodataAccess = new ShipToDataAccess();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Request.QueryString["id"] != "0")
                {

                    var ShipTOID = Convert.ToInt32(Session["ShipTOID"]);
                    txtShiptoID.Text = ShipTOID.ToString();
                    if (ShipTOID > 0)
                    {
                        lblCustomerName.Visible = true;
                        GetShiptoData(ShipTOID);

                        Session["ShipTOID"] = null;
                    }
                }
                else
                {
                    txtCustomerName.Visible = true;
                    //Session["CustomerID"] = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["CustomerID"]);
                    //int CustId = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["CustomerID"]);
                    //lblCustomerName.Text = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["CustomerName"];
                }
                FillState();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Ship To Master";
                CustomerNameautofill.ContextKey = "0";

                //ShipEdit
                //if (Request.QueryString["id"] != null)
                //{

                //    if (Session["ShipTOID"] != null)
                //    {

                //    }
                //    else
                //    {
                //        var customerId = Convert.ToInt32(Request.QueryString["id"]);

                //        if (customerId > 0)
                //        {
                //            Session["CustomerID"] = customerId;
                //            SetShipTodata(customerId);
                //            txtCustomerName.Enabled = false;
                //        }

                //    }

                //}

            }
        }

        private void GetShiptoData(int shiptoID)
        {
            #region Step 1
            DataSet ds = shiptodataAccess.GetShipttoDetails(shiptoID);

            lblCustomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
            txtShipttoName.Text = ds.Tables[0].Rows[0]["ShipToName"].ToString();
            Session["CustomerID"] = ds.Tables[0].Rows[0]["CustomerID"].ToString();
            txtPhoneNo.Text = ds.Tables[0].Rows[0]["PhonNo"].ToString();
            txtMobilNo.Text = ds.Tables[0].Rows[0]["MobilNo"].ToString();
            txtLocation.Text = ds.Tables[0].Rows[0]["Location"].ToString();
            FillState();
            ddlState.SelectedValue = ds.Tables[0].Rows[0]["StateID"].ToString();
            FillDistrict(ddlState.SelectedValue.ToString());
            ddlDstrict.SelectedValue = ds.Tables[0].Rows[0]["DistrictID"].ToString();
            txtAddress1.Text = ds.Tables[0].Rows[0]["Address1"].ToString();
            txtAddress2.Text = ds.Tables[0].Rows[0]["Address2"].ToString();
            #endregion
        }

        private void SetShipTodata(int customerId)
        {
            DataSet ds = shiptodataAccess.GetCustomerDetailsById(customerId);
            txtCustomerName.Text = ds.Tables[0].Rows[0]["CustomerID"].ToString();
            txtCustomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Saveshipto();
            Session["CustomerID"] = null;
            Session["ShipTOID"] = null;
        }

        private void Saveshipto()
        {


            shipttoDTO.ShiptoID = Convert.ToInt32(txtShiptoID.Text);
            shipttoDTO.shiptoName = txtShipttoName.Text;
            shipttoDTO.PhoneNo = txtPhoneNo.Text;
            shipttoDTO.MobileNo = txtMobilNo.Text;
            shipttoDTO.StateID = ddlState.SelectedValue;
            shipttoDTO.District = ddlDstrict.SelectedValue;
            shipttoDTO.Location = txtLocation.Text;
            shipttoDTO.Address1 = txtAddress1.Text;
            shipttoDTO.Address2 = txtAddress2.Text;
            if (Session["CustomerID"] != null)
            {

                shipttoDTO.CustomerID = Convert.ToInt32(Session["CustomerID"]);

            }

            shipttoDTO.shiptoName = txtShipttoName.Text;
            if (Convert.ToInt32(txtShiptoID.Text) > 0)
            {
                bool result1 = shiptodataAccess.UpdateShipToDetails(shipttoDTO);
                ClearData();
                mp1.Show();
            }
            else
            {
                DataSet result = shiptodataAccess.InsertShiptoDetails(shipttoDTO);
                txtShiptoID.Text = result.Tables[0].Rows[0]["ShiptoID"].ToString();
                ClearData();
                mp1.Show();
            }

        }
        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDistrict(ddlState.SelectedValue.ToString());
        }
        private void FillDistrict(string p)
        {

            DataSet ds1 = new DataSet();
            shipttoDTO.p = Convert.ToInt32(p.ToString());
            ds1 = shiptodataAccess.FillDistrict(shipttoDTO);
            ddlDstrict.DataSource = ds1.Tables[0];

            ddlDstrict.DataTextField = "Name";
            ddlDstrict.DataValueField = "CityCode";
            ddlDstrict.DataBind();
            ddlDstrict.Items.Insert(0, new ListItem("Select District", "0"));

        }

        private void ClearData()
        {
            txtCustomerName.Text = "";
            txtAddress1.Text = "";
            txtAddress2.Text = "";
            txtMobilNo.Text = "";
            txtPhoneNo.Text = "";
            txtShipttoName.Text = "";
            ddlState.SelectedIndex = 0;
            ddlDstrict.SelectedIndex = 0;
            txtLocation.Text = "";
            Session["CustomrIDS"] = null;
        }
        private void FillState()
        {

            DataSet ds1 = new DataSet();
            ds1 = shiptodataAccess.FillState();
            ddlState.DataSource = ds1.Tables[0];


            ddlState.DataTextField = "State";
            ddlState.DataValueField = "Region_Code";
            ddlState.DataBind();
            ddlState.Items.Insert(0, new ListItem("Select State", "0"));
        }


        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> GetCustomerName(string prefixText, int count, string contextKey)
        {
            //if (contextKey != "0")
            //{
            //    DataSet dsDetails = new DataSet();
            //    SqlParameter[] parameter = new SqlParameter[3];

            //    parameter[0] = new SqlParameter("@prefixText", prefixText);
            //    parameter[1] = new SqlParameter("@selectDetails", null);
            //    parameter[2] = new SqlParameter("@customerID", contextKey);
            //    dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_ContactnameByID", parameter);
            //    List<string> customername = new List<string>();
            //    string cName;
            //    foreach (DataRow row in dsDetails.Tables[0].Rows)
            //    {

            //        cName = row["CustomerName"].ToString();
            //        customername.Add(cName);
            //    }

            //    return customername;
            //}
            //else
            //{
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomerName", parameter);
            List<string> customername = new List<string>();
            string cName;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                cName = row["CustomerName"].ToString();
                customername.Add(cName);
            }

            return customername;
            //}

        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            //DataSet dsDetails = new DataSet();
            //SqlParameter[] parameter = new SqlParameter[1];

            //parameter[0] = new SqlParameter("@CustomerName", txtCustomerName.Text);
            //dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomerName", parameter);
            //Session["CustomrID"] = dsDetails.Tables[0].Rows[0]["CustomerID"].ToString();


            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@CustomerName", txtCustomerName.Text);
            DataSet ds = DBConnection.ExecuteDataSetSPDB("Pro_CEMS_GetCustomerName", sp);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                Session["CustomerID"] = dt.Rows[0]["CustomerID"].ToString();
            }

        }

        //protected void gvShiptTo_RowCommand(object sender, GridViewCommandEventArgs e)
        //{

        //    if (e.CommandName == "cmdEdit")
        //    {
        //        int RowIndex = Convert.ToInt32(e.CommandArgument);
        //        int pageSize = gvShiptTo.PageSize;
        //        int pageIndex = gvShiptTo.PageIndex;
        //        int pageAdder = pageSize * pageIndex;


        //        CheckBox chkbox = new CheckBox();
        //        int Rows = gvShiptTo.Rows.Count;

        //        for (int i = 0; i < Rows; i++)
        //        {
        //            chkbox = (CheckBox)gvShiptTo.Rows[i].FindControl("chboxGrid");
        //            if (chkbox.Checked)
        //            {
        //                RowIndex = i;
        //            }
        //        }

        //        Label lblCustomerID = (Label)gvShiptTo.Rows[RowIndex].FindControl("lblCustomerID");
        //        Label lblCustomerName = (Label)gvShiptTo.Rows[RowIndex].FindControl("lblCustomerName");
        //        Label lblAddress1 = (Label)gvShiptTo.Rows[RowIndex].FindControl("lblAddress1");
        //        Label lblAddress2 = (Label)gvShiptTo.Rows[RowIndex].FindControl("lblAddress2");
        //        Label lblLocation = (Label)gvShiptTo.Rows[RowIndex].FindControl("lblLocation");
        //        Label lblState = (Label)gvShiptTo.Rows[RowIndex].FindControl("lblState");
        //        Label lblname = (Label)gvShiptTo.Rows[RowIndex].FindControl("lblname");
        //        Label lblMobilNo = (Label)gvShiptTo.Rows[RowIndex].FindControl("lblMobilNo");
        //        Label lblPhonNo = (Label)gvShiptTo.Rows[RowIndex].FindControl("lblPhonNo");
        //        Label lblDistrictID = (Label)gvShiptTo.Rows[RowIndex].FindControl("lblDistrictID");
        //        Label lblStateID = (Label)gvShiptTo.Rows[RowIndex].FindControl("lblStateID");
        //        Label lblShipTOID = (Label)gvShiptTo.Rows[RowIndex].FindControl("lblShipTOID");
        //        Label lblShipToName = (Label)gvShiptTo.Rows[RowIndex].FindControl("lblShipToName");


        //        txtShipttoName.Text = lblShipToName.Text;
        //        txtCustomerName.Text = lblCustomerName.Text;
        //        txtAddress1.Text = lblAddress1.Text;
        //        txtAddress2.Text = lblAddress2.Text;
        //        txtLocation.Text = lblLocation.Text;
        //        txtPhoneNo.Text = lblPhonNo.Text;
        //        txtMobilNo.Text = lblMobilNo.Text;
        //        Session["StateID"] = lblStateID.Text;
        //        Session["DistrictID"] = lblDistrictID.Text;
        //        Session["CustomerID"] = Convert.ToInt32(lblCustomerID.Text);
        //        Session["lblShipTOID"] = lblShipTOID.Text;


        //        FillDistrict(lblStateID.Text);
        //        try
        //        {
        //            ddlState.SelectedValue = lblStateID.Text;
        //        }
        //        catch
        //        {
        //            throw;
        //        }
        //        FillDistrict(ddlState.SelectedValue);
        //        try
        //        {
        //            ddlDstrict.SelectedValue = lblDistrictID.Text;
        //        }
        //        catch
        //        {
        //            throw;
        //        }
        //        btnSubmit.Text = "Update";
        //        hfchkEdit.Value = "1";

        //    }
        //}

        protected void btnActivate_Click(object sender, EventArgs e)
        {

            //CheckBox chkbox = new CheckBox();
            //int Rows = gvShiptTo.Rows.Count;
            //string ShipToIds = "";
            //Label lblCustomerID = new Label();
            //int RowIndex = 0;
            //for (int i = 0; i < Rows; i++)
            //{
            //    chkbox = (CheckBox)gvShiptTo.Rows[i].FindControl("chboxGrid");
            //    if (chkbox.Checked)
            //    {
            //        RowIndex = i;
            //        lblCustomerID = (Label)gvShiptTo.Rows[i].FindControl("lblCustomerID");
            //        ShipToIds += lblCustomerID.Text + ",";

            //    }
            //}

            //if (ShipToIds != "")
            //{
            //    shipttoDTO.ShiptoID = ShipToIds.Remove(ShipToIds.Length - 1, 1);
            //    shipttoDTO.Status = true;
            //    int flag = shiptodataAccess.ActiDeactivate(shipttoDTO);
            //    if (flag == 1)
            //    {
            //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
            //    }
            //}
            //else
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            //}
        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {

        }
        protected void btnBack_Click(object sender, EventArgs e)
        {
            //int RoleId = CookieInformationExtesionMethod.GetCookieInfo().RoleId;
            //if (RoleId == 1)
            //{
            //    Response.Redirect("CustomerList.aspx");
            //}
            //else
            //{
            //    Response.Redirect("CustomerList.aspx?id=" + Session["CustomerID"]);

            //}


            if (Request.QueryString["id"] != "0")
            {
                Response.Redirect("CustomerList.aspx?id=" + Session["CustomerID"]);
            }
            else
            {
                Response.Redirect("CustomerList.aspx");
            }

        }

        protected void btnok_Click(object sender, EventArgs e)
        {
            //int RoleId = CookieInformationExtesionMethod.GetCookieInfo().RoleId;
            //if (RoleId == 1)
            //{
            //    Session["CustomerID"] = null;
            //    Session["ShipTOID"] = null;
            //    Response.Redirect("ShipToList.aspx");

            //}
            //else
            //{
            //    Response.Redirect("ShipToList.aspx?id=" + Session["CustomerID"]);
            //    Session["CustomerID"] = null;
            //    Session["ShipTOID"] = null;

            //}
            if (Request.QueryString["id"] != "0")
            {
                Response.Redirect("CustomerList.aspx?id=" + Session["CustomerID"]);
            }
            else
            {
                Response.Redirect("CustomerList.aspx");
            }

        }


    }
}