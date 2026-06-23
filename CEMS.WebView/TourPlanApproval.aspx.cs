using CEMS.DataAccess;
using CEMS.DTO;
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
    public partial class TourPlanApproval : System.Web.UI.Page
    {
        TourPlanApprovalDataAccess tpads = new TourPlanApprovalDataAccess();
        TourPlanApprovalDTO tpadto = new TourPlanApprovalDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Tour Plan";


                var TourId = Convert.ToInt32(Request.QueryString["id"]);

                Session["TourId"] = TourId;

                if (TourId > 0)
                {
                    SetTourData(TourId);

                }
            }
        }


        private void SetTourData(int id)
        {

            tpadto.HeaderId = id.ToString();

            DataSet ds = tpads.GetDetailsById(tpadto);

            txtTourName.Text = ds.Tables[0].Rows[0]["TourName"].ToString();
            txtCutomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
            txtAgenda.Text = ds.Tables[0].Rows[0]["Agenda"].ToString();
            txtStartDate.Text = ds.Tables[0].Rows[0]["StartDate"].ToString();
            txtEndDate.Text = ds.Tables[0].Rows[0]["EndDate"].ToString();
            txtLocation.Text = ds.Tables[0].Rows[0]["Location"].ToString();


            gvtourplan.DataSource = ds;
            gvtourplan.DataBind();

            enablefields();
        }
        private void enablefields()
        {
            txtTourName.Enabled = false;
            txtCutomerName.Enabled = false;
            txtAgenda.Enabled = false;
            txtStartDate.Enabled = false;
            txtEndDate.Enabled = false;
            txtLocation.Enabled = false;

        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            string uid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            tpadto.HeaderId = Session["TourId"].ToString();
            tpadto.userid = uid;
            tpadto.comment = txtComment.Text;
            tpadto.status = ddlStatus.SelectedValue.ToString();
            try
            {
                int ds = tpads.ApproveTour(tpadto);
                if (ds > 0)
                {
                    uscMsgBox1.AddMessage1("Done", uscMsgBox.enmMessageType.Success, true, "");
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
                Response.Redirect("TourPlanApprovallist.aspx");
            }

        }
    }
}