using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;
using System.Configuration;
namespace CEMS.WebView
{
    public partial class DealerE1PriceList : System.Web.UI.Page
    {
        DealerE1PriceDataAccess dealerE1PriceDataAccess = new DealerE1PriceDataAccess();
        DealerE1PriceDTO dealerE1PriceDTO = new DealerE1PriceDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                
                Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                FillData();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Dealer E1 Price";
            }
        }

        private void FillData()
        {
            string DealerID = Session["DealerID"].ToString();
            DataSet ds = dealerE1PriceDataAccess.DealerE1PriceDetails(DealerID);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvDealerE1Price.DataSource = ds;
                    gvDealerE1Price.DataBind();
                    gvDealerE1Price.UseAccessibleHeader = true;
                    gvDealerE1Price.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvDealerE1Price.DataSource = null;
                    gvDealerE1Price.DataBind();
                }
            }
            catch
            {

            }
        }


        protected void btnActivate_Click(object sender, EventArgs e)
        {
            //hfchkEdit.Value = "0";
            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerE1Price.Rows.Count;
            string DealerE1Price = "";
            Label lblId = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerE1Price.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblId = (Label)gvDealerE1Price.Rows[i].FindControl("lblID");
                    DealerE1Price += lblId.Text + ",";

                }
            }

            if (DealerE1Price != "")
            {
                DealerE1Price = DealerE1Price.Remove(DealerE1Price.Length - 1, 1);
                dealerE1PriceDTO.Id = DealerE1Price;
                dealerE1PriceDTO.Status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = dealerE1PriceDataAccess.ActivateDeactivate(dealerE1PriceDTO);//TransportID, false
                if (flag == true)
                {
                    uscMsgBox1.AddMessage("Records Activated successfully", uscMsgBox.enmMessageType.Success);
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    FillData();

                }
            }
            else
            {
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
               // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }


        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            //hfchkEdit.Value = "0";
            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerE1Price.Rows.Count;
            string DealerE1Price = "";
            Label lblId = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerE1Price.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblId = (Label)gvDealerE1Price.Rows[i].FindControl("lblID");
                    DealerE1Price += lblId.Text + ",";
                }
            }

            if (DealerE1Price != "")
            {
                DealerE1Price = DealerE1Price.Remove(DealerE1Price.Length - 1, 1);
                dealerE1PriceDTO.Id = DealerE1Price;
                dealerE1PriceDTO.Status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = dealerE1PriceDataAccess.ActivateDeactivate(dealerE1PriceDTO);//TransportID, false
                if (flag == true)
                {
                    uscMsgBox1.AddMessage("Records Deactivated successfully", uscMsgBox.enmMessageType.Success);
                  //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    FillData();
                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
              //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Response.Redirect("DealerE1Price.aspx?id=0");
        }



        protected void gvDealerE1Price_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("DealerE1Price.aspx?id=" + commandArgs1);
                    break;
            }

        }
    }
}