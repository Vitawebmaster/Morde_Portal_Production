using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.Model;
using CEMS.WebView.UserControls;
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
    public partial class ChefDemoRequest : System.Web.UI.Page
    {
        ChefDemoViewModel sessionModel = new ChefDemoViewModel();
        ChefDemoRequestDataAccess cdrda = new ChefDemoRequestDataAccess();
        ChefDemoRequestDTO CFdto = new ChefDemoRequestDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Chef Demo Request";
                AutoCompleteExtenderDescription.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                var Id = Convert.ToInt32(Request.QueryString["id"]);
                Session["Chefid"] = Id;
                if (Id > 0)
                {
                    SetData(Id);
                }
            }
        }

        private void SetData(int id)
        {
            DataSet ds = cdrda.GetDataItem(id);
            if (ds.Tables[0].Rows.Count > 0 && ds != null)
            {
                lblchefname.Text = ds.Tables[0].Rows[0]["requiredchefid"].ToString();
                lbltourname.Text = ds.Tables[0].Rows[0]["tourhdrid"].ToString();
            }
        }
        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("ChefDemoList.aspx");
            }

        }
        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@userid ", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetCustomers_Customer360", parameter);

            List<string> parts = new List<string>();
            string cName, Cid;

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                cName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());

                parts.Add(item);
            }
            return parts;
        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string Cid = hfcustomerID.Value;
                if (Cid != "")
                {
                    Session["CustomerID"] = Cid;
                }

            }
            catch
            {
            }
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);
            parameter[2] = new SqlParameter("@userid", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("[Proc_MFPL_GetProducts_DisplayCustomerReturns]", parameter);
            List<string> Desc = new List<string>();
            string des, Id;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                Id = row["ItemId"].ToString();
                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["Description"].ToString(), row["ItemId"].ToString());
                Desc.Add(item);
            }
            return Desc;
        }

        protected void txtProductDescription_TextChanged(object sender, EventArgs e)
        {
            string Cid = hfProductId.Value;
            {
                Session["ProductId"] = Cid;
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            string Demotypeid = ddlDemoType.SelectedValue.ToString();
            string DemoTypename = ddlDemoType.SelectedItem.Text;
            string id = Session["Chefid"].ToString();
            int ds = cdrda.UpdateDetailsHeader(Demotypeid, DemoTypename, id);
            if (ds > 0)
            {
                foreach (GridViewRow row in gvTp.Rows)
                {
                    Label lblCustomerName = (Label)row.FindControl("lblCustomerName");
                    Label lblDate = (Label)row.FindControl("lblDate");
                    Label lblProduct = (Label)row.FindControl("lblProduct");
                    Label lblAttendees = (Label)row.FindControl("lblAttendees");
                    Label lblApplications = (Label)row.FindControl("lblApplications");
                    Label lblQueries = (Label)row.FindControl("lblQueries");

                    string customername = lblCustomerName.Text;
                    string date = lblDate.Text;
                    string product = lblProduct.Text;
                    string attndees = lblAttendees.Text;
                    string application = lblApplications.Text;
                    string query = lblQueries.Text;
                    string headerid = Session["Chefid"].ToString();

                    DataSet ds1 = cdrda.insertchefdetail(customername, date, product, attndees, application, query, headerid);
                    if(ds1.Tables[0].Rows.Count >0 && ds1!=null)
                    {
                        uscMsgBox1.AddMessage1("Record sumbmited Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                    }
                    else
                    {
                        uscMsgBox1.AddMessage("Some Error Occoured", uscMsgBox.enmMessageType.Error);
                    }
                }
            }
            else
            {
                uscMsgBox1.AddMessage("Some Error Occoured", uscMsgBox.enmMessageType.Error);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {

            ManageSession(CFdto);
            ChefDemoViewModel model = (ChefDemoViewModel)Session["ChefDemo"];

            BindItemGrid(model);



        }

        private void BindItemGrid(ChefDemoViewModel model)
        {

            gvTp.DataSource = model.ChefDemo;
            gvTp.DataBind();
        }


        private void ManageSession(ChefDemoRequestDTO cFdto)
        {
            int Index = 0;

            List<ChefDemoRequestDTO> list = new List<ChefDemoRequestDTO>();


            if (Session["Index"] != null)
            {
                Index = Convert.ToInt32(Session["Index"].ToString());
            }
            try
            {

                if (Session["ChefDemo"] == null)
                {
                    sessionModel.ChefDemo = new List<ChefDemoRequestDTO>();

                    //value set


                    cFdto.CustomerName = Session["CustomerID"].ToString();
                    cFdto.customer = txtCutomerName.Text;
                    cFdto.Date = txtStartDate.Text;
                    cFdto.Product = Session["ProductId"].ToString();
                    cFdto.Attendees = ddlScheduledAttendees.SelectedValue.ToString();
                    cFdto.Attendeesshow = ddlScheduledAttendees.SelectedItem.Text;
                    cFdto.Applications = txtApplications.Text;
                    cFdto.Queries = txtTechnicalQuery.Text;
                    cFdto.Index = 1;
                    cFdto.iddetail = "0";
                    list.Add(cFdto);
                    sessionModel.ChefDemo = list;
                    Session["ChefDemo"] = sessionModel;

                }
                else
                {

                    sessionModel = (ChefDemoViewModel)Session["ChefDemo"];

                    if (IsItemExistInSession(sessionModel, Index))
                    {
                        var obj = sessionModel.ChefDemo.SingleOrDefault(model => model.Index == Index);

                        obj.CustomerName = Session["CustomerID"].ToString();
                        obj.customer = txtCutomerName.Text;
                        obj.Date = txtStartDate.Text;
                        obj.Product = Session["ProductId"].ToString();
                        obj.Attendees = ddlScheduledAttendees.SelectedValue.ToString();
                        obj.Attendeesshow = ddlScheduledAttendees.SelectedItem.Text;
                        obj.Applications = txtApplications.Text;
                        obj.Queries = txtTechnicalQuery.Text;
                    }
                    else
                    {

                        ChefDemoRequestDTO obj = new ChefDemoRequestDTO();


                        var cnt = sessionModel.ChefDemo.Count;
                        if (sessionModel.ChefDemo.Any(model => model.Index == cnt))
                        {
                            obj.Index = (sessionModel.ChefDemo.Count + 1);
                        }
                        else
                        {
                            obj.Index = cnt;
                        }

                        obj.CustomerName = Session["CustomerID"].ToString();
                        obj.customer = txtCutomerName.Text;
                        obj.Date = txtStartDate.Text;
                        obj.Product = Session["ProductId"].ToString();
                        obj.Attendees = ddlScheduledAttendees.SelectedValue.ToString();
                        obj.Attendeesshow = ddlScheduledAttendees.SelectedItem.Text;
                        obj.Applications = txtApplications.Text;
                        obj.Queries = txtTechnicalQuery.Text;
                        cFdto.iddetail = "0";
                        sessionModel.ChefDemo.Add(obj);
                        Session["ChefDemo"] = sessionModel;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool IsItemExistInSession(ChefDemoViewModel model, int Index)
        {
            return model.ChefDemo.Any(m => m.Index == Index);
        }
    }
}