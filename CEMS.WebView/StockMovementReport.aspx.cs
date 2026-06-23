using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;


namespace CEMS.WebView
{
    public partial class StockMovementReport : System.Web.UI.Page

    {
        StockMovementReportDTO stockMovementReportDTO = new StockMovementReportDTO();
        IStockMovementReportPresenter stockMovementReportpresenter = (new Resolver()).ResolverStockMovementReportPresenter();

        string searchval;
        static string ItemID;
        protected void Page_Load(object sender, EventArgs e)
        {
            //when page for the first time
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Stock Movement Report";
                fillWHName();
            }
            
           // fillWH();
        }

        private void fillWHName()
        {
            DataSet ds = stockMovementReportpresenter.GetWHDetails();
            if (Common.IsValidDataSet(ds))
            {
                ddlWHName.DataSource = ds;
                ddlWHName.DataTextField = "WHName";
                ddlWHName.DataValueField = "WHID";
                ddlWHName.DataBind();
            }
            else
            {
                ddlWHName.DataSource = null;
                ddlWHName.DataBind();
            }
            //ddlWHName.Items.Insert(0, "select");
        }

        //private void setData()
        //{

        //}
        //private void fillWHName()
        //{
        //    //DataSet ds1 = new DataSet();
        //    //ds1 = stockMovementReportpresenter.GetWHDetails();
        //    //ddlWHName.DataSource = ds1;
        //    //ddlWHName.DataTextField = "WareHouseName";
        //    //ddlWHName.DataValueField = "WareHouseID";
        //    //ddlWHName.DataBind();
        //    //ddlWHName.Items.Insert(0, "select");
        //}




        protected void btnSubmit_Click(object sender, EventArgs e)
        {            
            CheckValue();
        }
        private void FillGrid(string searchval)
        {

            DataSet ds1 = new DataSet();
            try
            {
                ds1 = stockMovementReportpresenter.FillGV(stockMovementReportDTO);
                if (ds1 != null)
                {
                    gvStockMovementReport.DataSource = ds1;
                    gvStockMovementReport.DataBind();
                }
                else
                {
                    gvStockMovementReport.DataSource = null;
                    gvStockMovementReport.DataBind();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        //private void FillGrid(int numberval)
        //{
        //    DataSet ds1 = new DataSet();
        //    try
        //    {
        //       ds1 = stockMovementReportpresenter.FillGV(stockMovementReportDTO);
        //        if (ds1 != null)
        //        {
        //            gvStockMovementReport.DataSource = ds1;
        //            gvStockMovementReport.DataBind();
        //        }
        //        else
        //        {
        //            gvStockMovementReport.DataSource = null;
        //            gvStockMovementReport.DataBind();
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //private void FillGrid(DateTime? Date)
        //{
        //    DataSet ds1 = new DataSet();
        //    ds1 = stockMovementReportpresenter.FillGV(stockMovementReportDTO);
        //    try
        //    {
               
        //        if (ds1 != null)
        //        {
        //            gvStockMovementReport.DataSource = ds1;
        //            gvStockMovementReport.DataBind();
        //        }
        //        else
        //        {
        //            gvStockMovementReport.DataSource = null;
        //            gvStockMovementReport.DataBind();
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        private void FillGrid(DateTime? FromDate, DateTime? ToDate)
        {
            DataSet ds1 = new DataSet();
            try
            {
               // ds1 = purchaseorderlistpresenter.GetPOlistDetails(purchaseorderlistdto);
                ds1 = stockMovementReportpresenter.FillGV(stockMovementReportDTO);
                if (ds1 != null)
                {
                    gvStockMovementReport.DataSource = ds1;
                    gvStockMovementReport.DataBind();
                }
                else
                {
                    gvStockMovementReport.DataSource = null;
                    gvStockMovementReport.DataBind();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void CheckValue()
        {
            
            //if (txtFromDate != null && txtToDate != null)
            //{
            //    salesOrderListDTO.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    salesOrderListDTO.ToDate = Convert.ToDateTime(txtToDate);
            //    FillGrid(salesOrderListDTO.Dealername);
            //}

            if (txtItemNo.Text != "")
            {
                stockMovementReportDTO.searchtearm1 = txtItemNo.Text;
                

                FillGrid(stockMovementReportDTO.searchtearm1);
            }

           
            else if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string FrmDate1 = FromDate.ToString("yyyyMMdd");
                stockMovementReportDTO.FrmDate = FrmDate1;

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string TDate1 = ToDate.ToString("yyyyMMdd");
                stockMovementReportDTO.TDate = TDate1;
                FillGrid(stockMovementReportDTO.Fromdate, stockMovementReportDTO.Todate);
                //stockMovementReportDTO.Fromdate = Convert.ToDateTime(txtFromDate.Text);
                //stockMovementReportDTO.Todate = Convert.ToDateTime(txtToDate.Text);
                //FillGrid(stockMovementReportDTO.Fromdate, stockMovementReportDTO.Todate);
                //FillGrid(FrmDate1,TDate1);
            }

            //else if (ddlWHName.SelectedValue != null && ddlWHName.SelectedValue != "0")
            //{
            //    stockMovementReportDTO.searchtearm = ddlWHName.SelectedValue.ToString();
            //}
            //else
            //{
            //    ddlWHName.SelectedValue = "1";
            //}

            else if (ddlWHName.SelectedItem.Text != null)
            {

                stockMovementReportDTO.searchtearm = ddlWHName.SelectedIndex.ToString();
                FillGrid(stockMovementReportDTO.searchtearm);
            }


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

        
    }
}