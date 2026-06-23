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
using System.Configuration;
using System.Data.SqlClient;
using CEMS.WebView.ExtensionMethod;

public partial class StockListing : System.Web.UI.Page
{

    StockListingDTO stocklistingdto = new StockListingDTO();
    IStockListingPresenter stocklistingrPresenter = (new Resolver()).ResolverStockListingPresenter();
    string ItemID;
    //SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
    string firstname = "";
    string partname = "";
    string description = "";
    public static int DealerID;
   // public static string WHID;





    //string searchterm, searchtype;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            SetData();
            Session["DealerStateId"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
            autoPartandDes1.ContextKey = Session["DealerStateId"].ToString();
            DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);

        }
    }

    private void SetData()
    {

        FillWareHouseName();
        Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
        lblPagetitle.Text = "Stock List";
    }

    private void FillStockItem()
    {
        var DealerID = CookieInformationExtesionMethod.GetCookieInfo().DealerId;
        stocklistingdto.DealerID = DealerID.ToString();
        DataSet ds = stocklistingrPresenter.GetStockFill(stocklistingdto);
        if (Common.IsValidDataSet(ds))
        {
            gvStockListing.DataSource = ds;
            gvStockListing.DataBind();
            gvStockListing.UseAccessibleHeader = true;
            gvStockListing.HeaderRow.TableSection = TableRowSection.TableHeader;

        }
        else
        {
            gvStockListing.DataSource = null;
            gvStockListing.DataBind();
        }

    }
    private void FillWareHouseName()
    {

        DataSet dsDetails = new DataSet();
        Session["DealerID"] = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
        stocklistingdto.DealerID = Session["DealerID"].ToString();
        dsDetails = stocklistingrPresenter.Warehousename(stocklistingdto);

        if (dsDetails.Tables[0].Rows.Count > 0)
        {
            ddlWareHouseName.DataSource = dsDetails.Tables[0];
            ddlWareHouseName.DataValueField = "WHID";
            ddlWareHouseName.DataTextField = "WHName";
            ddlWareHouseName.DataBind();
            //ddlWareHouseName.Items.Insert(0, new ListItem("Select WareHouse", "0"));
        }

    }

    private void StockListSearchGrid(string FIRSTNAME, string partnumber, string Description)
    {
        Session["DealerID"] = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
        stocklistingdto.DealerID = Session["DealerID"].ToString();
        stocklistingdto.firstname = ddlWareHouseName.SelectedItem.Text;
        //stocklistingdto.partnumber = txtPartNo.Text;
        stocklistingdto.Description = txtDescription.Text;
        DataSet dsRegionDetails = stocklistingrPresenter.SearchStockList(stocklistingdto);//FIRSTNAME, partnumber, Description
        if (Common.IsValidDataSet(dsRegionDetails))
        {
            gvStockListing.DataSource = dsRegionDetails;
            gvStockListing.DataBind();

        }
        else
        {
            gvStockListing.DataSource = null;
            gvStockListing.DataBind();
        }

        gvStockListing.UseAccessibleHeader = true;
        gvStockListing.HeaderRow.TableSection = TableRowSection.TableHeader;
        dsRegionDetails = null;
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        lblTotalValue.Text = "";
        lblTotalQuantity.Text = "";
        decimal sum = 0;
        decimal sum1 = 0;
        decimal a;
        decimal b;
        decimal c;
        decimal add = 0;


        if (!String.IsNullOrWhiteSpace(ddlWareHouseName.SelectedItem.Text))
            firstname = ddlWareHouseName.SelectedItem.Text;
        else
            firstname = null;


        if (!String.IsNullOrWhiteSpace(txtDescription.Text))
            description = txtDescription.Text;
        else
            description = null;


        stocklistingdto.firstname = ddlWareHouseName.SelectedValue.ToString();
        //stocklistingdto.partnumber = txtPartNo.Text;
        stocklistingdto.Description = txtDescription.Text;
        stocklistingdto.DealerID = DealerID.ToString();
        DataSet ds = stocklistingrPresenter.SearchStockList(stocklistingdto);
        if (Common.IsValidDataSet(ds))
        {
            gvStockListing.DataSource = ds.Tables[0];
            gvStockListing.DataBind();
        }
        else
        {
            gvStockListing.DataSource = null;
            gvStockListing.DataBind();
        }
        //upRM.Update();

        ds = null;


      
        //  decimal temp = 0;
        foreach (GridViewRow row in gvStockListing.Rows)
        {

            Label lblStockValue = (Label)row.FindControl("lblStockValue");
            Label lblStock = (Label)row.FindControl("lblStock");


            if (lblStockValue.Text == "")
            {
                lblStockValue.Text = "0";


            }

            sum1 = Convert.ToDecimal(lblStockValue.Text) + sum1;
            lblTotalValue.Text = Convert.ToString(sum1);

            if (lblStock.Text == "")
            {
                lblStock.Text = "0";



            }
            sum = Convert.ToDecimal(lblStock.Text) + sum;
            lblTotalQuantity.Text = Convert.ToString(sum);


            a = Convert.ToDecimal(sum);
            b = Convert.ToDecimal(sum1);


            lblTotalQuantity.Text = a.ToString("#,##0.##");
            lblTotalValue.Text = b.ToString("#,##0.##");
            add = Convert.ToDecimal(sum + sum1);
            c = Convert.ToDecimal(add);



        }

    }


    protected void btnClear_Click(object sender, EventArgs e)
    {
        ddlWareHouseName.SelectedIndex = 0;
        //txtPartNo.Text = "";
        txtDescription.Text = "";
        gvStockListing.DataSource = null;
        gvStockListing.DataBind();
        lblTotalQuantity.Text = "";
        lblTotalValue.Text = "";
    }


    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> GetWHname(string prefixText)
    {
        DataSet dsDetails = new DataSet();

        dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "proc_CEMSRevamp_SearchWHName_Web");
        List<string> WHName = new List<string>();
        string cName;

        foreach (DataRow row in dsDetails.Tables[0].Rows)
        {
            cName = row["WHName"].ToString();
            WHName.Add(cName);
        }

        return WHName;
    }





    //[System.Web.Script.Services.ScriptMethod()]
    //[System.Web.Services.WebMethod]
    //public static List<string> GetParts(string prefixText)
    //{
    //    DataSet dsDetails = new DataSet();

    //    dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "proc_CEMSRevamp_SearchPartNo_Web");
    //    List<string> parts = new List<string>();
    //    string cName;

    //    foreach (DataRow row in dsDetails.Tables[0].Rows)
    //    {

    //        cName = row["ItemNo"].ToString();

    //        parts.Add(cName);

    //    }

    //    return parts;
    //}


    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> GetDes(string prefixText, int count, string contextKey)
    {
        DataSet dsDetails = new DataSet();

        //dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "proc_CEMSRevamp_SearchDes_Web");
        SqlParameter[] parameter = new SqlParameter[2];

        parameter[0] = new SqlParameter("@prefixText", prefixText);
        //parameter[1] = new SqlParameter("@WareHouseNo", contextKey);
        parameter[1] = new SqlParameter("@DealerID", DealerID);

        dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_SearchDes_WebStockList", parameter);//proc_CEMSRevamp_SearchDes_Web
        List<string> Des = new List<string>();
        string cName;

        foreach (DataRow row in dsDetails.Tables[0].Rows)
        {

            cName = row["Description"].ToString();

            Des.Add(cName);

        }

        return Des;
    }

    protected void ddlWareHouseName_SelectedIndexChanged(object sender, EventArgs e)
    {
        autoPartandDes1.ContextKey = ddlWareHouseName.SelectedValue.ToString();
    }

  



        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod(EnableSession = true)]
        //public static List<string> Getdescription(string prefixText, int count, string contextKey)
        //{
        //    // int DealerStateId=Convert.ToInt32();
        //    DataSet dsDetails = new DataSet();
        //    SqlParameter[] parameter = new SqlParameter[3];

        //    parameter[0] = new SqlParameter("@prefixText", contextKey);
        //    parameter[1] = new SqlParameter("@Product", null);
        //    if (prefixText == "6")
        //    {
        //        parameter[2] = new SqlParameter("@DealerState", prefixText);
        //    }
        //    else
        //    {
        //        parameter[2] = new SqlParameter("@DealerState", "99");
        //    }
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("Pro_CEMS_DisplayDescription", parameter);
        //    List<string> Desc = new List<string>();
        //    string des;
        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {
        //        des = row["Description"].ToString();
        //        Desc.Add(des);
        //    }

        //    return Desc;
        //}




    }
