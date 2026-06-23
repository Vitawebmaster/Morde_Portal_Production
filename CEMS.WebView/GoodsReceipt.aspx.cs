using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.Utility.BusinessComponentUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using CEMS.WebView.ViewModel;
using CEMS.DataAccess;
using CEMS.WebView.ExtensionMethod;
using CEMS.WebView.UserControls;

public partial class GoodsReceipt : System.Web.UI.Page
{
    GoodsReceiptDTO goodsreceiptdto = new GoodsReceiptDTO();
    IGoodsReceiptPresenter goodsreceiptPresenter = (new Resolver()).ResolverGoodsReceiptPresenter();
    string strSearch = "";
    DataTable dtPart = new DataTable();
    string searchval;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
     
            FillWareHouseDD();
            FillVendorStateNameDD();
            fillVendorDistrictDD("");
            btnSubmit.Visible = false;
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Goods Receipt";
            if (Request.QueryString["InvoiceNo"] != null)
            {
                int InvoiceNo = Convert.ToInt32(Crypts.Decrypt(Request.QueryString["InvoiceNo"].ToString()));
                txtInvoiceNo.Text = Convert.ToInt32(InvoiceNo).ToString();
                txtInvoiceNo.Enabled = false;

                //btnBack.Visible = true;
            }

            else if (Request.QueryString["GRID"] != null && Request.QueryString["CommandType"] == "View")
            {
                if (Convert.ToInt32(Request.QueryString["GRID"].ToString()) > 0)
                {
                    int GRID = Convert.ToInt32(Request.QueryString["GRID"].ToString());
                    ViewGRData(GRID);

                }
            }
            else
            {
                FillGrid(searchval);
            }

           



        }
    }

    private void FillWareHouseDD()
    {

        try
        {
            goodsreceiptdto.DealerID = CookieInformationExtesionMethod.GetCookieInfo().DealerId;
        }
        catch
        {
            Response.Redirect("Logout.aspx");
        }
        DataSet ds = goodsreceiptPresenter.GetWareHouseName(goodsreceiptdto);
        if (Common.IsValidDataSet(ds))
        {
            ddlWareHouseName.DataSource = ds;
            ddlWareHouseName.DataTextField = "WHName";
            ddlWareHouseName.DataValueField = "WHID";
            ddlWareHouseName.DataBind();
        }
        else
        {
            ddlWareHouseName.DataSource = null;
            ddlWareHouseName.DataBind();
        }
        //  ddlWareHouseName.Items.Insert(0, "Select");
    }


    private void FillVendorStateNameDD()
    {
        DataSet ds = goodsreceiptPresenter.GetStateName();
        if (Common.IsValidDataSet(ds))
        {
            ddlVendorState.DataSource = ds;
            ddlVendorState.DataTextField = "State";
            ddlVendorState.DataValueField = "StateID";
            ddlVendorState.DataBind();
        }
        else
        {
            ddlVendorState.DataSource = null;
            ddlVendorState.DataBind();
        }
        ddlVendorState.Items.Insert(0, "Select");
    }

    private void fillVendorDistrictDD(string p)
    {

        goodsreceiptdto.p = p;
        DataSet ds = goodsreceiptPresenter.GetDistrictName(goodsreceiptdto);//p
        if (Common.IsValidDataSet(ds))
        {
            ddlVendorDistrict.DataSource = ds;
            ddlVendorDistrict.DataTextField = "DistrictName";
            ddlVendorDistrict.DataValueField = "DistrictID";
            ddlVendorDistrict.DataBind();
        }
        else
        {
            ddlVendorDistrict.DataSource = null;
            ddlVendorDistrict.DataBind();
        }
        ddlVendorDistrict.Items.Insert(0, "Select");
    }



    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int counter = 0;
        CheckBox chkbox = new CheckBox();
        int Rows = gvGoodReceipt.Rows.Count;
        int RowIndex = 0;
        var listOfGoodsReceiptDto = new List<GoodsReceiptDTO>();

        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvGoodReceipt.Rows[i].FindControl("chkbox");

            if (chkbox.Checked)
            {
                RowIndex = i;
                counter++;

            }
        }
        if (counter == 0)
        {
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Checkbox')", true);
            //panelFailiure.Visible = false;
            //panelSuccess.Visible = false;
            //DisplayMeassges("Please Select Checkbox", "FailuerMessage");
            uscMsgBox1.AddMessage("Please Select Checkbox!!!", uscMsgBox.enmMessageType.Attention);
        }

        else
        {

            foreach (GridViewRow row in gvGoodReceipt.Rows)
            {
                chkbox = (CheckBox)row.FindControl("chkbox");

                if (chkbox.Checked)
                {
                    TextBox txtReceivedQty = (TextBox)row.FindControl("txtReceivedQty");
                    TextBox txtShortQty = (TextBox)row.FindControl("txtShortQty");

                    if (txtReceivedQty != null && Convert.ToDecimal(txtReceivedQty.Text) > 0)
                    {
                        if (txtShortQty.Text != "")
                        {
                            listOfGoodsReceiptDto = IsShortAndReceivedQunatityMatchWithInvoiceQuantity(row, Convert.ToDecimal(txtReceivedQty.Text), listOfGoodsReceiptDto);
                        }
                        else
                        {
                            listOfGoodsReceiptDto = IsReceivedQunatityMatchWithInvoiceQuantity(row, Convert.ToDecimal(txtReceivedQty.Text), listOfGoodsReceiptDto);
                        }
                    }
                    //  GetInvoicedetails(strSearch, CookieInformationExtesionMethod.GetCookieInfo().DealerId);
                }
            }
            //insert GoodsReceipt
            //obj is list Of listOfGoodsReceiptDto

            SaveGoodsReceipt(listOfGoodsReceiptDto);

        }

    }

    private void SaveGoodsReceipt(List<GoodsReceiptDTO> listOfGoodsReceiptDTO)
    {
        int POReceiptID = 0;
        int GoodReceiptNo = 0;
        string Message = "";
        var validItmes = listOfGoodsReceiptDTO.Where(model => model.IsValidItem == true).ToList();
        var inValidItems = listOfGoodsReceiptDTO.Where(model => model.IsValidItem == false).ToList();

        //case - 1
        if (validItmes.Count > 0)
        {
            var GoodsReceipt = new GoodReceiptInsertDataAccess();
            var goodsReceiptheader = validItmes.First();

            DataSet ds = GoodsReceipt.GetGoodReceipt(goodsReceiptheader);
            if (ds != null && ds.Tables.Count > 0)
            {
                //insert header
                POReceiptID = Convert.ToInt32(ds.Tables[0].Rows[0]["POReceiptID"].ToString());
                GoodReceiptNo = Convert.ToInt32(ds.Tables[0].Rows[0]["GoodReceiptNo"].ToString());

                foreach (var item in validItmes)
                {
                    //insert details
                    //insert stock
                    goodsreceiptdto.InvoiceDetailID = item.InvoiceDetailID;
                    goodsreceiptdto.ItemNo = item.ItemNo;
                    goodsreceiptdto.InvoiceNo = item.InvoiceNo;
                    goodsreceiptdto.SAPItemNo = item.SAPItemNo;
                    goodsreceiptdto.lblPortalPOItemID = item.lblPortalPOItemID;
                    goodsreceiptdto.ItemDesc = item.Description;
                    goodsreceiptdto.UOMID = item.UOMID;
                    goodsreceiptdto.POQty = item.POQty;
                    goodsreceiptdto.InvoiceQty = item.InvoiceQty;
                    goodsreceiptdto.DamagedQty = item.DamagedQty;
                    goodsreceiptdto.ReceiptQty = item.ReceiptQty;
                    goodsreceiptdto.GoodReceiptNo = GoodReceiptNo;
                    goodsreceiptdto.ShortQty = item.ShortQty;
                    goodsreceiptdto.POReceiptID = POReceiptID.ToString();
                    goodsreceiptdto.POPoratlID = item.POPoratlID;
                    goodsreceiptdto.PartNumber = item.PartNumber;

                    GoodsReceipt.GetGRItemDetails(goodsreceiptdto);


                    goodsreceiptdto.Description = item.Description;
                    goodsreceiptdto.WHID = item.WHID;
                    goodsreceiptdto.DealerID = item.DealerID;
                    goodsreceiptdto.UOM = item.UOM;
                    goodsreceiptdto.ReceiptQty = item.ReceiptQty;
                    GoodsReceipt.InsertStockItem(goodsreceiptdto);


                    goodsreceiptdto.invoiceid = item.invoiceid;


                    GoodsReceipt.GetMAP(goodsreceiptdto);



                }
            }
            //Message = "Goods Receipt Posted For Invoice Number" + goodsreceiptdto.InvoiceNo;
            btnSubmit.Visible = false;
            //DisplayMeassges(Message, "SuccessMessage");
            uscMsgBox1.AddMessage("Goods Receipt Posted For Invoice Number" + goodsreceiptdto.InvoiceNo, uscMsgBox.enmMessageType.Success);
            gvGoodReceipt.DataSource = null;
            gvGoodReceipt.DataBind();

        }

        //case - 2
        if (inValidItems.Count > 0)
        {
            //Message = "Goods Receipt Not Posted For Invoice Number" + goodsreceiptdto.InvoiceNo;
            //DisplayMeassges(Message, "Failuer");
            uscMsgBox1.AddMessage("Goods Receipt not Posted For Invoice Number" + goodsreceiptdto.InvoiceNo, uscMsgBox.enmMessageType.Error);
        }

    }

    //private void DisplayMeassges(List<GoodsReceiptDTO> listOfValidGoodsReceiptDTO, List<GoodsReceiptDTO> listOfInValidGoodsReceiptDTO)
    //{
    //    //construct the message
    //    ConstructSuccessMessage();
    //    ConstructFailiureMessage();
    //    UpdatePanel3.Update();
    //}


    private List<GoodsReceiptDTO> IsShortAndReceivedQunatityMatchWithInvoiceQuantity(GridViewRow row, decimal receivedQuantity, List<GoodsReceiptDTO> listOfGoodsReceiptDto)
    {

        int POReceiptID = 0;
        int GoodReceiptNo = 0;
        int dealerId=0;
        try
        {
             dealerId = CookieInformationExtesionMethod.GetCookieInfo().DealerId;
        }
        catch
        {
            Response.Redirect("Logout.aspx");
        }
         //Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
        Label lblInvoiceQty = (Label)row.FindControl("lblInvoiceQty");
        TextBox txtShortQty = (TextBox)row.FindControl("txtShortQty");
        Label lblPortalPOItemID = (Label)row.FindControl("lblPortalPOItemID");
        Label lblInvoiceID = (Label)row.FindControl("lblInvoiceID");
        Label lblInvoiceDetailID = (Label)row.FindControl("lblInvoiceDetailID");
        Label lblItemNo = (Label)row.FindControl("lblItemNo");
        Label lblInvoiceNo = (Label)row.FindControl("lblInvoiceNo");
        Label lblSAPItemNo = (Label)row.FindControl("lblSAPItemNo");
        Label lblItemDesc = (Label)row.FindControl("lblItemDesc");
        Label lblUOMID = (Label)row.FindControl("lblUOMID");
        Label lblQty = (Label)row.FindControl("lblQty");
        Label lblItemID = (Label)row.FindControl("lblItemID");
        TextBox txtReceivedQty = (TextBox)row.FindControl("txtReceivedQty");
        TextBox txtDamagedQty = (TextBox)row.FindControl("txtDamagedQty");
        if (txtShortQty.Text == "")
        {
            txtShortQty.Text = "0";
        }
        var result = (receivedQuantity + Convert.ToDecimal(txtShortQty.Text));

        if (result == Convert.ToDecimal(lblInvoiceQty.Text))
        {
            //valid Item - Header and Details

            GoodsReceiptDTO obj = new GoodsReceiptDTO();
            obj.IsValidItem = true;
            obj.WHID = ddlWareHouseName.SelectedValue;
            obj.InvoiceNo = txtInvoiceNo.Text;
            obj.POPoratlID = Convert.ToInt32(Session["POID"]);
            obj.InvoiceDetailID = Convert.ToInt32(lblInvoiceDetailID.Text);
            obj.DealerID = dealerId;

            //fill details
            obj.ItemNo = lblItemNo.Text;
            obj.InvoiceNo = lblInvoiceNo.Text;
            obj.SAPItemNo = lblSAPItemNo.Text;
            obj.lblPortalPOItemID = lblPortalPOItemID.Text;
            obj.ItemDesc = lblItemDesc.Text;
            obj.UOMID = Convert.ToInt32(lblUOMID.Text);
            if (lblQty.Text != "")
            {
                obj.POQty = Convert.ToDecimal(lblQty.Text);
            }
            else
            {
                obj.POQty = 0;
            }
            obj.InvoiceQty = Convert.ToDecimal(lblInvoiceQty.Text);
            if (txtDamagedQty.Text != "")
            {
                obj.DamagedQty = Convert.ToDecimal(txtDamagedQty.Text);
            }
            else
            {
                obj.DamagedQty = 0;
            }


            obj.ReceiptQty = txtReceivedQty.Text;
            obj.GoodReceiptNo = GoodReceiptNo;
            if (txtShortQty.Text != "")
            {
                obj.ShortQty = Convert.ToDecimal(txtShortQty.Text);
            }
            else
            {
                obj.ShortQty = 0;
            }

            obj.POReceiptID = POReceiptID.ToString();

            obj.PartNumber = lblItemID.Text;
            obj.ReceiptQty = txtReceivedQty.Text;
            obj.DamangedQty = txtDamagedQty.Text;
            obj.Description = lblItemDesc.Text;
            obj.UOM = lblUOMID.Text;
            obj.WHID = ddlWareHouseName.SelectedValue;
            obj.DealerID = dealerId;

            listOfGoodsReceiptDto.Add(obj);


        }

        else
        {
            //invalid Item
            GoodsReceiptDTO obj = new GoodsReceiptDTO();
            obj.IsValidItem = false;
            obj.ItemDesc = lblItemDesc.Text;
            listOfGoodsReceiptDto.Add(obj);
        }

        return listOfGoodsReceiptDto;

    }

    private List<GoodsReceiptDTO> IsReceivedQunatityMatchWithInvoiceQuantity(GridViewRow row, decimal receivedQuantity, List<GoodsReceiptDTO> listOfGoodsReceiptDto)
    {

        int POReceiptID = 0;
        int GoodReceiptNo = 0;
        int dealerId = 0;
        try
        {
            dealerId = CookieInformationExtesionMethod.GetCookieInfo().DealerId;
        }
        catch
        {
            Response.Redirect("Logout.aspx");
        }
        Label lblInvoiceQty = (Label)row.FindControl("lblInvoiceQty");
        TextBox txtShortQty = (TextBox)row.FindControl("txtShortQty");
        Label lblPortalPOItemID = (Label)row.FindControl("lblPortalPOItemID");
        Label lblInvoiceID = (Label)row.FindControl("lblInvoiceID");
        Label lblInvoiceDetailID = (Label)row.FindControl("lblInvoiceDetailID");
        Label lblItemNo = (Label)row.FindControl("lblItemNo");
        Label lblInvoiceNo = (Label)row.FindControl("lblInvoiceNo");
        Label lblSAPItemNo = (Label)row.FindControl("lblSAPItemNo");
        Label lblItemDesc = (Label)row.FindControl("lblItemDesc");
        Label lblUOMID = (Label)row.FindControl("lblUOMID");
        Label lblQty = (Label)row.FindControl("lblQty");
        Label lblItemID = (Label)row.FindControl("lblItemID");
        TextBox txtReceivedQty = (TextBox)row.FindControl("txtReceivedQty");
        TextBox txtDamagedQty = (TextBox)row.FindControl("txtDamagedQty");
        if (Convert.ToDecimal(txtReceivedQty.Text) == Convert.ToDecimal(lblInvoiceQty.Text))
        {
            //Header 
            GoodsReceiptDTO obj = new GoodsReceiptDTO();
            obj.IsValidItem = true;
            obj.WHID = ddlWareHouseName.SelectedValue;
            obj.InvoiceNo = txtInvoiceNo.Text;
            obj.POPoratlID = Convert.ToInt32(Session["POID"]);
            obj.DealerID = dealerId;
            obj.InvoiceDetailID = Convert.ToInt32(lblInvoiceDetailID.Text);
            //Details

            obj.ItemNo = lblItemNo.Text;
            obj.InvoiceNo = lblInvoiceNo.Text;
            obj.SAPItemNo = lblSAPItemNo.Text;
            obj.lblPortalPOItemID = lblPortalPOItemID.Text;
            obj.ItemDesc = lblItemDesc.Text;
            obj.UOMID = Convert.ToInt32(lblUOMID.Text);
            if (lblQty.Text != "")
            {
                obj.POQty = Convert.ToDecimal(lblQty.Text);
            }
            else
            {
                obj.POQty = 0;
            }
            obj.InvoiceQty = Convert.ToDecimal(lblInvoiceQty.Text);
            if (txtDamagedQty.Text != "")
            {
                obj.DamagedQty = Convert.ToDecimal(txtDamagedQty.Text);
            }
            else
            {
                obj.DamagedQty = 0;
            }


            obj.ReceiptQty = txtReceivedQty.Text;
            obj.GoodReceiptNo = GoodReceiptNo;
            if (txtShortQty.Text != "")
            {
                obj.ShortQty = Convert.ToDecimal(txtShortQty.Text);
            }
            else
            {
                obj.ShortQty = 0;
            }

            obj.POReceiptID = POReceiptID.ToString();


            obj.PartNumber = lblItemID.Text;
            obj.ReceiptQty = txtReceivedQty.Text;
            obj.DamangedQty = txtDamagedQty.Text;
            obj.Description = lblItemDesc.Text;
            obj.UOM = lblUOMID.Text;
            obj.WHID = ddlWareHouseName.SelectedValue;
            obj.DealerID = dealerId;
            //result1 = goodsreceiptPresenter.InsertStockItem(goodsreceiptdto); //ReceiptQty, UOM, PartNumber, Description, WHID
            listOfGoodsReceiptDto.Add(obj);

        }

        else
        {
            //invalid Item
            GoodsReceiptDTO obj = new GoodsReceiptDTO();
            obj.IsValidItem = false;
            obj.ItemDesc = lblItemDesc.Text;
            listOfGoodsReceiptDto.Add(obj);
        }

        return listOfGoodsReceiptDto;

    }


    //[System.Web.Script.Services.ScriptMethod()]
    //[System.Web.Services.WebMethod]
    //public static List<string> GetPONumber(string prefixText, int count)
    //{

    //    DataSet dsDetails = new DataSet();
    //    SqlParameter[] parameter = new SqlParameter[2];

    //    parameter[0] = new SqlParameter("@prefixText", prefixText);
    //    parameter[1] = new SqlParameter("@selectDetails", null);
    //    dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetPONumberFromInvoice", parameter);
    //    List<string> PONumber = new List<string>();
    //    string cName;
    //    foreach (DataRow row in dsDetails.Tables[0].Rows)
    //    {

    //        cName = row["PONO"].ToString();
    //        PONumber.Add(cName);
    //    }

    //    return PONumber;
    //}

    //[System.Web.Script.Services.ScriptMethod()]
    //[System.Web.Services.WebMethod]
    //public static List<string> GetInvoiceNumber(string prefixText, int count)
    //{

    //    DataSet dsDetails = new DataSet();
    //    SqlParameter[] parameter = new SqlParameter[2];
    //    parameter[0] = new SqlParameter("@prefixText", prefixText);
    //    parameter[1] = new SqlParameter("@selectDetails", null);
    //    dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetInvoiceNumber", parameter);
    //    List<string> PONumber = new List<string>();
    //    string cName;
    //    foreach (DataRow row in dsDetails.Tables[0].Rows)
    //    {

    //        cName = row["InvoiceNo"].ToString();
    //        PONumber.Add(cName);
    //    }

    //    return PONumber;
    //}


    //private void GetPOdetails(string searchTearm, int DealerID)
    //{
    //    goodsreceiptdto.searchTearm = searchTearm;
    //    goodsreceiptdto.DealerID = DealerID;
    //    DataSet ds = goodsreceiptPresenter.GetPODetails(goodsreceiptdto);
    //    if (Common.IsValidDataSet(ds))
    //    {
    //        gvGoodReceipt.DataSource = ds;
    //        gvGoodReceipt.DataBind();

    //    }
    //    else
    //    {
    //        gvGoodReceipt.DataSource = null;
    //        gvGoodReceipt.DataBind();
    //    }

    //}

    private void GetInvoicedetails(string searchTearm, int DealerID)
    {
        goodsreceiptdto.searchTearm = searchTearm;
        goodsreceiptdto.DealerID = DealerID;
        DataSet ds = goodsreceiptPresenter.GetInvoicedetails(goodsreceiptdto);
        if (Common.IsValidDataSet(ds))
        {
            gvGoodReceipt.DataSource = ds;
            gvGoodReceipt.DataBind();

        }
        else
        {
            gvGoodReceipt.DataSource = null;
            gvGoodReceipt.DataBind();
        }

    }

    protected void gvGoodReceipt_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                Label lblInvoiceNo = (Label)e.Row.FindControl("lblInvoiceNo");
                Label lblPortalPOItemID = (Label)e.Row.FindControl("lblPortalPOItemID");
                Label lblItemDesc = (Label)e.Row.FindControl("lblItemDesc");
                Label lblInvoiceQty = (Label)e.Row.FindControl("lblInvoiceQty");
                Label lblQty = (Label)e.Row.FindControl("lblQty");
                TextBox txtReceivedQty = (TextBox)e.Row.FindControl("txtReceivedQty");
                Label lblDamageQty = (Label)e.Row.FindControl("lblDamageQty");
                TextBox txtShortQty = (TextBox)e.Row.FindControl("txtShortQty");
                Label lblIsReceived = (Label)e.Row.FindControl("lblIsReceived");
                Label lblReceiptQty = (Label)e.Row.FindControl("lblReceiptQty");
                Label lblShortQty = (Label)e.Row.FindControl("lblShortQty");
                Label lblItemID = (Label)e.Row.FindControl("lblItemID");
                TextBox txtDamagedQty = (TextBox)e.Row.FindControl("txtDamagedQty");

                CheckBox chkbox = (CheckBox)e.Row.FindControl("chkbox");
                txtReceivedQty.Text = lblInvoiceQty.Text;

                string invNO = lblInvoiceNo.Text;
                string itemno = lblPortalPOItemID.Text;
                string PDesc = lblItemDesc.Text;
                DataSet dsMatchInvoiceQty = new DataSet();

                goodsreceiptdto.InvoiceNo = lblInvoiceNo.Text;
                goodsreceiptdto.ItemID = Convert.ToInt32(lblItemID.Text);
                goodsreceiptdto.ItemDesc = lblItemDesc.Text;
                Label lblPOPortalID = (Label)e.Row.FindControl("lblPOPortalID");
                Label lblInvoiceDetailID = (Label)e.Row.FindControl("lblInvoiceDetailID");
                goodsreceiptdto.POPoratlID = Convert.ToInt32(lblPOPortalID.Text);
                goodsreceiptdto.InvoiceDetailID = Convert.ToInt32(lblInvoiceDetailID.Text);
                goodsreceiptdto.lblPortalPOItemID = itemno;

                dsMatchInvoiceQty = goodsreceiptPresenter.getGOODReceiptDetails(goodsreceiptdto);

                decimal receiveQty = 0;
                decimal invoiceqty = 0;
                decimal shortqty = 0;
                decimal POQty = 0;
                decimal DamageQty = 0;

                if (dsMatchInvoiceQty.Tables[0].Rows.Count > 0)
                {
                    if (dsMatchInvoiceQty.Tables[0].Rows[0]["Qty"].ToString() != "")
                    {
                        POQty = Convert.ToDecimal(dsMatchInvoiceQty.Tables[0].Rows[0]["Qty"].ToString());
                        lblQty.Text = POQty.ToString();
                    }
                }


                if (dsMatchInvoiceQty.Tables[1].Rows.Count > 0)
                {
                    DataRow DrEditUser = dsMatchInvoiceQty.Tables[1].Rows[0];
                    receiveQty = Convert.ToDecimal(DrEditUser["ReceiptQty"].ToString());
                    // invoiceqty = Convert.ToInt32(DrEditUser["InvoiceQty"].ToString());
                    shortqty = Convert.ToDecimal(DrEditUser["ShortQty"].ToString());
                    DamageQty = Convert.ToDecimal(DrEditUser["DamagedQty"].ToString());
                    if (shortqty == 0)
                    {
                        //if (receiveQty == invoiceqty)
                        //{
                        lblReceiptQty.Text = receiveQty.ToString();
                        lblShortQty.Text = shortqty.ToString();
                        lblDamageQty.Text = DamageQty.ToString();
                        lblIsReceived.Text = "True";
                        chkbox.Enabled = false;
                        txtDamagedQty.Visible = false;
                        txtReceivedQty.Visible = false;
                        txtShortQty.Visible = false;
                        //}

                    }
                    else
                    {
                        decimal Sum = Convert.ToDecimal((receiveQty)) + Convert.ToDecimal(shortqty);
                        //if (Sum == invoiceqty)
                        //{

                        lblReceiptQty.Text = receiveQty.ToString();
                        lblDamageQty.Text = DamageQty.ToString();
                        lblShortQty.Text = shortqty.ToString();
                        lblIsReceived.Text = "True";
                        chkbox.Enabled = false;
                        txtDamagedQty.Visible = false;
                        txtReceivedQty.Visible = false;
                        txtShortQty.Visible = false;
                        //}

                    }
                }





            }
            catch (Exception ex)
            {
              throw ex;
            }

        }

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        int dealerId = 0;
        try
        {
            dealerId = CookieInformationExtesionMethod.GetCookieInfo().DealerId;
        }
        catch
        {
            Response.Redirect("Logout.aspx");
        }
        DataSet ds = new DataSet();
        string sp_name = "Proc_CEMSMFPL_InvoiceData";
        SqlParameter[] param = new SqlParameter[2];
        param[0] = new SqlParameter("@InvoiceNo", txtInvoiceNo.Text);
        param[1] = new SqlParameter("@DealerID", dealerId);

        try
        {
            ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);

            if (ds.Tables[0].Rows.Count > 0)
            {
                Session["POID"] = ds.Tables[0].Rows[0]["POPortalID"].ToString();
                txtCurrDate.Text = ds.Tables[0].Rows[0]["PODate"].ToString();
                txtPOStatus.Text = ds.Tables[0].Rows[0]["POStatus"].ToString();
                txtVendorName.Text = ds.Tables[0].Rows[0]["VendorName"].ToString();
                txtVendorContact.Text = ds.Tables[0].Rows[0]["PhoneNo"].ToString();
                txtAddress.Text = ds.Tables[0].Rows[0]["Address1"].ToString();
                ddlVendorState.SelectedItem.Text = ds.Tables[0].Rows[0]["State"].ToString();
                ddlVendorDistrict.SelectedItem.Text = ds.Tables[0].Rows[0]["DistrictName"].ToString();
                txtVendorPinCode.Text = ds.Tables[0].Rows[0]["Pincode"].ToString();
                txtPurchaseOrderNo.Text = ds.Tables[0].Rows[0]["PONO"].ToString();
                //Session["POStatusID"] = ds.Tables[0].Rows[0]["PONO"].ToString();


                //panelFailiure.Visible = false;
                //panelSuccess.Visible = false;
            }
        }

        catch
        {
            throw;
        }


        strSearch = txtInvoiceNo.Text;
        goodsreceiptdto.DealerID = dealerId;
        GetInvoicedetails(strSearch, dealerId);
        btnSubmit.Visible = true;
    }


    public void ViewGRData(int GRID)
    {
        int dealerId = 0;
        try
        {
            dealerId = CookieInformationExtesionMethod.GetCookieInfo().DealerId;
        }
        catch
        {
            Response.Redirect("Logout.aspx");
        }
        btnSearch.Visible = false;
        DataSet ds = new DataSet();
        SqlParameter[] param = new SqlParameter[1];
        param[0] = new SqlParameter("@GRID", GRID);
        ds = DBConnection.ExecuteDataSetSPDB("Proc_ViewGoodsReceipt", param);
        string invoiceNo = ds.Tables[0].Rows[0]["InvoiceNo"].ToString();
        txtInvoiceNo.Text = invoiceNo;
        ddlWareHouseName.SelectedItem.Text = ds.Tables[0].Rows[0]["WHName"].ToString();
        GetGRdetails(GRID);
        btnSubmit.Visible = false;
        ddlWareHouseName.Enabled = false;
        txtInvoiceNo.Enabled = false;
    }

    private void GetGRdetails(int gRID)
    {
        GoodsReceiptDataAccess GRDataAccess = new GoodsReceiptDataAccess();
        DataSet ds = GRDataAccess.ViewGRDetails(gRID);
        if (Common.IsValidDataSet(ds))
        {
            gvGRView.DataSource = ds;
            gvGRView.DataBind();

        }
        else
        {
            gvGRView.DataSource = null;
            gvGRView.DataBind();
        }
    }

    private void FillGrid(string searchval)
    {
        try
        {
            string WhereText = "";
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            DataSet ds1 = new DataSet();
            if (DealerID != "")
            {

                WhereText += "and  DealerMaster.DealerID= '" + DealerID + "'";

            }



            //     string AllFilters = "" + FilterDealerName + " " + FilterCustomerName + " " + FilterStatus + " " + FilterBillNo + " ";


            string str = " select  distinct(idm.InvoiceNo),idhr.InvoiceType,idhr.Payer, idhr.InvoiceDate, Sum(idm.InvoiceQty) as [InvoiceQty] , idm.SAPSalesOrder,idhr.InvoiceAmount as NetValRs " +
                         //" idm.CST, idm.VAT, idm.NetValRs, idm.TaxRs, idm.SAPSalesOrder " +
                         " from InvoiceDetailMaster idm " +
                         " join InvoiceHDR idhr on idhr.InvoiceID=idm.InvoiceID " +
                         " join DealerMaster on DealerMaster.Dealer_SAP_ID=idhr.Payer where idhr.InvoiceType='F2' " + WhereText +

                         " group by (idm.InvoiceNo),idhr.Payer, idhr.InvoiceDate, idm.SAPSalesOrder,idhr.InvoiceAmount,idhr.InvoiceType ";




            ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
            if (ds1.Tables[0].Rows.Count > 0 && ds1 != null)
            {
                gvGRInvoiceList.DataSource = ds1;
                gvGRInvoiceList.DataBind();
                gvGRInvoiceList.UseAccessibleHeader = true;
                gvGRInvoiceList.HeaderRow.TableSection = TableRowSection.TableHeader;
                DataTable table;
                table = ds1.Tables[0];


            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        FillGrid(searchval);
    }

    protected void gvGRInvoiceList_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        InvoiceListDataAccess ILDataAcess = new InvoiceListDataAccess();
        DataSet ds = new DataSet();
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblInvoiceNo = (Label)e.Row.FindControl("lblInvoiceNo");
            LinkButton lnkGr = (LinkButton)e.Row.FindControl("lnkGr");
            ds = ILDataAcess.GetGRDetailForInvoices(lblInvoiceNo.Text);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                if (Convert.ToInt32(ds.Tables[0].Rows[0]["InvoiceDetails"].ToString()) == Convert.ToInt32(ds.Tables[0].Rows[0]["IsGoodsReceipt"].ToString()))
                {
                    lnkGr.Visible = false;
                }
                else
                {
                    lnkGr.Visible = true;
                }


            }

            {
                if (lnkGr.Visible == false)
                    e.Row.Visible = false;
            }
        }
    }

    protected void gvGRInvoiceList_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "cmdReceipt")
        {
            try
            {
                int Row = Convert.ToInt32(e.CommandArgument);
                Label lblInvoiceNo = (Label)gvGRInvoiceList.Rows[Row].FindControl("lblInvoiceNo");
                txtInvoiceNo.Text = lblInvoiceNo.Text;
                gvGRInvoiceList.DataSource = null;
                gvGRInvoiceList.DataBind();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

    protected void imgHelp_Click(object sender, ImageClickEventArgs e)
    {
        Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "GoodsReceiptHelp.aspx"));
    }
}




