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
    public partial class SampleRequestForm_approval_Factory : System.Web.UI.Page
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
            var SRID = Convert.ToInt32(Request.QueryString["id"]);

            GetGrid(SRID);
        }

        private void GetGrid(int id)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DataSet ds = new DataSet();

            if (UID == "43")
            {
                ds = srds.FillGrid_Factory(id);
            }
            else
            {

                uscMsgBox1.AddMessage1("You are not authorised to use this transaction", uscMsgBox.enmMessageType.Info, true, "");
            }
            try
            {
                if (ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0)
                {
                    gvSRListSalesRep.DataSource = ds.Tables[2];
                    gvSRListSalesRep.DataBind();
                    gvSRListSalesRep.UseAccessibleHeader = true;
                    gvSRListSalesRep.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvSRListSalesRep.DataSource = null;
                    gvSRListSalesRep.DataBind();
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

        protected void gvSRListSalesRep_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            //GridView grid = sender as GridView;
            //string commandArgs = e.CommandArgument.ToString();

            //switch (e.CommandName)
            //{
            //    case "AssigntoHQ":
            //        AssigntoHQ(commandArgs);

            //        break;

            //}
        }
        private void AssigntoHQ()
        {
            int ds = 0;
            int counter = 0;
            CheckBox chkbox = new CheckBox();
            int Rows = gvSRListSalesRep.Rows.Count;
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvSRListSalesRep.Rows[i].FindControl("chkbox");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    counter++;
                }
            }
            if (counter == 0)
            {
                uscMsgBox1.AddMessage("Please Select the Checkbox", uscMsgBox.enmMessageType.Attention);
            }
            else
            {
                foreach (GridViewRow gv in gvSRListSalesRep.Rows)
                {
                    CheckBox ck = (CheckBox)gv.FindControl("chkbox");
                    
                    if (ck.Checked == true)
                    {
                        TextBox txtSampleGiven = (TextBox)gv.FindControl("txtSampleGiven");
                        Label lblid = (Label)gv.FindControl("lblid");
                        srdto.status = "4";// Assigned back to HQ
                        srdto.Assignto = "43";// person in the factory
                        srdto.Assigntofactory = "2";//Assigned back to HQ
                        srdto.QtyAssignedByFactory = txtSampleGiven.Text;
                        srdto.sampID = lblid.Text;
                        ds = srds.FactoryOnRequest(srdto);
                        
                    }
                }
                if (ds > 0)
                {
                    uscMsgBox2.AddMessage1("done", uscMsgBox.enmMessageType.Success,true,"");
                }
                else
                {
                    uscMsgBox1.AddMessage("Some error occured", uscMsgBox.enmMessageType.Success);
                }
            }
        }

        protected void btnAssignToFactory_Click(object sender, EventArgs e)
        {
            AssigntoHQ();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("SampleRequestApproval_Factory.aspx");
        }
    }
}