using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DTO;
using CEMS.DataAccess;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class ProductMaster1 : System.Web.UI.Page
    {
        ProductMaster1DataAccess productMaster1DataAccess = new ProductMaster1DataAccess();
        ProductMasterDTO productMasterDTO = new ProductMasterDTO();
        string searchterm, searchtype;
        static string ItemID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Products Master";
                FillBaseUOMDD();
                FillSalesUnitDD();
                FillDivisionDD();
                FillCommission();
                FillddlSalesOrgtDD();
                FillDistChannel();
                FillDropDown();
                FillWeight();
                // FillStatet();

                ddlBaseUOM.SelectedValue = "1";
                ddlWeightUnit.SelectedValue = "1";
                ddlBaseUOM.Enabled = false;
                ddlWeightUnit.Enabled = false;
                //   txtAltUOM2.Enabled = false;
                if (Request.QueryString["id"] != null)
                {
                    //SetData();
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
                    btnSubmit.Visible = false;
                    txtMaterialcode.Enabled = false;
                    txtMaterialDescription.Enabled = false;
                    txtForPrintingonInvoice.Enabled = false;
                    txtActualProductCode.Enabled = false;
                    txtOriginalNomenclatureoftheProduct.Enabled = false;
                    ddlDivision.Enabled = false;
                    ddlSalesOrg.Enabled = false;
                    ddlDistChannel.Enabled = false;
                    //    txtSalesUnit.Enabled = false;



                    //txtProductionLeadTime.Enabled = false;
                    //txtBatchManagement.Enabled = false;
                    //txtGRprocessingtime.Enabled = false;
                    //txtSafetyStockRequired.Enabled = false;
                    //txtMinimumShelfLife.Enabled = false;
                    //txtTotalShelfLifeinNumberofDays.Enabled = false;
                    //txtValuationClass.Enabled = false;
                    //txtStoragecondition.Enabled = false;

                    //Commnented For GST
                    //txtTaxDataVAT.Enabled = false;
                    //txtMRPAbatement.Enabled = false;
                    //txtED.Enabled = false;
                    txtMaterialTarriffClassification.Enabled = false;
                    txtBrand.Enabled = false;
                    ddlCommissionGroup.Enabled = false;



                    ddlMaterialGroup.Enabled = false;
                    ddlMaterialGroup1.Enabled = false;
                    ddlMaterialGroup2.Enabled = false;
                    ddlMaterialGroup3.Enabled = false;
                    ddlMaterialGroup3.Enabled = false;
                    ddlMaterialGroup4.Enabled = false;
                    ddlMaterialGroup5.Enabled = false;
                    ddlMaterialFreightGroup.Enabled = false;


                    ddlBaseUOM.Enabled = false;
                    ddlSalesUnit.Enabled = false;
                    //  txtAltUOM1.Text = ds.Tables[0].Rows[0]["AltUOM1"].ToString();
                    txtAltUOM2.Enabled = false;
                    //txtAltUOM3.Enabled = false;
                    //txtAltUOM4.Enabled = false;
                    //txtAltUOM5.Enabled = false;
                    //   txtAltUOM6.Enabled = false;

                    ddlWeightUnit.Enabled = false;
                    txtGrossWeight.Enabled = false;
                    txtNetWeight.Enabled = false;


                }

            }
        }



        private void SetProductData(int id)
        {
            #region Step 1
            productMasterDTO.ProductID = id.ToString();
            DataSet ds = productMaster1DataAccess.GetProductDetailsById(productMasterDTO);

            txtProductId.Text = ds.Tables[0].Rows[0]["ItemID"].ToString();
            txtMaterialcode.Text = ds.Tables[0].Rows[0]["ItemNo"].ToString();
            txtMaterialDescription.Text = ds.Tables[0].Rows[0]["Description"].ToString();
            txtForPrintingonInvoice.Text = ds.Tables[0].Rows[0]["ForPrintingonInvoice"].ToString();
            txtActualProductCode.Text = ds.Tables[0].Rows[0]["ActualProductCode"].ToString();
            txtOriginalNomenclatureoftheProduct.Text = ds.Tables[0].Rows[0]["OriginalNomenclatureoftheProduct"].ToString();
            ddlDivision.SelectedValue = ds.Tables[0].Rows[0]["Division"].ToString();
            ddlSalesOrg.SelectedValue = ds.Tables[0].Rows[0]["SlaesOrg"].ToString();
            ddlDistChannel.SelectedValue = ds.Tables[0].Rows[0]["DistrChannel"].ToString();

            //ddlStateID.SelectedValue = ds.Tables[0].Rows[0]["StateID"].ToString();



            #endregion

            #region Step2
            //txtProductionLeadTime.Text = ds.Tables[0].Rows[0]["ProductionLeadTime"].ToString();
            //txtBatchManagement.Text = ds.Tables[0].Rows[0]["BatchManagement"].ToString();
            //txtGRprocessingtime.Text = ds.Tables[0].Rows[0]["GRprocessingtime"].ToString();
            //txtSafetyStockRequired.Text = ds.Tables[0].Rows[0]["SafetyStockRequired"].ToString();
            //txtMinimumShelfLife.Text = ds.Tables[0].Rows[0]["MinimumShelfLife"].ToString();
            //txtTotalShelfLifeinNumberofDays.Text = ds.Tables[0].Rows[0]["TotalShelf"].ToString();
            //txtValuationClass.Text = ds.Tables[0].Rows[0]["ValuationClass"].ToString();
            //txtStoragecondition.Text = ds.Tables[0].Rows[0]["Storagecondition"].ToString();
            #endregion

            #region Step3
            //Commnented For GST
            //txtTaxDataVAT.Text = ds.Tables[0].Rows[0]["TaxDataVAT"].ToString();
            //txtMRPAbatement.Text = ds.Tables[0].Rows[0]["MRPAbatement"].ToString();
            //txtED.Text = ds.Tables[0].Rows[0]["ExciseDuty"].ToString();
            txtMaterialTarriffClassification.Text = ds.Tables[0].Rows[0]["MaterialTarriff"].ToString();
            txtBrand.Text = ds.Tables[0].Rows[0]["Brand"].ToString();
            ddlCommissionGroup.SelectedValue = ds.Tables[0].Rows[0]["CommissionGroup"].ToString();
            try
            { ddlGSTType.SelectedValue = ds.Tables[0].Rows[0]["GSTType"].ToString(); }
            catch
            { }

            #endregion

            #region step4
            ddlMaterialGroup.SelectedValue = ds.Tables[0].Rows[0]["MaterialGroup"].ToString();
            ddlMaterialGroup1.SelectedValue = ds.Tables[0].Rows[0]["MaterialGroup1"].ToString();
            ddlMaterialGroup3.SelectedValue = ds.Tables[0].Rows[0]["MaterialGroup2"].ToString();
            ddlMaterialGroup3.SelectedValue = ds.Tables[0].Rows[0]["MaterialGroup3"].ToString();
            ddlMaterialGroup4.SelectedValue = ds.Tables[0].Rows[0]["MaterialGroup4"].ToString();
            ddlMaterialGroup5.SelectedValue = ds.Tables[0].Rows[0]["MaterialGroup5"].ToString();
            ddlMaterialFreightGroup.SelectedValue = ds.Tables[0].Rows[0]["MaterialFreightGroup"].ToString();

            #endregion

            #region step5
            ddlBaseUOM.SelectedValue = ds.Tables[0].Rows[0]["UOMID"].ToString();
            try
            {
                ddlSalesUnit.SelectedValue = ds.Tables[0].Rows[0]["AltUOM1"].ToString();
            }
            catch
            {

            }
            //  txtAltUOM1.Text = ds.Tables[0].Rows[0]["AltUOM1"].ToString();
            txtAltUOM2.Text = ds.Tables[0].Rows[0]["SalesUnitQty"].ToString();
            try
            {
                ddlSalesUnittwo.SelectedValue = ds.Tables[0].Rows[0]["AltUOM2"].ToString();
            }
            catch
            {

            }

            //txtAltUOM3.Text = ds.Tables[0].Rows[0]["AltUOM3"].ToString();
            txtAltUOM4.Text = ds.Tables[0].Rows[0]["SalesUnitQty2"].ToString();
            //txtAltUOM5.Text = ds.Tables[0].Rows[0]["AltUOM5"].ToString();
            //   txtAltUOM6.Text = ds.Tables[0].Rows[0]["AltUOM6"].ToString();

            #endregion

            #region step6
            ddlWeightUnit.SelectedValue = ds.Tables[0].Rows[0]["WeightUnit"].ToString();
            txtGrossWeight.Text = ds.Tables[0].Rows[0]["GrossWeight"].ToString();
            txtNetWeight.Text = ds.Tables[0].Rows[0]["NetWeight"].ToString();

            #endregion


        }


        private void FillDivisionDD()
        {
            DataSet ds1 = new DataSet();
            ds1 = productMaster1DataAccess.GetDivision();
            ddlDivision.DataSource = ds1.Tables[0];
            ddlDivision.DataTextField = "Description";
            ddlDivision.DataValueField = "ID";
            ddlDivision.DataBind();
        }

        private void FillCommission()
        {
            DataSet ds1 = new DataSet();
            ds1 = productMaster1DataAccess.GetCommission();
            ddlCommissionGroup.DataSource = ds1.Tables[0];
            ddlCommissionGroup.DataTextField = "ComissionGroup";
            ddlCommissionGroup.DataValueField = "ID";
            ddlCommissionGroup.DataBind();
        }

        private void FillSalesUnitDD()
        {
            DataSet ds1 = new DataSet();
            ds1 = productMaster1DataAccess.GetAltUnitOfMeasure();

            ddlSalesUnit.DataSource = ds1.Tables[0];
            ddlSalesUnit.DataTextField = "UOMName";
            ddlSalesUnit.DataValueField = "UOMID";
            ddlSalesUnit.DataBind();

            ddlSalesUnittwo.DataSource = ds1.Tables[0];
            ddlSalesUnittwo.DataTextField = "UOMName";
            ddlSalesUnittwo.DataValueField = "UOMID";
            ddlSalesUnittwo.DataBind();

        }

        private void FillddlSalesOrgtDD()
        {
            DataSet ds1 = new DataSet();
            ds1 = productMaster1DataAccess.GetddlSalesOrg();
            ddlSalesOrg.DataSource = ds1.Tables[0];
            ddlSalesOrg.DataTextField = "Description";
            ddlSalesOrg.DataValueField = "SalesOrganisationID";
            ddlSalesOrg.DataBind();
        }

        private void FillBaseUOMDD()
        {
            DataSet ds1 = new DataSet();
            ds1 = productMaster1DataAccess.GetUnitOfMeasure();
            ddlBaseUOM.DataSource = ds1.Tables[0];
            ddlBaseUOM.DataTextField = "UOMName";
            ddlBaseUOM.DataValueField = "UOMID";
            ddlBaseUOM.DataBind();

        }

        private void FillWeight()
        {
            DataSet ds1 = new DataSet();
            ds1 = productMaster1DataAccess.GetUnitOfMeasure();
            ddlWeightUnit.DataSource = ds1.Tables[0];
            ddlWeightUnit.DataTextField = "UOMName";
            ddlWeightUnit.DataValueField = "UOMID";
            ddlWeightUnit.DataBind();

        }

        private void FillStatet()
        {
            DataSet ds1 = new DataSet();
            ds1 = productMaster1DataAccess.GetStateCode();
            //ddlStateID.DataSource = ds1.Tables[0];
            //ddlStateID.DataTextField = "Description";
            //ddlStateID.DataValueField = "DistributerStateCode";
            //ddlStateID.DataBind();

        }

        private void FillDistChannel()

        {
            DataSet ds1 = new DataSet();
            ds1 = productMaster1DataAccess.GetDistChannel();
            ddlDistChannel.DataSource = ds1.Tables[0];
            ddlDistChannel.DataTextField = "Description";
            ddlDistChannel.DataValueField = "DistributionChannelID";
            ddlDistChannel.DataBind();

        }

        private void FillDropDown()
        {
            DataSet ds1 = new DataSet();
            ds1 = productMaster1DataAccess.FillDropdown();
            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlMaterialGroup.DataSource = ds1.Tables[0];
                ddlMaterialGroup.DataTextField = "MaterialGroup";
                ddlMaterialGroup.DataValueField = "ID";
                ddlMaterialGroup.DataBind();
                ddlMaterialGroup.DataBind();
            }
            if (ds1.Tables[1].Rows.Count > 0)
            {
                ddlMaterialGroup1.DataSource = ds1.Tables[1];
                ddlMaterialGroup1.DataTextField = "MaterialGroup";
                ddlMaterialGroup1.DataValueField = "ID";
                ddlMaterialGroup1.DataBind();
            }

            if (ds1.Tables[2].Rows.Count > 0)
            {
                ddlMaterialGroup2.DataSource = ds1.Tables[2];
                ddlMaterialGroup2.DataTextField = "MaterialGroup";
                ddlMaterialGroup2.DataValueField = "ID";
                ddlMaterialGroup2.DataBind();
            }

            if (ds1.Tables[3].Rows.Count > 0)
            {
                ddlMaterialGroup3.DataSource = ds1.Tables[3];
                ddlMaterialGroup3.DataTextField = "MaterialGroup";
                ddlMaterialGroup3.DataValueField = "ID";
                ddlMaterialGroup3.DataBind();
            }

            if (ds1.Tables[4].Rows.Count > 0)
            {
                ddlMaterialGroup4.DataSource = ds1.Tables[4];
                ddlMaterialGroup4.DataTextField = "MaterialGroup";
                ddlMaterialGroup4.DataValueField = "ID";
                ddlMaterialGroup4.DataBind();
            }

            if (ds1.Tables[5].Rows.Count > 0)
            {
                ddlMaterialGroup5.DataSource = ds1.Tables[5];
                ddlMaterialGroup5.DataTextField = "MaterialGroup";
                ddlMaterialGroup5.DataValueField = "ID";
                ddlMaterialGroup5.DataBind();
            }

            if (ds1.Tables[6].Rows.Count > 0)
            {
                ddlMaterialFreightGroup.DataSource = ds1.Tables[6];
                ddlMaterialFreightGroup.DataTextField = "MaterialGroup";
                ddlMaterialFreightGroup.DataValueField = "ID";
                ddlMaterialFreightGroup.DataBind();
            }
        }

        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetItems(string prefixText, int count)
        //{

        //    DataSet dsDetails = new DataSet();
        //    SqlParameter[] parameter = new SqlParameter[2];

        //    parameter[0] = new SqlParameter("@prefixText", prefixText);
        //    parameter[1] = new SqlParameter("@selectDetails", null);
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetItemsForPO", parameter);
        //    List<string> ItemCodes = new List<string>();
        //    string items;
        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {
        //        items = row["ModelNo"].ToString();

        //        ItemCodes.Add(items);
        //    }

        //    return ItemCodes;
        //}

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveProduct();

        }

        protected void btnBACK_Click(object sender, EventArgs e)
        {
            Response.Redirect("ProductList.aspx");
        }

        private void SaveProduct()
        {
            productMasterDTO.Materialcode = txtMaterialcode.Text;
            productMasterDTO.MaterialDescription = txtMaterialDescription.Text;
            productMasterDTO.ForPrintingonInvoice = txtForPrintingonInvoice.Text;
            productMasterDTO.ActualProductCode = txtActualProductCode.Text;
            productMasterDTO.OriginalNomenclatureoftheProduct = txtOriginalNomenclatureoftheProduct.Text;
            productMasterDTO.Division = ddlDivision.SelectedValue.ToString();

            //if (ddlDivision.SelectedValue != null && ddlDivision.SelectedValue != "0")
            //{
            //    productMasterDTO.BaseUOM = Convert.ToInt32(ddlBaseUOM.SelectedValue.ToString());
            //}
            //else
            //{
            //    ddlBaseUOM.SelectedValue = "1";
            //}
            productMasterDTO.SlaesOrg = ddlSalesOrg.SelectedValue.ToString();
            productMasterDTO.DistrChannel = ddlDistChannel.SelectedValue.ToString();
            //    productMasterDTO.SalesUnit = txtSalesUnit.Text;
            //productMasterDTO.ProductionLeadTime = txtProductionLeadTime.Text;
            //productMasterDTO.BatchManagement = txtBatchManagement.Text;
            //productMasterDTO.GRprocessingtime = txtGRprocessingtime.Text;
            //productMasterDTO.SafetyStockRequired = txtSafetyStockRequired.Text;
            //productMasterDTO.MinimumShelfLife = txtMinimumShelfLife.Text;
            //productMasterDTO.TotalShelf = txtTotalShelfLifeinNumberofDays.Text;
            //productMasterDTO.ValuationClass = txtValuationClass.Text;
            //productMasterDTO.Storagecondition = txtStoragecondition.Text;
            //Commnented For GST
            //productMasterDTO.TaxDataVAT = txtTaxDataVAT.Text;
            //productMasterDTO.MRPAbatement = txtMRPAbatement.Text;
            //productMasterDTO.ExciseDuty = txtED.Text;
            productMasterDTO.MaterialTarriff = txtMaterialTarriffClassification.Text;
            productMasterDTO.Brand = txtBrand.Text;
            productMasterDTO.CommissionGroup = ddlCommissionGroup.SelectedValue.ToString();
            productMasterDTO.MaterialGroup = ddlMaterialGroup.SelectedValue.ToString();
            productMasterDTO.MaterialGroup1 = ddlMaterialGroup1.SelectedValue.ToString();
            productMasterDTO.MaterialGroup2 = ddlMaterialGroup2.SelectedValue.ToString();
            productMasterDTO.MaterialGroup3 = ddlMaterialGroup3.SelectedValue.ToString();
            productMasterDTO.MaterialGroup4 = ddlMaterialGroup4.SelectedValue.ToString();
            productMasterDTO.MaterialGroup5 = ddlMaterialGroup5.SelectedValue.ToString();
            productMasterDTO.MaterialFreightGroup = ddlMaterialFreightGroup.Text;

            if (ddlBaseUOM.SelectedValue != null && ddlBaseUOM.SelectedValue != "0")
            {
                productMasterDTO.BaseUOM = Convert.ToInt32(ddlBaseUOM.SelectedValue.ToString());
            }
            else
            {
                ddlBaseUOM.SelectedValue = "1";
            }

            if (ddlSalesUnit.SelectedValue != null && ddlSalesUnit.SelectedValue != "0")
            {
                productMasterDTO.AltUOM1 = ddlSalesUnit.SelectedValue.ToString();
            }
            else
            {
                ddlSalesUnit.SelectedValue = "1";
            }
            productMasterDTO.SalesUnitQty = txtAltUOM2.Text;


            if (ddlSalesUnittwo.SelectedValue != null && ddlSalesUnittwo.SelectedValue != "0")
            {
                productMasterDTO.SalesUnittwo = ddlSalesUnittwo.SelectedValue.ToString();
            }
            else
            {
                ddlSalesUnittwo.SelectedValue = "1";
            }

            //productMasterDTO.AltUOM3 = txtAltUOM3.Text;
            productMasterDTO.AltUOM3 = txtAltUOM4.Text;
            //productMasterDTO.AltUOM5 = txtAltUOM5.Text;
            //     productMasterDTO.AltUOM6 = txtAltUOM6.Text;
            productMasterDTO.WeightUnit = ddlWeightUnit.SelectedValue.ToString();
            productMasterDTO.GrossWeight = txtGrossWeight.Text;
            productMasterDTO.NetWeight = txtNetWeight.Text;
            productMasterDTO.ItemID = txtProductId.Text;
            // productMasterDTO.StateID = ddlStateID.SelectedValue.ToString();

            //if (ddlStateID.SelectedValue != null && ddlStateID.SelectedValue != "0")
            //{
            //    productMasterDTO.StateID = ddlStateID.SelectedValue.ToString();
            //}
            //else
            //{
            try
            {
                //  ddlStateID.SelectedValue = "1";
                //  productMasterDTO.StateID = ddlStateID.SelectedValue.ToString();
            }
            catch
            {

            }
            //}
            productMasterDTO.GSTType = ddlGSTType.SelectedValue.ToString();
            int result = 0;
            if (Convert.ToInt32(txtProductId.Text) > 0)
            {
                //update
                result = productMaster1DataAccess.UpdateProduct(productMasterDTO);
                if (result == 1)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                }
                else
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                }
            }
            else
            {
                //insert
                DataSet result1 = productMaster1DataAccess.InsertProductDetails(productMasterDTO);
                txtProductId.Text = result1.Tables[0].Rows[0]["ItemID"].ToString();

                if (Convert.ToInt32(txtProductId.Text) > 0)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                }
                else
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                }
            }


            Response.Redirect("ProductList.aspx");
        }


    }
}