using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Configuration;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;


namespace CEMS.WebView
{
    public partial class OtherTaxes : System.Web.UI.Page
    {
        OtherTaxesDTO otherTaxesDTO = new OtherTaxesDTO();
        IOtherTaxesPresenter otherTaxesPresenter = (new Resolver()).ResolverOtherTaxesPresenter();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack == true)
            {
                FillStateDropdown();
                FillDataInGridView();

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Other Taxes";
            }
        }

        private void FillDataInGridView()
        {
            DataSet ds = otherTaxesPresenter.FillGV();
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvOtherTaxes.DataSource = ds.Tables[0];
                gvOtherTaxes.DataBind();
                gvOtherTaxes.UseAccessibleHeader = true;
                gvOtherTaxes.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
        }

        private void FillStateDropdown()
        {
            DataSet ds = otherTaxesPresenter.FillDD();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlState.DataSource = ds.Tables[0];
                ddlState.DataTextField = "State";
                ddlState.DataValueField = "StateID";
                ddlState.DataBind();
            }
        }

        protected void txtEndDate_TextChanged(object sender, EventArgs e)
        {
            //if (txtTaxPercent.Text != "")
            //{
            //    string TotalNoOfDays;

            //    IFormatProvider theCultureInfo = new System.Globalization.CultureInfo("en-GB", true);
            //    DateTime StartDate = DateTime.ParseExact(txtStartDate.Text, "dd/MM/yyyy", theCultureInfo);
            //    DateTime EndDate = DateTime.ParseExact(txtEndDate.Text, "dd/MM/yyyy", theCultureInfo);
            //    TotalNoOfDays = ((EndDate - StartDate).TotalDays).ToString();

            //    //if (Convert.ToDecimal(TotalNoOfDays) == 0)
            //    //{
            //    //    decimal Counter = 0;
            //    //    Counter = Convert.ToDecimal(TotalNoOfDays);
            //    //    Counter = Counter + 1;
            //    //}
            //    if (Convert.ToDecimal(TotalNoOfDays) < 0)
            //    {
            //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Proper Date Range!!!')", true);
            //        txtStartDate.Text = "";
            //        txtEndDate.Text = "";
            //    }
            //}

            //else
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Enter Tax In Percentage(%)')", true);
            //}
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                //if (ddlState.SelectedItem.Text == "Select")
                //{
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select State!!!')", true);
                //}
                //else if (txtTaxPercent.Text == "")
                //{
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Enter Tax Percentage!!!')", true);
                //}
                //else if (txtStartDate.Text == "")
                //{
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Start Date')", true);
                //}
                //else if (txtEndDate.Text == "")
                //{
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select End Date')", true);
                //}
                //else
                {
                    string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                    otherTaxesDTO.DealerID = DealerID;
                    otherTaxesDTO.StateID = ddlState.Text;
                    Session["StateID"] = otherTaxesDTO.StateID.ToString();
                    //otherTaxesDTO.StateName = ddlState.SelectedItem.Text;
                    otherTaxesDTO.TaxInPercentage = txtTaxPercent.Text;
                    otherTaxesDTO.StartDate = txtStartDate.Text;
                    otherTaxesDTO.EndDate = txtEndDate.Text;
                    otherTaxesDTO.StateName = ddlState.SelectedItem.Text;
                    if (ddlState.SelectedItem.Text != "")
                    {
                        otherTaxesDTO.StartDate = txtStartDate.Text;// +" " + "12:00:00 AM";
                        DateTime NewStartDate = DateTime.Parse(txtStartDate.Text);
                        DateTime TodayDate = DateTime.Parse(otherTaxesDTO.StartDate);

                        otherTaxesDTO.EndDate = txtEndDate.Text + " " + "12:00:00 AM";
                        DateTime NewEndDate = DateTime.Parse(otherTaxesDTO.EndDate);
                        DateTime TodayEndDate = DateTime.Parse(otherTaxesDTO.EndDate);

                        DataSet ds = otherTaxesPresenter.CheckData(otherTaxesDTO);
                        if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                        {
                            string ExistingStarDate = ds.Tables[0].Rows[0]["Start_Date"].ToString();
                            DateTime EXStartDate = DateTime.Parse(ExistingStarDate);

                            string ExistingEndDate = ds.Tables[0].Rows[0]["End_Date"].ToString();
                            DateTime EXEndDate = DateTime.Parse(ExistingEndDate);

                            string StateID = ds.Tables[0].Rows[0]["StateID"].ToString();
                            Session["StateID"] = StateID.ToString();

                            if (NewStartDate <= EXStartDate)//(NewStartDate > EXStartDate)
                            {
                                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected START DATE is greater than the EXISTING START DATE!!!')", true);
                                uscMsgBox1.AddMessage("You selected START DATE is greater than the EXISTING START DATE!!!", uscMsgBox.enmMessageType.Attention);
                            }

                            else if (NewEndDate < EXStartDate)//NewStartDate > EXStartDate
                            {
                                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You have selected End date is less against State & Item no ')", true);
                                uscMsgBox1.AddMessage("You have selected End date is less against State & Item no", uscMsgBox.enmMessageType.Attention);
                            }

                            else if (NewStartDate > TodayEndDate)//NewStartDate >= TodayDate
                            {
                                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select proper date range!!!')", true);
                                uscMsgBox1.AddMessage("Please select proper date range!!!", uscMsgBox.enmMessageType.Attention);
                            }
                            else
                            {
                                bool result = otherTaxesPresenter.InsertStatewiseTax(otherTaxesDTO);

                                if (result == true)
                                {
                                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Data submitted successfully!!!')", true);
                                    uscMsgBox1.AddMessage("Data submitted successfully!!!", uscMsgBox.enmMessageType.Success);
                                    Clearfields();
                                    FillDataInGridView();
                                }
                                else
                                {
                                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Ooops Some Issue Occured!!!')", true);
                                    uscMsgBox1.AddMessage("Ooops Some Issue Occured!!!", uscMsgBox.enmMessageType.Error);
                                }
                            }
                        }
                        else
                        {
                            bool result = otherTaxesPresenter.InsertStatewiseTax(otherTaxesDTO);

                            if (result == true)
                            {
                                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Data submitted successfully!!!')", true);
                                uscMsgBox1.AddMessage("Data submitted successfully!!!", uscMsgBox.enmMessageType.Success);
                                Clearfields();
                                FillDataInGridView();
                            }
                            else
                            {
                                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Ooops Some Issue Occured!!!')", true);
                                uscMsgBox1.AddMessage("Ooops Some Issue Occured!!!", uscMsgBox.enmMessageType.Error);
                            }
                        }

                    }
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        private void Clearfields()
        {
            ddlState.SelectedIndex = -1;
            txtTaxPercent.Text = "";
            txtStartDate.Text = "";
            txtEndDate.Text = "";
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";
            //AddRolesManager obj = new AddRolesManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvOtherTaxes.Rows.Count;
            string Ids = "";
            Label lblRoleID = new Label();
            int RowIndex = 0;

            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvOtherTaxes.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblRoleID = (Label)gvOtherTaxes.Rows[i].FindControl("lblID");
                    Ids += lblRoleID.Text + ",";
                }
            }
            if (Ids != "")
            {
                Ids = Ids.Remove(Ids.Length - 1, 1);

                otherTaxesDTO.ID = Ids;
                otherTaxesDTO.Status = true;
                bool flag = otherTaxesPresenter.ActivateDeactivate(otherTaxesDTO);//RoleIds, false
                if (flag == true)
                {
                    //ShowSuccessToast("Records deactivated successfully.");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);

                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);

                    FillDataInGridView();
                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }
            FillDataInGridView();
        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";
            //AddRolesManager obj = new AddRolesManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvOtherTaxes.Rows.Count;
            string Ids = "";
            Label lblRoleID = new Label();
            int RowIndex = 0;

            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvOtherTaxes.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblRoleID = (Label)gvOtherTaxes.Rows[i].FindControl("lblID");
                    Ids += lblRoleID.Text + ",";
                }
            }
            if (Ids != "")
            {
                Ids = Ids.Remove(Ids.Length - 1, 1);

                otherTaxesDTO.ID = Ids;
                otherTaxesDTO.Status = false;
                bool flag = otherTaxesPresenter.ActivateDeactivate(otherTaxesDTO);//RoleIds, false
                if (flag == true)
                {
                    //ShowSuccessToast("Records deactivated successfully.");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillDataInGridView();
                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }
            FillDataInGridView();
        }

        protected void gvOtherTaxes_PreRender(object sender, EventArgs e)
        {
            gvOtherTaxes.UseAccessibleHeader = true;
            gvOtherTaxes.HeaderRow.TableSection = TableRowSection.TableHeader;

        }
    }
}