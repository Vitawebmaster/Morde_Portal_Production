using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DTO;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using System.Configuration;
using CEMS.WebView.UserControls;
using DataAccess;
using System.Web.Services;
using System.Text;

namespace CEMS.WebView
{
    public partial class Tasks : System.Web.UI.Page
    {
        TasksDTO tasksDTO = new TasksDTO();
        TasksDataAccess taskDataAccess = new TasksDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                Session["UID"] = UID.ToString();
                FillGrid(Session["UID"].ToString());
                FillStatus();
                BindAssignChk(Session["UID"].ToString());

            }
        }

        [WebMethod(EnableSession = true)]
        public static string DisplayInformation(int id)
        {
            //DataSet ds = new DataSet();

            //ds = TasksDataAccess.BindDetails_PreviousMeetings(id);

            //return ds.ToString();

            //return "AllReport.aspx?id=" + id;
            return "AllReport.aspx";

        }
        //public static string BindMeetingDetailsHTML(DataSet ds)
        //{
        //    StringBuilder sb = new StringBuilder();

        //    sb.Append(" <div class='modal-dialog'>");
        //    sb.Append("<div class='modal-content'>");
        //    sb.Append("  <div class='modal-header'>");
        //    sb.Append("<button type='button' class='close' data-dismiss='modal' aria-hidden='true'>&times;</button>");
        //    sb.Append("<h4 class='modal-title'><i class='fa fa-envelope-o'></i> Item Price Details : </h4>");
        //    sb.Append(" </div>");
        //    sb.Append("<form action='#' method='post'>");
        //    sb.Append("<div class='modal-body'>");
        //    sb.Append("<table  class='table table-bordered table-striped' width='100%'><tr>");
        //    sb.Append("<td align=" + "left" + ">" + "Customer Name" + "</td><td align=" + "left" + ">" + ds.Tables[0].Rows[0]["TaskName"].ToString() + "</td></tr>");
        //    //sb.Append("<td align=" + "left" + ">" + "Date" + "</td><td align=" + "left" + ">" + ds.Tables[0].Rows[0]["VisitDate"].ToString() + "</td></tr>");
        //    //sb.Append("<td align=" + "left" + ">" + "Status" + "</td><td align=" + "left" + ">" + ds.Tables[0].Rows[0]["Status"].ToString() + "</td></tr>");
        //    //sb.Append("<td align=" + "left" + ">" + "Other Details" + "</td><td align=" + "left" + ">" + ds.Tables[0].Rows[0]["OtherPoints"].ToString() + "</td></tr>");
        //    //sb.Append("<td align=" + "left" + ">" + "Previous visit" + "</td><td align=" + "left" + ">" + ds.Tables[0].Rows[0]["previous Date"].ToString() + "</td></tr>");

        //    sb.Append("</tr></table>");
        //    sb.Append(" </div>");
        //    sb.Append(" <div class='modal-footer clearfix'>");
        //    sb.Append("  <button type='button' class='btn btn-danger' data-dismiss='modal'><i class='fa fa-times'></i> Discard</button>");
        //    sb.Append("</div>");
        //    sb.Append(" </form>");
        //    sb.Append(" </div>");
        //    sb.Append("</div>");
        //    return sb.ToString();
        //}

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            upDate.Update();
            //UpStatus.Update
        }

        protected void btnListview_Click(object sender, EventArgs e)
        {

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            tasksDTO.TaskName = txtTaskName.Text;
            tasksDTO.TasksDetails = txtDetails.Text;
            //tasksDTO.TargetDate = txtTargetDate.Text;

            DateTime dtTargetDate = DateTime.Parse(txtTargetDate.Text);
            string TargetDate = dtTargetDate.ToString("yyyy-MM-dd");
            tasksDTO.TargetDate = TargetDate;
            //tasksDTO.StartDate = txtStartDate.Text;

            DateTime dtStartDate = DateTime.Parse(txtStartDate.Text);
            string StartDate = dtStartDate.ToString("yyyy-MM-dd");
            tasksDTO.StartDate = StartDate;

            tasksDTO.Priority = ddlPriority.SelectedValue.ToString();
            tasksDTO.Status = ddlStatus.SelectedValue.ToString();
            tasksDTO.Timebound = ddlTimebound.SelectedIndex.ToString();
            tasksDTO.UserID = Session["UID"].ToString();
            if (btnSubmit.Text == "Submit")
            {
                String AssignTaskUserID = "";
                //bool result = false;
                //int Count = 0;
                //for (int i = 0; i <= chkAssignTo.Items.Count - 1; i++)
                //{
                //    if (chkAssignTo.Items[i].Selected)
                //    {
                //        if (AssignTaskUserID == "")
                //        {
                //            AssignTaskUserID = chkAssignTo.Items[i].Value;
                //        }
                //        else
                //        {
                //            //str += "," + chkAssignTo.Items[i].Value;
                //            AssignTaskUserID = "";
                //            AssignTaskUserID += chkAssignTo.Items[i].Value;
                //        }
                //        Count++;
                //        if (Count > 0)
                //        {
                //            if (result == false)
                //            {
                //                result = taskDataAccess.InsertTask(tasksDTO);
                //            }
                //            tasksDTO.AssignTaskUserID = AssignTaskUserID;
                //            tasksDTO.AssignedBy = Convert.ToInt32(Session["UID"]);
                //            bool InsertResult= taskDataAccess.AssignTaskToUser(tasksDTO);
                //        }
                //        else
                //        {
                //            uscMsgBox1.AddMessage("Please select user to assign task!!! ", uscMsgBox.enmMessageType.Attention);
                //        }
                //    }
                //}

                //if (Count > 0)
                //{
                //}
                //else
                //{
                //    uscMsgBox1.AddMessage("Please select at least one user to assign task!!! ", uscMsgBox.enmMessageType.Attention);
                //}

                DataSet result = new DataSet();
                DataSet InsertResult = new DataSet();
                int count = 0;
                string id = "";
                for (int i = 0; i < ListBox2.Items.Count; i++)
                {
                    if (ListBox2.Items[i].Selected == true)
                    {
                        //if (result.Tables[0].Rows.Count > 0 && result!=null)
                       // {
                            result = taskDataAccess.InsertTask(tasksDTO);
                       // }
                        AssignTaskUserID = "";
                        tasksDTO.AssignTaskUserID = ListBox2.Items[i].Value;
                        tasksDTO.AssignedBy = Convert.ToInt32(Session["UID"]);
                        InsertResult = taskDataAccess.AssignTaskToUser(tasksDTO);

                    }
                    count++;

                }
                if (count > 0)
                {
                    //if(InsertResult.Tables[0].Rows.Count >0 && InsertResult.Tables[0]!=null)
                    //{
                    //   // id = InsertResult.Tables[0].Rows[0]["id"].ToString();
                    //}

                    if (result.Tables[0].Rows.Count > 0 && result != null)
                    {
                        id = result.Tables[0].Rows[0]["id"].ToString();
                    }
                        uscMsgBox1.AddMessage("Task Create successfully and your Taskid is " + id , uscMsgBox.enmMessageType.Success);
                }
                else
                {
                    uscMsgBox1.AddMessage("Please select one user to assign task!", uscMsgBox.enmMessageType.Attention);
                }
            }

            else
            {
                tasksDTO.Priority = ddlPriority.SelectedValue.ToString();
                tasksDTO.Status = ddlStatus.SelectedValue.ToString();
                tasksDTO.Timebound = ddlTimebound.SelectedIndex.ToString();
                bool result = taskDataAccess.UpdateTasks(tasksDTO);
                if (result == true)
                {
                    FillStatus();
                }
                else
                {

                }
            }
            //uscMsgBox1.AddMessage("Task Create successfully and your Taskid is ", uscMsgBox.enmMessageType.Attention);
            FillGrid(Session["UID"].ToString());
            //ClearData();
        }

        protected void btnCreatedByme_Click(object sender, EventArgs e)
        {
            FillGridCreatedByme(Session["UID"].ToString());
        }

        private void FillGridCreatedByme(string UID)
        {
            DataSet ds = taskDataAccess.CreatedByme(UID);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvTasks.DataSource = ds;
                    gvTasks.DataBind();
                    gvTasks.UseAccessibleHeader = true;
                    gvTasks.HeaderRow.TableSection = TableRowSection.TableHeader;

                    gvAssignByMe.DataSource = null;
                    gvAssignByMe.DataBind();

                    gvAssignToMe.DataSource = null;
                    gvAssignToMe.DataBind();

                    upPopup.Update();
                }
                else
                {
                    gvTasks.DataSource = null;
                    gvTasks.DataBind();

                    gvAssignByMe.DataSource = null;
                    gvAssignByMe.DataBind();

                    gvAssignToMe.DataSource = null;
                    gvAssignToMe.DataBind();

                    upPopup.Update();
                }
            }
            catch { }
        }

        protected void btnAssignByMe_Click(object sender, EventArgs e)
        {
            FillGridAssignByMe(Session["UID"].ToString());
        }

        private void FillGridAssignByMe(string UID)
        {
            DataSet ds = taskDataAccess.AssignByMe(UID);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvAssignByMe.DataSource = ds;
                    gvAssignByMe.DataBind();
                    gvAssignByMe.UseAccessibleHeader = true;
                    gvAssignByMe.HeaderRow.TableSection = TableRowSection.TableHeader;

                    gvTasks.DataSource = null;
                    gvTasks.DataBind();

                    gvAssignToMe.DataSource = null;
                    gvAssignToMe.DataBind();

                    upPopup.Update();
                }
                else
                {
                    gvAssignByMe.DataSource = null;
                    gvAssignByMe.DataBind();

                    gvTasks.DataSource = null;
                    gvTasks.DataBind();

                    gvAssignToMe.DataSource = null;
                    gvAssignToMe.DataBind();

                    upPopup.Update();
                }
            }
            catch { }
        }

        protected void AssignToMe_Click(object sender, EventArgs e)
        {
            FillGridAssignToMe(Session["UID"].ToString());
        }

        private void FillGridAssignToMe(string UID)
        {
            DataSet ds = taskDataAccess.AssignToMe(UID);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvAssignToMe.DataSource = ds;
                    gvAssignToMe.DataBind();
                    gvAssignToMe.UseAccessibleHeader = true;
                    gvAssignToMe.HeaderRow.TableSection = TableRowSection.TableHeader;


                    gvAssignByMe.DataSource = null;
                    gvAssignByMe.DataBind();

                    gvTasks.DataSource = null;
                    gvTasks.DataBind();

                    upPopup.Update();
                }
                else
                {
                    gvAssignByMe.DataSource = null;
                    gvAssignByMe.DataBind();

                    gvTasks.DataSource = null;
                    gvTasks.DataBind();

                    gvAssignToMe.DataSource = null;
                    gvAssignToMe.DataBind();

                    upPopup.Update();
                }
            }
            catch { }
        }

        public void FillStatus()
        {
            DataSet ds = taskDataAccess.GetStatus();
            if (Common.IsValidDataSet(ds))
            {
                ddlStatus.DataSource = ds;
                ddlStatus.DataTextField = "Task_Status";
                ddlStatus.DataValueField = "Task_Status_ID";
                ddlStatus.DataBind();
            }
            else
            {
                ddlStatus.DataSource = null;
                ddlStatus.DataBind();
            }
        }

        public void BindAssignChk(string UID)
        {
            DataSet ds = taskDataAccess.BindAssign(UID);
            if (Common.IsValidDataSet(ds))
            {
               
                ListBox1.DataSource = ds;
                ListBox1.DataTextField = "Name";
                ListBox1.DataValueField = "UserID";
                ListBox1.DataBind();

            }
            else
            {
              
                ListBox1.DataSource = null;
                ListBox1.DataBind();
            }
        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {

        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {

        }

        protected void gvTasks_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
            switch (e.CommandName)
            {
                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("EditTasks.aspx?id=" + commandArgs1);
                    break;
            }



            //Control ctrl = e.CommandSource as Control;
            //if (ctrl != null)
            //{
            //    GridViewRow gv = ctrl.Parent.NamingContainer as GridViewRow;
            //    try
            //    {
            //        Label Id = (Label)gv.FindControl("ID");
            //        DataSet ds = taskDataAccess.UpdateTasks();
            //        SqlParameter[] param = new SqlParameter[2];
            //        param[0] = new SqlParameter("@ID", Id.Text);
            //        param[1] = new SqlParameter("@Operation", "proc_CEMS_Insert_Tasks");
            //        //ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_AdminLeave_Web", param);
            //        txtTaskName.Text = "";
            //        //txtLeaveTypeID.Text = ds.Tables[0].Rows[0]["LeaveType_ID"].ToString();
            //        //txtTypeOfLeave.Text = ds.Tables[0].Rows[0]["TypeOfLeave"].ToString();
            //        //txtDescription.Text = ds.Tables[0].Rows[0]["Description"].ToString();
            //        //txtEligibleDays.Text = ds.Tables[0].Rows[0]["LeaveDays"].ToString();
            //        //Button1.Text = "Update";
            //    }
            //    catch (Exception ex)
            //    {
            //        throw ex;
            //    }
        }

       

        public void FillGrid(string UID)
        {
            DataSet ds = taskDataAccess.FillGrid(UID);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvTasks.DataSource = ds;
                    gvTasks.DataBind();
                    gvTasks.UseAccessibleHeader = true;
                    gvTasks.HeaderRow.TableSection = TableRowSection.TableHeader;

                }
                else
                {
                    gvTasks.DataSource = null;
                    gvTasks.DataBind();
                }
            }
            catch { }
        }

        protected void lnkEdit_Click(object sender, EventArgs e)
        {
            Response.Redirect("EditTasks.aspx?id");
        }

        protected void gvAssignToMe_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
            switch (e.CommandName)
            {
                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("EditTasks.aspx?id=" + commandArgs1);
                    break;
            }

        }

        protected void gvAssignByMe_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
            switch (e.CommandName)
            {
                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("EditTasks.aspx?id=" + commandArgs1);
                    break;
            }

        }

        protected void btn1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < ListBox1.Items.Count; i++)
            {
                if (ListBox1.Items[i].Selected)
                {
                    ListBox2.Items.Add(ListBox1.Items[i]);
                    ListBox1.Items.RemoveAt(i);
                }
            }
        }

        protected void btn3_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < ListBox2.Items.Count; i++)
            {
                if (ListBox2.Items[i].Selected)
                {
                    ListBox1.Items.Add(ListBox2.Items[i]);
                    ListBox2.Items.RemoveAt(i);
                }
            }
        }


        //protected void gvTasks_RowEditing(object sender, GridViewEditEventArgs e)
        //{
        //    gvTasks.EditIndex = e.NewEditIndex;
        //    Session["UID"].ToString();
        //    FillStatus();
        //    gvTasks.EditIndex = e.NewEditIndex;
        //    // Label lbl = (Label)gvTasks.Rows[e].FindControl("lblDealerID");
        //    Label lblTasksName = (Label)gvTasks.Rows[e.NewEditIndex].FindControl("lblTasksName");
        //    Label lblTasksDetails = (Label)gvTasks.Rows[e.NewEditIndex].FindControl("lblTasksDetails");
        //    Label lblPriority = (Label)gvTasks.Rows[e.NewEditIndex].FindControl("lblPriority");
        //    Label lblStatus = (Label)gvTasks.Rows[e.NewEditIndex].FindControl("lblStatus");
        //    Label lblStartDate = (Label)gvTasks.Rows[e.NewEditIndex].FindControl("lblStartDate");
        //    Label lblTargetDate = (Label)gvTasks.Rows[e.NewEditIndex].FindControl("lblTargetDate");
        //    Label lblUserID = (Label)gvTasks.Rows[e.NewEditIndex].FindControl("lblUserID");
        //    try
        //    {
        //        ddlStatus.SelectedValue = lblStatus.Text;
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //    btnSubmit.Text = "UpdateTasks";
        //    updatepanel1.Update();
        //}

    }
    //protected void lnkEdit_Click(object sender, EventArgs e)
    //{

    //}

    //protected void gvTasks_RowCommand1(object sender, GridViewCommandEventArgs e)
    //{
    //    GridView grid = sender as GridView;
    //    string commandArgs = e.CommandArgument.ToString();
    //    switch (e.CommandName)
    //    {
    //        case "Edit":
    //            string commandArgs1 = e.CommandArgument.ToString();
    //            Response.Redirect("EditTasks.aspx?id=" + commandArgs1);
    //            break;
    //    }
    //}

}
