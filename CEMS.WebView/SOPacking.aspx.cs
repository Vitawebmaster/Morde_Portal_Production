using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;
using DataAccess;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class SOPacking : System.Web.UI.Page
    {
        DataTable dtPart = new DataTable();
        SOPackingDataAccess sOPackingDataAccess = new SOPackingDataAccess();
        SoPackingDTO soPackingDTO = new SoPackingDTO();
        int SoPackingHeaderID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //GetDealerName();
                Session.Remove("Packing");
                string dID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                Session["DealerID"] = dID.ToString();
                FillPackagingmaterial();
            }
        }

        //private void GetDealerName()
        //{
        //    Dealer_360DataAccess d360ds = new Dealer_360DataAccess();
        //    Dealer_360DTO d360DTO = new Dealer_360DTO();

        //    string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
        //    string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
        //    if (DID == "1")
        //    {
        //        d360DTO.UserId = "";
        //    }
        //    else
        //    {
        //        d360DTO.UserId = UID;
        //    }
        //    DataSet ds = d360ds.FillDealerName(d360DTO);
        //    try
        //    {
        //        if (Common.IsValidDataSet(ds))
        //        {
        //            ddlDistributor.DataSource = ds;
        //            ddlDistributor.DataTextField = "DealerName";
        //            ddlDistributor.DataValueField = "DealerID";
        //            ddlDistributor.DataBind();
        //        }
        //        else
        //        {
        //            ddlDistributor.DataSource = null;
        //            ddlDistributor.DataBind();
        //        }
        //    }
        //    catch
        //    {

        //    }
        //}

        private void FillPackagingmaterial()
        {
            try
            {
                DataSet ds = SOPackingDataAccess.Packagingmaterial();
                if (Common.IsValidDataSet(ds))
                {
                    ddlPackingMaterial.DataSource = ds;
                    ddlPackingMaterial.DataTextField = "Material";
                    ddlPackingMaterial.DataValueField = "ID";
                    ddlPackingMaterial.DataBind();
                }
                else
                {
                    ddlPackingMaterial.DataSource = null;
                    ddlPackingMaterial.DataBind();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void ddlPackingMaterial_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillPackagingType(ddlPackingMaterial.SelectedValue.ToString());
        }

        private void FillPackagingType(string PackingMaterialID)
        {
            try
            {
                DataSet ds = SOPackingDataAccess.PackagingType(PackingMaterialID);
                if (Common.IsValidDataSet(ds))
                {
                    ddlMaterialType.DataSource = ds;
                    ddlMaterialType.DataTextField = "MaterialType";
                    ddlMaterialType.DataValueField = "ID";
                    ddlMaterialType.DataBind();
                }
                else
                {
                    ddlMaterialType.DataSource = null;
                    ddlMaterialType.DataBind();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void BtnView_Click(object sender, EventArgs e)
        {
            ViewBillNumber();
        }

        private void ViewBillNumber()
        {
            try
            {
                DataSet ds = SOPackingDataAccess.FillGrid(Session["DealerID"].ToString(), txtBillNo.Text);
                if (Common.IsValidDataSet(ds))
                {
                    gvPacking.DataSource = ds;
                    gvPacking.DataBind();
                    btnPack.Visible = true;
                    //btnUnpack.Visible = true;
                }
                else
                {
                    gvPacking.DataSource = null;
                    gvPacking.DataBind();
                    btnPack.Visible = false;
                    //btnUnpack.Visible = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void btnPack_Click(object sender, EventArgs e)
        {
            int count = 0;
            foreach (GridViewRow row in gvPacking.Rows)
            {
                CheckBox chboxGrid = (CheckBox)row.FindControl("chboxGrid");
                HiddenField hfBillItemId = (HiddenField)row.FindControl("hfBillItemId");
                Label lblBillNumber = (Label)row.FindControl("lblBillNumber");
                HiddenField hfItemID = (HiddenField)row.FindControl("hfItemID");
                Label lblBilledQty = (Label)row.FindControl("lblBilledQty");
                string packingMaterial = ddlPackingMaterial.SelectedItem.Text;
                string packingMaterialID = ddlPackingMaterial.SelectedValue;
                string materialType = ddlMaterialType.SelectedItem.Text;
                string materialTypeID = ddlMaterialType.SelectedValue;
                if (chboxGrid.Checked)
                {
                    count++;
                    InsertItemsToTempTable(hfBillItemId.Value, lblBillNumber.Text, hfItemID.Value, lblBilledQty.Text, packingMaterial.ToString(), materialType.ToString(), packingMaterialID, materialTypeID);
                    //clearPartsData();
                }
            }
            if (count == 0)
            {
                uscMsgBox1.AddMessage("Please Select One Record.", uscMsgBox.enmMessageType.Attention);
            }
        }

        private void InsertItemsToTempTable(string BillItemId, string BillNumber, string ItemID, string BilledQty, string packingMaterial, string materialType, string packingMaterialID, string materialTypeID)
        {
            Session["BillItemId"] = BillItemId + "|";
            Session["BillNumber"] = BillNumber + "|";
            Session["ItemID"] = ItemID + "|";
            Session["BilledQty"] = BilledQty + "|";
            Session["packingMaterial"] = packingMaterial + "|";
            Session["materialType"] = materialType + "|";

            Session["packingMaterialID"] = packingMaterialID + "|";
            Session["materialTypeID"] = materialTypeID + "|";
            CreateTablePart();
        }

        private void clearPartsData()
        {
            ddlPackingMaterial.SelectedIndex = -1;
            ddlMaterialType.SelectedIndex = -1;
            Session["BillItemId"] = null;
            Session["BillNumber"] = null;
            Session["ItemID"] = null;
            Session["BilledQty"] = null;
            Session["packingMaterial"] = null;
            Session["materialType"] = null;

            Session["packingMaterialID"] = null;
            Session["materialTypeID"] = null;
        }

        private void CreateTablePart()
        {
            int Count = 0;
            string[] sa = Session["BillItemId"].ToString().Split('|');
            string[] sb = Session["BillNumber"].ToString().Split('|');
            string[] sc = Session["ItemID"].ToString().Split('|');
            string[] sd = Session["BilledQty"].ToString().Split('|');
            string[] se = Session["packingMaterial"].ToString().Split('|');
            string[] sf = Session["materialType"].ToString().Split('|');

            string[] sg = Session["packingMaterialID"].ToString().Split('|');
            string[] sh = Session["materialTypeID"].ToString().Split('|');

            int recordnum = sa.Length;
            int count = 0;
            dtPart = (DataTable)Session["Packing"];
            if (dtPart != null)
            {
                count = dtPart.Rows.Count;
            }
            else
            {
                createTableForPart();
            }


            for (int j = 0; j < recordnum - 1; j++)
            {
                DataRow dr = dtPart.NewRow();
                dr["ID"] = (count + 1).ToString();
                dr["BillItemId"] = sa[j].ToString();
                dr["BillNumber"] = sb[j].ToString();
                dr["ItemID"] = sc[j].ToString();
                dr["BilledQty"] = sd[j].ToString();
                dr["packingMaterial"] = se[j].ToString();
                dr["materialType"] = sf[j].ToString();

                dr["packingMaterialID"] = sg[j].ToString();
                dr["materialTypeID"] = sh[j].ToString();
                dtPart.Rows.Add(dr);
                bool result = false;
                result = sOPackingDataAccess.UpdatePackingStatus(sa[j].ToString());
                count++;
            }
            if (count >= 2)
            {
                //ddlPackingMaterial.SelectedIndex = -1;
                //ddlMaterialType.SelectedIndex = -1;
            }
            else
            {
                ddlPackingMaterial.SelectedIndex = -1;
                ddlMaterialType.SelectedIndex = -1;
            }
            Session["Packing"] = dtPart;
            if (Session["Packing"] != null)
            {
                btnUnpack.Visible = true;
                btnsubmit.Visible = true;
                CtrlUCPacking.Bind(dtPart);
                ViewBillNumber();
            }
            else
            {
                btnUnpack.Visible = false;
                btnsubmit.Visible = false;
            }

        }

        public DataTable createTableForPart()
        {
            dtPart = new DataTable();
            dtPart.Columns.Add("ID");
            dtPart.Columns.Add("BillItemId");
            dtPart.Columns.Add("BillNumber");
            dtPart.Columns.Add("ItemID");
            dtPart.Columns.Add("BilledQty");
            dtPart.Columns.Add("packingMaterial");
            dtPart.Columns.Add("materialType");
            dtPart.Columns.Add("packingMaterialID");
            dtPart.Columns.Add("materialTypeID");
            return dtPart;
        }

        protected void btnUnpack_Click(object sender, EventArgs e)
        {
            DataTable dtPacking = (DataTable)Session["Packing"];
            if (dtPacking.Rows != null && dtPacking.Rows.Count > 0)
            {
                string[] array = new string[dtPacking.Rows.Count];
                string ids = null;
                for (int i = 0; i < dtPacking.Rows.Count; i++)
                {
                    array[i] = dtPacking.Rows[i]["BillItemId"].ToString();
                    //ids = ids + array[i] + ",";
                    //ids = "'"+ array[i] + "'";
                    ids = array[i];
                    if (ids != "")
                    {
                        bool result = sOPackingDataAccess.UpdateUnPackingStatus(ids);
                        //ids = "";
                    }
                }
                //string Id = ids;
                //Id = Id.Substring(0, Id.Length -1);
            }
            Session.Remove("Packing");
            btnUnpack.Visible = false;
            btnsubmit.Visible = false;
            CtrlUCPacking.Bind(dtPart);
            ViewBillNumber();
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            //int resultPPR = 0;
            bool result = false;
            try
            {
                if (Session["Packing"] != null)
                {
                    DataSet ds = sOPackingDataAccess.InsertHeaderRecord(txtBillNo.Text, ddlPackingMaterial.SelectedValue, ddlMaterialType.SelectedValue);
                    if (ds != null)
                    {
                        SoPackingHeaderID = Convert.ToInt32(ds.Tables[0].Rows[0]["HeaderID"].ToString());
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Ooops!!! Some Issue Occured!!!!')", true);
                    }

                    if (Session["Packing"] != null)
                    {
                        DataTable dtSoPackingDetails = (DataTable)Session["Packing"];
                        for (int i = 0; i < dtSoPackingDetails.Rows.Count; i++)
                        {
                            soPackingDTO.SoPackingHeaderID = SoPackingHeaderID.ToString();
                            soPackingDTO.BillItemId = dtSoPackingDetails.Rows[i]["BillItemId"].ToString();
                            soPackingDTO.BillNumber = dtSoPackingDetails.Rows[i]["BillNumber"].ToString();
                            soPackingDTO.ItemID = dtSoPackingDetails.Rows[i]["ItemID"].ToString();
                            soPackingDTO.BilledQty = dtSoPackingDetails.Rows[i]["BilledQty"].ToString();
                            soPackingDTO.packingMaterial = dtSoPackingDetails.Rows[i]["packingMaterialID"].ToString();
                            soPackingDTO.materialType = dtSoPackingDetails.Rows[i]["materialTypeID"].ToString();
                            result = sOPackingDataAccess.InsertSOPackingDetails(soPackingDTO);
                        }
                        if (result == true)
                        {
                            uscMsgBox1.AddMessage("Record submitted successfully and your Packing Id is : " + SoPackingHeaderID + "", uscMsgBox.enmMessageType.Success);
                            ClearFields();
                        }
                        else
                        {
                            uscMsgBox1.AddMessage("Oops some issue occured your record not submitted.", uscMsgBox.enmMessageType.Error);
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void ClearFields()
        {
            txtBillNo.Text = "";
            ddlPackingMaterial.SelectedIndex = -1;
            ddlMaterialType.SelectedIndex = -1;
            CtrlUCPacking.Bind(dtPart);
            btnUnpack.Visible = false;
            btnsubmit.Visible = false;
            Session.Remove("Packing");
            gvPacking.DataSource = null;
            gvPacking.DataBind();
        }
    }
}