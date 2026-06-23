using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class SampleRequestForSalesEmployeeApprovalList : System.Web.UI.Page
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
        private void GetGrid1(string id)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DataSet ds = new DataSet();


            ds = srds.FillGridView(id);


            try
            {
                if (ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0)
                {
                    gvview.DataSource = ds.Tables[2];
                    gvview.DataBind();
                    gvview.UseAccessibleHeader = true;
                    gvview.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvview.DataSource = null;
                    gvview.DataBind();
                }
            }
            catch
            {

            }

        }
        private void GetGrid()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DataSet ds = new DataSet();

            if (UID == "43")
            {
                ds = srds.FillGrid1();
            }
            else
            {

                uscMsgBox1.AddMessage1("You are not authorised to use this transaction", uscMsgBox.enmMessageType.Info, true, "");
            }
            try
            {
                if (ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0)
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
        public void MessageAnswered1(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("SampleRequestForSalesEmployeeApprovalList.aspx");
            }

        }
        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("LandingPage.aspx");
            }

        }

        protected void gvSRListSalesRep_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                //case "Reject":
                //    Reject(commandArgs);

                //    break;

                //case "Assigntofactory":
                //    string commandArgs1 = e.CommandArgument.ToString();
                //    Factory(commandArgs1);
                //    break;

                //case "AssignBackToSalesTeam":
                //    string commandArgs2 = e.CommandArgument.ToString();
                //    AssignBackToSalesTeam(commandArgs2);
                //    break;

                case "view":
                    string commandArgs3 = e.CommandArgument.ToString();
                    GetGrid1(commandArgs3);
                    gvSRListSalesRep.DataSource = null;
                    gvSRListSalesRep.DataBind();
                    btnback.Visible = true;
                    break;

                case "cmdApprove":
                    string commandArgs4 = e.CommandArgument.ToString();
                    Response.Redirect("SampleRequestform_approval_hq.aspx?id=" + commandArgs4);
                    break;

                case "AssignBacktoSalesTeam":
                    string commandArgs5 = e.CommandArgument.ToString();
                    AssignBackToSalesTeam(commandArgs5);
                    Session["SRNo"] = commandArgs5;
                    btnDistribution.Visible = false;
                    btnAssignBackToSalesTeam.Visible=true;
                    break;

            }
        }
        private void AssignBackToSalesTeam(string commandArgs)
        {
            gvSRListSalesRep.DataSource = null;
            gvSRListSalesRep.DataBind();

            DataSet ds = srds.GridToAssignToSelesRep(commandArgs);

            if (ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0)
            {
                gvview.DataSource = ds.Tables[2];
                gvview.DataBind();
            }
            else
            {
                gvview.DataSource = null;
                gvview.DataBind();
            }

        }


        //private void Reject(string commandArgs)
        //{
        //    srdto.status = "2";// 2 meanes Rejected
        //    srdto.Assignto = "43";// person in the factory
        //    srdto.Assigntofactory = "0";//Not In Factory
        //    int ds = srds.HQActionOnRequest(commandArgs, srdto);
        //    if (ds > 0)
        //    {
        //        uscMsgBox2.AddMessage1("Done", uscMsgBox.enmMessageType.Success, true, "");
        //    }
        //}

        //private void Factory(string commandArgs1)
        //{
        //    srdto.status = "3";// Assigned To Factory
        //    srdto.Assignto = "43";// person in the factory
        //    srdto.Assigntofactory = "1";//In Factory
        //    int ds = srds.HQActionOnRequest(commandArgs1, srdto);
        //    if (ds > 0)
        //    {
        //        uscMsgBox2.AddMessage1("Done", uscMsgBox.enmMessageType.Success, true, "");
        //    }
        //}

        protected void gvSRListSalesRep_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //foreach (GridViewRow row in gvSRListSalesRep.Rows)
            //{

            //}

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
               
                Label lblid = (Label)e.Row.FindControl("lblid");
                LinkButton lnkcmApprove = (LinkButton)e.Row.FindControl("lnkcmApprove");
                LinkButton lnkAssignBacktoSalesTeam = (LinkButton)e.Row.FindControl("lnkAssignBacktoSalesTeam");
                DataSet ds = srds.GetCount(lblid.Text);
               
                if (Convert.ToInt32(ds.Tables[2].Rows[0]["createdcount"]) > 0)
                {
                    lnkcmApprove.Visible = true;

                }
               

                //if (lnkcmApprove.Visible == false)
                //{
                //    lnkAssignBacktoSalesTeam.Visible = true;
                //}
                //else
                //{
                //    lnkAssignBacktoSalesTeam.Visible = false;
                //}

                Label lblSampleRequestNo = (Label)e.Row.FindControl("lblSampleRequestNo");
              
                DataSet ds1 = srds.GridToAssignToSelesRep(lblSampleRequestNo.Text);

                if (ds1.Tables[2] != null && ds1.Tables[2].Rows.Count > 0 && lnkcmApprove.Visible == false)
                {
                    lnkAssignBacktoSalesTeam.Visible = true;
                }

                if(lnkcmApprove.Visible == false  && lnkAssignBacktoSalesTeam.Visible == false)
                {
                    e.Row.Visible = false;
                }
               

            }
        }

        protected void btnback_Click(object sender, EventArgs e)
        {
            Response.Redirect("SampleRequestForSalesEmployeeApprovalList.aspx");
            btnback.Visible = false;
        }

        //protected void gvview_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    GridView grid = sender as GridView;
        //    string commandArgs = e.CommandArgument.ToString();

        //    switch (e.CommandName)
        //    {

        //        case "AssignBackToSalesTeam":
        //            string commandArgs5 = e.CommandArgument.ToString();
        //            AssignBackToSalesTeam1(commandArgs5);
        //            break;

        //    }
        //}

        //private void AssignBackToSalesTeam1()
        //{
        //    srdto.status = "5";// 5 meanes AssignBackToSalesTeam
        //    srdto.Assignto = "43";// person in the factory

        //    int ds = srds.AssignBackToSalesTeam(commandArgs, srdto);
        //    if (ds > 0)
        //    {
        //        uscMsgBox2.AddMessage("Done", uscMsgBox.enmMessageType.Success);

        //        DataSet ds1 = srds.GridToAssignToSelesRep(Session["SRNo"].ToString());

        //        if (ds1.Tables[2] != null && ds1.Tables[2].Rows.Count > 0)
        //        {
        //            gvview.DataSource = ds1.Tables[2];
        //            gvview.DataBind();
        //        }
        //        else
        //        {
        //            gvview.DataSource = null;
        //            gvview.DataBind();
        //        }

        //    }
        //}

        protected void btnDistribution_Click(object sender, EventArgs e)
        {
            Response.Redirect("SampleRequest_ViewDistribution_HQ.aspx");
        }

        protected void btnAssignBackToSalesTeam_Click(object sender, EventArgs e)
        {
            int ds = 0;
            int counter = 0;
            CheckBox chkbox = new CheckBox();
            int Rows = gvview.Rows.Count;
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvview.Rows[i].FindControl("chkbox");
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
                foreach (GridViewRow gv in gvview.Rows)
                {
                    CheckBox ck = (CheckBox)gv.FindControl("chkbox");

                    if (ck.Checked == true)
                    {
                       
                        Label lblid = (Label)gv.FindControl("lblid");
                        srdto.status = "5";// 5 meanes AssignBackToSalesTeam
                        srdto.Assignto = "43";// person in the factory                  
                        srdto.sampID = lblid.Text;
                        ds = srds.AssignBackToSalesTeam(srdto);

                    }
                }
                if (ds > 0)
                {
                    uscMsgBox2.AddMessage1("done", uscMsgBox.enmMessageType.Success, true, "");
                }
                else
                {
                    uscMsgBox1.AddMessage("Some error occured", uscMsgBox.enmMessageType.Success);
                }
            }
        }
    }
}