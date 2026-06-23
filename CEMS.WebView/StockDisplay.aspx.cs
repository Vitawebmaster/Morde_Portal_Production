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

public partial class StockDisplay : System.Web.UI.Page
{
    StockDisplayDTO stockdisplaydto = new StockDisplayDTO();
    IStockDisplayPresenter stockDisplayPresenter = (new Resolver()).ResolverStockDisplayPresenter();
    string firstname = "";
    string partname = "";
    string description = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Stock Display";
            FillPageGrid();
            
        }
    }

    private void FillPageGrid()
    {

        DataSet dsDetails = new DataSet();

       dsDetails = stockDisplayPresenter.SearchWHNameNo();
        if (dsDetails.Tables[0].Rows.Count > 0)
        {
            ddlWHnameNo.DataSource = dsDetails.Tables[0];
            ddlWHnameNo.DataTextField = "FIRSTNAME";
            ddlWHnameNo.DataValueField = "WHNO";
            ddlWHnameNo.DataBind();
        }
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> GetParts(string prefixText)
    {
        DataSet dsDetails = new DataSet();
        
        dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "proc_CEMSRevamp_SearchPartNo_Web");
        List<string> parts = new List<string>();
        string cName;

        foreach (DataRow row in dsDetails.Tables[0].Rows)
        {
            //String From DataBase(dbValues)
            cName = row["ItemNo"].ToString();

            parts.Add(cName);

        }

        return parts;
    }

    protected void txtSearchPart_TextChanged(object sender, EventArgs e)
    {
        DataSet dsDetails = new DataSet();
      

        dsDetails = AutoComplete.FetchAutoComplete(null, txtSearchPart.Text.Replace("'", "''"), "proc_CEMSRevamp_SearchPartNo_Web");
        DataTable dt = dsDetails.Tables[0];
        if (dt.Rows.Count > 0)
        {
            txtSearchDescription.Text = dt.Rows[0]["Description"].ToString();
        }
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]

    public static List<string> GetDes(string prefixText)
    {
        DataSet dsDetails = new DataSet();
       
        dsDetails = AutoComplete.FetchAutoComplete(null, null, "proc_CEMSRevamp_SearchDes_Web");
        List<string> Des = new List<string>();
        string cName;

        foreach (DataRow row in dsDetails.Tables[0].Rows)
        {
           
            cName = row["Description"].ToString();

            Des.Add(cName);

        }

        return Des;
    }

    protected void txtSearchDescription_TextChanged(object sender, EventArgs e)
    {
        DataSet dsDetails = new DataSet();
        dsDetails = AutoComplete.FetchAutoComplete(null, txtSearchDescription.Text.Replace("'", "''"), "proc_CEMSRevamp_SearchDes_Web");
        DataTable dt = dsDetails.Tables[0];
        if (dt.Rows.Count > 0)
        {
            txtSearchPart.Text = dt.Rows[0]["ItemNo"].ToString();
        }
    }



    private void FillStockSearchGrid(string FIRSTNAME, string partnumber, string Description)
    {
      
        stockdisplaydto.FIRSTNAME = FIRSTNAME;
        stockdisplaydto.partnumber = partnumber;
        stockdisplaydto.Description = Description;
        DataSet dsRegionDetails = stockDisplayPresenter.SearchStockDisplay(stockdisplaydto);//FIRSTNAME, partnumber, Description
        if (Common.IsValidDataSet(dsRegionDetails))
        {
            gvStockDisplay.DataSource = dsRegionDetails;
            gvStockDisplay.DataBind();
          
        }
        else
        {
            gvStockDisplay.DataSource = null;
            gvStockDisplay.DataBind();
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        firstname = ddlWHnameNo.SelectedValue.ToString();
        partname = txtSearchPart.Text;
        description = txtSearchDescription.Text;
        FillStockSearchGrid(firstname, partname, description);//firstname, partname, description
    }

   
}