using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using CEMS.Utility.DataAccessUtility;
using CEMS.IPresenter;
using CEMS.DTO;
using CEMS.Presenter.Resolver;
namespace CEMS.WebView
{
    public partial class CreateDelivery : System.Web.UI.Page
    {
        ICreateDeliveryPresenter createdeliveryPresenter = (new Resolver()).ResolveCreateDeliveryPresenter();
        CreateDeliveryDTO crdelDTO = new CreateDeliveryDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                SetData();
            }
        }

        private void SetData()
        {
            //  (this.Master as CEMS_Revamp).SetPageName("Create Delivery");

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {

        }

        private void ShowSuccessToast(string Message)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            FillGrid();
        }

        protected void gvCreateDelivery_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            //int RowIndex = Convert.ToInt32(e.CommandArgument);
            //Label lblItemNo = (Label)gvCreateDelivery.Rows[RowIndex].FindControl("lblItemNo");
            //FillGridCreateDelivery(lblItemNo.Text);
        }

        private void FillGrid()
        {
            try
            {

                DataSet ds = createdeliveryPresenter.FillGrid();

                gvCreateDelivery.DataSource = ds.Tables[0];
                gvCreateDelivery.DataBind();
            }
            catch (Exception)
            {

                throw;
            }

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {

            if (txtItemNo.Text != "")
            {
                FillGridCreateDelivery(txtItemNo.Text);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "updatealert", "alert('Please Enter SO Number')", true);

            }




        }

        private void FillGridCreateDelivery(string SalesOrderID)
        {

            crdelDTO.SalesOrderNo = SalesOrderID;

            try
            {
                DataSet ds = createdeliveryPresenter.FillGridCreateDelivery(crdelDTO);
                if (ds.Tables != null && ds.Tables[1].Rows.Count > 0)
                {
                    //txtSalesOderNo.Text = ds.Tables[1].Rows[0]["SalesOrderID"].ToString();
                    //txtShipToID.Text = ds.Tables[1].Rows[0]["ShipToID"].ToString();
                    txtDate.Text = ds.Tables[1].Rows[0]["WhenEntered"].ToString();
                    ViewState["DealerID"] = ds.Tables[1].Rows[0]["DealerId"].ToString();
                }


                //-----------Show Info Bill To--------------------------
                if (ds.Tables != null && ds.Tables[2].Rows.Count > 0)
                {
                    txtbtName.Text = ds.Tables[2].Rows[0]["CustomerName"].ToString();
                    txtbtaddress.Text = ds.Tables[2].Rows[0]["Address1"].ToString();
                    txtbtState.Text = ds.Tables[2].Rows[0]["DistrictName"].ToString();
                    txtbtPin.Text = ds.Tables[2].Rows[0]["PinCode"].ToString();
                }
                //-----------Show Info Ship To--------------------------
                if (ds.Tables != null && ds.Tables[3].Rows.Count > 0)
                {
                    txtstName.Text = ds.Tables[3].Rows[0]["CustomerName"].ToString();
                    txtstAddress.Text = ds.Tables[3].Rows[0]["Address1"].ToString();
                    txtstState.Text = ds.Tables[3].Rows[0]["DistrictID"].ToString();
                    txtstPin.Text = ds.Tables[3].Rows[0]["PinCode"].ToString();
                }

                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvCreateDelivery.DataSource = ds.Tables[0];
                    gvCreateDelivery.DataBind();
                    gvCreateDelivery.UseAccessibleHeader = true;
                    gvCreateDelivery.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
            catch (Exception)
            {

                throw;
            }

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            DataSet result = null;
            string DelvId = "";
            int counter = 0, chkcounter = 0;
            crdelDTO.SalesOrderNo = txtItemNo.Text;
            try
            {

                DataSet ds = createdeliveryPresenter.InsertDeliveryHeader(crdelDTO);
                if (ds != null)
                {
                    DelvId = ds.Tables[0].Rows[0]["DeliveryNo"].ToString();


                }


                else
                {
                    // ScriptManager.RegisterClientScriptBlock(this.Page.GetType(), "updatealert", @"&lt;script language='javascript'>setTimeout(""alert('Oops some error occured')"",500); </script>");
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "updatealert", "alert('Oops some error occured')", true);

                }
            }
            catch
            {

            }



            foreach (GridViewRow row in gvCreateDelivery.Rows)

            {
                CheckBox chkGrid = (CheckBox)row.FindControl("chboxGrid");
                TextBox TxtQty = (TextBox)row.FindControl("txtDeliveryQuantity");
                if (chkGrid.Checked == true && TxtQty.Text != "")
                {
                    chkcounter++;
                    Label txtItemID = (Label)row.FindControl("lblItemID");
                    Label SalesOrderItemID = (Label)row.FindControl("lblSalesOrderItemID");
                    Label stock = (Label)row.FindControl("lblStackQuantity");
                    TextBox DelQty = (TextBox)row.FindControl("txtDeliveryQuantity");
                    Label SalesQty = (Label)row.FindControl("lblQuantity");
                    Label lblDelQty = (Label)row.FindControl("lblDelQty");
                    Label lblOpenQty = (Label)row.FindControl("lblOpenQty");

                    if (Convert.ToInt32(DelQty.Text) > Convert.ToInt32(stock.Text) || Convert.ToInt32(DelQty.Text) > Convert.ToInt32(lblOpenQty.Text) && chkGrid.Checked == false)

                    {

                        counter++;


                    }
                    else
                    {

                        counter = 0;


                    }

                }
                //else
                //{
                //    ////ShowSuccessToast("Please select checkbox And Enter Delivery Quantity");
                //    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select checkbox And Enter Delivery Quantity')", true);
                //    chkcounter = 0;
                //}

            }

            if (counter == 0 && chkcounter > 0)
            {
                foreach (GridViewRow row in gvCreateDelivery.Rows)

                {

                    CheckBox chkGrid = (CheckBox)row.FindControl("chboxGrid");
                    TextBox TxtQty = (TextBox)row.FindControl("txtDeliveryQuantity");
                    if (chkGrid.Checked == true && TxtQty.Text != "")
                    { //Label lblPONumber = (Label)gv.Cells[0].FindControl("lblPONumber");


                        Label lbltemNo = (Label)row.FindControl("lblItemID");
                        Label SalesOrderItemID = (Label)row.FindControl("lblSalesOrderItemID");
                        Label stock = (Label)row.FindControl("lblStackQuantity");
                        TextBox DelQty = (TextBox)row.FindControl("txtDeliveryQuantity");
                        Label SalesQty = (Label)row.FindControl("lblQuantity");
                        Label lblDelQty = (Label)row.FindControl("lblDelQty");
                        Label lblOpenQty = (Label)row.FindControl("lblOpenQty");


                        //if (Convert.ToInt32(TxtQty.Text) >= Convert.ToInt32(stock.Text) && Convert.ToInt32(TxtQty.Text) <= Convert.ToInt32(SalesQty.Text))
                        //{
                        //    crdelDTO.DeliveryQuantity = Convert.ToString(Convert.ToInt32(TxtQty.Text) - Convert.ToInt32(stock.Text));
                        //}
                        //else
                        //{
                        crdelDTO.DeliveryQuantity = TxtQty.Text;
                        //}
                        crdelDTO.ItemCode = lbltemNo.Text;
                        crdelDTO.SalesOrderNo = txtItemNo.Text;
                        crdelDTO.SalesOrderItemID = SalesOrderItemID.Text;
                        crdelDTO.delId = DelvId;

                        result = createdeliveryPresenter.InsertDeliveryItems(crdelDTO);
                        if (result.Tables[0].Rows.Count > 0)
                        {
                            string delNo = result.Tables[0].Rows[0]["DeliveryNo"].ToString();
                            displayMessage(delNo);
                        }
                    }
                }
            }

            else if (counter > 0 && chkcounter > 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Delivery Quantity exides with either Stock Or SO Quantity')", true);
            }

            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select checkbox And Enter Delivery Quantity')", true);

            }
        }

        public void displayMessage(string delNo)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Delevery Created With No. " + delNo + " Successfully')", true);


            gvCreateDelivery.DataSource = null;
            gvCreateDelivery.DataBind();
        }

        protected void gvCreateDelivery_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            int PQ = 0;
            int RQ = 0;
            int SQ = 0;
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                try
                {
                    Label ItemID = (Label)e.Row.FindControl("lblItemID");
                    Label SalesOrderItemID = (Label)e.Row.FindControl("lblSalesOrderItemID");

                    DataSet dsBalQty = new DataSet();
                    string SP_Text = "proc_CEMSRevamp_DML_DeliveryType_Web";
                    SqlParameter[] param = new SqlParameter[4];
                    param[0] = new SqlParameter("@totItemID", ItemID.Text);
                    param[1] = new SqlParameter("@totSalesOrderItemID", SalesOrderItemID.Text);
                    param[2] = new SqlParameter("@Operation", "Total");
                    param[3] = new SqlParameter("@DealerId", ViewState["DealerID"].ToString());

                    dsBalQty = DBConnection.ExecuteDataSetSPDB(SP_Text, param);

                    Label IssuedQty = (Label)e.Row.FindControl("lblDelQty");
                    TextBox txtDeliveryQuantity = (TextBox)e.Row.FindControl("txtDeliveryQuantity");
                    Label lblStock = (Label)e.Row.FindControl("lblStackQuantity");
                    Label OpenQty = (Label)e.Row.FindControl("lblOpenQty");
                    Label SOQty = (Label)e.Row.FindControl("lblQuantity");


                    if (dsBalQty.Tables[0].Rows.Count > 0 && dsBalQty.Tables[0].Rows[0]["Stock"].ToString() != "")
                    {
                        PQ = Convert.ToInt32(dsBalQty.Tables[0].Rows[0]["Stock"].ToString());
                    }
                    else
                    {
                        PQ = 0;
                    }
                    if (dsBalQty.Tables[1].Rows.Count > 0 && dsBalQty.Tables[1].Rows[0]["Issue Qty"].ToString() != "")
                    {
                        RQ = Convert.ToInt32(dsBalQty.Tables[1].Rows[0]["Issue Qty"].ToString());
                    }
                    else
                    {
                        RQ = 0;
                    }



                    //DataRow DrEditUser = dsBalQty.Tables[0].Rows[0];
                    IssuedQty.Text = RQ.ToString();
                    lblStock.Text = PQ.ToString();
                    OpenQty.Text = Convert.ToString(Convert.ToInt32(SOQty.Text) - Convert.ToInt32(IssuedQty.Text));

                    txtDeliveryQuantity.Text = OpenQty.Text;
                    txtDeliveryQuantity.BackColor = System.Drawing.Color.Yellow;


                }
                catch (Exception ex)
                {
                    throw;

                }
            }
        }

        protected void gvCreateDelivery_PreRender(object sender, EventArgs e)
        {
            gvCreateDelivery.UseAccessibleHeader = true;
            gvCreateDelivery.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
    }
}

