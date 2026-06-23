using System;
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
    public partial class GRList : System.Web.UI.Page
    {
        GRListDTO grListDTO = new GRListDTO();
        IGRListPresenter grListPresenter = (new Resolver()).ResolverGRListPresenter();
        string strSearch = "";
        string SearchBy = "";
        string searchval;
        string searchval1;  
        string serchterm;
        string fromdate;
        string todate;
        string invoiceno;
        string itemid;

        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        DataSet ds = new DataSet();


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Good Receipts List";
                Session["DealerStateId"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
                AutoCompleteExtenderDescription.ContextKey = Session["DealerStateId"].ToString();
               
                // FillGrid("");
                //txtPoNo.Enabled = false;
                //txtInvoiceNo.Enabled = false;
                //txtProductNo.Enabled = false;
                //txtFromDate.Enabled = false;
                //txtToDate.Enabled = false;

                AutoCompleteExtenderDescription.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            }
               

        }


        //private void FillGrid(string searchval)
        // {
        //     DataSet ds1 = new DataSet();

        //     {
        //         try
        //      //new edit open
        //         {
        //             if (searchval == "POID")
        //             {
        //                 grListDTO.searchtearm = txtPoNo.Text;
        //                 grListDTO.searchval = searchval;
        //             }
        //             else if (searchval == "InvoiceNo")
        //             {
        //                 grListDTO.searchtearm1 = txtInvoiceNo.Text;
        //                 grListDTO.searchval = searchval;
        //             }
        //             else if (searchval == "ItemID")
        //             {
        //                 grListDTO.searchtearm2 = txtProductNo.Text;
        //                 grListDTO.searchval = searchval;
        //             }
        //             else if (searchval == "Date")
        //             {
        //                 grListDTO.FromDate =Convert.ToDateTime(txtFromDate.Text);

        //                 grListDTO.ToDate = Convert.ToDateTime(txtToDate.Text);
        //                 grListDTO.searchval = searchval;
        //             }

        //             else
        //             {
        //                 grListDTO.searchval = searchval;
        //             }

        //             string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
        //             grListDTO.DealerID = DealerID;
        //             ds1 = grListPresenter.FillGV(grListDTO);
        //             if(ds1.Tables[0].Rows.Count>0 && ds1!=null)
        //             {
        //             gvGRList.DataSource = ds1;
        //             gvGRList.DataBind();
        //             gvGRList.UseAccessibleHeader = true;
        //             gvGRList.HeaderRow.TableSection = TableRowSection.TableHeader;
        //             }
        //             else
        //             {
        //                 gvGRList.DataSource = null;
        //                 gvGRList.DataBind();
        //         }

        //         }
        //         catch (Exception ex)
        //         {
        //             throw ex;
        //         }
        //     }
        // }
        //protected void ddlSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if(ddlSearchBy.SelectedValue=="Date")
        //    {
        //        txtFromDate.Enabled = true;
        //        txtFromDate.Focus();
        //        txtToDate.Enabled = true;

        //    }
        //    else if(ddlSearchBy.SelectedValue=="POID")
        //    {
        //        txtPoNo.Enabled = true;
        //        txtPoNo.Focus();
        //    }
        //    else if(ddlSearchBy.SelectedValue=="InvoiceNo")
        //    {
        //        txtInvoiceNo.Enabled = true;
        //        txtInvoiceNo.Focus();
        //    }
        //    else if(ddlSearchBy.SelectedValue=="ItemID")
        //    {
        //        txtProductNo.Enabled = true;
        //        txtProductNo.Focus();
        //    }
        //}

        private void FillAllDataInGrid(string DealerID)
        {
            grListDTO.DealerID = DealerID;

            try
            {
                //string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                DataSet ds = new DataSet();
                grListDTO.DealerID = DealerID;
                ds = grListPresenter.FillGVSearchALL(grListDTO);
                if (ds.Tables[0].Rows.Count > 0 && ds != null)
                {
                    gvGRList.DataSource = ds;
                    gvGRList.DataBind();
                }
                else
                {  //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert Message", "alert('No Physical Inventory History Found')", true);

                    gvGRList.DataSource = null;
                    gvGRList.DataBind();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void FilterValues()
             

        {
            int count = 0;
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            string WhereText = "";
            lblTotalQuantity.Text = "";
            lblTotalValue.Text = "";
            DataSet dsDetails = new DataSet();

            if (DealerID != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and GoodReceipt.DealerID='" + DealerID + "'";
                }
                else
                {
                    WhereText = "where GoodReceipt.DealerID='" + DealerID + "'";
                }
            }


            if (txtPoNo.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and PurchaseOrder.PONumber='" + txtPoNo.Text + "'";
                }
                else
                {
                    WhereText = "where PurchaseOrder.PONumber='" + txtPoNo.Text + "'";
                }
            }



            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                if (WhereText != "")


                {
                    WhereText += "and Convert(varchar(20),GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
                else
                {
                    WhereText = "where Convert(varchar(20),GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
            }




            if (txtProductNo.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and GoodsReceiptItem.Description= '" + txtProductNo.Text + "'";
                }
                else
                {
                    WhereText = "where GoodsReceiptItem.Description= '" + txtProductNo.Text + "'";
                }
            }

            if (txtInvoiceNo.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and GoodReceipt.InvoiceNo= '" + txtInvoiceNo.Text + "'";
                }
                else
                {
                    WhereText = "where GoodReceipt.InvoiceNo= '" + txtInvoiceNo.Text + "'";
                }
            }



            string str = " select GoodReceipt.POReceiptID , GoodReceipt.DealerID,GoodReceipt.POID,PurchaseOrder.PONumber,GoodReceipt.GoodReceiptNo  AS [GR No],GoodReceipt.WhenEntered as [GR Date],GoodReceipt.InvoiceNo,InvoiceHDR.InvoiceDate, " +
                          " GoodsReceiptItem.Description,GoodsReceiptItem.POQty [PO Qty],GoodsReceiptItem.ReceiptQty,isNull( InvoiceDetailMaster.NetValRs ,0)as NetValue from GoodReceipt " +
                          "  join GoodsReceiptItem on GoodsReceiptItem.POReceiptID=GoodReceipt.POReceiptID  " +
                          "  join InvoiceHDR on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo " +
                          "  join  InvoiceDetailMaster on GoodsReceiptItem.InvoiceDetailID=InvoiceDetailMaster.InvoiceDetailID " +
                          "  join PurchaseOrder on PurchaseOrder.POID=GoodReceipt.POID " + WhereText;


            //dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
            if (count == 0)
            {
                SqlCommand cmd = new SqlCommand(str, Con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dsDetails);

                if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
                {
                    gvGRList.DataSource = dsDetails;
                    gvGRList.DataBind();

                    DataTable table;
                    table = dsDetails.Tables[0];

                    // Declare an object variable.
                    decimal Quantity, NetValue;
                    Quantity = Convert.ToDecimal(table.Compute("Sum(ReceiptQty)", ""));
                    NetValue = Convert.ToDecimal(table.Compute("Sum(NetValue)", ""));
                    lblTotalQuantity.Text = Quantity.ToString("#,##0.##");
                    lblTotalValue.Text = NetValue.ToString("#,##0.##");
                    gvGRList.UseAccessibleHeader = true;
                    gvGRList.HeaderRow.TableSection = TableRowSection.TableHeader;
                       upBL.Update();
                }
                else
                {
                    gvGRList.DataSource = null;
                    gvGRList.DataBind();
                    uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                    //DisplayMeassges("There is no record found!!!", "SuccessMessage");
                }
            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                gvGRList.DataSource = null;
                gvGRList.DataBind();
               
            }
            
            //  Session.Remove("ItemId");
        }
       

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            
            FilterValues();

            //string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            //grListDTO.DealerID = DealerID;
            // CheckValue();



            //new comment after this line
            //if (txtPoNo.Text == "" && txtInvoiceNo.Text == "" && txtProductNo.Text == "" && txtFromDate.Text == "" && txtToDate.Text == "")
            //{
            //    FillAllDataInGrid(DealerID);
            //}
            //else
            //{
            //    if (txtPoNo.Text != "")
            //    {
            //        grListDTO.searchtearm = (txtPoNo.Text);

            //        // grListDTO.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
            //        FillGrid(grListDTO);
            //    }
            //    else if (txtInvoiceNo.Text != "")
            //    {
            //        grListDTO.searchtearm1 = txtInvoiceNo.Text;
            //        //   grListDTO.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
            //        FillGrid(grListDTO);
            //    }
            //    else if (txtProductNo.Text != "")
            //    {
            //        grListDTO.searchtearm2 = txtProductNo.Text;
            //        //  grListDTO.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
            //        FillGrid(grListDTO);
            //    }

            //    else if (txtFromDate.Text != "" && txtToDate.Text != "")
            //    {
            //        grListDTO.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //        grListDTO.ToDate = Convert.ToDateTime(txtToDate.Text);
            //        FillGrid(grListDTO);
            //    }

            //    else if (txtPoNo.Text !="" && txtInvoiceNo.Text !="" && txtProductNo.Text!="")
            //    {
            //        grListDTO.searchtearm = txtPoNo.Text;
            //        grListDTO.searchtearm1 = txtInvoiceNo.Text;
            //        grListDTO.searchtearm2 = txtProductNo.Text;
            //        FillGrid(grListDTO);
            //    }

            //    else
            //    {
            //        FillGrid(grListDTO);
            //    }

            //    txtPoNo.Text = "";
            //    txtProductNo.Text = "";
            //    txtInvoiceNo.Text = "";
            //    txtFromDate.Text = "";
            //    txtToDate.Text = "";
            //}
            //  string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            // grListDTO.DealerID = DealerID;
            // CheckValue();

            //if (txtPoNo.Text != "" && txtInvoiceNo.Text == "" && txtProductNo.Text == "" && txtFromDate.Text == "" && txtToDate.Text == "")
            //{
            //    grListDTO.searchtearm = (txtPoNo.Text);

            //    // grListDTO.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
            //    FillGrid(grListDTO);
            //}
            //else if (txtInvoiceNo.Text != "" && txtPoNo.Text == "" && txtProductNo.Text == "" && txtFromDate.Text == "" && txtToDate.Text == "")
            //{
            //    grListDTO.searchtearm1 = txtInvoiceNo.Text;
            //    //   grListDTO.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
            //    FillGrid(grListDTO);
            //}
            //else if (txtProductNo.Text != "" && txtInvoiceNo.Text == "" && txtPoNo.Text == "" && txtFromDate.Text == "" && txtToDate.Text == "")
            //{
            //    grListDTO.searchtearm2 = txtProductNo.Text;
            //    //  grListDTO.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
            //    FillGrid(grListDTO);
            //}

            //else if (txtFromDate.Text != "" && txtToDate.Text != "" && txtInvoiceNo.Text == "" && txtProductNo.Text == "" && txtPoNo.Text == "" )
            //{
            //    grListDTO.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    grListDTO.ToDate = Convert.ToDateTime(txtToDate.Text);
            //    FillGrid(grListDTO);
            //}


            //else if (txtPoNo.Text == "" && txtInvoiceNo.Text == "" && txtProductNo.Text == "" && txtFromDate.Text == "" && txtToDate.Text == "")
            //{
            //    FillGrid(grListDTO);
            //}
            

            //else if (txtPoNo.Text!="" && txtFromDate.Text != "" && txtToDate.Text != "" && txtInvoiceNo.Text=="" && txtProductNo.Text=="")
            //{
            //    grListDTO.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    grListDTO.ToDate = Convert.ToDateTime(txtToDate.Text);
            //    grListDTO.searchtearm = txtPoNo.Text;
            //    //  grListDTO.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
            //    FillGrid(grListDTO);
            //}
            //else if (txtPoNo.Text == "" && txtFromDate.Text != "" && txtToDate.Text != "" && txtInvoiceNo.Text != "" && txtProductNo.Text == "")

            //{
            //    grListDTO.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    grListDTO.ToDate = Convert.ToDateTime(txtToDate.Text);
               
            //    grListDTO.searchtearm1 = txtInvoiceNo.Text;
                
            //  //  grListDTO.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
            //    FillGrid(grListDTO);
            //}
            //else if (txtPoNo.Text == "" && txtFromDate.Text != "" && txtToDate.Text != "" && txtInvoiceNo.Text == "" && txtProductNo.Text != "")
            //{
            //    grListDTO.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    grListDTO.ToDate = Convert.ToDateTime(txtToDate.Text);
            //    grListDTO.searchtearm2 = txtProductNo.Text;
            //    //  grListDTO.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
            //    FillGrid(grListDTO);
            //}

            //else if (txtPoNo.Text != "" && txtFromDate.Text == "" && txtToDate.Text == "" && txtInvoiceNo.Text != "" && txtProductNo.Text == "")

            //{
            //    grListDTO.searchtearm = txtPoNo.Text;
            //    grListDTO.searchtearm1 = txtInvoiceNo.Text;
            //    FillGrid(grListDTO);
            //}
            //else if (txtPoNo.Text != "" && txtFromDate.Text == "" && txtToDate.Text == "" && txtInvoiceNo.Text == "" && txtProductNo.Text != "")

            //{
            //    grListDTO.searchtearm = txtPoNo.Text;
            //    grListDTO.searchtearm2 = txtProductNo.Text;
            //    FillGrid(grListDTO);
            //}

            //else if (txtPoNo.Text == "" && txtFromDate.Text == "" && txtToDate.Text == "" && txtInvoiceNo.Text != "" && txtProductNo.Text != "")

            //{
            //    grListDTO.searchtearm1 = txtInvoiceNo.Text;
            //    grListDTO.searchtearm2 = txtProductNo.Text;
            //    FillGrid(grListDTO);
            //}

            //else if (txtPoNo.Text != "" && txtFromDate.Text == "" && txtToDate.Text == "" && txtInvoiceNo.Text != "" && txtProductNo.Text != "")

            //{
            //    grListDTO.searchtearm = txtPoNo.Text;
            //    grListDTO.searchtearm2 = txtProductNo.Text;
            //    grListDTO.searchtearm1 = txtInvoiceNo.Text;
            //    FillGrid(grListDTO);
            //}

            //else if (txtPoNo.Text != "" && txtFromDate.Text != "" && txtToDate.Text != "" && txtInvoiceNo.Text == "" && txtProductNo.Text != "")

            //{
            //    grListDTO.searchtearm = txtPoNo.Text;
            //    grListDTO.searchtearm2 = txtProductNo.Text;
            //    grListDTO.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    grListDTO.ToDate = Convert.ToDateTime(txtToDate.Text);
            //    FillGrid(grListDTO);
            //}

            //else if (txtPoNo.Text != "" && txtFromDate.Text != "" && txtToDate.Text != "" && txtInvoiceNo.Text != "" && txtProductNo.Text == "")

            //{
            //    grListDTO.searchtearm = txtPoNo.Text;
            //    grListDTO.searchtearm1 = txtInvoiceNo.Text;
            //    grListDTO.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    grListDTO.ToDate = Convert.ToDateTime(txtToDate.Text);
            //    FillGrid(grListDTO);
            //}

            //else if (txtPoNo.Text == "" && txtFromDate.Text != "" && txtToDate.Text != "" && txtInvoiceNo.Text != "" && txtProductNo.Text != "")

            //{
            //    grListDTO.searchtearm1 = txtInvoiceNo.Text;
            //    grListDTO.searchtearm2 = txtProductNo.Text;
            //    grListDTO.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    grListDTO.ToDate = Convert.ToDateTime(txtToDate.Text);
            //    FillGrid(grListDTO);
            //}
            //txtFromDate.Text = "";
            //txtToDate.Text = "";
            //txtPoNo.Text = "";
            //txtProductNo.Text = "";
            //txtInvoiceNo.Text = "";
            //if (ddlSearchBy.SelectedItem.Text == "Invoice No" && txtInvoiceNo.Text == "")
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter Invoice No!!!')", true);
            //}

            //else if (ddlSearchBy.SelectedItem.Text == "Item ID" && txtProductNo.Text == "")
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter Product No!!!')", true);
            //}

            //else if (ddlSearchBy.SelectedItem.Text == "PO No" && txtPoNo.Text == "")
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter Purchase Order No!!!')", true);
            //}
            //else if (ddlSearchBy.SelectedItem.Text == "Date" && txtFromDate.Text == "")
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter From Date!!!')", true);
            //}

            //else if (ddlSearchBy.SelectedItem.Text == "Date" && txtToDate.Text == "")
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter To Date!!!')", true);
            //}
            //else
            //{
            //    searchval = ddlSearchBy.SelectedValue;
            //    FillGrid(searchval);
            //    txtFromDate.Text = "";
            //    txtToDate.Text = "";
            //    txtPoNo.Text = "";
            //    txtInvoiceNo.Text = "";
            //    txtProductNo.Text = "";
            //}
        }

        private void FillGrid(GRListDTO grListDTO)
        {
            DataSet ds = new DataSet();
            try
            {
                string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                grListDTO.DealerID = DealerID;
                ds = grListPresenter.FillGV(grListDTO);
                if (ds.Tables[0].Rows.Count > 0 && ds != null)
                {
                    gvGRList.DataSource = ds;
                    gvGRList.DataBind();
                }
                else
                {  //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert Message", "alert('No Physical Inventory History Found')", true);

                    gvGRList.DataSource = null;
                    gvGRList.DataBind();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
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

        protected void gvGRList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmdView")
            {
          
                int RowIndex = Convert.ToInt32(e.CommandArgument);


                Label lblPOReceiptID = (Label)gvGRList.Rows[RowIndex].FindControl("lblPOReceiptID");
                try
                {
                    Response.Redirect("GoodsReceipt.aspx?GRID=" + lblPOReceiptID.Text+ "&CommandType=View");
                }

                catch
                {
                    throw;
                }

            }
        }

        //protected void Button1_Click(object sender, EventArgs e)
        //{
        //    Response.Redirect("http://dev4.copia21.com/purchaseorderlist.aspx");
        //}

        //protected void Button2_Click(object sender, EventArgs e)
        //{
        //    Response.Redirect("http://dev4.copia21.com/InvoiceList.aspx");
        //}


        //FillGVListSearchGrid(string searchBy, string searchValue);
        ///new edit comment
        //if(ddlSearchBy.SelectedValue=="Date")//new edit
        //{
        //    grListDTO.searchval = txtFromDate.Text + txtToDate.Text;
        //   // grListDTO.FromDate = txtFromDate.Text; //new edit1
        //    //grListDTO.ToDate = txtToDate.Text; //new edit1
        //   // grListDTO.searchval1 = txtToDate.Text;
        //    grListDTO.searchtearm = ddlSearchBy.SelectedValue;
        //    FillGrid(grListDTO.searchval, grListDTO.searchtearm);
        //}
        //else  if (ddlSearchBy.SelectedValue == "POID")
        //{

        //    grListDTO.searchval = txtPoNo.Text;
        //    grListDTO.searchtearm = ddlSearchBy.SelectedValue;
        //    FillGrid(grListDTO.searchval, grListDTO.searchtearm);
        //    txtPoNo.Text = "";
        //    txtPoNo.Enabled = false;
        //}
        //else if (ddlSearchBy.SelectedValue=="InvoiceNo")
        //{

        //    grListDTO.searchval = txtInvoiceNo.Text;
        //    grListDTO.searchtearm = ddlSearchBy.SelectedValue;
        //    FillGrid(grListDTO.searchval, grListDTO.searchtearm);
        //    txtInvoiceNo.Text = "";
        //    txtInvoiceNo.Enabled = false;
        //}
        //else if(ddlSearchBy.SelectedValue=="ItemID")
        //{

        //    grListDTO.searchval = txtProductNo.Text;
        //    grListDTO.searchtearm = ddlSearchBy.SelectedValue;
        //    FillGrid(grListDTO.searchval, grListDTO.searchtearm);
        //    txtProductNo.Text = "";
        //    txtProductNo.Enabled = false;
        //}
        //    //grListDTO.searchval = txtInvoiceNo.Text;
        //grListDTO.searchval = txtProductNo.Text;
        ////  grListDTO.searchtearm = ddlSearchBy.SelectedValue;
        //// FillGrid(grListDTO.searchval,grListDTO.searchtearm);
        //  grListDTO.POID = txtPoNo.Text;
        //FillGrid(searchval,fromdate,todate, invoiceno, itemid);


    }
}