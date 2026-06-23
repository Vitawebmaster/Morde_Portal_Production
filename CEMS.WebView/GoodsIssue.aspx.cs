using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;

public partial class GoodsIssue : System.Web.UI.Page
{
    IGoodIssuePresenter giPresenter = (new Resolver()).ResolveGoodsIssuePresenter();
    GoodsIssueDTO giDTO = new GoodsIssueDTO();
    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
    static string SalsOrdNo = "", delvryno = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
        lblPagetitle.Text = "Goods Issue";
        SetData();
    }
    private void SetData()
    {


    }

    private void ShowSuccessToast(string Message)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
    }
    protected void ddlDeliveryNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        //FillGridCreateDelivery(txtItemNo.Text, ddlDeliveryNo.Text);
        //ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);

    }
    protected void txtItemNo_TextChanged(object sender, EventArgs e)
    {
        ddlDeliveryNo.SelectedIndex = -1;
        FillDropdown();
    }

    private void FillDropdown()
    {
        try
        {
            SqlCommand cmdShowDD = new SqlCommand("proc_CEMSRevamp_DML_GoodsIssue_Web", Con);
            cmdShowDD.CommandType = CommandType.StoredProcedure;
            cmdShowDD.Parameters.AddWithValue("@SalesOrderNo", txtItemNo.Text);
            cmdShowDD.Parameters.AddWithValue("@Operation", "Show_DropDown");
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmdShowDD);
            da.Fill(ds);
            ddlDeliveryNo.DataSource = ds.Tables[0];
            ddlDeliveryNo.DataTextField = "DeliveryID";
            ddlDeliveryNo.DataValueField = "DeliveryID";
            ddlDeliveryNo.DataBind();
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

    protected void btnsearch_Click(object sender, EventArgs e)
    {
        DataSet ds = new DataSet();
        giDTO.SalsOrdNo = txtItemNo.Text;
        giDTO.delvNo = ddlDeliveryNo.Text;

        ds = giPresenter.FillGridCreateDelivery(giDTO);
        if (ds.Tables[0].Rows.Count > 0)
        {

            gvGoodsIssue.DataSource = ds.Tables[0];
            gvGoodsIssue.DataBind();
        }

        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Items Found')", true);

        }
    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        //try
        //{
        //    SqlCommand cmdSalesOrderID = new SqlCommand("proc_CEMSRevamp_DML_GoodsIssue_Web", Con);
        //    cmdSalesOrderID.CommandType = CommandType.StoredProcedure;
        //    cmdSalesOrderID.Parameters.AddWithValue("@SalesOrderID1", SalsOrdNo);
        //    cmdSalesOrderID.Parameters.AddWithValue("@DeliveryNo", delvryno);
        //    cmdSalesOrderID.Parameters.AddWithValue("@Operation", "issueDelivery");
        //    DataSet ds = new DataSet();
        //    SqlDataAdapter da = new SqlDataAdapter(cmdSalesOrderID);
        //    da.Fill(ds);
        //    gvGoodsIssue.DataSource = ds.Tables[0];
        //    gvGoodsIssue.DataBind();
        //}
        //catch (Exception)
        //{

        //    throw;
        //}
        //finally
        //{
        //    Con.Close();
        //}
        foreach (GridViewRow row in gvGoodsIssue.Rows)
        {
            Label lblIssueQty = (Label)row.FindControl("lblIssueQuantity");
            Label lblPartno1 = (Label)row.FindControl("lblPartNumber");
            Label lblItemID = (Label)row.FindControl("lblItemNo");
            Label lbldelvItmId = (Label)row.FindControl("lbldelvItemID");

            giDTO.IssueQty = lblIssueQty.Text;
            giDTO.Partno1 = lblPartno1.Text;
            giDTO.ItemID = lblItemID.Text;
            giDTO.delvitmid = lbldelvItmId.Text;
            giDTO.delvNo = ddlDeliveryNo.SelectedValue.ToString();
            bool result = giPresenter.InsertGoodsIssue(giDTO);
            if (result == true)
            {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Goods Issued Successfully')", true);

                gvGoodsIssue.DataSource = null;
                gvGoodsIssue.DataBind();
                txtItemNo.Text = "";
            }
        }
    }
}





