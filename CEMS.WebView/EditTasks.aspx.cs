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
using iTextSharp.text.pdf.parser;

namespace CEMS.WebView
{
    public partial class EditTasks : System.Web.UI.Page
    {
        TasksDTO tasksDTO = new TasksDTO();
        TasksDataAccess taskDataAccess = new TasksDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;

            if (!IsPostBack)
            {
                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                Session["UID"] = UID.ToString();
                FillStatus();
                //BindAssignChk(Session["UID"].ToString());
                if (Request.QueryString["id"] != null)
                {
                    int Concern = Convert.ToInt32(Request.QueryString["id"]);
                    SetTaskData(Concern);

                }
            }

        }

        private void SetTaskData(int id)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            Session["id"] = id;
            //FillStatus();
            if (id != 0)
            {
                DataSet ds1 = new DataSet();
                EnabledFalseControl();
                //BindListBox1(id);
                //BindListBox1(id);
                DataSet ds = new DataSet();
                ds = taskDataAccess.SetTaskOnControls(id);
                ds1 = taskDataAccess.GetAssigntoUser(UID, id);

                txtTaskName.Text = ds.Tables[0].Rows[0]["TaskName"].ToString();
                txtDetails.Text = ds.Tables[0].Rows[0]["Details"].ToString();

                ddlPriority.SelectedItem.Text = ds.Tables[0].Rows[0]["Priority"].ToString();
                ddlPriority.SelectedValue = ds.Tables[0].Rows[0]["PriorityID"].ToString();
                Session["PriorityID"] = ddlPriority.SelectedValue;
                //FillStatus();
                ddlStatus.SelectedItem.Text = ds.Tables[0].Rows[0]["Task_Status"].ToString();
                ddlStatus.SelectedValue = ds.Tables[0].Rows[0]["StatusID"].ToString();


                #region AssignUser
                if (ds1 != null && ds1.Tables[0].Rows.Count > 0)
                {
                    ListBox1.DataSource = ds1.Tables[0];
                    ListBox1.DataTextField = "Name";
                    ListBox1.DataValueField = "UserID";
                    ListBox1.DataBind();
                }
                if (ds1.Tables[1] != null && ds1.Tables[1].Rows.Count > 0)
                {
                    ListBox2.DataSource = ds1.Tables[1];
                    ListBox2.DataTextField = "Name";
                    ListBox2.DataValueField = "User_ID";
                    ListBox2.DataBind();
                }
                //string[] Assignarray = new string[ds.Tables[2].Rows.Count];
                //string AssignUser = null;
                //for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                //{

                //    Assignarray[i] = ds.Tables[2].Rows[i]["User_ID"].ToString();
                //    AssignUser = AssignUser + Assignarray[i]+"\n";
                //    if(AssignUser != "")
                //    {
                //        if (AssignUser != "")
                //        {
                //            chkAssignTo.Items[i].Selected = true;
                //            Assignarray[i] = "";
                //            chkAssignTo.SelectedValue = AssignUser;
                //            // chkAssignTo.SelectedValue = AssignUser;
                //            //chkAssignTo.SelectedValue = AssignUser[i].ToString();
                //            //  chkAssignTo.ch
                //        }
                //        else
                //        {
                //            chkAssignTo.Items[i].Selected = false;
                //        }
                //    }
                //}
                //string AssignUsers  = AssignUser;


                #endregion

                #region AssignUserNew
                //    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ConnectionString))
                //{
                //    string str = " create table #Temp (ID bit, Name Varchar(50),UserID int)" +
                //                 " insert into #temp select '1',Name as [Name],UserID from UserMaster where UserID="+ Session["UID"].ToString() + "" +
                //                 " union" +
                //                 " select '1',UserName as [Name],UserID from DeligationMaster where ManagerID=" + Session["UID"].ToString() + "" +
                //                 " select t.ID,t.Name,t.UserID,isnull(Convert(bit,a.User_ID),0) as [User_ID] from #Temp t left join Assign_Task A on  t.UserID=a.User_ID" +
                //                 " and a.Create_Task_ID= "+ id + " " +
                //                 " drop table #Temp";
                //    using (SqlCommand cmd = new SqlCommand(str, conn))
                //    {
                //        conn.Open();
                //        using (SqlDataReader dataReader = cmd.ExecuteReader())
                //        {
                //            if (dataReader.HasRows == true)
                //            {
                //                while (dataReader.Read())
                //                {
                //                    ListItem oItem = new ListItem();
                //                    oItem.Text = dataReader["Name"].ToString();
                //                    oItem.Value = dataReader["User_ID"].ToString();
                //                    oItem.Selected = Convert.ToBoolean(dataReader["User_ID"]);
                //                    //chkAssignTo.Items.Add(oItem);
                //                    chkAssignTo.Items.Add(oItem);
                //                }
                //            }
                //        }
                //        conn.Close();
                //    }
                //}
                #endregion

                Session["StatusID"] = ddlStatus.SelectedValue;
                if (Convert.ToInt32(ddlStatus.SelectedValue) == 5)
                {
                    ddlStatus.Enabled = false;
                    txtComment.Visible = false;
                    btnSubmit.Visible = false;
                    up.Update();
                }
                else
                {
                    txtComment.Visible = true;
                    btnSubmit.Visible = true;
                    up.Update();
                }

                ddlTimebound.SelectedItem.Text = ds.Tables[0].Rows[0]["Timebound"].ToString();
                ddlTimebound.SelectedValue = ds.Tables[0].Rows[0]["TimeboundID"].ToString();
                Session["TimeboundID"] = ddlTimebound.SelectedValue;

                txtStartDate.Text = ds.Tables[0].Rows[0]["StartDate"].ToString();
                txtTargetDate.Text = ds.Tables[0].Rows[0]["TargetDate"].ToString();

                string[] array = new string[ds.Tables[1].Rows.Count];
                string History = null;
                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    array[i] = ds.Tables[1].Rows[i]["Comment"].ToString();
                    History = History + "Comment: " + array[i] + "\n";

                    array[i] = ds.Tables[1].Rows[i]["Time:"].ToString();
                    History = History + "Time: " + array[i] + "\n";

                    array[i] = ds.Tables[1].Rows[i]["Commented by"].ToString();
                    History = History + "Commented by: " + array[i] + "\n";

                    History = History + " ";
                    History = History + " ";
                    History = History + "\n";

                }
                txtHistory.Text = History;

                btnSubmit.Text = "Update";
            }
        }


        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("Tasks.aspx");
            }

        }


        private void EnabledFalseControl()
        {
            txtTaskName.Enabled = false;
            txtDetails.Enabled = false;

            ddlPriority.Enabled = false;
            ddlPriority.Enabled = false;

            ddlTimebound.Enabled = false;
            ddlTimebound.Enabled = false;

            txtStartDate.Enabled = false;
            txtTargetDate.Enabled = false;
            //assign.Visible = true;
            txtHistory.Enabled = false;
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
                //chkAssignTo.DataSource = ds;
                //chkAssignTo.DataTextField = "Name";
                //chkAssignTo.DataValueField = "UserID";
                //chkAssignTo.DataBind();
            }
            else
            {
                //chkAssignTo.DataSource = null;
                //chkAssignTo.DataBind();
            }
        }

        private void SetTasksData(int id)
        {
            //// var customerId1 = Convert.ToInt32(Request.QueryString["id"]);
            //// txtCustomerId.Text = Request.QueryString["id"].ToString();
            //DataSet ds = taskDataAccess.UpdateTasks();
            //txtTaskName.Text = ds.Tables[0].Rows[0]["TasksName"].ToString();
            //txtDetails.Text = ds.Tables[0].Rows[0]["Details"].ToString();
            //txtTargetDate.Text = ds.Tables[0].Rows[0]["TargetDate"].ToString();
            //txtStartDate.Text = ds.Tables[0].Rows[0]["StartDate"].ToString();
        }


        //private void ClearData()
        //{
        //    txtTaskName.Text = "";
        //    txtDetails.Text = "";
        //    ddlPriority.Text = "";
        //    ddlStatus.Text = "";
        //    ddlTimebound.Text = "";
        //    txtStartDate.Text = "";
        //    txtTargetDate.Text = "";
        //    txtComment.Text = "";
        //   // txtHistory.Text = "";
        //}
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Update")
            {
                if (flFileUpload.HasFile)
                {
                    try
                    {
                        hfUpload.Value = flFileUpload.FileName;
                        flFileUpload.SaveAs(Server.MapPath("~/FileUploadForTasks/") + hfUpload.Value);
                        StatusLabel.Text = "Upload status: File uploaded!";
                      
                    }
                    catch (Exception ex)
                    {
                        StatusLabel.Text = "Upload status: The file could not be uploaded. The following error occured: " + ex.Message;

                    }
                }


                tasksDTO.ID = Session["id"].ToString();
                tasksDTO.TaskName = txtTaskName.Text;
                tasksDTO.TasksDetails = txtDetails.Text;

                tasksDTO.Status = ddlStatus.SelectedItem.Text;
                tasksDTO.StatusID = ddlStatus.SelectedValue;

                tasksDTO.Priority = ddlPriority.SelectedItem.Text;
                tasksDTO.PriorityID = ddlPriority.SelectedValue;

                tasksDTO.Timebound = ddlTimebound.SelectedItem.Text;
                tasksDTO.TimeboundID = ddlTimebound.SelectedValue;

                tasksDTO.Comment = txtComment.Text;
                tasksDTO.UserID = Session["UID"].ToString();
                tasksDTO.FileUpload = hfUpload.Value;
                bool result1 = taskDataAccess.InsertHistory(tasksDTO);


                bool result = false;
                int count = 0;
                for (int i = 0; i < ListBox2.Items.Count; i++)
                {
                    //if (ListBox2.Items[i].Selected == true)
                    //{
                    if (result == false)
                    {
                        tasksDTO.ID = Session["id"].ToString();
                        result = taskDataAccess.DeleteTask(tasksDTO);
                    }
                    //AssignTaskUserID = "";
                    tasksDTO.ID = Session["id"].ToString();
                    tasksDTO.TaskName = txtTaskName.Text;
                    tasksDTO.AssignTaskUserID = ListBox2.Items[i].Value;
                    tasksDTO.AssignedBy = Convert.ToInt32(Session["UID"]);
                    result = taskDataAccess.InsertAssignTaskToUser(tasksDTO);
                    //bool result1 = taskDataAccess.InsertHistory(tasksDTO);
                    //}
                    count++;

                }
                if (count > 0)
                {
                    uscMsgBox1.AddMessage1("Taskid " + Session["id"].ToString() + " has been updated successfully ", uscMsgBox.enmMessageType.Success, true, "");
                }
                else
                {
                    uscMsgBox1.AddMessage("Please select one user to assign task!", uscMsgBox.enmMessageType.Attention);
                }
                //Response.Write("Inserted");
                //bool result = taskDataAccess.InsertHistory(tasksDTO);
                //if (result == true)
                //{
                //    Response.Redirect("Tasks.aspx");
                //}
                //else
                //{

                //}
            }
            //ClearData();
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

            //if (Convert.ToInt32(ddlStatus.SelectedValue) == 5)
            //{
            //    txtComment.Visible = false;
            //    btnSubmit.Visible = false;
            //    up.Update();
            //}
            //else
            //{
            //    txtComment.Visible = true;
            //    btnSubmit.Visible = true;
            //    up.Update();
            //}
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
    }
}