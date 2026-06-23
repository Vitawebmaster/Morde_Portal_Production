using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.ExtensionMethod;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class ShipToList : System.Web.UI.Page
    {
        ShiptoDTO shipttoDTO = new ShiptoDTO();
        ShipToDataAccess shiptodataAccess = new ShipToDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Ship To List";
                FillShiptoGrid();
                // CheckCoockieshipto();
            }
        }

        //private void CheckCoockieshipto()
        //{
        //    //if (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"]] != null && (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"] != null && (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"] != null)))
        //    //{
        //    //    FillShiptoGrid();
        //    //}
        //    //else if (Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"]] != null && (Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"].ToString()]["CustomerID"] != null && (Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"].ToString()]["CustomerName"] != null)))
        //    //{
        //    //    var customerId = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"].ToString()]["CustomerID"]);
        //    //    if (customerId > 0)
        //    //    {
        //    //        FillShiptoGridForCustomer(customerId);
        //    //    }
        //    //}


        //    int RoleId = CookieInformationExtesionMethod.GetCookieInfo().RoleId;
        //    if (RoleId == 1)
        //    {
        //        FillShiptoGrid();
        //    }
        //    else
        //    {
        //        var customerId = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["CustomerID"]);
        //        if (customerId > 0)
        //        {
        //            FillShiptoGridForCustomer(customerId);
        //        }

        //    }
        //}
        private void FillShiptoGridForCustomer(int customerId)
        {
            DataSet ds = shiptodataAccess.GetSHipToGrid(customerId);
            if (Common.IsValidDataSet(ds))
            {
                gvShiptTo.DataSource = ds;
                gvShiptTo.DataBind();
                gvShiptTo.UseAccessibleHeader = true;
                gvShiptTo.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvShiptTo.DataSource = null;
                gvShiptTo.DataBind();
            }
        }
        private void FillShiptoGrid()
        {

            DataSet ds = shiptodataAccess.GetSHipToGrid();
            if (Common.IsValidDataSet(ds))
            {
                gvShiptTo.DataSource = ds;
                gvShiptTo.DataBind();
                gvShiptTo.UseAccessibleHeader = true;
                gvShiptTo.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvShiptTo.DataSource = null;
                gvShiptTo.DataBind();
            }
        }

        protected void gvShiptTo_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
            Session["ShipTOID"] = commandArgs;
            switch (e.CommandName)
            {
                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Session["ShipTOID"] = commandArgs1.ToString();
                    Response.Redirect("ShipToMaster.aspx?id=" + Session["ShipTOID"]);
                    break;
            }

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Response.Redirect("ShipToMaster.aspx?id=0");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvShiptTo.Rows.Count;
            string ShipToPersonIDS = "";
            Label lblShipTOID = new Label();
            int RowIndex = 0;
            if (gvShiptTo.Rows.Count > 0)
            {
                for (int i = 0; i < gvShiptTo.Rows.Count; i++)
                {
                    {
                        chkbox = (CheckBox)gvShiptTo.Rows[i].FindControl("chboxGrid");
                        if (chkbox.Checked == true)
                        {
                            RowIndex = i;
                            lblShipTOID = (Label)gvShiptTo.Rows[i].FindControl("lblShipTOID");
                            ShipToPersonIDS = "" + lblShipTOID.Text + " ";
                            if (ShipToPersonIDS != "")
                            {
                                shipttoDTO.ShiptoID = Convert.ToInt32(ShipToPersonIDS);
                                bool result = shiptodataAccess.Delete(shipttoDTO);
                                lblShipTOID.Text = "";
                                ShipToPersonIDS = "";
                                mp1.Show();
                            }
                        }

                    }
                }
            }

        }

        protected void btnok_Click(object sender, EventArgs e)
        {
            //int RoleId = CookieInformationExtesionMethod.GetCookieInfo().RoleId;
            //if (RoleId == 1)
            //{
            //    FillShiptoGrid();
            //}
            //else
            //{
            //    var customerId = CookieInformationExtesionMethod.GetCookieInfo().DealerId;//Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["CustomerID"]);
            //    if (customerId > 0)
            //    {
            //        FillShiptoGridForCustomer(customerId);
            //    }

            //}

            if (Request.QueryString["id"] != "0")
            {
                var customerId = CookieInformationExtesionMethod.GetCookieInfo().DealerId;
                FillShiptoGridForCustomer(customerId);
            }
            else
            {
                FillShiptoGrid();
            }
        }

    }
}