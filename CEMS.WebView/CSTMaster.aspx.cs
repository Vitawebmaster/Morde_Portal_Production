using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using CEMS.WebView.UserControls;


namespace CEMS.WebView
{
    public partial class CSTMaster : System.Web.UI.Page
    {
        CSTDTO cstdto = new CSTDTO();
        ICSTPresenter cstpresenter = (new Resolver()).ResolverCSTPresenter();
        protected void Page_Load(object sender, EventArgs e)
        {
            //FillGrid();
            if (!Page.IsPostBack)
            {
                GetStates();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "CST ";
            }
        }

        private void GetStates()
        {
            //CustomerMasterManager obj = new CustomerMasterManager();
            DataSet ds = cstpresenter.GetStates();

            if (Common.IsValidDataSet(ds))
            {
                ddlState.DataSource = ds;
                ddlState.DataValueField = "StateID";
                ddlState.DataTextField = "State";
                ddlState.DataBind();
            }
            else
            {
                ddlState.DataSource = null;
                ddlState.DataBind();
            }

            ddlState.Items.Insert(0, "Select");
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //foreach (GridViewRow row in gvCST.Rows)
            //{

            //    CheckBox chkGrid = (CheckBox)row.FindControl("chboxGrid");
            //    TextBox txtCST = (TextBox)row.FindControl("txtCST");
            //    if (chkGrid.Checked == true && txtCST.Text != "")
            //    { 
            //        Label lblStateID = (Label)row.FindControl("lblStateID");
            //        //Label txtStartDate = (Label)row.FindControl("txtStartDate");
            //        //Label txtEnddate = (Label)row.FindControl("txtEndDate");
            //        if (btnSubmit.Text == "Submit")
            //        {
            //            //cstdto.State = ddlState.SelectedValue.ToString();
            //            //cstdto.CST = txtCST.Text;
            //            cstdto.CST = txtCST.Text;
            //            cstdto.StateID = lblStateID.Text;
            //            //cstdto.StartDate = txtStartDate.Text;
            //            //cstdto.EndDate = txtEndDate.Text;

            //            bool result = cstpresenter.Insertcst(cstdto);
            //        }
            //    }
            //}
            if (btnSubmit.Text == "Submit")
            {
                if (txtStartDate.Text == "")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select start date!!!')", true);
                    uscMsgBox1.AddMessage("Please select start date!!!", uscMsgBox.enmMessageType.Attention);
                }
                else if (txtEndDate.Text == "")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select end date!!!')", true);
                    uscMsgBox1.AddMessage("Please select end date!!!", uscMsgBox.enmMessageType.Attention);
                }
                else
                {
                    cstdto.State = ddlState.SelectedValue.ToString();
                    Session["StateID"] = ddlState.SelectedValue.ToString();
                    cstdto.CST = txtCST.Text;
                    cstdto.CSTWithCForm = txtCSTWithCForm.Text;
                    cstdto.StartDate = txtStartDate.Text + " " + "12:00:00 AM";
                    DateTime NewStartDate = DateTime.Parse(cstdto.StartDate);

                    cstdto.EndDate = txtEndDate.Text + " " + "12:00:00 AM";
                    DateTime NewEndDate = DateTime.Parse(cstdto.EndDate);

                    cstdto.StateID = ddlState.SelectedValue.ToString();
                    DataSet ds = cstpresenter.CheckData(cstdto);
                    if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                    {
                        string ExistingStarDate = ds.Tables[0].Rows[0]["StartDate"].ToString();
                        DateTime EXStartDate = DateTime.Parse(ExistingStarDate);

                        string ExistingEndDate = ds.Tables[0].Rows[0]["EndDate"].ToString();
                        DateTime EXEndDate = DateTime.Parse(ExistingEndDate);

                        string CSTID = ds.Tables[0].Rows[0]["CSTID"].ToString();
                        Session["CSTID"] = CSTID.ToString();
                        //string ExD = EXStartDate.ToString("MM/dd/yyyy");
                        //if (EXStartDate < NewStartDate || NewEndDate < EXStartDate || NewStartDate > EXStartDate)

                        if (EXStartDate > NewStartDate)//(EXStartDate < NewStartDate)
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected START DATE is greater than the EXISTING START DATE!!!')", true);
                            uscMsgBox1.AddMessage("You selected START DATE is greater than the EXISTING START DATE!!!", uscMsgBox.enmMessageType.Attention);
                        }

                        else if (NewEndDate < EXStartDate)//(NewEndDate > EXStartDate)------------------------------DONE
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected END DATE is greater than the EXISTING START DATE!!!')", true);
                            uscMsgBox1.AddMessage("You selected END DATE is greater than the EXISTING START DATE!!!", uscMsgBox.enmMessageType.Attention);
                        }
                        else if (NewStartDate >= NewEndDate)//(NewEndDate > EXStartDate)
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected END DATE is greater than the EXISTING START DATE!!!')", true);
                            uscMsgBox1.AddMessage("You selected END DATE is greater than the EXISTING START DATE!!!", uscMsgBox.enmMessageType.Attention);
                        }

                        //else if (NewEndDate > EXStartDate)//(NewEndDate < EXStartDate)
                        //{
                        //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected END DATE is greater than the EXISTING START DATE!!!')", true);
                        //}

                        else if (NewStartDate < EXStartDate)//(NewStartDate > EXStartDate)
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected START DATE is greater than the EXISTING START DATE!!!')", true);
                            uscMsgBox1.AddMessage("You selected START DATE is greater than the EXISTING START DATE!!!", uscMsgBox.enmMessageType.Attention);
                        }
                        else
                        {
                            //--------------------------------get Previous Day-------------------------------------
                            DateTime PreviousNewStartDate = DateTime.Parse(cstdto.StartDate);
                            PreviousNewStartDate = PreviousNewStartDate.AddDays(-1);

                            cstdto.StateID = Session["StateID"].ToString();
                            cstdto.CSTID = Session["CSTID"].ToString();
                            cstdto.PreviousDate = PreviousNewStartDate.ToString();
                            bool result1 = cstpresenter.Update(cstdto);
                            //-------------------------------------------------------------------------------------
                            bool result = cstpresenter.Insertcst(cstdto);

                            if (result == true)
                            {
                                ClearData();
                                // FillGrid();
                                Session["StateID"] = "";
                                Session["CSTID"] = "";
                                Response.Redirect("CSTList.aspx");
                                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record inserted successfully!!!')", true);
                                uscMsgBox1.AddMessage("Record inserted successfully!!!", uscMsgBox.enmMessageType.Success);
                            }
                            else
                            {
                                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                                uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                                ClearData();
                            }
                        }
                    }
                    else
                    {
                        bool result = cstpresenter.Insertcst(cstdto);
                        if (result == true)
                        {
                            ClearData();
                            // FillGrid();
                            Session["StateID"] = "";
                            Session["CSTID"] = "";
                            Response.Redirect("CSTList.aspx");
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record inserted successfully!!!')", true);
                            uscMsgBox1.AddMessage("Record inserted successfully!!!", uscMsgBox.enmMessageType.Success);
                        }
                        else
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                            uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                            ClearData();
                        }
                    }
                }
            }
        }
        private void ClearData()
        {
            ddlState.SelectedIndex = -1;
            txtCST.Text = ""; ;
            txtStartDate.Text = "";
            txtEndDate.Text = "";
        }
        protected void btnActivate_Click(object sender, EventArgs e)
        {
        }
        protected void btnDeActivate_Click(object sender, EventArgs e)
        {

        }

        protected void btnBACK_Click(object sender, EventArgs e)
        {
            Response.Redirect("CSTList.aspx");
        }

    }
}