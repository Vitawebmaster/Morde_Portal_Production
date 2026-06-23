using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.ExtensionMethod;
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
    public partial class BasicSalesPriceForCustomers : System.Web.UI.Page
    {
        BasicSalesPriceForCustomersDataAccess BSPForCustomersDataAccess = new BasicSalesPriceForCustomersDataAccess();
        BasicSalesPriceForCustomersDTO BSPForCustomersDTO = new BasicSalesPriceForCustomersDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //uscMsgBox1.MsgBoxAnswered += MessageAnswered;
                Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                SetData();

                var customerId = Convert.ToInt32(Request.QueryString["id"]);


                //txtCustomerName.Text = Request.QueryString["id"].ToString();
                if (customerId > 0)
                {
                    SetCustomerData(customerId);

                }
            }
        }
        private void SetCustomerData(int id)
        {

            // txtCustomerName.Text = Request.QueryString["id"].ToString();
            BSPForCustomersDTO.Id = id.ToString();
            BSPForCustomersDTO.dealerid = Session["DealerID"].ToString();
            DataSet ds = BSPForCustomersDataAccess.GetCustomerDetailsById(BSPForCustomersDTO);

            Session["CustomerID"] = ds.Tables[0].Rows[0]["CustomerID"].ToString();
            txtCustomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
            FillProductGrid();
        }

        private void SetData()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Basic Sales Price For Customer";
            FillDDlCustomerGroup();

            autoCustomerName.ContextKey = Session["DealerID"].ToString();
        }


        public void ClearData()
        {
            foreach (GridViewRow gv in gvBasicSPCustomers.Rows)
            {
                TextBox txtBasicSalesPrice = (TextBox)gv.FindControl("txtBasicSalesPrice");

                txtBasicSalesPrice.Text = "";
            }

            txtCustomerName.Text = "";
            ddlCustomerGroup.SelectedIndex = -1;

            gvBasicSPCustomers.DataSource = null;
            gvBasicSPCustomers.DataBind();
            btnSubmit.Visible = false;

            Session.Remove("CustomerID");


        }

        private void FillDDlCustomerGroup()
        {
            string did = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            BSPForCustomersDTO.dealerid = did;
            DataSet ds = BSPForCustomersDataAccess.GetCustomerGroup(BSPForCustomersDTO);
            if (Common.IsValidDataSet(ds))
            {
                ddlCustomerGroup.DataSource = ds;
                ddlCustomerGroup.DataTextField = "CustomerGroupName";
                ddlCustomerGroup.DataValueField = "CustomerGroupID";
                ddlCustomerGroup.DataBind();
            }
            else
            {
                ddlCustomerGroup.DataSource = null;
                ddlCustomerGroup.DataBind();
            }

        }


        private void FillProductGrid()
        {
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            BSPForCustomersDTO.dealerid = DealerID;
            //    BSPForCustomersDTO.CustomerId = Session["CustomerID"].ToString();

            DataSet ds = BSPForCustomersDataAccess.GetGrid(BSPForCustomersDTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvBasicSPCustomers.DataSource = ds;
                    gvBasicSPCustomers.DataBind();
                    gvBasicSPCustomers.UseAccessibleHeader = true;
                    gvBasicSPCustomers.HeaderRow.TableSection = TableRowSection.TableHeader;
                    btnSubmit.Visible = true;

                }
                else
                {
                    gvBasicSPCustomers.DataSource = null;
                    gvBasicSPCustomers.DataBind();
                    btnSubmit.Visible = false;
                }
            }
            catch
            {

            }


        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_SearchCustomerForDealer_Web", parameter);

            List<string> parts = new List<string>();
            string cName, Cid;

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                cName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());

                parts.Add(item);
            }
            return parts;
        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {

            if (txtCustomerName.Text != "")
            {
                DataSet dsDetails = new DataSet();
                string CustId = hfCustomerId.Value;
                string contextKey = Session["DealerID"].ToString();


                SqlParameter[] parameter = new SqlParameter[3];

                parameter[0] = new SqlParameter("@prefixText", null);
                parameter[1] = new SqlParameter("@selectDetails", CustId);
                parameter[2] = new SqlParameter("@DealerID", contextKey);
                dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);

                DataTable dt = dsDetails.Tables[0];
                if (dt.Rows.Count > 0)
                {

                    Session["CustomerID"] = dt.Rows[0]["CustomerID"].ToString();

                }


            }


        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //if (ddlCustomerGroup.SelectedIndex > 0)
            //{
            //    BSPForCustomersDTO.Customergroup = ddlCustomerGroup.SelectedValue.ToString();
            //    DataSet ds = BSPForCustomersDataAccess.getCustomerNAme(BSPForCustomersDTO);

            //}
            //else
            //{

            //}
            int count = 0;
            int counter = 0;
            int j = 0;
            int m = 0;
            int l = 0;
            int insert = 0;

            CheckBox chkbox = new CheckBox();
            int Rows = gvBasicSPCustomers.Rows.Count;
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvBasicSPCustomers.Rows[i].FindControl("chboxGrid");

                if (chkbox.Checked)
                {
                    RowIndex = i;
                    counter++;

                }
            }
            foreach (GridViewRow gv in gvBasicSPCustomers.Rows)
            {
                CheckBox ck = (CheckBox)gv.FindControl("chboxGrid");


                if (ck.Checked == true)
                {
                    TextBox txtBasicSalesPrice = (TextBox)gv.FindControl("txtBasicSalesPrice");
                    Label lblMRPPrice = (Label)gv.FindControl("lblMRPPrice");
                    if (txtBasicSalesPrice.Text != "")
                    {
                        count++;
                        if (Convert.ToDecimal(txtBasicSalesPrice.Text) > Convert.ToDecimal(lblMRPPrice.Text))
                        {
                            j++;
                        }
                        if (txtBasicSalesPrice.Text == "0")
                        {
                            m++;

                        }
                       
                    }


                }
            }
            if (counter < 1)
            {
                uscMsgBox1.AddMessage("Please Select the Checkbox", uscMsgBox.enmMessageType.Attention);
            }
            else if (counter != count)
            {
                uscMsgBox1.AddMessage("You Have Not Entered The Price", uscMsgBox.enmMessageType.Attention);

            }
            else if (j != 0)
            {
                uscMsgBox1.AddMessage("Basic Price Cannot be greater than MRP Price", uscMsgBox.enmMessageType.Attention);
            }
            else if (m != 0)
            {
                uscMsgBox1.AddMessage("Basic Price Cannot be 0", uscMsgBox.enmMessageType.Attention);
            }
            
            else
            {

                if (Session["CustomerID"] != null)
                {
                    foreach (GridViewRow gv in gvBasicSPCustomers.Rows)
                    {
                        CheckBox ck = (CheckBox)gv.FindControl("chboxGrid");


                        if (ck.Checked == true)
                        {

                            Label lblItemID = (Label)gv.FindControl("lblItemID");
                            TextBox txtBasicSalesPrice = (TextBox)gv.FindControl("txtBasicSalesPrice");


                            {
                                BSPForCustomersDTO.ItemId = lblItemID.Text;
                                //if (ddlCustomerGroup.SelectedIndex>0)
                                //{
                                //    BSPForCustomersDTO.Customergroup = ddlCustomerGroup.SelectedValue.ToString();

                                //}
                                //else

                                {
                                    BSPForCustomersDTO.CustomerId = Session["CustomerID"].ToString();
                                }
                                BSPForCustomersDTO.BasicPrice = txtBasicSalesPrice.Text;
                                BSPForCustomersDTO.dealerid = CookieInformationExtesionMethod.GetCookieInfo().DealerId.ToString();



                                DataSet result = BSPForCustomersDataAccess.InsertBSPForCustomers(BSPForCustomersDTO);
                                insert++;



                            }

                        }
                    }
                    if (insert != 0)
                    {
                        uscMsgBox1.AddMessage("Submitted", uscMsgBox.enmMessageType.Success);
                        FillProductGrid();
                    }
                }
                else
                {
                    uscMsgBox1.AddMessage("Please Select Customer", uscMsgBox.enmMessageType.Attention);
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            //System.Threading.Thread.Sleep(1);

            FillProductGrid();





        }

        protected void gvBasicSPCustomers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                try
                {

                    CheckBox ck = (CheckBox)e.Row.FindControl("chboxGrid");
                    TextBox txtBasicSalesPrice = (TextBox)e.Row.FindControl("txtBasicSalesPrice");
                    Label lblItemID = (Label)e.Row.FindControl("lblItemID");
                    LinkButton lnkDelete = (LinkButton)e.Row.FindControl("lnkDelete");
                    //if (ddlCustomerGroup.SelectedIndex > 0)
                    //{

                    //    BSPForCustomersDTO.Customergroup = ddlCustomerGroup.SelectedValue.ToString();

                    //}
                    //else
                    {
                        BSPForCustomersDTO.CustomerId = Session["CustomerID"].ToString();
                    }


                    BSPForCustomersDTO.ItemId = lblItemID.Text;
                    BSPForCustomersDTO.dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                    DataSet ds = BSPForCustomersDataAccess.GetpriceByCustomer(BSPForCustomersDTO);

                    txtBasicSalesPrice.Text = ds.Tables[0].Rows[0]["BasicSalesPrice"].ToString();
                    if (txtBasicSalesPrice.Text != null)
                    {
                        txtBasicSalesPrice.Enabled = false;
                        ck.Enabled = false;
                        decimal d = Decimal.Parse(txtBasicSalesPrice.Text);
                        decimal rounded = Decimal.Round(d, 2);
                        txtBasicSalesPrice.Text = rounded.ToString();
                        lnkDelete.Visible = true;

                    }



                }

                catch
                {

                }
            }
        }

        protected void btnclear_Click(object sender, EventArgs e)
        {
            ClearData();
        }

        protected void btnback_Click(object sender, EventArgs e)
        {
            Response.Redirect("BasicSalesPriceForCustomersList.aspx");
        }

        protected void lnkDelete_Click(object sender, EventArgs e)
        {
            LinkButton ctrl = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;

            Label lblItemID = (Label)grdvw.FindControl("lblItemID");


            BSPForCustomersDTO.CustomerId = Session["CustomerID"].ToString();

            BSPForCustomersDTO.dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];

            BSPForCustomersDTO.ItemId = lblItemID.Text;


            DataSet ds = BSPForCustomersDataAccess.RemoveEntry(BSPForCustomersDTO);

            FillProductGrid();

        }

        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "BasicSalesPriceForCustomersHelp.aspx"));
        }
    }
}