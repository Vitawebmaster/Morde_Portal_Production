using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.Model;
using CEMS.WebView.UserControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class ChefDemoView : System.Web.UI.Page
    {
        ChefDemoViewModel sessionModel = new ChefDemoViewModel();
        ChefDemoRequestDTO CFdto = new ChefDemoRequestDTO();
        ChefDemoRequestDataAccess cdrda = new ChefDemoRequestDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            if (!IsPostBack)
            {

                lblReason.Visible = false;
                txtreason.Visible = false;
                var Id = Convert.ToInt32(Request.QueryString["id"]);
                Session["Chefid"] = Id;
                if (Id > 0)
                {
                    SetData(Id);
                }
            }

        }
        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("ChefDemoViewList.aspx");
            }

        }
        private void SetData(int id)
        {
            ChefDemoViewModel viewModel = new ChefDemoViewModel();
            viewModel.ChefDemo = cdrda.bindDetails(id);
            Session["ChefDemo"] = viewModel;
            var result = viewModel.ChefDemo.Where(model => model.headerid == Request.QueryString["id"].ToString()).FirstOrDefault();
            lbltourname.Text = result.tourname;
            lblchefname.Text = result.chefname;
            ddlDemoType.Text = result.demoname;
            gvTp.DataSource = viewModel.ChefDemo;
            gvTp.DataBind();
        }

        protected void ddlApprove_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ddlApprove.SelectedValue=="3")
            {
                lblReason.Visible = true;
                txtreason.Visible = true;
            }
            else
            {
                lblReason.Visible = false;
                txtreason.Visible = false;
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string approveid = ddlApprove.SelectedValue.ToString();
            string approvedvalue = ddlApprove.SelectedItem.Text;
            string date = txtStartDate.Text;
            string reason = txtreason.Text;
            string headerid = Session["Chefid"].ToString();

            int ds = cdrda.UpdateChefApprovalStatus(approveid, approvedvalue, date, reason, headerid);
            if(ds >0)
            {
                SendEmailUsingGmail();

                uscMsgBox1.AddMessage1("Record sumbmited Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
            }
            else
            {
                uscMsgBox1.AddMessage("Some Error Occoured", uscMsgBox.enmMessageType.Error);
            }

        }

        private void SendEmailUsingGmail()
        {
            try
            {
                string urlPath = Common.GetBaseURL() + "/ManageUserPassword.aspx";
                StringBuilder str = new StringBuilder();
                str.Append("<html>");
                str.Append("<div>");

            
                if (ddlApprove.SelectedValue == "1")
                {
                    str.Append("<br><br> Chef Have approved the tour plan </br></br>");
                }
                if (ddlApprove.SelectedValue == "2")
                {
                    str.Append("<br><br> Chef Have Rejected the tour plan </br></br>");
                }
                if (ddlApprove.SelectedValue == "3")
                {
                    str.Append("<br><br> Chef Have Rescheduled the tour plan </br></br>");
                }

                str.Append("</div>");
                str.Append("<html>");
                SmtpClient smtp = new SmtpClient();

                smtp.Credentials = new NetworkCredential("cds@morde.in", "Mfpl@1234");
                smtp.Port = 25;
                smtp.Host = "smtpauth.morde.in";
                smtp.EnableSsl = false;
                MailMessage message = new MailMessage();
                message.IsBodyHtml = true;

                message.From = new MailAddress("cds@morde.in");
                message.To.Add("Sakshi.gupta@copiacs.com");
                message.To.Add("atul.p@copiacs.com");
                if (ddlApprove.SelectedValue=="1")
                {
                    message.Subject = "Approve";
                }
                if (ddlApprove.SelectedValue == "2")
                {
                    message.Subject = "Reject";
                }
                if (ddlApprove.SelectedValue == "3")
                {
                    message.Subject = "Reschedule";
                }
            
                message.Body = str.ToString();

                smtp.Send(message);

            }
            catch (Exception ex)
            {

            }
        }

    }
}