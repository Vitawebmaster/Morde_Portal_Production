using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.WebView.UserControls;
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
    public partial class SampleRequestApproval_Factory : System.Web.UI.Page
    {
        SampleRequestForSalesEmployeeDataAccess srds = new SampleRequestForSalesEmployeeDataAccess();
        SampleRequestForSalesEmployeeDTO srdto = new SampleRequestForSalesEmployeeDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            uscMsgBox2.MsgBoxAnswered += MessageAnswered1;
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Sample Request";
                SetData();
            }
        }

        private void SetData()
        {
            GetGrid();
        }

        private void GetGrid()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DataSet ds = new DataSet();

            if (UID == "43")
            {
                ds = srds.FillGrid_Factory1();
            }
            else
            {

                uscMsgBox1.AddMessage1("You are not authorised to use this transaction", uscMsgBox.enmMessageType.Info, true, "");
            }
            try
            {
                if (ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0)
                {
                    gvSRListgridSalesRep.DataSource = ds.Tables[2];
                    gvSRListgridSalesRep.DataBind();
                    gvSRListgridSalesRep.UseAccessibleHeader = true;
                    gvSRListgridSalesRep.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvSRListgridSalesRep.DataSource = null;
                    gvSRListgridSalesRep.DataBind();
                }
            }
            catch
            {

            }

        }

        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("LandingPage.aspx");
            }

        }

        public void MessageAnswered1(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("SampleRequestApproval_Factory.aspx");
            }

        }

        protected void gvSRListgridSalesRep_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "AssigntoHQ":
                    AssigntoHQ(commandArgs);
                    break;

                case "cmdApprove":
                    Response.Redirect("SampleRequestForm_approval_Factory.aspx?id=" + commandArgs);
                    break;

            }
        }
        private void AssigntoHQ(string commandArgs)
        {
            //srdto.status = "4";// Assigned back to HQ
            //srdto.Assignto = "43";// person in the factory
            //srdto.Assigntofactory = "2";//Assigned back to HQ
            //int ds = srds.FactoryOnRequest(commandArgs, srdto);
            //if (ds > 0)
            //{
            //    uscMsgBox2.AddMessage1("Done", uscMsgBox.enmMessageType.Success,true,"");
            //}
        }

       
    }
}