using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.Utility.BusinessComponentUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

using CEMS.DataAccess;


namespace CEMS.WebView
{
    public partial class PIAdvanceApproval : System.Web.UI.Page
    {
        PhysicalInventoryApprovalDTO physicalinventoryapprovaldto = new PhysicalInventoryApprovalDTO();
        IPhysicalInventoryApprovalPresenter physicalinventoryapprovalPresenter = (new Resolver()).ResolverPhysicalInventoryApprovalPresenter();
        PhysicalInventoryApprovalDataAccess PIDA = new PhysicalInventoryApprovalDataAccess();

        string approveby, Itemid, stock, status;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                SetData();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "PI Approval";

            }
        }

        private void SetData()
        {
            int UserId = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"]);
            FillPhyicalInventory(UserId);
            //  FillPIDetailsNoDD(ddlPIDetailsNo, UserId);
        }

        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "PIAdvanceApprovalHelp.aspx"));
        }

        private void FillPhyicalInventory(int userId)
        {
            physicalinventoryapprovaldto.UserID = userId;
            DataSet ds = PIDA.GetPIDetailsNo(physicalinventoryapprovaldto);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvPIPending.DataSource = ds.Tables[0];
                gvPIPending.DataBind();

                gvPIPending.UseAccessibleHeader = true;
                gvPIPending.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvPIPending.DataSource = null;
                gvPIPending.DataBind();
            }
                if (ds.Tables[1].Rows.Count > 0)
            {
                gvApporvedPI.DataSource = ds.Tables[1];
                gvApporvedPI.DataBind();

                gvApporvedPI.UseAccessibleHeader = true;
                gvApporvedPI.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                //gvPIPending.DataSource = null;
                //gvPIPending.DataBind();
                gvApporvedPI.DataSource = null;
                gvApporvedPI.DataBind();
            }
        }

        protected void gvPIPending_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            DataRowView drv = (DataRowView)e.Row.DataItem;
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblPIStatusId = (Label)e.Row.FindControl("lblPIStatusId");
                LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                if (Convert.ToInt32(lblPIStatusId.Text) == 1)
                {
                    lnkEdit.Visible = false;
                }
            }
        }

        protected void gvPIPending_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditRow")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);

                Session["PIID"] = RowIndex;

                Response.Redirect("PhysicalInventoryApprove.aspx");

            }
        }
      

 
    }
}