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
using CEMS.WebView.UserControls;


public partial class PhysicalInventoryCount : System.Web.UI.Page
{
    PhysicalInventoryCountDTO physicalinventoryCountdto = new PhysicalInventoryCountDTO();
    IPhysicalInventoryCountPresenter PhysicalInventoryCountPresenter = (new Resolver()).ResolverPhysicalInventoryCountPresenter();
    string status;
    string Createdby, countedbty;
    // string Createddate;
    string strSearch;
    string Pidetailid;
    string PIId, Createby, Countqty, itemid, stock;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            btnSubmit.Visible = false;
            //   Button1.Visible = false;
            SetData();
        }
    }
    private void SetData()
    {
        Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
        lblPagetitle.Text = "Physical Inventory Count";
        int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
        FillPINoDD(ddlPINo, DealerID);
    }

    private void FillPINoDD(DropDownList ddl, int DealerID)
    {
        // PICountManager obj = new PICountManager();

        physicalinventoryCountdto.DealerID = DealerID;
        DataSet ds = PhysicalInventoryCountPresenter.GetPhysicalInventoryNo(physicalinventoryCountdto);

        if (Common.IsValidDataSet(ds))
        {

            ddl.DataSource = ds;
            ddl.DataValueField = "PIID";
            ddl.DataTextField = "PINO";
            ddl.DataBind();
        }
        else
        {
            ddl.DataSource = null;
            ddl.DataBind();
        }

        ddl.Items.Insert(0, "Select");
    }



    private void FillSearchGrid(string strSearch)
    {

        //  PICountManager obj = new PICountManager();
        physicalinventoryCountdto.searchTearm = strSearch;
        physicalinventoryCountdto.DealerID= Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
        DataSet dsDetails = PhysicalInventoryCountPresenter.GetSearchPIDetails(physicalinventoryCountdto);
        if (Common.IsValidDataSet(dsDetails))
        {
            status = dsDetails.Tables[0].Rows[0]["PhyStatus"].ToString();
            Session["statusID"] = dsDetails.Tables[0].Rows[0]["Status"].ToString();
            Createdby = dsDetails.Tables[0].Rows[0]["Name"].ToString();
            txtStatus.Text = status;
            txtCreatedBy.Text = Createdby;

            DateTime Createddate = Convert.ToDateTime(dsDetails.Tables[0].Rows[0]["PIDate"].ToString());
            txtDate.Text = Createddate.ToShortDateString();
            txtDate.Text = Createddate.ToString("dd/MM/yyyy");
            gvPIDetails.DataSource = dsDetails;
            gvPIDetails.DataBind();
        }
        else
        {
            gvPIDetails.DataSource = null;
            gvPIDetails.DataBind();
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        strSearch = ddlPINo.SelectedItem.Text;
        if (strSearch != "Select")
        {
            FillSearchGrid(strSearch);
        }
        else
        {
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select PI No')", true);
            //panelFailiure.Visible = false;
            //panelSuccess.Visible = false;
            //DisplayMeassges("Please Select Item", "FailuerMessage", "SamePage");
            uscMsgBox1.AddMessage("Please Select Item", uscMsgBox.enmMessageType.Attention);
        }
        btnSubmit.Visible = true;
        //  Button1.Visible = true;
    }

    private void DisplayMeassges(string Message, String Messagetype, String RedirectType)
    {
        //construct the message
        if (Messagetype == "SuccessMessage")
        {
            ConstructSuccessMessage(Message);
        }
        else
        {
            ConstructFailiureMessage(Message);
        }

        if (RedirectType == "NewPage")
        {
            Session["IsRedirect"] = "True";
        }
        else
        {
            Session["IsRedirect"] = "False";
        }
        up.Update();
  //      Mp1.Show();
        up.Update();
    }

    private void ConstructSuccessMessage(string Message)
    {

        var strMessage = new System.Text.StringBuilder();

        strMessage.Append("<div>");
        strMessage.Append("<strong>");
        strMessage.Append(Message);
        strMessage.Append("</strong>");
        strMessage.Append("</div>");

     //   lblSuccessMessage.Text = strMessage.ToString();
     //   panelSuccess.Visible = true;

        //UpdatePanel2.Update();


    }

    private void ConstructFailiureMessage(string Message)
    {

        var strMessage = new System.Text.StringBuilder();

        strMessage.Append("<div>");
        strMessage.Append("<strong>");
        strMessage.Append(Message);
        strMessage.Append("</strong>");
        strMessage.Append("</div>");

       // lblFailureMessage.Text = strMessage.ToString();
    //    panelFailiure.Visible = true;
        //UpdatePanel2.Update();

    }

    protected void imgHelp_Click(object sender, ImageClickEventArgs e)
    {
        Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "PhysicalInventoryCountHelp.aspx"));
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int counter = 0;
        CheckBox chkbox = new CheckBox();
        int Rows = gvPIDetails.Rows.Count;
        int RowIndex = 0;
        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvPIDetails.Rows[i].FindControl("chboxGrid");

            if (chkbox.Checked)
            {
                RowIndex = i;
                counter++;

            }
        }

        if (counter < 1)
        {
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Checkbox')", true);
         //   panelFailiure.Visible = false;
         //   panelSuccess.Visible = false;
            //DisplayMeassges("Please Select Checkbox", "FailuerMessage", "SamePage");
            uscMsgBox1.AddMessage("Please Select Checkbox", uscMsgBox.enmMessageType.Attention);

        }
        else
        {
            DataSet ds = new DataSet();
            DataSet ds1 = new DataSet();

            countedbty = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            CheckBox chk = new CheckBox();
            int Rows1 = gvPIDetails.Rows.Count;

            //SqlParameter[] parameter1 = new SqlParameter[3];
            //parameter1[0] = new SqlParameter("@Piid", ddlPINo.SelectedValue);
            //parameter1[1] = new SqlParameter("@Status", "CountCreated");
            //parameter1[2] = new SqlParameter("@CountedBy", countedbty);

            physicalinventoryCountdto.PINo = ddlPINo.SelectedValue;
            physicalinventoryCountdto.countedbty = countedbty;
            ds1 = PhysicalInventoryCountPresenter.UPdatePIHDR(physicalinventoryCountdto);
            //DataSet ds1 = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_UPdatePIHDR", parameter1);
            if (ds1 != null)
            {

            }



            foreach (GridViewRow gv in gvPIDetails.Rows)
            {

                CheckBox ck = (CheckBox)gv.FindControl("chboxGrid");

                if (ck.Checked == true)
                {
                    TextBox txtCountqty = (TextBox)gv.Cells[0].FindControl("txtCountQty");
                    Label lblItemId = (Label)gv.Cells[0].FindControl("lblItemID");
                    Label lblStock = (Label)gv.Cells[0].FindControl("lblStock");
                    //TextBox txtCountqty = (TextBox)gvPIDetails.Rows[i].FindControl("txtCountQty");
                    //Label lblItemId = (Label)gvPIDetails.Rows[i].FindControl("lblItemID");
                    //Label lblStock = (Label)gvPIDetails.Rows[i].FindControl("lblStock");

                    Createby = hfUserID.Value;
                    Countqty = txtCountqty.Text;
                    itemid = lblItemId.Text;
                    stock = lblStock.Text;

                    //SqlParameter[] parameter = new SqlParameter[7];
                    //parameter[0] = new SqlParameter("@Piid", ddlPINo.SelectedValue);
                    //parameter[1] = new SqlParameter("@CreatedBy", countedbty);
                    //parameter[2] = new SqlParameter("@Status", "CountCreated");
                    //parameter[3] = new SqlParameter("@CountQty", Countqty);
                    //parameter[4] = new SqlParameter("@CountedBy", countedbty);
                    //parameter[5] = new SqlParameter("@ItemID", itemid);
                    //parameter[6] = new SqlParameter("@Stock", stock);

                    //DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_UPdatePIDetail", parameter);

                    physicalinventoryCountdto.Createby = hfUserID.Value;
                    physicalinventoryCountdto.Countqty = txtCountqty.Text;
                    physicalinventoryCountdto.itemid = lblItemId.Text;
                    physicalinventoryCountdto.stock = lblStock.Text;
                    physicalinventoryCountdto.Createby = countedbty;
                    physicalinventoryCountdto.PINo = ddlPINo.SelectedValue;

                    ds = PhysicalInventoryCountPresenter.UPdatePIDetail(physicalinventoryCountdto);

                  
                }
                // }
                //}
                else
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                  //  panelFailiure.Visible = false;
                 //   panelSuccess.Visible = false;
                    //DisplayMeassges("No Record Selected", "FailuerMessage", "SamePage");
                    uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Info);
                }
                // }
            }

            if (ds != null)
            {
                Pidetailid = ds.Tables[0].Rows[0]["PIDetailID"].ToString();
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Physical Inventory Count created succesfully!!!')", true);
              //  panelFailiure.Visible = false;
               // panelSuccess.Visible = false;
                //DisplayMeassges("PI Count created successfully & your PI Count Id is " + Pidetailid.ToString() + "", "FailuerMessage", "SamePage");
                uscMsgBox1.AddMessage("PI Count created successfully & your PI Count Id is " + Pidetailid.ToString() + "", uscMsgBox.enmMessageType.Success);
                ClearData();
                gvPIDetails.DataSource = null;
                gvPIDetails.DataBind();


                Response.Redirect("PhysicalInventoryCount.aspx");

                //FillSearchGrid("");

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Physical Inventory created successfully and your PI Id is = " + Pidetailid.ToString() + "')", true);
            }
        }
        
        //if (ddlPINo.SelectedItem.Text != "Select")
        //{
        //    FillSearchGrid(ddlPINo.SelectedItem.Text);
        //}
       
    }
    protected void btnok_Click(object sender, EventArgs e)
    {
        up.Update();
     

    }
    protected void gvPIDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                Label lblwhid = (Label)e.Row.FindControl("lblWhid");
                Label lblitemid = (Label)e.Row.FindControl("lblItemID");
                Label lblStock = (Label)e.Row.FindControl("lblStock");
                string whid = lblwhid.Text;
                string itemid = lblitemid.Text;
                DataSet dsTQty = new DataSet();
                //string sp = "Proc_CEMSRevamp_InsertStock";
                //SqlParameter[] param = new SqlParameter[2];
                //param[0] = new SqlParameter("@warehouseId", whid);
                //param[1] = new SqlParameter("@itemid", itemid);
                //dsTQty = DBConnection.ExecuteDataSetSPDB(sp, param);

                physicalinventoryCountdto.whid = lblwhid.Text;
                physicalinventoryCountdto.itemid = lblitemid.Text;
                dsTQty = PhysicalInventoryCountPresenter.InsertStock(physicalinventoryCountdto);
                int Stock = 0;


                if (dsTQty.Tables[0].Rows.Count > 0)
                {
                    DataRow DrEditUser = dsTQty.Tables[0].Rows[0];
                    Stock = Convert.ToInt32(DrEditUser["stock"].ToString());
                    lblStock.Text = Stock.ToString();
                }


            }
            catch (Exception ex)
            {

            }
        }


    }
    private void DownLoadPDF(string id)
    {
        Document itextDoc = new Document(PageSize.A4, 60, 20, 20, 20);
        PdfWriter pdfDoc = PdfWriter.GetInstance(itextDoc, Response.OutputStream);

        System.Net.WebClient webClient = new System.Net.WebClient();
        //passing url of local web page to read its html content
        //Stream responseData = webClient.OpenRead("http://localhost:56024/PhysicalInventoryPdf.aspx?id="+id+"");
        Stream responseData = webClient.OpenRead("http://localhost:56024/PhysicalInventoryPdf.aspx?id=" + id);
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
    }
    //protected void Button1_Click(object sender, EventArgs e)
    //{
    //    var id = ddlPINo.SelectedItem.Text;
    //    DownLoadPDF(id);

    //}
    private void ClearData()
    {
        ddlPINo.SelectedIndex = -1;
        txtCreatedBy.Text = "";
        txtStatus.Text = "";
        txtDate.Text = "";
    }

}