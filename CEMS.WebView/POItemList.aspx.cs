using System;
using CEMS.DataAccess;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;
using System.Data.SqlClient;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class POItemList : System.Web.UI.Page
    {
        POItemListDataAccess poItemListDataAccess = new POItemListDataAccess();
        private string FilterDate;
        private string FilterStatus;
        private string FilterDescription;

        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        DataSet ds = new DataSet();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["dID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                AutoCompleteExtenderDescription.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString();
                FillStatus();
            }

        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {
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

        private void FillStatus()
        {
            DataSet ds1 = new DataSet();
            ds1 = poItemListDataAccess.GetPoStatus();
            if (ds1.Tables[0].Rows.Count > 0 && ds1 != null)
            {
                ddlPOStatus.DataSource = ds1;
                ddlPOStatus.DataTextField = "POStatus";
                ddlPOStatus.DataValueField = "POStatusID";
                ddlPOStatus.DataBind();
            }
            else
            {
                ddlPOStatus.DataSource = null;
                ddlPOStatus.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            //DateTime fDate = DateTime.Parse(txtFromDate.Text);
            //string ProperfDate = fDate.ToString("yyyyMMdd");

            //DateTime tDate = DateTime.Parse(txtToDate.Text);
            //string PropertDate = tDate.ToString("yyyyMMdd");

            //DataSet dsGetPoItemList = new DataSet();
            //dsGetPoItemList = poItemListDataAccess.GetPoItemList(ProperfDate, PropertDate, ddlPOStatus.SelectedValue, Session["ModelID"].ToString(), Session["dID"].ToString());
            //if (dsGetPoItemList.Tables[0].Rows.Count > 0 && dsGetPoItemList != null)
            //{
            //    gvPOItemList.DataSource = dsGetPoItemList;
            //    gvPOItemList.DataBind();
            //}
            //else
            //{
            //    gvPOItemList.DataSource = null;
            //    gvPOItemList.DataBind();
            //}

            string str = "";
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime fDate = DateTime.Parse(txtFromDate.Text);
                string ProperfDate = fDate.ToString("yyyyMMdd");

                DateTime tDate = DateTime.Parse(txtToDate.Text);
                string PropertDate = tDate.ToString("yyyyMMdd");

                FilterDate = "and Convert (Varchar,PO.WhenEntered,112) between '" + ProperfDate + "'  and '" + PropertDate + "'";
            }
            else
            {
                FilterDate = "";
            }

            if (ddlPOStatus.SelectedIndex > 0)
            {
                FilterStatus = "and poi.ItemStatusID=" + ddlPOStatus.SelectedValue + "";
            }
            else
            {
                FilterStatus = "";
            }

            if (txtDiscription.Text != "")
            {
                FilterDescription = "and im.ItemID='" + Session["ModelID"].ToString() + "'";
            }
            else
            {
                FilterDescription = "";
            }

            string AllFilters = " " + FilterDate + " " + FilterStatus + " " + FilterDescription + "";

            if (AllFilters != "")
            {
                str = @"select PO.PONumber,POI.POItemID as [POItem ID],Convert (Varchar,PO.WhenEntered,106) as [PO Date],Convert (Varchar,PO.deliveryDate,106) as [Delivery Date],
                        IM.Description,PIPD.Basicprice as [Basic Price],POI.Qty,Sum(Isnull(IDM.InvoiceQty,0)) as [Invoice Qty],POI.Qty-Sum(Isnull(IDM.InvoiceQty,0)) as [Balance Qty],
                        (POI.Qty-Sum(Isnull(IDM.InvoiceQty,0)))*PIPD.Basicprice as [Value for Balance Qty]
                        from PUrchaseOrderItem POI 
                        join PurchaseOrder PO on POI.POID=PO.POId
                        join ItemMaster IM on IM.ItemId=POI.ModelId
                        join POItemPriceDLT PIPD on  PIPD.POItemID=POI.POItemID 
                        left join InvoiceDetailMaster IDM on IDM.PortalPOItemNo=POI.POITemid
                        where PO.DealerID=" + Session["dID"].ToString() + "" + AllFilters + "group by PO.PONumber,POI.POItemID,poi.ItemStatusID,Convert (Varchar,PO.WhenEntered,106) ,Convert (Varchar,PO.deliveryDate,106)," +
                        "IM.Description,PIPD.Basicprice,POI.Qty";

                SqlCommand cmd = new SqlCommand(str, Con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvPOItemList.DataSource = ds;
                    gvPOItemList.DataBind();
                    gvPOItemList.UseAccessibleHeader = true;
                    gvPOItemList.HeaderRow.TableSection = TableRowSection.TableHeader;
                   // ScriptManager.RegisterStartupScript(gvPOItemList, gvPOItemList.GetType(), "fnClickRedraw", builder.ToString(), false);
                }
                else
                {
                    gvPOItemList.DataSource = null;
                    gvPOItemList.DataBind();
                }
            }
        }

        protected void txtDiscription_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            string contextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@Product", txtDiscription.Text.Replace("'", "''"));

            if (contextKey == "6")
            {
                parameter[2] = new SqlParameter("@DealerState", contextKey);
            }
            else
            {
                parameter[2] = new SqlParameter("@DealerState", "99");
            }
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0 && dt.Rows.Count <= 1)
            {
                Session["ModelID"] = dt.Rows[0]["ItemId"].ToString();
            }
        }

        protected void gvPOItemList_PreRender(object sender, EventArgs e)
        {
            gvPOItemList.UseAccessibleHeader = true;
            gvPOItemList.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
    }
}