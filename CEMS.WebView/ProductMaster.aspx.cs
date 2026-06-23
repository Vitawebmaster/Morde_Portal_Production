using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using System.Configuration;
using CEMS.DataAccess;
namespace CEMS.WebView
{
public partial class ProductMaster : System.Web.UI.Page
{

    ProductMasterDTO productmasterDTO = new ProductMasterDTO();
    IProductMasterPresenter productMasterPresenter = (new Resolver()).ResolverProductMasterPresenter();

  //  ProductMasterDataAccess productMasterDataAccess = (new Resolver()).ResolverProductMasterDataAccess();
    string searchterm, searchtype;
     static string ItemID;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ddlBaseUOM.SelectedValue = "1";
            ddlBaseUOM.Enabled = false;
         //   txtAltUOM2.Enabled = false;
            if (Request.QueryString["id"] != null)
            {
                SetData();
                var productId = Convert.ToInt32(Request.QueryString["id"]);
                txtProductId.Text = Request.QueryString["id"].ToString();
                //update customer
                if (productId > 0)
                    SetProductData(productId);


            }
            if (Request.QueryString["CommandType"] == "View")
            {

                var productId = Convert.ToInt32(Request.QueryString["id"]);
                txtProductId.Text = Request.QueryString["id"].ToString();
                btnSave1.Visible = false;
                btnSave2.Visible = false;
                btnSave3.Visible = false;
                btnSave4.Visible = false;
                btnSave5.Visible = false;              
                btnSubmit.Visible = false;
               
            }

        }

        
    }

    private void SetProductData(int id)
    {
        #region Step 1


        productmasterDTO.ProductID = id.ToString();
        DataSet ds = productMasterPresenter.GetProductDetailsById(productmasterDTO);

        txtProductId.Text = ds.Tables[0].Rows[0]["ItemID"].ToString();
        txtMaterialcode.Text = ds.Tables[0].Rows[0]["ItemNo"].ToString();
        txtMaterialDescription.Text = ds.Tables[0].Rows[0]["Description"].ToString();
        txtForPrintingonInvoice.Text = ds.Tables[0].Rows[0]["ForPrintingonInvoice"].ToString();
        txtActualProductCode.Text = ds.Tables[0].Rows[0]["ActualProductCode"].ToString();
        txtOriginalNomenclatureoftheProduct.Text = ds.Tables[0].Rows[0]["OriginalNomenclatureoftheProduct"].ToString();
        txtDivision.Text = ds.Tables[0].Rows[0]["Division"].ToString();
        txtSlaesOrg.Text = ds.Tables[0].Rows[0]["SlaesOrg"].ToString();
        txtDistrChannel.Text = ds.Tables[0].Rows[0]["DistrChannel"].ToString();
        txtSalesUnit.Text = ds.Tables[0].Rows[0]["SalesUnit"].ToString();
        
      
        #endregion

        #region Step2
        txtProductionLeadTime.Text = ds.Tables[0].Rows[0]["ProductionLeadTime"].ToString();
        txtBatchManagement.Text = ds.Tables[0].Rows[0]["BatchManagement"].ToString();
        txtGRprocessingtime.Text = ds.Tables[0].Rows[0]["GRprocessingtime"].ToString();
        txtSafetyStockRequired.Text = ds.Tables[0].Rows[0]["SafetyStockRequired"].ToString();
        txtMinimumShelfLife.Text = ds.Tables[0].Rows[0]["MinimumShelfLife"].ToString();
        txtTotalShelfLifeinNumberofDays.Text = ds.Tables[0].Rows[0]["TotalShelf"].ToString();
        txtValuationClass.Text = ds.Tables[0].Rows[0]["ValuationClass"].ToString();
        txtStoragecondition.Text = ds.Tables[0].Rows[0]["Storagecondition"].ToString();
        #endregion

        #region Step3
        txtTaxDataVAT.Text = ds.Tables[0].Rows[0]["TaxDataVAT"].ToString();
        txtMRPAbatement.Text = ds.Tables[0].Rows[0]["MRPAbatement"].ToString();
        txtED.Text = ds.Tables[0].Rows[0]["ExciseDuty"].ToString();
        txtMaterialTarriffClassification.Text = ds.Tables[0].Rows[0]["MaterialTarriff"].ToString();
        txtBrand.Text = ds.Tables[0].Rows[0]["Brand"].ToString();
        txtCommissionGroup.Text = ds.Tables[0].Rows[0]["CommissionGroup"].ToString();
        #endregion

        #region step4
        txtMaterialGroup.Text = ds.Tables[0].Rows[0]["MaterialGroup"].ToString();
        txtMaterialGroup1.Text = ds.Tables[0].Rows[0]["MaterialGroup1"].ToString();
        txtMaterialGroup3.Text = ds.Tables[0].Rows[0]["MaterialGroup2"].ToString();
        txtMaterialGroup3.Text = ds.Tables[0].Rows[0]["MaterialGroup3"].ToString();
        txtMaterialGroup4.Text = ds.Tables[0].Rows[0]["MaterialGroup4"].ToString();
        txtMaterialGroup5.Text = ds.Tables[0].Rows[0]["MaterialGroup5"].ToString();
        txtMaterialFreightGroup.Text = ds.Tables[0].Rows[0]["MaterialFreightGroup"].ToString();
        
        #endregion

        #region step5
        ddlBaseUOM.SelectedValue = ds.Tables[0].Rows[0]["UOMID"].ToString();
        ddlSalesUnit.SelectedValue = ds.Tables[0].Rows[0]["AltUOM1"].ToString();
      //  txtAltUOM1.Text = ds.Tables[0].Rows[0]["AltUOM1"].ToString();
        txtAltUOM2.Text = ds.Tables[0].Rows[0]["AltUOM2"].ToString();
        txtAltUOM3.Text = ds.Tables[0].Rows[0]["AltUOM3"].ToString();
        txtAltUOM4.Text = ds.Tables[0].Rows[0]["AltUOM4"].ToString();
        txtAltUOM5.Text = ds.Tables[0].Rows[0]["AltUOM5"].ToString();
        txtAltUOM6.Text = ds.Tables[0].Rows[0]["AltUOM6"].ToString();
       
        #endregion

        #region step6
        txtWeightUnit.Text = ds.Tables[0].Rows[0]["WeightUnit"].ToString();
        txtGrossWeight.Text = ds.Tables[0].Rows[0]["GrossWeight"].ToString();
        txtNetWeight.Text = ds.Tables[0].Rows[0]["NetWeight"].ToString();

        #endregion

    
    }

    private void SetData()
    {
        fillUOM();
        fillUOM1();
    }

    private void fillUOM()
    {
        DataSet ds1 = new DataSet();
        ds1 = productMasterPresenter.GetUnitOfMeasure();
        ddlBaseUOM.DataSource = ds1.Tables[0];
        ddlBaseUOM.DataTextField = "UOMName";
        ddlBaseUOM.DataValueField = "UOMID";
        ddlBaseUOM.DataBind();
       
    }

    private void fillUOM1()
    {
        DataSet ds1 = new DataSet();
        ds1 = productMasterPresenter.GetAltUnitOfMeasure();
        ddlSalesUnit.DataSource = ds1.Tables[0];
        ddlSalesUnit.DataTextField = "UOMName";
        ddlSalesUnit.DataValueField = "UOMID";
        ddlSalesUnit.DataBind();

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
       
        SaveProduct();
    }

    #region Manage Visibility of Wizard
    protected void btnNextStep1_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 1;
    }
    protected void btnNextStep2_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 2;
    }
    protected void btnNextStep3_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 3;
    }
    protected void btnNextStep4_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 4;
    }
    protected void btnNextStep5_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 5;
    }
   
    protected void btnBackStep2_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 0;
    }
    protected void btnBackStep3_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 1;
    }
    protected void btnBackStep4_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 2;
    }
    protected void btnBackStep5_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 3;
    }
    protected void btnBackStep6_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 4;
    }
  
    #endregion 
    private void SaveProduct()
    {

        productmasterDTO.Materialcode = txtMaterialcode.Text;
        productmasterDTO.MaterialDescription = txtMaterialDescription.Text;
        productmasterDTO.ForPrintingonInvoice = txtForPrintingonInvoice.Text;
        productmasterDTO.ActualProductCode = txtActualProductCode.Text;
        productmasterDTO.OriginalNomenclatureoftheProduct = txtOriginalNomenclatureoftheProduct.Text;
        productmasterDTO.Division = txtDivision.Text;
        productmasterDTO.SlaesOrg = txtSlaesOrg.Text;
        productmasterDTO.DistrChannel = txtDistrChannel.Text;
        productmasterDTO.SalesUnit = txtSalesUnit.Text;
        productmasterDTO.ProductionLeadTime = txtProductionLeadTime.Text;
        productmasterDTO.BatchManagement = txtBatchManagement.Text;
        productmasterDTO.GRprocessingtime = txtGRprocessingtime.Text;
        productmasterDTO.SafetyStockRequired = txtSafetyStockRequired.Text;
        productmasterDTO.MinimumShelfLife = txtMinimumShelfLife.Text;
        productmasterDTO.TotalShelf = txtTotalShelfLifeinNumberofDays.Text;
        productmasterDTO.ValuationClass = txtValuationClass.Text;
        productmasterDTO.Storagecondition = txtStoragecondition.Text;
        productmasterDTO.TaxDataVAT = txtTaxDataVAT.Text;
        productmasterDTO.MRPAbatement = txtMRPAbatement.Text;
        productmasterDTO.ExciseDuty = txtED.Text;
        productmasterDTO.MaterialTarriff = txtMaterialTarriffClassification.Text;
        productmasterDTO.Brand = txtBrand.Text;
        productmasterDTO.CommissionGroup = txtCommissionGroup.Text;
        productmasterDTO.MaterialGroup = txtMaterialGroup.Text;
        productmasterDTO.MaterialGroup1 = txtMaterialGroup1.Text;
        productmasterDTO.MaterialGroup2 = txtMaterialGroup2.Text;
        productmasterDTO.MaterialGroup3 = txtMaterialGroup3.Text;
        productmasterDTO.MaterialGroup4 = txtMaterialGroup4.Text;
        productmasterDTO.MaterialGroup5 = txtMaterialGroup5.Text;
        productmasterDTO.MaterialFreightGroup = txtMaterialFreightGroup.Text;


        if (ddlBaseUOM.SelectedValue != null && ddlBaseUOM.SelectedValue != "0")
        {
            productmasterDTO.BaseUOM = Convert.ToInt32(ddlBaseUOM.SelectedValue.ToString());
        }
        else
        {
            ddlBaseUOM.SelectedValue = "1";
        }

        if (ddlSalesUnit.SelectedValue != null && ddlSalesUnit.SelectedValue != "0")
        {
            productmasterDTO.AltUOM1 = ddlSalesUnit.SelectedValue.ToString();
        }
        else
        {
            ddlSalesUnit.SelectedValue = "1";
        }

       


      //  productmasterDTO.AltUOM1 = txtAltUOM1.Text;
        productmasterDTO.AltUOM2 = txtAltUOM2.Text;
        productmasterDTO.AltUOM3 = txtAltUOM3.Text;
        productmasterDTO.AltUOM4 = txtAltUOM4.Text;
        productmasterDTO.AltUOM5 = txtAltUOM5.Text;
        productmasterDTO.AltUOM6 = txtAltUOM6.Text;
        productmasterDTO.WeightUnit = txtWeightUnit.Text;
        productmasterDTO.GrossWeight = txtGrossWeight.Text;
        productmasterDTO.NetWeight = txtNetWeight.Text;
        productmasterDTO.ItemID = txtProductId.Text;
   
        

        int result = 0;
        if (Convert.ToInt32(txtProductId.Text) > 0)
        {
            //update
            result = productMasterPresenter.UpdateProduct(productmasterDTO);
            if (result == 1)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Updated Successfully!!!')", true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
            }
        }
        else
        {
            //insert
            DataSet result1 = productMasterPresenter.InsertProductDetails(productmasterDTO);
            txtProductId.Text = result1.Tables[0].Rows[0]["ItemID"].ToString();

            if (Convert.ToInt32(txtProductId.Text) > 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
            }
        }
    }


    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("ProductList.aspx");
    }
    protected void btnSave1_Click(object sender, EventArgs e)
    {
        SaveProduct();
    }

    protected void btnSave2_Click(object sender, EventArgs e)
    {
        SaveProduct();
    }

    protected void btnSave3_Click(object sender, EventArgs e)
    {
        SaveProduct();
    }

    protected void btnSave4_Click(object sender, EventArgs e)
    {
        SaveProduct();
    }

    protected void btnSave5_Click(object sender, EventArgs e)
    {
        SaveProduct();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> GetItems(string prefixText, int count)
    {

        DataSet dsDetails = new DataSet();
        SqlParameter[] parameter = new SqlParameter[2];

        parameter[0] = new SqlParameter("@prefixText", prefixText);
        parameter[1] = new SqlParameter("@selectDetails", null);
        dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetItemsForPO", parameter);
        List<string> ItemCodes = new List<string>();
        string items;
        foreach (DataRow row in dsDetails.Tables[0].Rows)
        {
            items = row["ModelNo"].ToString();

            ItemCodes.Add(items);
        }

        return ItemCodes;
    }

    protected void txtMaterialcode_TextChanged(object sender, EventArgs e)
    {
        DataSet dsDetails = AutoComplete.FetchAutoComplete(null, txtMaterialcode.Text.Replace("'", "''"), "Proc_CEMSRevamp_GetItemsForPO");
        DataTable dt = dsDetails.Tables[0];
        if (dt.Rows.Count > 0)
        {
            ItemID = dt.Rows[0]["ModelID"].ToString();
            txtMaterialDescription.Text = dt.Rows[0]["ProductDescription"].ToString();

        }

    }

    //protected void ddlSalesUnit_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    DataSet ds = new DataSet();
    //    string UOMId = ddlSalesUnit.SelectedValue.ToString();
    //    productmasterDTO.AltUOM2 = txtAltUOM2.Text;
    //      ds = productMasterPresenter.getsalesUOMQty(productmasterDTO);//UOMId

    //}

   
   
}
}