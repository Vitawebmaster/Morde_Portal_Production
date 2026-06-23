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
    public partial class LocalVat : System.Web.UI.Page
    {
        ILocalVatPresenter localVatPresenter = (new Resolver()).ResolverLocalVatPresenter();
        LocalVatDTO localVatDTO = new LocalVatDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack == true)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Local VAT";
                FillStateDropdown();
                FillDataInGridView();

            }
        }

        private void FillDataInGridView()
        {
            DataSet ds = localVatPresenter.FillGV();
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvLocalVat.DataSource = ds.Tables[0];
                gvLocalVat.DataBind();
                gvLocalVat.UseAccessibleHeader = true;
                gvLocalVat.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }

        private void FillStateDropdown()
        {
            hfchkEdit.Value = "1";
            DataSet ds = localVatPresenter.FillDD();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlState.DataSource = ds.Tables[0];
                ddlState.DataTextField = "State";
                ddlState.DataValueField = "StateID";
                ddlState.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";
            try
            {
                if (ddlState.SelectedItem.Text == "Select")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select State!!!')", true);
                    uscMsgBox1.AddMessage("Please Select State!!!", uscMsgBox.enmMessageType.Attention);
                }
                else if (txtLocalVat.Text == "")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Enter Local Vat!!!')", true); 
                    uscMsgBox1.AddMessage("Please Enter Local Vat!!!", uscMsgBox.enmMessageType.Attention);
                }
                else if (txtStartDate.Text == "")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Start Date')", true);
                    uscMsgBox1.AddMessage("Please select end date!!!", uscMsgBox.enmMessageType.Attention);
                }
                else if (txtEndDate.Text == "")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select End Date')", true);
                    uscMsgBox1.AddMessage("Please select end date!!!", uscMsgBox.enmMessageType.Attention);
                }
                else
                {
                    string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                    localVatDTO.DealerID = DealerID;
                    localVatDTO.StateID = ddlState.SelectedValue.ToString();
                    //otherTaxesDTO.StateName = ddlState.SelectedItem.Text;
                    localVatDTO.LocalVat = txtLocalVat.Text;
                    localVatDTO.StartDate = txtStartDate.Text;
                    localVatDTO.EndDate = txtEndDate.Text;

                    localVatDTO.StartDate = txtStartDate.Text + " " + "12:00:00 AM";
                    DateTime NewStartDate = DateTime.Parse(localVatDTO.StartDate);
                    DateTime TodayDate = DateTime.Parse(localVatDTO.StartDate);

                    localVatDTO.EndDate = txtEndDate.Text + " " + "12:00:00 AM";
                    DateTime NewEndDate = DateTime.Parse(localVatDTO.EndDate);
                    DateTime TodayEndDate = DateTime.Parse(localVatDTO.EndDate);

                    DataSet ds = localVatPresenter.CheckData(localVatDTO);
                    if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                    {
                        string ExistingStarDate = ds.Tables[0].Rows[0]["Start_date"].ToString();
                        DateTime EXStartDate = DateTime.Parse(ExistingStarDate);

                        string ExistingEndDate = ds.Tables[0].Rows[0]["End_date"].ToString();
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
                            uscMsgBox1.AddMessage("You have selected End date is less against State & Item no ", uscMsgBox.enmMessageType.Attention);
                        }

                        else if (NewStartDate > TodayEndDate)//NewStartDate >= TodayDate
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select proper date range!!!')", true);
                            uscMsgBox1.AddMessage("Please select proper date range!!!", uscMsgBox.enmMessageType.Attention);
                        }
                        else
                        {
                            bool result = localVatPresenter.InsertLocalVat(localVatDTO);
                            if (result == true)
                            {
                                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Data submitted successfully!!!')", true);
                                uscMsgBox1.AddMessage("Data submitted successfully!!!", uscMsgBox.enmMessageType.Success);
                                Clearfields();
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
            txtLocalVat.Text = "";
            txtStartDate.Text = "";
            txtEndDate.Text = "";
            FillDataInGridView();
        }

        protected void txtEndDate_TextChanged(object sender, EventArgs e)
        {
            hfchkEdit.Value = "1";
            //if (txtLocalVat.Text != "")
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
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Enter Local Vat')", true);
            //}
        }

        //protected void gvLocalVat_PreRender(object sender, EventArgs e)
        //{
        //    gvLocalVat.UseAccessibleHeader = true;
        //    gvLocalVat.HeaderRow.TableSection = TableRowSection.TableHeader;
        //}
    }
}