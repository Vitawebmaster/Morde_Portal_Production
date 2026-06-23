using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class StockMovementMaster : System.Web.UI.Page
    {
        public string ItemID, UOMID;
        StockMovementDTO stockMovementDTO = new StockMovementDTO();
        IStockMovementPresenter stockMovementPresenter = (new Resolver()).ResolverstockMovementPresenter();
        StockMovementDataAccess stockMovementDataAccess = new StockMovementDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Stock Movement";
                AutoDescription.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];

                fillWareHouseDropdown();
                fillToWareHouseDropdown();
            }
        }
        private void fillWareHouseDropdown()
        {

            Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            stockMovementDTO.DealerID = Convert.ToInt32(Session["DealerID"].ToString());

            DataSet ds1 = stockMovementPresenter.getWareHouse(stockMovementDTO);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlFromWH.DataSource = ds1;
                ddlFromWH.DataTextField = "WHName";
                ddlFromWH.DataValueField = "WHID";
                ddlFromWH.DataBind();

            }
            ddlFromWH.Items.Insert(0, "Select");
        }
        private void fillToWareHouseDropdown()
        {

            Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            stockMovementDTO.DealerID = Convert.ToInt32(Session["DealerID"].ToString());

            DataSet ds1 = stockMovementPresenter.getWareHouse(stockMovementDTO);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlToWHName.DataSource = ds1;
                ddlToWHName.DataTextField = "WHName";
                ddlToWHName.DataValueField = "WHID";
                ddlToWHName.DataBind();

            }
            ddlToWHName.Items.Insert(0, "Select");
        }

        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetDescription(string prefixText, int count, string contextKey)
        //{
        //    DataSet dsDetails = new DataSet();
        //    SqlParameter[] parameter = new SqlParameter[2];
        //    parameter[0] = new SqlParameter("@prefixText", prefixText);
        //    parameter[1] = new SqlParameter("@WarehouseNo", contextKey);
        //    // dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "Proc_CEMSRevamp_StockDispose");
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_StockMovementTextDesc", parameter);
        //    List<string> ItemCodes = new List<string>();
        //    string items;
        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {
        //        string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["Description"].ToString(), row["PartNumber"].ToString());

        //        ItemCodes.Add(item);
        //    }

        //    //foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    //{
        //    //    items = row["Description"].ToString();

        //    //    ItemCodes.Add(items);
        //    //}

        //    return ItemCodes;
        //}


        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> GetDescription(string prefixText, int count, string contextKey)
        {
            // int DealerStateId=Convert.ToInt32();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);

            parameter[2] = new SqlParameter("@DealerId", contextKey);

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProductsForDealer", parameter);
            List<string> Desc = new List<string>();
            string des , itemid;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                itemid = row["itemid"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["Description"].ToString(), row["itemid"].ToString());

                Desc.Add(item);

                
            }

            return Desc;
        }



        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            DataSet result = new DataSet();
          
            {
                stockMovementDTO.stock = txtStock.Text;
                string StockMovementID;

                int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
                stockMovementDTO.FromWHID = Convert.ToInt32(ddlFromWH.SelectedValue);
                stockMovementDTO.ToWHID = Convert.ToInt32(ddlToWHName.SelectedValue);
                stockMovementDTO.ItemID = Convert.ToInt32(Session["PartNumber"]);
                stockMovementDTO.Qty = Convert.ToInt32(txtQty.Text.Replace(",", ""));
                stockMovementDTO.DealerID = Convert.ToInt32(DealerID);
                if (Convert.ToDecimal(txtStock.Text) < Convert.ToDecimal(txtQty.Text))
                {
                    uscMsgBox1.AddMessage("Sorry Quantity is Greter than Stock!", uscMsgBox.enmMessageType.Attention);
                }
                else
                {
                    result = stockMovementPresenter.InsertStockMovement(stockMovementDTO);


                    //   stockMovementDataAccess.GetMAP(stockMovementDTO);
                    if (result != null)
                    {
                        StockMovementID = result.Tables[0].Rows[0]["StockMovementID"].ToString();
                        stockMovementDTO.StockMovementNo = Convert.ToInt32(result.Tables[0].Rows[0]["StockMovementNo"]);

                        if (btnSubmit.Text == "Submit")
                        {


                            for (int i = 0; i <= 1; i++)
                            {
                                SqlParameter[] sp1 = new SqlParameter[8];
                                sp1[0] = new SqlParameter("@FromWHID", ddlFromWH.SelectedValue);
                                sp1[1] = new SqlParameter("@ToWHID", ddlToWHName.SelectedValue);
                                sp1[2] = new SqlParameter("@ItemID", Session["PartNumber"]);
                                sp1[3] = new SqlParameter("@Description", txtDesc.Text);
                                sp1[4] = new SqlParameter("@Qty", txtQty.Text.Replace(",", ""));
                                sp1[5] = new SqlParameter("@dealerID", DealerID);
                                sp1[6] = new SqlParameter("@UOMID", Session["UOM"]);
                                if (i == 0)
                                {
                                    sp1[7] = new SqlParameter("@Mode", "FromWH");
                                }
                                else
                                {
                                    sp1[7] = new SqlParameter("@Mode", "ToWH");
                                }
                                string spname = "Proc_MFPLUpdateWHToWHStock";
                                //int result1 = SqlHelper.ExecuteNonQuery("Proc_MFPLUpdateWHToWHStock", sp);

                                int result1 = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, spname, sp1);


                                if (i == 0)
                                {
                                    SqlParameter[] sp2 = new SqlParameter[2];
                                    sp2[0] = new SqlParameter("@WareHouseNo", ddlFromWH.SelectedValue);
                                    sp2[1] = new SqlParameter("@PartNumber", Session["PartNumber"]);

                                    string spname1 = "proc_CEMSMFPL_MAPPI";
                                    int result2 = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, spname1, sp2);
                                }
                                else
                                {
                                    SqlParameter[] sp3 = new SqlParameter[2];
                                    sp3[0] = new SqlParameter("@WareHouseNo", ddlToWHName.SelectedValue);
                                    sp3[1] = new SqlParameter("@PartNumber", Session["PartNumber"]);

                                    string spname2 = "proc_CEMSMFPL_MAPPI";
                                    int result3 = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, spname2, sp3);

                                }



                            }
                        }
                        Response.Redirect("StockMovementList.aspx?StockMovementNo = " + stockMovementDTO.StockMovementNo);
                        txtDesc.Text = "";
                        //txtUOM.Text = "";
                        txtStock.Text = "";
                        //txtItemNo.Text = "";
                        ddlFromWH.SelectedIndex = 0;
                        ddlToWHName.SelectedIndex = 0;
                        uscMsgBox1.AddMessage("Stock Transfered From " + ddlFromWH.SelectedItem.Text + " To " + ddlToWHName.SelectedItem.Text + "!!!", uscMsgBox.enmMessageType.Success);
                        // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Stock Transfered From " + ddlFromWH.SelectedItem.Text + " To " + ddlToWHName.SelectedItem.Text + "!!!')", true);

                    }
                }
            }
        }

        protected void ddlToWHName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlFromWH_SelectedIndexChanged(object sender, EventArgs e)
        {
            AutoDescription.ContextKey = ddlFromWH.SelectedValue;
            //DataSet dsDetails = new DataSet();
            //dsDetails = AutoComplete.FetchAutoComplete(null, ddlFromWH.SelectedValue.Replace("'", "''"), "Proc_CEMSRevamp_StockDispose");
            //DataTable dt = dsDetails.Tables[0];
            //if (dt.Rows.Count > 0)
            //{
            //    try
            //    {

            //        ddlDesc.DataSource = dt;
            //        ddlDesc.DataTextField = "Description";
            //        ddlDesc.DataValueField = "PartNumber";
            //        ddlDesc.DataBind();
            //        ddlDesc.Items.Insert(0, "Select");

            //    }
            //    catch
            //    {

            //    }
            //}
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("StockMovementList.aspx");
        }

        protected void txtDesc_TextChanged(object sender, EventArgs e)
        {
            string ItmeId = hfAutoItemId.Value;
            string contextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString();
            DataSet dsDetails = new DataSet();
            // dsDetails = AutoComplete.FetchAutoComplete(null, ddlDesc.SelectedValue.Replace("'", "''"), "Proc_CEMSRevamp_StockMovementTextDesc");
            SqlParameter[] sp = new SqlParameter[2];
            sp[0] = new SqlParameter("@WarehouseNo", ddlFromWH.SelectedValue);
            sp[1] = new SqlParameter("@selectDetails", ItmeId);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_StockMovementTextDesc", sp);
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {
                try
                {
                    //txtItemNo.Text = dt.Rows[0]["ItemNo"].ToString();
                    txtStock.Text = dt.Rows[0]["Stock"].ToString();
                    Session["PartNumber"] = dt.Rows[0]["PartNumber"].ToString();
                    ItemID = Session["PartNumber"].ToString();
                    //txtUOM.Text = dt.Rows[0]["UOMName"].ToString();
                    Session["UOM"] = dt.Rows[0]["UOM"].ToString();
                    //UOMID = Session["UOM"].ToString();
                }
                catch
                {

                }

            }
        }


    }
}