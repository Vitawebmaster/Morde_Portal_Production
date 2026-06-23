using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System.Data;
using System.Drawing;
using System.Data.SqlClient;
using System.Configuration;
using CEMS.WebView.ExtensionMethod;


namespace CEMS.WebView
{
    public partial class SampleApprovalNew : System.Web.UI.Page
    {
       
        SampleApprovalDTO sampleApprovalDTO = new SampleApprovalDTO();
        ISampleApprovalPresenter sampleApprovalPresenter = (new Resolver()).ResolverSampleApprovalPresenter();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Approve Samples";
                //FillStatus();
                fillSampleGrid();
                fillApproveSampleGrid();
              
            }
        }


        private void fillSampleGrid()
        {
            DataSet ds = new DataSet();
            //   Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            string UserId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
            // sampleApprovalDTO.DealerID = Session["DealerID"].ToString();
            sampleApprovalDTO.UserId = UserId;
            ds = sampleApprovalPresenter.GetSampleGrid(sampleApprovalDTO);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvSample.DataSource = ds.Tables[0];
                gvSample.DataBind();
                gvSample.UseAccessibleHeader = true;
                gvSample.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvSample.DataSource = null;
                gvSample.DataBind();
            }

        }



        private void fillApproveSampleGrid()
        {
            DataSet ds = new DataSet();
            //   Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            string UserId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
            // sampleApprovalDTO.DealerID = Session["DealerID"].ToString();
            sampleApprovalDTO.UserId = UserId;
            ds = sampleApprovalPresenter.GetSampleGrid(sampleApprovalDTO);
            if (ds.Tables[1].Rows.Count > 0)
            {
                gvApproveSample.DataSource = ds.Tables[1];
                gvApproveSample.DataBind();
                gvApproveSample.UseAccessibleHeader = true;
                gvApproveSample.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvApproveSample.DataSource = null;
                gvApproveSample.DataBind();
            }

        }


     


        
        protected void btnAddItem_Click(object sender, EventArgs e)
        {

        }

     

        protected void gvSample_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            // hfchkEdit.Value = "1";
            //if (e.CommandName == "cmdEdit")
            //{
            //    int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
            //    int pageSize = gvSample.PageSize;
            //    int pageIndex = gvSample.PageIndex;
            //    int pageAdder = pageSize * pageIndex;

            //    //UOMManager obj = new UOMManager();

            //    //CheckBox chkbox = new CheckBox();
            //    //int Rows = gvSample.Rows.Count;
            //    ////int RowIndex = 0;
            //    //for (int i = 0; i < Rows; i++)
            //    //{
            //    //    chkbox = (CheckBox)gvSample.Rows[i].FindControl("chboxGrid");
            //    //    if (chkbox.Checked)
            //    //    {
            //    //        RowIndex = i;
            //    //    }
            //    //}

            //    Label lblSampleRequestID = (Label)gvSample.Rows[RowIndex].FindControl("lblSampleRequestID");
            //    // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
            //    Label lblItemID = (Label)gvSample.Rows[RowIndex].FindControl("lblItemID");
            //    Label lblItemNo = (Label)gvSample.Rows[RowIndex].FindControl("lblItemNo");
            //    Label lblWHID = (Label)gvSample.Rows[RowIndex].FindControl("lblWHID");
            //    Label lblWHName = (Label)gvSample.Rows[RowIndex].FindControl("lblWHName");
            //    //Label lblNoOfSample = (Label)gvSample.Rows[RowIndex].FindControl("lblNoOfSample");
            //    Label lblUOM = (Label)gvSample.Rows[RowIndex].FindControl("lblUOM");
            //    Label lblUOMID = (Label)gvSample.Rows[RowIndex].FindControl("lblUOMID");
            //    Label lblRequestDate = (Label)gvSample.Rows[RowIndex].FindControl("lblRequestDate");
            //    Label lblStatusName = (Label)gvSample.Rows[RowIndex].FindControl("lblStatusName");
            //    Label lblDescription = (Label)gvSample.Rows[RowIndex].FindControl("lblDescription");
            //    Label lblSamplesize = (Label)gvSample.Rows[RowIndex].FindControl("lblSamplesize");
            //    Label lblBaseUnit = (Label)gvSample.Rows[RowIndex].FindControl("lblBaseUnit");
            //    Label lblNoOfSample = (Label)gvSample.Rows[RowIndex].FindControl("lblNoOfSample");
            //    Label lblSampleQty = (Label)gvSample.Rows[RowIndex].FindControl("lblSampleQty");
            //    Label lblCustomerName = (Label)gvSample.Rows[RowIndex].FindControl("lblCustomerName");



            //    Session["SampleRequestID"] = lblSampleRequestID.Text;
            //    //txtWHName.Text = lblWHName.Text;
            //    //txtItemNo.Text = lblItemNo.Text;
            //    //txtstatus.Text = lblStatusName.Text;
            //    //txtRequestDate.Text = lblRequestDate.Text;
            //    //txtUOM.Text = lblUOM.Text;
            //    //Session["ItemID"] = lblItemID.Text;
            //    //txtdesc.Text = lblDescription.Text;
            //    //txtCustomername.Text = lblCustomerName.Text;
            //    //txtSampleQty.Text = lblSampleQty.Text;
            //    //txtQty.Text = lblNoOfSample.Text;
            //    //txtBaseUOM.Text = lblBaseUnit.Text;
            //    //txtSamplesize.Text = lblSamplesize.Text;


            //    //btnUpdate.Text = "Update";
            //    accordion.Visible = true;

            if (e.CommandName == "EditRow")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);

                Session["SampleRequestID"] = RowIndex;

                Response.Redirect("SampleApprovalMaster.aspx");

            }


        }

        protected void gvSample_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            DataRowView drv = (DataRowView)e.Row.DataItem;
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblStatusname = (Label)e.Row.FindControl("lblStatusName");
                LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                if ((lblStatusname.Text) == "Approve")
                {
                    lnkEdit.Visible = false;
                }
            }
        }

     

    }
}