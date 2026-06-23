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
using CEMS.WebView.UserControls;
namespace CEMS.WebView
{
    public partial class FreightMasterList : System.Web.UI.Page
    {
        FreightDTO freightdto = new FreightDTO();
        IFreightPresenter freightpresenter = (new Resolver()).ResolverFreightPresenter();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Freight Master";
                FillGrid();
            }
        }
        private void FillGrid()
        {

            //string ProdNo = txtSearchProd.Text;
            DataSet ds1 = new DataSet();
            try
            {
                //purchaseorderDTO.ProdNo = ProdNo;
                ds1 = freightpresenter.GetFreightDetails();//ProdNo
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    gvFreight.DataSource = ds1;
                    gvFreight.DataBind();
                    gvFreight.UseAccessibleHeader = true;
                    gvFreight.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("FreightMaster.aspx?id=0");
        }

        protected void gvProduct_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
            switch (e.CommandName)
            {
                case "View":


                    commandArgs = e.CommandArgument.ToString();
                    Response.Redirect("FreightMaster.aspx?id=" + commandArgs + "&CommandType=View");
                    break;


            }
        }


        protected void gv_RowDataBound(object sender, GridViewRowEventArgs e)
        {


            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink lnk = (HyperLink)e.Row.FindControl("lnkEdit");
                    Label lblProductId = (Label)e.Row.FindControl("lblID");

                    lnk.NavigateUrl = "FreightMaster.aspx?id=" + lblProductId.Text;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }



        }
        protected void btnActivate_Click(object sender, EventArgs e)
        {

            CheckBox chkbox = new CheckBox();
            int Rows = gvFreight.Rows.Count;
            string IDs = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvFreight.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvFreight.Rows[i].FindControl("lblID");
                    IDs += lblID.Text + ",";
                }
            }
            if (IDs != "")
            {
                IDs = IDs.Remove(IDs.Length - 1, 1);
                freightdto.ID = IDs;
                freightdto.status = true;
                int flag = freightpresenter.ActivateDeactivate(freightdto);//ProductIDs, true
                if (flag == 1)
                {

                    FillGrid();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Activated Successfully')", true);
                    uscMsgBox1.AddMessage("Activated Successfully", uscMsgBox.enmMessageType.Success);
                    FillGrid();

                }
            }
            else
            {

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Error);
            }

        }

        protected void btnDeActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvFreight.Rows.Count;
            string IDs = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvFreight.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvFreight.Rows[i].FindControl("lblID");
                    IDs += lblID.Text + ",";
                }
            }
            if (IDs != "")
            {
                IDs = IDs.Remove(IDs.Length - 1, 1);
                freightdto.ID = IDs;
                freightdto.status = false;
                int flag = freightpresenter.ActivateDeactivate(freightdto);//ProductIDs, true
                if (flag == 1)
                {

                    FillGrid();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('deactivated Successfully')", true);
                    uscMsgBox1.AddMessage("deactivated Successfully", uscMsgBox.enmMessageType.Success);
                    FillGrid();

                }
            }
            else
            {

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Error);
            }
        }
    }
}