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
using DataAccess;

namespace CEMS.WebView
{
    public partial class ASMFeedBackList1 : System.Web.UI.Page
    {
        CreateNationalTargetDataAccess createNationalTargetDataAccess = new CreateNationalTargetDataAccess();
        CreateAsmTargetDataAccess createAsmTargetDataAccess = new CreateAsmTargetDataAccess();
        ASMFeedBackDataAccess asmfeedbackdataaccess = new ASMFeedBackDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "ASM FeedBack List";


                string UserID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                Session["userid"] = UserID;
                FillGrid1(UserID);


            }
        }

        private void FillGrid1(string userid) /*forcreate*/
        {

            DataSet ds = asmfeedbackdataaccess.FillGridForASmFeedBack(userid);
            if (Common.IsValidDataSet(ds))
            {
                GridView1.DataSource = ds;
                GridView1.DataBind();
            }
            else
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
           

            if (e.CommandName == "Create")
            {
                string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
                string idtarget = commandArgs[0];
                string NationalTargetID = commandArgs[1];
                Response.Redirect("ASMFeedBack.aspx?idtarget=" + idtarget + "&NationalTargetID=" + NationalTargetID);
            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");
                LinkButton lnkCreate = (LinkButton)e.Row.FindControl("lnkCreate");
                if (lblStatus.Text == "Confirm By ASM")
                {
                    lnkCreate.Visible = false;

                }
                else
                {
                    lnkCreate.Visible = true;
                }
            }
        }
    }
}