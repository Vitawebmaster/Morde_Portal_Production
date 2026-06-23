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

namespace CEMS.WebView
{
    public partial class DealerDiscountMatrixList : System.Web.UI.Page
    {
        DealerDiscountMatrixDTO dealerDiscountMatrixDTO = new DealerDiscountMatrixDTO();
        IDealerDiscountMatrixPresenter dealerDiscountMatrixPresenter = (new Resolver()).ResolverDealerDiscountMatrixPresenter();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Dealer Discount Matrix";
                FillGrid();
            }


        }

        private void FillGrid()
        {

            DataSet ds1 = new DataSet();

            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            dealerDiscountMatrixDTO.dealerID = DealerID;
            ds1 = dealerDiscountMatrixPresenter.GetDiscountMatrixDetails(dealerDiscountMatrixDTO);
            if (Common.IsValidDataSet(ds1))
            {
                gvDealerDiscount.DataSource = ds1;
                gvDealerDiscount.DataBind();
                gvDealerDiscount.UseAccessibleHeader = true;
                gvDealerDiscount.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvDealerDiscount.DataSource = null;
                gvDealerDiscount.DataBind();
            }

        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("DealerDiscountMatrix.aspx");
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerDiscount.Rows.Count;
            string DiscountIDs = "";
            Label lblDiscountID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerDiscount.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDiscountID = (Label)gvDealerDiscount.Rows[i].FindControl("lblDiscountID");
                    DiscountIDs += lblDiscountID.Text + ",";
                }
            }
            if (DiscountIDs != "")
            {
                DiscountIDs = DiscountIDs.Remove(DiscountIDs.Length - 1, 1);
                dealerDiscountMatrixDTO.DiscountID = DiscountIDs;
                dealerDiscountMatrixDTO.status = true;
                int flag = dealerDiscountMatrixPresenter.ActivateDeactivate(dealerDiscountMatrixDTO);
                if (flag == 1)
                {

                    FillGrid();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Activated Successfully')", true);
                    FillGrid();

                }
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            }

        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerDiscount.Rows.Count;
            string DiscountIDs = "";
            Label lblDiscountID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerDiscount.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDiscountID = (Label)gvDealerDiscount.Rows[i].FindControl("lblDiscountID");
                    DiscountIDs += lblDiscountID.Text + ",";
                }
            }
            if (DiscountIDs != "")
            {
                DiscountIDs = DiscountIDs.Remove(DiscountIDs.Length - 1, 1);
                dealerDiscountMatrixDTO.DiscountID = DiscountIDs;
                dealerDiscountMatrixDTO.status = false;
                int flag = dealerDiscountMatrixPresenter.ActivateDeactivate(dealerDiscountMatrixDTO);
                if (flag == 1)
                {

                    FillGrid();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Dectivated Successfully')", true);
                    FillGrid();

                }
            }
            else
            {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            }
        }

        protected void gvDealerDiscount_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;


            switch (e.CommandName)
            {
                case "cmdEdit":
                    string commandArgs = e.CommandArgument.ToString();
                    Response.Redirect("DealerDiscountMatrix.aspx?id=" + commandArgs + "&CommandType=cmdEdit");
                    break;


                //case "AddContact":
                //    string commandArgs2 = e.CommandArgument.ToString();
                //    Response.Redirect("DealerContactPerson.aspx?id=" + commandArgs2 + "&FromOtherPage=" + "true");
                //    break;

            }
        }
    }
}