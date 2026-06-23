using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Configuration;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System.Collections.Generic;
using CEMS.DataAccess;
using CEMS.WebView.UserControls;


namespace CEMS.WebView
{
    public partial class AdvanceApprovalNew : System.Web.UI.Page
    {
        AdvanseRequestApproveRejectDTO advanseRequestApproveRejectDTO = new AdvanseRequestApproveRejectDTO();
        IAdvanseRequestApproveRejectPresenter advanseRequestApproveRejectPresenter = (new Resolver()).ResolverAdvanseRequestApproveRejectPresenter();
        AdvanseRequestApproveRejectDataAccess advanseRequestApproveRejectDataAccess = new AdvanseRequestApproveRejectDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                //txtUserName.Text = UName.ToString();
                FillGrid(UID);
                SetData();
                ApproveManagerGrid(UID);
                divAdminExpenseManagement.Visible = false;

            }
        }

        private void ApproveManagerGrid(string UID)
        {
            try
            {
                //AdvanseRequestApproveRejectManager obj = new AdvanseRequestApproveRejectManager();
                DataSet ds = advanseRequestApproveRejectDataAccess.ApproveManagerGrid(UID);
                if (Common.IsValidDataSet(ds))
                {
                    gvApproveRequest.DataSource = ds;
                    gvApproveRequest.DataBind();
                    gvApproveRequest.UseAccessibleHeader = true;
                    gvApproveRequest.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvApproveRequest.DataSource = null;
                    gvApproveRequest.DataBind();
                }
                ds = null;
                advanseRequestApproveRejectPresenter = null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Advance Request Approve Reject";
        }
        private void ShowSuccessToast(string Message)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
        }

        private void FillGrid(string UID)
        {
            try
            {
                //AdvanseRequestApproveRejectManager obj = new AdvanseRequestApproveRejectManager();
                DataSet ds = advanseRequestApproveRejectPresenter.FillDataInGrid(UID);
                if (Common.IsValidDataSet(ds))
                {
                    gvAdvanseReqApproveReject.DataSource = ds;
                    gvAdvanseReqApproveReject.DataBind();
                    gvAdvanseReqApproveReject.UseAccessibleHeader = true;
                    gvAdvanseReqApproveReject.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvAdvanseReqApproveReject.DataSource = null;
                    gvAdvanseReqApproveReject.DataBind();
                }
                ds = null;
                advanseRequestApproveRejectPresenter = null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void FillDataInDropDown()
        {
            try
            {
                //AdvanseRequestApproveRejectManager obj = new AdvanseRequestApproveRejectManager();
                DataSet ds = advanseRequestApproveRejectPresenter.FillDataInDropDown();
                if (Common.IsValidDataSet(ds))
                {

                    ddlStatus.DataValueField = ds.Tables[1].Columns["Advanced_Req_Status_ID"].ToString();
                    ddlStatus.DataTextField = ds.Tables[1].Columns["Advanced_Req_Status"].ToString();
                    ddlStatus.DataSource = ds.Tables[1];
                    ddlStatus.DataBind();

                    ddlMngrStatus.DataValueField = ds.Tables[2].Columns["Advanced_Req_Status_ID"].ToString();
                    ddlMngrStatus.DataTextField = ds.Tables[2].Columns["Advanced_Req_Status"].ToString();
                    ddlMngrStatus.DataSource = ds.Tables[2];
                    ddlMngrStatus.DataBind();
                }
                else
                {
                    ddlStatus.DataSource = null;
                    ddlMngrStatus.DataSource = null;
                }
                ds = null;
                advanseRequestApproveRejectPresenter = null;
            }
            catch (Exception)
            {

                throw;
            }
        }
        protected void gvAdvanseReqApproveReject_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            divAdminExpenseManagement.Visible = true;
            VisibleTrueControls();
            try
            {
                FillDataInDropDown();
                Control ctrl = e.CommandSource as Control;
                if (ctrl != null)
                {
                    GridViewRow gvRow = ctrl.Parent.NamingContainer as GridViewRow;
                    Label lblAdvReqId = (Label)gvRow.FindControl("lblAdvanceRequestId");
                    hfAdvReqId.Value = lblAdvReqId.Text;
                    DataSet ds = new DataSet();
                    SqlParameter[] param = new SqlParameter[2];
                    param[0] = new SqlParameter("@AdvReqId", lblAdvReqId.Text);
                    param[1] = new SqlParameter("@Operation", "FillDataInControls");
                    ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);
                    txtName.Text = ds.Tables[0].Rows[0]["User_Name"].ToString();
                    txtDate.Text = ds.Tables[0].Rows[0]["Date"].ToString();
                    txtAdvanceAmmountRequest.Text = ds.Tables[0].Rows[0]["AdvAmmountRequest"].ToString();
                    ddlStatus.SelectedItem.Text = ds.Tables[0].Rows[0]["Status"].ToString();
                    txtReasonforAdvanced.Text = ds.Tables[0].Rows[0]["ReasonforAdvanced"].ToString();
                }

            }

            catch (Exception)
            {
                throw;
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
        }

        private void VisibleTrueControls()
        {
            lblManagerApproval1.Visible = true;
            lblUserAdvanceRequest.Visible = true;
            lblName.Visible = true;
            txtName.Visible = true;
            lblDate.Visible = true;
            txtDate.Visible = true;
            lblAdvanceAmmountRequest.Visible = true;
            txtAdvanceAmmountRequest.Visible = true;
            lblStatus.Visible = true;
            ddlStatus.Visible = true;
            lblReasonforAdvanced.Visible = true;
            txtReasonforAdvanced.Visible = true;
            lblMngrStatus.Visible = true;
            ddlMngrStatus.Visible = true;
            lblManagerComment.Visible = true;
            TxtManagerComment.Visible = true;
            btnUpdate.Visible = true;
            btnCancel.Visible = true;
        }


        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                if (btnUpdate.Text == "Update")
                {
                    if (ddlMngrStatus.SelectedItem.Text == "Select")
                    {
                      
                        uscMsgBox1.AddMessage("Message: Please select Status First", uscMsgBox.enmMessageType.Attention);
                    }
                    else if (TxtManagerComment.Text == "")
                    {
                      
                        uscMsgBox1.AddMessage("Message: Please enter comment!!!", uscMsgBox.enmMessageType.Attention);
                    }
                    else
                    {
                       
                        string AdvReqId = hfAdvReqId.Value;
                        advanseRequestApproveRejectDTO.AdvReqId = hfAdvReqId.Value;
                        advanseRequestApproveRejectDTO.MngrStatusText = ddlMngrStatus.SelectedItem.Text;
                        advanseRequestApproveRejectDTO.ManagerComment = TxtManagerComment.Text;
                        advanseRequestApproveRejectDTO.MngrStatusID = ddlMngrStatus.Text;
                       
                        bool result = advanseRequestApproveRejectPresenter.UpdateManagerStatus(advanseRequestApproveRejectDTO);//AdvReqId, ddlMngrStatus.SelectedItem.Text, TxtManagerComment.Text, ddlMngrStatus.Text
                        if (result == true)
                        {
                          
                            uscMsgBox1.AddMessage("Message: Manager status has been successful", uscMsgBox.enmMessageType.Success);
                            FillGrid(UID);
                            ClearFields();
                            VisibleFalseControls();
                            divAdminExpenseManagement.Visible = false;
                            //upRM.Update();
                        }
                        else
                        {
                           
                            uscMsgBox1.AddMessage("Message:Some error occurred", uscMsgBox.enmMessageType.Error);
                            divAdminExpenseManagement.Visible = false;
                            //FillGrid();
                            //upRM.Update();

                        }
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void ClearFields()
        {
            TxtManagerComment.Text = "";
            ddlMngrStatus.SelectedIndex = -1;
            hfAdvReqId.Value = "";
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearFields();
            VisibleFalseControls();
        }

        private void VisibleFalseControls()
        {
            lblManagerApproval1.Visible = false;
            lblUserAdvanceRequest.Visible = false;
            lblName.Visible = false;
            txtName.Visible = false;
            lblDate.Visible = false;
            txtDate.Visible = false;
            lblAdvanceAmmountRequest.Visible = false;
            txtAdvanceAmmountRequest.Visible = false;
            lblStatus.Visible = false;
            ddlStatus.Visible = false;
            lblReasonforAdvanced.Visible = false;
            txtReasonforAdvanced.Visible = false;
            lblMngrStatus.Visible = false;
            ddlMngrStatus.Visible = false;
            lblManagerComment.Visible = false;
            TxtManagerComment.Visible = false;
            btnUpdate.Visible = false;
            btnCancel.Visible = false;
        }

        protected void btnUpate1_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
        }
    }
}
