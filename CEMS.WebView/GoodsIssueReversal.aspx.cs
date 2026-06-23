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


public partial class GoodsIssueReversal : System.Web.UI.Page
{
    GoodsIssueReversalDTO goodsissuereversaldto = new GoodsIssueReversalDTO();
    IGoodsIssueReversalPresenter goodsissuereversalPresenter = (new Resolver()).ResolverGoodsIssueReversalPresenter();
    DataSet ds = new DataSet();
    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            SetData();
        }
    }

    private void SetData()
    {
       // (this.Master as CEMS_Revamp).SetPageName("Goods Issue Reversal");
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        
        if (cboSearchDeliveryID.Value == "Delivery ID" && txtDeliveryID.Text != "")
        {
            FillGridCreateDelivery(txtDeliveryID.Text);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
        }
        else
        {
            ShowSuccessToast("Please select Dropdown OR Enter Delivery Id No.");
        }
    }

    private void FillGridCreateDelivery(string DeliveryID)
    {
        try
        {
            Session[DeliveryID] = txtDeliveryID.Text;
            //SqlCommand cmd = new SqlCommand("proc_CEMSRevamp_DML_GIReversal_Web", Con);
            //cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@DeliveryID", txtDeliveryID.Text);
            //cmd.Parameters.AddWithValue("@Operation", "Search_DeliveryId");
            //SqlDataAdapter da = new SqlDataAdapter(cmd);
            goodsissuereversaldto.DeliveryID = txtDeliveryID.Text;
            goodsissuereversalPresenter.GIReversal_Web(goodsissuereversaldto);
            // da.Fill(ds);
            gvGIReversal.DataSource = ds;
            gvGIReversal.DataBind();
        }
        catch (Exception)
        {
            throw;
        }
        finally
        {
            Con.Close();
        }

    }

    private void ShowSuccessToast(string Message)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow row in gvGIReversal.Rows)
        {
            Label DeliveryID = (Label)row.FindControl("lblDeliveryID");
            Label PartNumber = (Label)row.FindControl("lblPartNumber");
            Label Description = (Label)row.FindControl("lblDescription");
            Label UOM = (Label)row.FindControl("lblUOM");
            Label IssueQty = (Label)row.FindControl("lblIssueQty");
            TextBox ReverseQty = (TextBox)row.FindControl("txtReverseQty");
            CheckBox SelectReverse = (CheckBox)row.FindControl("chkSelectReverse");
            CheckBox chboxGrid = (CheckBox)row.FindControl("chboxGrid");
            Label TotalReverseQty= (Label)row.FindControl("lblTotalReverseQty");

            if (TotalReverseQty.Text == "")
            {
                TotalReverseQty.Text = "0";
            }

            if (chboxGrid.Checked == true && ReverseQty.Text != "" && SelectReverse.Text != "" && SelectReverse.Checked==true)
            {
                if (Convert.ToInt32(ReverseQty.Text) < Convert.ToInt32(IssueQty.Text) && Convert.ToInt32(IssueQty.Text) > Convert.ToInt32(TotalReverseQty.Text))
                    
                {
                  //  GoodsIssueReversalManager obj = new GoodsIssueReversalManager();
                    goodsissuereversaldto.DeliveryID = DeliveryID.Text;
                    goodsissuereversaldto.Part_ID = PartNumber.Text;
                    goodsissuereversaldto.Description = Description.Text;
                    goodsissuereversaldto.UOM = UOM.Text;
                    goodsissuereversaldto.IssueQty = IssueQty.Text;
                    goodsissuereversaldto.ReverseQty = ReverseQty.Text;
                    goodsissuereversaldto.SelectReverse = SelectReverse.Text;
                    DataSet result = goodsissuereversalPresenter.InsertDeliveryID(goodsissuereversaldto);//DeliveryID.Text, PartNumber.Text, Description.Text, UOM.Text, IssueQty.Text, ReverseQty.Text, SelectReverse.Text
                    if (result.Tables[0].Rows.Count > 0)
                    {
                        string delID = result.Tables[0].Rows[0]["DeliveryId"].ToString();
                        ShowSuccessToast("Delivery Id No. " + delID + " reversed successfully!!!!");
                        //txtDeliveryID.Text = "";
                        chkboxSelectAll.Checked = false;
                        gvGIReversal.DataSource = null;
                        gvGIReversal.DataBind();
                        //ClearFields();
                        //FillGrid();
                        //ShowSuccessToast("Record Inserted Successfully");
                    }
                   
                }
                else
                {                    
                    ShowSuccessToast("Issue quantity less than reverse quantity");  
                }
            }
            else
            {
                ShowSuccessToast("Please select checkbox And Enter Reverse Quantity");
            }

        }
    }
}