using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DataAccess;
using System.Data.SqlClient;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;

namespace CEMS.WebView
{
    public partial class ASMTargetList : System.Web.UI.Page
    {
        CreateNationalTargetDataAccess createNationalTargetDataAccess = new CreateNationalTargetDataAccess();
        CreateAsmTargetDataAccess createAsmTargetDataAccess = new CreateAsmTargetDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "ASMTarget List";
                FillGrid1();

                string UserID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                FillGrid();

            }
        }



        private void FillGrid()

        {
            DataSet ds = createAsmTargetDataAccess.FillAsmListGrid();
            if (Common.IsValidDataSet(ds))
            {
                gvAsmTarget.DataSource = ds;
                gvAsmTarget.DataBind();
            }
            else
            {
                gvAsmTarget.DataSource = null;
                gvAsmTarget.DataBind();
            }
        }


        protected void gvAsmTarget_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {

                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("CreateASMTarget.aspx?id=" + commandArgs1);
                    break;
            }
        }


        private void FillGrid1() /*CreationGrid*/
        {

            DataSet ds = createNationalTargetDataAccess.FillGridForASmCreation();
            if (Common.IsValidDataSet(ds))
            {
                gvCreatedNationalTarget.DataSource = ds;
                gvCreatedNationalTarget.DataBind();
            }
            else
            {
                gvCreatedNationalTarget.DataSource = null;
                gvCreatedNationalTarget.DataBind();
            }
        }

        protected void gvCreatedNationalTarget_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblID = (Label)e.Row.FindControl("lblID");

                string id = lblID.Text;
                DataSet ds = createNationalTargetDataAccess.FillGridForASmCreation1(id);
                if (ds.Tables[0].Rows.Count > 0 && ds != null)
                {
                    e.Row.Visible = false;
                }
            }


        }



        //protected void btnCreateASM_Click(object sender, EventArgs e)
        //{
        //    FillGrid1();
        //    gvAsmTarget.DataSource = null;
        //    gvAsmTarget.DataBind();

        //}

        //protected void btnEditASM_Click(object sender, EventArgs e)
        //{
        //    string UserID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
        //    FillGrid(UserID);
        //    gvCreatedNationalTarget.DataSource = null;
        //    gvCreatedNationalTarget.DataBind();
        //}

        protected void gvCreatedNationalTarget_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "Create":
                    string commandArg = e.CommandArgument.ToString();
                    Response.Redirect("CreateASMTarget.aspx?idtarget=" + commandArgs);
                    break;
            }
        }

        protected void gvAsmTarget_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //Label lblStatus = (Label)e.Row.FindControl("lblStatus");
            //LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
            //if (lblStatus.Text == "Released to ASM")
            //{
            //    lnkEdit.Enabled = false;
            //}

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");
                LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                if (lblStatus.Text == "Released to ASM" || lblStatus.Text == "Confirm By ASM")
                {
                    lnkEdit.Visible = false;
                    
                }
                else
                {
                    lnkEdit.Visible = true;
                }
            }
        }
    }
}