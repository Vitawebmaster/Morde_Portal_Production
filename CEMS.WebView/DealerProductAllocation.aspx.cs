using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class DealerProductAllocation : System.Web.UI.Page
    {
        DealerProductAllocationDataAccess dealerProductAllocationDataAccess = new DealerProductAllocationDataAccess();
        DealerProductAllocationDTO dealerProductAllocationDTO = new DealerProductAllocationDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                FillDropDown();
                ddlDealer.Visible = false;
                lblstate.Visible = false;
                lblStatus1.Visible = false;
                ddlStatus.Visible = false;
                btndeallocate.Visible = false;
                btnSubmit.Visible = false;
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Dealer Product Allocation";
            }

        }
        private void FillDropDown()
        {
            DataSet ds1 = new DataSet();
            ds1 = dealerProductAllocationDataAccess.FillDropdown();

            if (ds1.Tables[1].Rows.Count > 0)
            {
                ddlState.DataSource = ds1.Tables[1];
                ddlState.DataTextField = "State";
                ddlState.DataValueField = "Region_Code";
                ddlState.DataBind();
            }
        }
        private void FillProductGrid()
        {
            dealerProductAllocationDTO.StateID = ddlState.SelectedValue.ToString();


            DataSet ds = dealerProductAllocationDataAccess.GetProductDetails(dealerProductAllocationDTO);
            if (Common.IsValidDataSet(ds))
            {
                gvDPAllocation.DataSource = ds;
                gvDPAllocation.DataBind();
                gvDPAllocation.UseAccessibleHeader = true;
                gvDPAllocation.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvDPAllocation.DataSource = null;
                gvDPAllocation.DataBind();
            }

            ds = null;
        }

        //protected void btnSearch_Click(object sender, EventArgs e)
        //{


            //ddlDealer.Visible = true;
            //lblstate.Visible = true;

            //lblStatus1.Visible = true;
            //ddlStatus.Visible = true;



            //dealerProductAllocationDTO.RegionStateID = ddlState.SelectedValue.ToString();
            //DataSet ds = dealerProductAllocationDataAccess.GETState(dealerProductAllocationDTO);

            //ddlDealer.DataSource = ds.Tables[0];
            //ddlDealer.DataTextField = "DealerName";
            //ddlDealer.DataValueField = "DealerID";
            //ddlDealer.DataBind();

      //  }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            int count = 0;
            int ds=0;
            foreach (GridViewRow row in gvDPAllocation.Rows)
            {
                Label lblProductID = (Label)row.FindControl("lblProductID");
                Label lblMaterialcode = (Label)row.FindControl("lblMaterialcode");
                Label lblMaterialDescription = (Label)row.FindControl("lblMaterialDescription");
                Label lblBrand = (Label)row.FindControl("lblBrand");
                CheckBox chboxGrid = (CheckBox)row.FindControl("chboxGrid");


                if (chboxGrid.Checked)
                {
                    count++;
                    dealerProductAllocationDTO.ProductID = lblProductID.Text;
                    dealerProductAllocationDTO.DealerID = ddlDealer.SelectedValue.ToString();
                    dealerProductAllocationDTO.status = "Allocated";
                    ds = dealerProductAllocationDataAccess.AllocateProducts(dealerProductAllocationDTO);
                    



                }


                FillProductGrid();

            }
            if (ds > 0)
            {

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Products Allocated')", true);
                uscMsgBox1.AddMessage("Products Allocated", uscMsgBox.enmMessageType.Success);
                dealerProductAllocationDTO.DealerID = ddlDealer.SelectedValue.ToString();
                //DataSet ds1 = dealerProductAllocationDataAccess.sortdealerproduct(dealerProductAllocationDTO);
                //gvDPAllocation.DataSource = ds1;
                //gvDPAllocation.DataBind();

            }
            else
            {
                uscMsgBox1.AddMessage("Some Error Occured'", uscMsgBox.enmMessageType.Error);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
                FillProductGrid();
            }

        }

        protected void ddlDealer_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillProductGrid();

            lblStatus1.Visible = true;
            ddlStatus.Visible = true;
            //dealerProductAllocationDTO.DealerID = ddlDealer.SelectedValue;
            //DataSet ds = dealerProductAllocationDataAccess.GetDealersProduct(dealerProductAllocationDTO);
            //CheckBox chkboxGridIsWeb = new CheckBox();
            //CheckBox chkboxGridIsMobile = new CheckBox();

            //Label lblStatus = new Label();
            //for (int i = 0; i < gvDPAllocation.Rows.Count; i++)
            //{

            //    lblStatus = (Label)gvDPAllocation.Rows[i].FindControl("lblStatus");

            //    lblStatus.Text = "";



            //}

            //if (Common.IsValidDataSet(ds))
            //{
            //    int Rows = gvDPAllocation.Rows.Count;

            //    Label lblProductID = new Label();
            //    for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
            //    {

            //        for (int i = 0; i < Rows; i++)
            //        {
            //            lblStatus = (Label)gvDPAllocation.Rows[i].FindControl("lblStatus");
            //            lblProductID = (Label)gvDPAllocation.Rows[i].FindControl("lblProductID");
            //            if (lblProductID.Text == ds.Tables[0].Rows[j]["ItemId"].ToString())
            //            {
            //                lblStatus.Text = ds.Tables[0].Rows[j]["Status"].ToString();

            //            }

            //        }

            //    }

            //}


        }



        protected void btnDeallocate_Click(object sender, EventArgs e)
        {
            int count = 0;
            int ds;
            foreach (GridViewRow row in gvDPAllocation.Rows)
            {
                Label lblProductID = (Label)row.FindControl("lblProductID");
                Label lblMaterialcode = (Label)row.FindControl("lblMaterialcode");
                Label lblMaterialDescription = (Label)row.FindControl("lblMaterialDescription");
                Label lblBrand = (Label)row.FindControl("lblBrand");
                CheckBox chboxGrid = (CheckBox)row.FindControl("chboxGrid");


                if (chboxGrid.Checked)
                {
                    count++;
                    dealerProductAllocationDTO.ProductID = lblProductID.Text;
                    dealerProductAllocationDTO.DealerID = ddlDealer.SelectedValue.ToString();
                    dealerProductAllocationDTO.status = "Deallocated";
                    ds = dealerProductAllocationDataAccess.DEAllocateProducts(dealerProductAllocationDTO);
                    if (ds > 0)
                    {

                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Products Deallocated')", true);
                        uscMsgBox1.AddMessage("Products Deallocated", uscMsgBox.enmMessageType.Success);

                        //dealerProductAllocationDTO.DealerID = ddlDealer.SelectedValue.ToString();
                        //DataSet ds1 = dealerProductAllocationDataAccess.sortdealerproduct(dealerProductAllocationDTO);

                    }
                    else
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
                        uscMsgBox1.AddMessage("Some Error Occured", uscMsgBox.enmMessageType.Error);

                    }


                }
                FillProductGrid();


            }


        }

        protected void gvDPAllocation_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                try
                {
                    Label lblItemID = (Label)e.Row.FindControl("lblProductID");
                    dealerProductAllocationDTO.ProductID = lblItemID.Text;
                    dealerProductAllocationDTO.DealerID = ddlDealer.SelectedValue;
                    DataSet ds = dealerProductAllocationDataAccess.GetDealersProduct(dealerProductAllocationDTO);
                    Label lblStatus = (Label)e.Row.FindControl("lblStatus");

                    lblStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();
                }
                catch
                {
                }
            }

        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlStatus.SelectedItem.Text == "Allocated")
            {
                dealerProductAllocationDTO.DealerID = ddlDealer.SelectedValue;
                dealerProductAllocationDTO.status = ddlStatus.SelectedItem.Text;
                DataSet ds = dealerProductAllocationDataAccess.Sortbystatus(dealerProductAllocationDTO);
                gvDPAllocation.DataSource = ds;
                gvDPAllocation.DataBind();
            }
            else if (ddlStatus.SelectedItem.Text == "Deallocated")
            {
                dealerProductAllocationDTO.DealerID = ddlDealer.SelectedValue;
                dealerProductAllocationDTO.status = ddlStatus.SelectedItem.Text;
                DataSet ds = dealerProductAllocationDataAccess.Sortbystatus(dealerProductAllocationDTO);
                gvDPAllocation.DataSource = ds;
                gvDPAllocation.DataBind();
            }
            else if (ddlStatus.SelectedItem.Text == "All")
            {
                FillProductGrid();
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
                uscMsgBox1.AddMessage("Some Error Occured", uscMsgBox.enmMessageType.Error);
            }
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlDealer.Visible = true;
            lblstate.Visible = true;

       


            btndeallocate.Visible = true;
            btnSubmit.Visible = true;


            dealerProductAllocationDTO.RegionStateID = ddlState.SelectedValue.ToString();
            DataSet ds = dealerProductAllocationDataAccess.GETState(dealerProductAllocationDTO);

            ddlDealer.DataSource = ds.Tables[0];
            ddlDealer.DataTextField = "DealerName";
            ddlDealer.DataValueField = "DealerID";
            ddlDealer.DataBind();

        }
    }
}