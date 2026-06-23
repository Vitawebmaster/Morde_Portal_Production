using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class packeging : System.Web.UI.Page
{
    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
    static string SONO = "", delno = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            SetData();
        }
    }

    private void SetData()
    {
        //(this.Master as CEMS_Revamp).SetPageName("Packaging");
        FillMaterialType();
        //throw new NotImplementedException();
    }

    private void FillMaterialType()
    {
        try
        {
            SqlCommand cmdShowDD = new SqlCommand("proc_CEMSRevamp_DML_PakegingMaterial_Web", Con);
            cmdShowDD.CommandType = CommandType.StoredProcedure;

            cmdShowDD.Parameters.AddWithValue("@Mode", "fillMaterial");
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmdShowDD);
            da.Fill(ds);
            ddlPakagingMaterial.DataSource = ds.Tables[0];
            ddlPakagingMaterial.DataTextField = "Material";
            ddlPakagingMaterial.DataValueField = "ID";
            ddlPakagingMaterial.DataBind();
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

    protected void txtSearchSalesOrderNo_TextChanged(object sender, EventArgs e)
    {
        SONO = txtSearchSalesOrderNo.Text;
        ddlDeliveryNo.SelectedIndex = -1;
        FillDropdown(txtSearchSalesOrderNo.Text);
    }

    private void FillDropdown(string soNo)
    {
        try
        {
            SqlCommand cmdShowDD = new SqlCommand("proc_CEMSRevamp_DML_GoodsIssue_Web", Con);
            cmdShowDD.CommandType = CommandType.StoredProcedure;
            cmdShowDD.Parameters.AddWithValue("@SalesOrderNo", soNo);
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
    protected void btnCreateLead_Click(object sender, EventArgs e)
    {
        //delno = ;
        if (ddlDeliveryNo.SelectedIndex < 0)
        {
            delno = "0";

        }
        else
        {
            delno = ddlDeliveryNo.SelectedItem.Text;
        }

        FillGrid(txtSearchSalesOrderNo.Text, delno);

        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
    }

    private void FillGrid(string SalesOrderNo, string DeliveryNo)
    {
        try
        {
            SqlCommand cmdSalesOrderID = new SqlCommand("proc_CEMSRevamp_getDeliveryItemsForPackaging_Web", Con);
            cmdSalesOrderID.CommandType = CommandType.StoredProcedure;
            cmdSalesOrderID.Parameters.AddWithValue("@SalesOrderNo", SalesOrderNo);
            cmdSalesOrderID.Parameters.AddWithValue("@DeliveryNo", DeliveryNo);
            //cmdSalesOrderID.Parameters.AddWithValue("@Operation", "Show_SalesOrderNo");
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmdSalesOrderID);
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvGoodsIssued.DataSource = ds.Tables[0];
                gvGoodsIssued.DataBind();
            }
            else
            {
                gvGoodsIssued.DataSource = null;
                gvGoodsIssued.DataBind();
            }

            if (ds.Tables[1].Rows.Count > 0)
            {
                gvPackedItems.DataSource = ds.Tables[1];
                gvPackedItems.DataBind();
            }
            else
            {
                gvPackedItems.DataSource = null;
                gvPackedItems.DataBind();
            }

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

    protected void ddlPakagingMaterial_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillPackagingType(ddlPakagingMaterial.SelectedValue.ToString());
    }

    private void FillPackagingType(string materialid)
    {
        try
        {
            SqlCommand cmdShowDD = new SqlCommand("proc_CEMSRevamp_DML_PakegingMaterial_Web", Con);
            cmdShowDD.CommandType = CommandType.StoredProcedure;
            cmdShowDD.Parameters.AddWithValue("@materialId", materialid);
            cmdShowDD.Parameters.AddWithValue("@Mode", "materialtype");
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmdShowDD);
            da.Fill(ds);
            ddlMaterialType.DataSource = ds.Tables[0];
            ddlMaterialType.DataTextField = "MaterialType";
            ddlMaterialType.DataValueField = "Id";
            ddlMaterialType.DataBind();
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


    protected void btnAdd_Click(object sender, EventArgs e)
    {
        int count = 0;
        CheckBox chkbox = new CheckBox();
        int Rows = gvGoodsIssued.Rows.Count;
        string RegionIds = "";
        Label lblDeliveryNo = new Label();
        Label lblItemNo = new Label();
        Label lblIssueQuantity = new Label();

        int RowIndex = 0;
        //  foreach (GridView row in gvGoodsIssued.Rows)
        //  {
        //      CheckBox chkbox = (CheckBox)row.FindControl("gvchkPart");
        //      if (chkbox.Checked == true)
        //      {
        //          rows = rows + 1;
        //      }


        //}
        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvGoodsIssued.Rows[i].FindControl("gvchkPart");

            if (chkbox.Checked)
            {
                RowIndex = i;
                //lblRegionID = (Label)gvGoodsIssued.Rows[i].FindControl("lblRegionID");
                count = count + 1;

            }


        }
        if (count > 1 || count < 1)
        {
            //Message to show
          //  DBConnection.Show("Select One Record");
        }
        else
        {
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvGoodsIssued.Rows[i].FindControl("gvchkPart");

                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDeliveryNo = (Label)gvGoodsIssued.Rows[i].FindControl("gvlblDeliveryNo");
                    lblItemNo = (Label)gvGoodsIssued.Rows[i].FindControl("gvlblItemId");
                    lblIssueQuantity = (Label)gvGoodsIssued.Rows[i].FindControl("gvlblIssueQuantity");
                }


            }

            try
            {
                SqlCommand cmdSalesOrderID = new SqlCommand("proc_CEMSRevamp_DMLForPackaging_Web", Con);
                cmdSalesOrderID.CommandType = CommandType.StoredProcedure;
                cmdSalesOrderID.Parameters.AddWithValue("@SalesOrderNo", SONO);
                cmdSalesOrderID.Parameters.AddWithValue("@DeliveryNo", lblDeliveryNo.Text);
                cmdSalesOrderID.Parameters.AddWithValue("@ItemNo", lblItemNo.Text);
                cmdSalesOrderID.Parameters.AddWithValue("@DelQty", lblIssueQuantity.Text);

                cmdSalesOrderID.Parameters.AddWithValue("@MaterialId", ddlPakagingMaterial.SelectedValue.ToString());
                cmdSalesOrderID.Parameters.AddWithValue("@MaterialTypeId", ddlMaterialType.SelectedValue.ToString());
                cmdSalesOrderID.Parameters.AddWithValue("@MaterialNo", txtPackNo.Text);
                cmdSalesOrderID.Parameters.AddWithValue("@NoOfPackage", TXtNoOfPackages.Text);
                cmdSalesOrderID.Parameters.AddWithValue("@Mode", "PackItems");
                cmdSalesOrderID.Parameters.AddWithValue("@StausId", "3");

                DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter(cmdSalesOrderID);
                da.Fill(ds);
                FillGrid(SONO, delno);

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
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        FillGrid("", "");
        txtSearchSalesOrderNo.Text = "";
        FillDropdown("");
        upRM.Update();
    }

    protected void btnUnpack_Click(object sender, EventArgs e)
    {
        int count = 0;
        CheckBox chkbox = new CheckBox();
        int Rows = gvPackedItems.Rows.Count;
        //string RegionIds = "";
        Label lblDeliveryNo = new Label();
        Label lblItemNo = new Label();
        Label lblIssueQuantity = new Label();
        int RowIndex = 0;
        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvPackedItems.Rows[i].FindControl("gvchkUnpack");

            if (chkbox.Checked)
            {
                RowIndex = i;
                //lblRegionID = (Label)gvGoodsIssued.Rows[i].FindControl("lblRegionID");
                count = count + 1;

            }


        }
        if (count < 1)
        {
            //Message to show
          //  DBConnection.Show("Select One Record");
        }
        else
        {
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvPackedItems.Rows[i].FindControl("gvchkUnpack");

                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDeliveryNo = (Label)gvPackedItems.Rows[i].FindControl("gvlblDelNo");
                    lblItemNo = (Label)gvPackedItems.Rows[i].FindControl("gvitmId");
                    lblIssueQuantity = (Label)gvPackedItems.Rows[i].FindControl("gvlbldelqty");

                    UnpackItems(lblDeliveryNo.Text, lblItemNo.Text, lblIssueQuantity.Text);
                }


            }
        }
    }

    private void UnpackItems(string delNo, string ItemId, string Qty)
    {
        try
        {
            SqlCommand cmdSalesOrderID = new SqlCommand("proc_CEMSRevamp_DMLForPackaging_Web", Con);
            cmdSalesOrderID.CommandType = CommandType.StoredProcedure;

            cmdSalesOrderID.Parameters.AddWithValue("@SalesOrderNo", SONO);
            cmdSalesOrderID.Parameters.AddWithValue("@DeliveryNo", delNo);
            
            cmdSalesOrderID.Parameters.AddWithValue("@ItemNo", ItemId);
            cmdSalesOrderID.Parameters.AddWithValue("@DelQty", Qty);

            cmdSalesOrderID.Parameters.AddWithValue("@Mode", "UnPack");
            cmdSalesOrderID.Parameters.AddWithValue("@StausId", "2");

            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmdSalesOrderID);
            da.Fill(ds);
            FillGrid(SONO, delno);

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
}