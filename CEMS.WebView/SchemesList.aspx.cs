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
using CEMS.DataAccess;

namespace CEMS.WebView
{
    public partial class SchemesList : System.Web.UI.Page
    {
        SchemesDataAccess schemesDataAccess = new SchemesDataAccess();
       SchemesDTO schemesDTO = new SchemesDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillGrid();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Schemes List";
            }
        }

        private void FillGrid()
        {
            DataSet ds1 = new DataSet();
            try
            {
                ds1 = schemesDataAccess.GetDiscountMatrixDetails();
                if (Common.IsValidDataSet(ds1))
                {
                    gvDiscount.DataSource = ds1;
                    gvDiscount.DataBind();
                    gvDiscount.UseAccessibleHeader = true;
                    gvDiscount.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void fillgridforscheme()
        {
            DataSet ds2 = new DataSet();
            try
            {
                ds2 = schemesDataAccess.GetDiscountschemeDetails();
                if (Common.IsValidDataSet(ds2))
                {
                    GridView1.DataSource = ds2;
                    GridView1.DataBind();
                    GridView1.UseAccessibleHeader = true;
                    GridView1.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("Schemes.aspx");
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvDiscount.Rows.Count;
            string DiscountIDs = "";
            Label lblDiscountID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDiscount.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDiscountID = (Label)gvDiscount.Rows[i].FindControl("lblDiscountID");
                    DiscountIDs += lblDiscountID.Text + ",";
                }
            }
            if (DiscountIDs != "")
            {
                DiscountIDs = DiscountIDs.Remove(DiscountIDs.Length - 1, 1);
                schemesDTO.DiscountID = DiscountIDs;
                schemesDTO.status = true;
                int flag = schemesDataAccess.ActivateDeactivate(schemesDTO);
                if (flag == 1)
                {

                    FillGrid();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Activated Successfully')", true);
                    FillGrid();

                }
            }
            else
            {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            }
        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvDiscount.Rows.Count;
            string DiscountIDs = "";
            Label lblDiscountID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDiscount.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDiscountID = (Label)gvDiscount.Rows[i].FindControl("lblDiscountID");
                    DiscountIDs += lblDiscountID.Text + ",";
                }
            }
            if (DiscountIDs != "")
            {
                DiscountIDs = DiscountIDs.Remove(DiscountIDs.Length - 1, 1);
                schemesDTO.DiscountID = DiscountIDs;
                schemesDTO.status = false;
                int flag = schemesDataAccess.ActivateDeactivate(schemesDTO);
                if (flag == 1)
                {

                    FillGrid();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Dectivated Successfully')", true);
                    FillGrid();

                }
            }
            else
            {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            }
        }

        protected void gvDiscount_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            

            switch (e.CommandName)
            {
                case "cmdEdit":
                    string commandArgs = e.CommandArgument.ToString();
                    Response.Redirect("Schemes.aspx?id=" + commandArgs + "&CommandType=cmdEdit");
                    break;

                case "View":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("Schemes.aspx?id=" + commandArgs1 + "&CommandType=View");
                    break;

            }



            //case "AddContact":
            //    string commandArgs2 = e.CommandArgument.ToString();
            //    Response.Redirect("DealerContactPerson.aspx?id=" + commandArgs2 + "&FromOtherPage=" + "true");
            //    break;




            //hfchkEdit.Value = "1";
            //if (e.CommandName == "cmdEdit")
            //{

            //    int RowIndex = Convert.ToInt32(e.CommandArgument);


            //    Label lblDiscountID = (Label)gvDiscount.Rows[RowIndex].FindControl("lblDiscountID");
            //    HiddenField hfDiscountBy = (HiddenField)gvDiscount.Rows[RowIndex].FindControl("hfDiscountBy");
            //    HiddenField hfDiscountCategory = (HiddenField)gvDiscount.Rows[RowIndex].FindControl("hfDiscountCategory");
            //    HiddenField hfItemID = (HiddenField)gvDiscount.Rows[RowIndex].FindControl("hfItemID");
            //    Label lblProductCode = (Label)gvDiscount.Rows[RowIndex].FindControl("lblProductCode");
            //    Label lblProductDiscription = (Label)gvDiscount.Rows[RowIndex].FindControl("lblProductDiscription");
            //    HiddenField hfDiscountType = (HiddenField)gvDiscount.Rows[RowIndex].FindControl("hfDiscountType");
            //    Label lblDiscountValue = (Label)gvDiscount.Rows[RowIndex].FindControl("lblDiscountValue");
            //    HiddenField hfAssignTo = (HiddenField)gvDiscount.Rows[RowIndex].FindControl("hfAssignTo");
            //    Label lblAssignmentValue = (Label)gvDiscount.Rows[RowIndex].FindControl("lblAssignmentValue");
            //    Label lblClaimGeneration = (Label)gvDiscount.Rows[RowIndex].FindControl("lblClaimGeneration");
            //    Label lblStartdate = (Label)gvDiscount.Rows[RowIndex].FindControl("lblStartdate");
            //    Label lblEndDate = (Label)gvDiscount.Rows[RowIndex].FindControl("lblEndDate");
            //    Label lblDiscountName = (Label)gvDiscount.Rows[RowIndex].FindControl("lblDiscountName");


            //    Session["hfItemID"] = hfItemID.Value;
            //    Session["DiscountID"] = lblDiscountID.Text;

                //try
                //{
                //    ddlDiscountBy.SelectedValue = hfDiscountBy.Value;
                //}

                //catch
                //{
                //}

                //try
                //{
                //    ddlDiscountCategory.SelectedValue = hfDiscountCategory.Value;
                //}

                //catch
                //{
                //}

                //try
                //{
                //    ddlDiscountType.SelectedValue = hfDiscountType.Value;
                //}


                //catch
                //{
                //}
                //try
                //{
                //    ddlAssignTo.SelectedValue = hfAssignTo.Value;
                //}

                //catch
                //{
                //}
                ////  txtName.Text = lblDiscountID.Text;
                //txtProductCode.Text = lblProductCode.Text;
                //txtProductDescription.Text = lblProductDiscription.Text;
                //txtDiscountValue.Text = lblDiscountValue.Text;


                ////txtAssignmentValue.Text = lblAssignmentValue.Text;
                //txtClaimGeneration.Text = lblClaimGeneration.Text;
                //txtStartdate.Text = lblStartdate.Text;
                //txtEndDate.Text = lblEndDate.Text;
                //txtDiscountName.Text = lblDiscountName.Text;




                //ddlDiscountBy.Enabled = false;
                //ddlDiscountCategory.Enabled = false;
                //ddlDiscountType.Enabled = false;
                //ddlAssignTo.Enabled = false;
                //txtProductCode.Enabled = false;
                //txtProductDescription.Enabled = false;
                //txtDiscountValue.Enabled = false;
                //txtClaimGeneration.Enabled = false;
                //txtStartdate.Enabled = false;
                //ddlCustomerName.Enabled = false;
                //ddlSegment2.Enabled = false;
                //ddlSegment1.Enabled = false;
                //ddlCPCGroup.Enabled = false;
                //txtDiscountName.Enabled = false;

                //btnSubmit.Text = "Update";
            //}
        }

        protected void btnScheme_Click(object sender, EventArgs e)
        {
            fillgridforscheme();
            GridView1.Visible = true;
            gvDiscount.Visible = false;
            btnScheme.Visible = false;
            btnDiscount.Visible = true;

        }

        protected void btnDiscount_Click(object sender, EventArgs e)
        {
            FillGrid();
            gvDiscount.Visible = true;
            GridView1.Visible = false;
            btnDiscount.Visible = false;
            btnScheme.Visible = true;
        }
    }
}