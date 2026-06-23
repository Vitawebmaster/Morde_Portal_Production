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
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.Collections;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{

    public partial class CreatePhysicalInventory : System.Web.UI.Page
    {
        // string strSearch;
        string Piid, PINo;
        public int DealerID;
        PhysicalInventoryDTO physicalinventorydto = new PhysicalInventoryDTO();
        IPhysicalInventoryPresenter physicalinventorPresenter = (new Resolver()).ResolverPhysicalInventoryPresenter();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Create Physical Inventory Document";

                //  PasrtsAutoFill.ContextKey ="1";
                // DealerID = Convert.ToInt32(Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]));
                if (Request.QueryString["PIID"] != null && Request.QueryString["CommandType"] == "View")
                {
                    if (Convert.ToInt32(Request.QueryString["PIID"].ToString()) > 0)
                    {
                        int PIID = Convert.ToInt32(Request.QueryString["PIID"].ToString());
                        ViewPIDocumentData(PIID);

                    }
                }
                else
                {
                    uscMsgBox1.MsgBoxAnswered += MessageAnswered;
                    hfUserID.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                    SetData();
                }
            }

        }

        private void ViewPIDocumentData(int PIID)
        {
            FillWHNameDD(ddlWarehouse, DealerID);
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[1];

            parameter[0] = new SqlParameter("@PIID", PIID);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_ViewTransactionPIDocument", parameter);
            ddlWarehouse.SelectedValue = dsDetails.Tables[0].Rows[0]["WHID"].ToString();
            ddlWarehouse.Enabled = false;
            btnSearch.Visible = false;
            btnClear.Visible = false;

            BindViewGrid(PIID);

        }

        private void BindViewGrid(int PIID)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@PIID", PIID);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_ViewTransactionPIDocument", parameter);
            gvPIDetails.DataSource = dsDetails.Tables[1];
            gvPIDetails.DataBind();
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]

        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {
            //// int DealerStateId=Convert.ToInt32();
            //DataSet dsDetails = new DataSet();
            //SqlParameter[] parameter = new SqlParameter[3];

            //parameter[0] = new SqlParameter("@prefixText", prefixText);
            //parameter[1] = new SqlParameter("@Product", null);
            //if (contextKey == "6")
            //{
            //    parameter[2] = new SqlParameter("@DealerState", contextKey);
            //}
            //else
            //{
            //    parameter[2] = new SqlParameter("@DealerState", "99");
            //}
            //dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            //List<string> Desc = new List<string>();
            //string des;
            //foreach (DataRow row in dsDetails.Tables[0].Rows)
            //{
            //    des = row["Description"].ToString();
            //    Desc.Add(des);
            //}

            //return Desc;

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);

            parameter[2] = new SqlParameter("@DealerId", contextKey);

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProductsForDealer", parameter);
            List<string> Desc = new List<string>();
            string des;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                Desc.Add(des);

            }

            return Desc;

        }



        private void SetData()
        {

            FillWHNameDD(ddlWarehouse, DealerID);

           
        }

        private void FillWHNameDD(DropDownList ddl, int DealerID)
        {
            Session["DealerID"] = Convert.ToInt32(Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]));
            physicalinventorydto.DealerID = Convert.ToInt32(Session["DealerID"]);
            DataSet ds = physicalinventorPresenter.GetWareHouseName(physicalinventorydto);

            if (Common.IsValidDataSet(ds))
            {
                ddl.DataSource = ds;
                ddl.DataValueField = "WHID";
                ddl.DataTextField = "WHName";
                ddl.DataBind();
            }
            else
            {
                ddl.DataSource = null;
                ddl.DataBind();
            }

            ddl.Items.Insert(0, "Select");
        }


        private void FillDDPhyStatus(DropDownList ddlStatus)
        {

            DataSet ds = physicalinventorPresenter.GetPhyStatus();

            if (Common.IsValidDataSet(ds))
            {
                ddlStatus.DataSource = ds;
                ddlStatus.DataValueField = "PhyStatusID";
                ddlStatus.DataTextField = "PhyStatus";
                ddlStatus.DataBind();
            }
            else
            {
                ddlStatus.DataSource = null;
                ddlStatus.DataBind();
            }

            ddlStatus.Items.Insert(0, "Select");
        }


        private void FillSearchGrid(PhysicalInventoryDTO physicalinventorydto)
        {
            DataTable dt = new DataTable();
            physicalinventorydto.searchTearm = ddlWarehouse.SelectedValue.ToString();
            physicalinventorydto.DealerID = Convert.ToInt32(Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]));
            DataSet dsDetails = physicalinventorPresenter.GetSearchWareHouseName(physicalinventorydto);

            if (Common.IsValidDataSet(dsDetails))
            {

                gvPI.DataSource = dsDetails;
                gvPI.DataBind();
                //AjaxControlToolkit.AutoCompleteExtender PasrtsAutoFill = (AjaxControlToolkit.AutoCompleteExtender)gvPI.FooterRow.FindControl("PasrtsAutoFill");
                PasrtsAutoFill.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            }
            else
            {
                gvPI.DataSource = null;
                gvPI.DataBind();
                PasrtsAutoFill.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            }
        }



        protected void btnSearch_Click(object sender, EventArgs e)
        {

            physicalinventorydto.strSearch = ddlWarehouse.SelectedItem.Text;
            if (physicalinventorydto.strSearch != "Select")
            {
                FillSearchGrid(physicalinventorydto);
                lnkAddbtn.Visible = true;
                btnSubmit.Visible = true;
            }
            else
            {
                uscMsgBox1.AddMessage("Please Select WH Name", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select WH Name')", true);
                btnSubmit.Visible = false;
                lnkAddbtn.Visible = true;
            }

            //SetInitialRow();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlWarehouse.SelectedIndex = -1;
            FillSearchGrid(physicalinventorydto);
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            int counter = 0;
            CheckBox chkbox = new CheckBox();
            int Rows = gvPI.Rows.Count;
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvPI.Rows[i].FindControl("chboxGrid");

                if (chkbox.Checked)
                {
                    RowIndex = i;
                    counter++;

                }
            }

            if (counter < 1)
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Checkbox')", true);
                uscMsgBox1.AddMessage("Please Select Checkbox", uscMsgBox.enmMessageType.Attention);

            }
            else
            {
                string DealerID;
                DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];


                string CreatedBy, WHID, ItemId, ItemCode, Uomid;
                CreatedBy = hfUserID.Value;
                WHID = ddlWarehouse.SelectedValue;
                SqlParameter[] sparam = new SqlParameter[5];
                sparam[0] = new SqlParameter("@CreatedBy", CreatedBy);
                sparam[1] = new SqlParameter("@WHID", WHID);
                sparam[2] = new SqlParameter("@Status", "1");
                sparam[3] = new SqlParameter("@dealerID", DealerID);
                sparam[4] = new SqlParameter("@ObjectTypeNo", "103");

                DataSet ds = DBConnection.ExecuteDataSetSPDB("CEMS_Revamp_InsertPIHDR_Web", sparam);

                if (ds != null && ds.Tables.Count > 0)
                {
                    PINo = ds.Tables[0].Rows[0]["PINo"].ToString();
                    Piid = ds.Tables[0].Rows[0]["PIID"].ToString();
                }
                else
                {
                    uscMsgBox1.AddMessage("Invalid Dealar", uscMsgBox.enmMessageType.Info);
                    //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Invalid Dealar'", true);
                }
                foreach (GridViewRow gv in gvPI.Rows)
                {

                    CheckBox ck = (CheckBox)gv.FindControl("chboxGrid");

                    if (ck.Checked == true)
                    {
                        Label lblItemID = (Label)gv.Cells[0].FindControl("lblItemID");
                        Label lblItemCode = (Label)gv.Cells[0].FindControl("lblItemCode");
                        Label lblUOMId = (Label)gv.Cells[0].FindControl("lblUOMID");
                        ItemId = lblItemID.Text;
                        ItemCode = lblItemCode.Text;
                        Uomid = lblUOMId.Text;

                        SqlParameter[] sparam1 = new SqlParameter[5];
                        sparam1[0] = new SqlParameter("@ItemID", ItemId);
                        if (Uomid != null)
                        {
                            sparam1[1] = new SqlParameter("@UOMID", Uomid);
                        }
                        else
                        {
                            Uomid = "0";
                        }
                        sparam1[2] = new SqlParameter("@Piid", Piid);
                        sparam1[3] = new SqlParameter("@CreatedBy", CreatedBy);
                        sparam1[4] = new SqlParameter("@PINO", PINo);
                        DataSet ds1 = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_InserItemIN_PIDetail", sparam1);
                        if (ds1 != null)
                        {


                            int Rows1 = gvPI.Rows.Count;
                            string ItemIds = "";
                            Label lblDealerID = new Label();

                            for (int i = 0; i < Rows1; i++)
                            {
                                chkbox = (CheckBox)gvPI.Rows[i].FindControl("chboxGrid");
                                if (chkbox.Checked)
                                {
                                    RowIndex = i;
                                    lblItemID = (Label)gvPI.Rows[i].FindControl("lblItemID");
                                    ItemIds += lblItemID.Text + ",";
                                }
                            }

                            if (ItemIds != "")
                            {
                                physicalinventorydto.ProductID = ItemIds.Remove(ItemIds.Length - 1, 1);
                                physicalinventorydto.ProductID = ItemIds.ToString();
                                physicalinventorydto.status = false;
                                int flag = physicalinventorPresenter.ActivateDeactivate(physicalinventorydto);
                                if (flag == 0)
                                {
                                    FillSearchGrid(physicalinventorydto);
                                }
                            }


                            // DisplayMeassges("Physical Inventory  PI No is " + PINo.ToString() + " Created  Successfully", "SuccessMessage");
                            // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert(' = " + + "')", true);
                            btnSubmit.Visible = false;
                            lnkAddbtn.Visible = false;

                        }
                    }

                }
                if (Convert.ToInt32(PINo) != 0)
                {
                    uscMsgBox1.AddMessage("Physical Inventory  PI No is " + PINo.ToString() + " Created  Successfully", uscMsgBox.enmMessageType.Success);
                }
                //var id = PINo.ToString();
                //DownLoadPDF(id);
                gvPI.Visible = false;
                FillSearchGrid(physicalinventorydto);
                ddlWarehouse.SelectedIndex = -1;
            }
        }


        private void DownLoadPDF(string id)
        {
            Document itextDoc = new Document(PageSize.A4, 60, 20, 20, 20);
            PdfWriter pdfDoc = PdfWriter.GetInstance(itextDoc, Response.OutputStream);
            string urlPath = Common.GetBaseURL() + "/PhysicalInventoryPdf.aspx?id=" + id;
            System.Net.WebClient webClient = new System.Net.WebClient();
            //passing url of local web page to read its html content
            // Stream responseData = webClient.OpenRead("http://localhost:56025/PhysicalInventoryPdf.aspx?id=" + id );
            Stream responseData = webClient.OpenRead(urlPath);
            //Stream responseData = webClient.OpenRead("http://dev4.copia21.com/PhysicalInventoryPdf.aspx?id=" + id);
            //converting stream into stream reader object
            StreamReader inputstream = new StreamReader(responseData);
            //If you want to read text from other source like plain text file or user input, ignore all above lines
            StringWriter sw = new StringWriter();
            HtmlTextWriter writer = new HtmlTextWriter(sw);
            writer.Write(inputstream.ReadToEnd());
            StringReader sr = new StringReader(sw.ToString());


            //Parse into IElement

            List<IElement> elements = HTMLWorker.ParseToList(sr, null);
            //Open the Document
            itextDoc.Open();
            //loop through all elements
            foreach (IElement el in elements)
            {
                //add individual element to Document
                itextDoc.Add(el);
            }
            //Close the document
            itextDoc.Close();
            //set the Response object
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=Inventory.pdf");
            Response.End();
            ddlWarehouse.SelectedIndex = -1;
        }

        //protected void txtItemCode_TextChanged(object sender, EventArgs e)
        //{
        //    Control control1 = null;


        //    if (gvPI.FooterRow != null)
        //    {
        //        control1 = gvPI.FooterRow;
        //    }
        //    else
        //    {
        //        control1 = gvPI.Controls[0].Controls[0];
        //    }
        //    string desc, UOM;
        //    DataSet dsDetails = new DataSet();
        //    //GridViewRow currentRow = (GridViewRow)((TextBox)sender).Parent.Parent.Parent.Parent;
        //    TextBox txtItemCode = (TextBox)control1.FindControl("txtItemCode");
        //    TextBox txtDesc = (TextBox)control1.FindControl("txtDesc");
        //    TextBox txtUOM = (TextBox)control1.FindControl("txtUOM");

        //    dsDetails = AutoComplete.FetchAutoComplete(null, txtItemCode.Text.Replace("'", "''"), "Proc_CEMSRevamp_ItemDetails");
        //    DataTable dt = dsDetails.Tables[0];
        //    if (dt.Rows.Count > 0)
        //    {
        //        try
        //        {

        //            desc = dt.Rows[0]["Description"].ToString();
        //            txtDesc.Text = desc;
        //            UOM = dt.Rows[0]["UOMName"].ToString();
        //            txtUOM.Text = UOM;
        //            Session["ItemID"] = dt.Rows[0]["ItemID"].ToString();
        //            Session["UOMID"] = dt.Rows[0]["UOMID"].ToString();

        //        }
        //        catch
        //        {

        //        }

        //    }

        //}

        protected void gvPI_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string DealerID;
            Session["DealerID"] = Convert.ToInt32(Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]));
            DealerID = Session["DealerID"].ToString();
            string Uomid, description, ItemId;
            Control control = null;

            if (e.CommandName.Equals("Submit"))
            {
                if (gvPI.FooterRow != null)
                {
                    control = gvPI.FooterRow;
                }
                else
                {
                    control = gvPI.Controls[0].Controls[0];
                }

                //TextBox txtItemCode = (TextBox)control.FindControl("txtItemCode");
                TextBox txtDesc = (TextBox)control.FindControl("txtDesc");
                TextBox txtUOM = (TextBox)control.FindControl("txtUOM");

                if (Session["ItemID"] != null && Session["UOMID"] != null)
                {
                    ItemId = Session["ItemID"].ToString();
                    Uomid = Session["UOMID"].ToString();
                    description = txtDesc.Text;
                    SqlParameter[] sparam1 = new SqlParameter[5];
                    sparam1[0] = new SqlParameter("@PartNumber", ItemId);
                    sparam1[1] = new SqlParameter("@UOM", Uomid);
                    sparam1[2] = new SqlParameter("@WareHouseNo", ddlWarehouse.SelectedValue);
                    sparam1[3] = new SqlParameter("@Description", description);
                    sparam1[4] = new SqlParameter("@dealerId", DealerID);
                    DataSet ds1 = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_InserItemIN_StockItem", sparam1);
                    if (ds1 != null && ds1.Tables.Count > 0)
                    {
                        physicalinventorydto.strSearch = ddlWarehouse.SelectedItem.Text;
                        FillSearchGrid(physicalinventorydto);
                        panelfailure.Visible = false;
                    }
                    else
                    {
                        DisplayMeassges(description);
                        txtDesc.Text = "";
                        txtUOM.Text = "";
                    }
                }

            }

        }

        private void DisplayMeassges(string description)
        {
            var desc = description;
            ConstructFailiureMessage(desc);
        }

        private void ConstructFailiureMessage(string desc)
        {
            var strMessage = new System.Text.StringBuilder();
            strMessage.Append("<div>");
            strMessage.Append("<strong>");
            strMessage.Append(desc + "" + " Alredy Exist");
            strMessage.Append("</strong>");
            strMessage.Append("</div>");

            lblFailureMessage.Text = strMessage.ToString();
            panelfailure.Visible = true;


        }

        //protected void txtDesc_TextChanged(object sender, EventArgs e)
        //{
        //    Control control1 = null;


        //    if (gvPI.FooterRow != null)
        //    {
        //        control1 = gvPI.FooterRow;
        //    }
        //    else
        //    {
        //        control1 = gvPI.Controls[0].Controls[0];
        //    }
        //    string desc, UOM;
        //    //TextBox txtItemCode = (TextBox)control1.FindControl("txtItemCode");
        //    TextBox txtDesc = (TextBox)control1.FindControl("txtDesc");
        //    TextBox txtUOM = (TextBox)control1.FindControl("txtUOM");
        //    DataSet ds = new DataSet();
        //    string contextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString();
        //    DataSet dsDetails = new DataSet();
        //    SqlParameter[] parameter = new SqlParameter[3];
        //    parameter[0] = new SqlParameter("@prefixText", null);
        //    parameter[1] = new SqlParameter("@Product", txtDesc.Text.Replace("'", "''"));

        //    if (contextKey == "6")
        //    {
        //        parameter[2] = new SqlParameter("@DealerState", contextKey);
        //    }
        //    else
        //    {
        //        parameter[2] = new SqlParameter("@DealerState", "99");
        //    }
        //    //  parameter[2] = new SqlParameter("@DealerState", Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString());
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
        //    DataTable dt = dsDetails.Tables[0];
        //    if (dt.Rows.Count > 0 && dt.Rows.Count <= 1)
        //    {
        //        try
        //        {

        //            desc = dt.Rows[0]["Description"].ToString();
        //            txtDesc.Text = desc;
        //            UOM = dt.Rows[0]["UOMName"].ToString();
        //            txtUOM.Text = UOM;
        //            Session["ItemID"] = dt.Rows[0]["ItemID"].ToString();
        //            Session["UOMID"] = dt.Rows[0]["UOMID"].ToString();
        //            Session["ItemNo"] = dt.Rows[0]["ItemNo"].ToString();
        //        }
        //        catch
        //        {

        //        }
        //    }
        //}


        protected void btnCancle_Click(object sender, EventArgs e)
        {

        }

        protected void btnAddtoCart_Click(object sender, EventArgs e)
        {
            string DealerID, ItemId, Uomid, description;
            Session["DealerID"] = Convert.ToInt32(Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]));
            DealerID = Session["DealerID"].ToString();

            ItemId = Session["ItemID"].ToString();
            Uomid = Session["UOMID"].ToString();
            description = txtDesc.Text;
            SqlParameter[] sparam1 = new SqlParameter[5];
            sparam1[0] = new SqlParameter("@PartNumber", ItemId);
            sparam1[1] = new SqlParameter("@UOM", Uomid);
            sparam1[2] = new SqlParameter("@WareHouseNo", ddlWarehouse.SelectedValue);
            sparam1[3] = new SqlParameter("@Description", description);
            sparam1[4] = new SqlParameter("@dealerId", DealerID);
            DataSet ds1 = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_InserItemIN_StockItem", sparam1);
            if (ds1 != null && ds1.Tables.Count > 0)
            {
                physicalinventorydto.strSearch = ddlWarehouse.SelectedItem.Text;
                FillSearchGrid(physicalinventorydto);
                panelfailure.Visible = false;
                rowaddNew.Visible = false;
                txtDesc.Text = "";
                txtUOM.Text = "";
            }
            else
            {
                DisplayMeassges(description);
                txtDesc.Text = "";
                txtUOM.Text = "";
            }
        }

        protected void lnkAddbtn_Click(object sender, EventArgs e)
        {
            rowaddNew.Visible = true;
        }

        protected void txtDesc_TextChanged(object sender, EventArgs e)
        {


            DataSet ds = new DataSet();
            string contextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@Product", txtDesc.Text.Replace("'", "''"));

            if (contextKey == "6")
            {
                parameter[2] = new SqlParameter("@DealerState", contextKey);
            }
            else
            {
                parameter[2] = new SqlParameter("@DealerState", "99");
            }
            //  parameter[2] = new SqlParameter("@DealerState", Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString());
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0 && dt.Rows.Count <= 1)
            {
                try
                {

                    //desc = dt.Rows[0]["Description"].ToString();
                    //txtDesc.Text = desc;
                    txtUOM.Text = dt.Rows[0]["UOMName"].ToString();
                    Session["ItemID"] = dt.Rows[0]["ItemID"].ToString();
                    Session["UOMID"] = dt.Rows[0]["UOMID"].ToString();
                    Session["ItemNo"] = dt.Rows[0]["ItemNo"].ToString();
                }
                catch
                {

                }
            }
        }

        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "PhysicalInventoryHelp.aspx"));
        }

        //protected void gvPI_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    bool IsStockActive;
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        try
        //        {
        //            Label lblItemID = (Label)e.Row.FindControl("lblItemID");
        //            CheckBox chboxGrid = (CheckBox)e.Row.FindControl("chboxGrid");

        //            string ItemID = lblItemID.Text;
        //            string WHID = ddlWarehouse.SelectedValue;

        //            DataSet dsDeactive = new DataSet();

        //            physicalinventorydto.ItemId = ItemID.ToString();
        //            physicalinventorydto.WarehouseID = WHID.ToString();

        //            dsDeactive = physicalinventorPresenter.GetDeactivateRecord(physicalinventorydto);

        //            if (dsDeactive.Tables[0].Rows.Count > 0)
        //            {
        //                DataRow DrDeactive = dsDeactive.Tables[0].Rows[0];
        //                IsStockActive = Convert.ToBoolean(DrDeactive["IsStockActive"].ToString());
        //                if (IsStockActive == false)
        //                {
        //                    chboxGrid.Visible = false;
        //                }
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }

        //    }
        //}

        //[System.Web.Services.WebMethod]
        //public static string YesModClick(object sender, EventArgs e)
        //{
        //    string strToRtn = "";
        //    // The code that you want to execute when the user clicked yes goes here
        //    return strToRtn;
        //}

        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                uscMsgBox1.AddMessage("You have just confirmed the transaction. The user saved successfully. You have entered ", uscMsgBox.enmMessageType.Info);//" + txtArg.Text + " as argument."
            }
            else
            {
                uscMsgBox1.AddMessage("You have just cancelled the transaction.", uscMsgBox.enmMessageType.Info);
            }
        }

    }




}