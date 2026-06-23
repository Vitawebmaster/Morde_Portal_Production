using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;

public partial class ExpMgmntAdmin : System.Web.UI.Page
{
    ExpMgmntAdminDTO expMgmntAdminDTO = new ExpMgmntAdminDTO();
    IExpMgmntAdminPresenter expMgmntAdminPresenter = (new Resolver()).ResolverExpMgmntAdminPresenter();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack==true)
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Expence Admin";
            FillGrid();
        }
    }

    private void ShowSuccessToast(string Message)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        expMgmntAdminDTO.ExpenseType = txtExpenseType.Text;
        expMgmntAdminDTO.ExpenseDetails = txtExpenseDetails.Text;
        DataSet ds1 = expMgmntAdminPresenter.CheckRecords(expMgmntAdminDTO);
        if (ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Expense type " + txtExpenseType.Text + " and Expense Details " + txtExpenseDetails.Text + " already exist!!!')", true);
        }
        else
        {
            try
            {
                if (txtExpenseType.Text == "")
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Enter Expense Type!!!')", true);
                }
                else if (txtExpenseDetails.Text == "")
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Enter Expense Details!!!')", true);
                }
                else
                {
                    expMgmntAdminDTO.ExpenseType = txtExpenseType.Text;
                    expMgmntAdminDTO.ExpenseDetails = txtExpenseDetails.Text;
                    bool result = expMgmntAdminPresenter.AddExpMgmnt(expMgmntAdminDTO);
                    //SqlParameter[] param = new SqlParameter[3];
                    //param[0] = new SqlParameter("@ExpenseType", txtExpenseType.Text);
                    //param[1] = new SqlParameter("@ExpenseDetails", txtExpenseDetails.Text);
                    //param[2] = new SqlParameter("@Operation", "AddExpDetails");
                    //int resultPPR = DBConnection.ExecuteNonQuery("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);
                    if (result == true)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Data has been Added successfully!!!')", true);
                        FillGrid();
                        ClearFields();
                        
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

    }

    private void FillGrid()
    {
        try
        {
            //DataSet ds = new DataSet();
            DataSet ds = expMgmntAdminPresenter.FillDD();
            //SqlParameter[] param = new SqlParameter[1];
            //param[0] = new SqlParameter("@Operation", "FillGrid");
            //ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);
            if (Common.IsValidDataSet(ds))
            {
                gvExpMgmntAdmin.DataSource = ds;
                gvExpMgmntAdmin.DataBind();
                gvExpMgmntAdmin.UseAccessibleHeader = true;
                gvExpMgmntAdmin.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvExpMgmntAdmin.DataSource = null;
                gvExpMgmntAdmin.DataBind();
            }
            //upRM.Update();
        }
        catch (Exception)
        {
            throw;
        }
    }
    protected void gvExpMgmntAdmin_PreRender(object sender, EventArgs e)
    {
        gvExpMgmntAdmin.UseAccessibleHeader = true;
        gvExpMgmntAdmin.HeaderRow.TableSection = TableRowSection.TableHeader;
    }

    //protected void gvExpMgmntAdmin_RowEditing(object sender, GridViewEditEventArgs e)
    //{
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
    //}

    protected void gvExpMgmntAdmin_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        VisibleTrueControls();
        Control ctrl = e.CommandSource as Control;
        if (ctrl != null)
        {
            GridViewRow gv = ctrl.Parent.NamingContainer as GridViewRow;
            try
            {
                Label Expense_ID = (Label)gv.FindControl("lblExpenseID");
                Session["EID"] = Expense_ID.Text;
                expMgmntAdminDTO.EID = Expense_ID.Text;

                //DataSet ds = new DataSet();
                DataSet ds = expMgmntAdminPresenter.FillDataInControls(expMgmntAdminDTO);
                //SqlParameter[] param = new SqlParameter[2];
                //param[0] = new SqlParameter("@ExpenseID", Expense_ID.Text);
                //param[1] = new SqlParameter("@Operation", "FillData");
                //ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);

                //txtExpense_ID.Text = ds.Tables[0].Rows[0]["Expense_ID"].ToString();
                txtExpenseType.Text = ds.Tables[0].Rows[0]["Expense_Type"].ToString();
                txtExpenseDetails.Text = ds.Tables[0].Rows[0]["Expense_Details"].ToString();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            //string HolidayID = (gvHolydayCalender.SelectedRow.FindControl("lblHoliday_ID") as Label).Text;
            expMgmntAdminDTO.EID = Convert.ToString(Session["EID"]);
            expMgmntAdminDTO.ExpenseType = txtExpenseType.Text;
            expMgmntAdminDTO.ExpenseDetails = txtExpenseDetails.Text;
            //DataSet ds = new DataSet();
            bool result = expMgmntAdminPresenter.UpdateExpMgmnt(expMgmntAdminDTO);
            //SqlParameter[] param = new SqlParameter[4];
            //param[0] = new SqlParameter("@Expense_ID", Session["EID"]);
            //param[1] = new SqlParameter("@PopUptxtExpenseType", txtExpenseType.Text);
            //param[2] = new SqlParameter("@PopUpExpenseDetails", txtExpenseDetails.Text);
            //param[3] = new SqlParameter("@Operation", "Update");
            //int resultPPR = DBConnection.ExecuteNonQuery("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);
            //int resultPPR;
            if (result == true)
            {
                FillGrid();
                ClearFields();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Selected record has been Updated successfully!!!')", true);
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        try
        {
            expMgmntAdminDTO.EID = Convert.ToString(Session["EID"]);
            //DataSet ds = new DataSet();
            bool result = expMgmntAdminPresenter.DeleteExpMgmnt(expMgmntAdminDTO);
            //SqlParameter[] param = new SqlParameter[2];
            //param[0] = new SqlParameter("@Expense_ID", Session["EID"]);
            //param[1] = new SqlParameter("@Operation", "Delete");
            //int resultPPR = DBConnection.ExecuteNonQuery("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);
            if (result == true)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Selected record has been deleted successfully!!!')", true);
                FillGrid();
                ClearFields();
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        VisibleFalseControls();
        ClearFields();
    }

    private void VisibleFalseControls()
    {
        btnUpdate.Visible = false;
        btnDelete.Visible = false;
        btnCancel.Visible = false;
        Session["EID"] = "";
    }

    private void VisibleTrueControls()
    {
        btnUpdate.Visible = true;
        btnDelete.Visible = true;
        btnCancel.Visible = true;
    }

    private void ClearFields()
    {
        VisibleFalseControls();
        txtExpenseType.Text = "";
        txtExpenseDetails.Text = "";
    }
}