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
using CEMS.WebView.UserControls;
namespace CEMS.WebView
{
    public partial class CSTList : System.Web.UI.Page
    {
        CSTDTO cstdto = new CSTDTO();
      ICSTPresenter cstpresenter = (new Resolver()).ResolverCSTPresenter();

        protected void Page_Load(object sender, EventArgs e)
        {
            SetData();
            FillGrid();
        }


        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "CST ";
        }
        private void FillGrid()
        {

            //string ProdNo = txtSearchProd.Text;
            DataSet ds1 = new DataSet();
            try
            {
                //purchaseorderDTO.ProdNo = ProdNo;
                ds1 = cstpresenter.GetCSTDetails();//ProdNo
                if (ds1.Tables[0].Rows.Count > 0)
                {

                    gvCST.DataSource = ds1;
                    gvCST.DataBind();
                    gvCST.UseAccessibleHeader = true;
                    gvCST.HeaderRow.TableSection = TableRowSection.TableHeader;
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
            int Rows = gvCST.Rows.Count;
            string StateID = "";
            Label lblStateID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCST.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblStateID = (Label)gvCST.Rows[i].FindControl("lblStateID");
                    StateID += lblStateID.Text + ",";
                }
            }
            if (StateID != "")
            {
                StateID = StateID.Remove(StateID.Length - 1, 1);
                cstdto.StateID = StateID;
                cstdto.status = true;
                int flag = cstpresenter.ActivateDeactivate(cstdto);//ProductIDs, true
                if (flag == 1)
                {

                    FillGrid();
                    uscMsgBox1.AddMessage("Activated Successfully", uscMsgBox.enmMessageType.Success);
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Activated Successfully')", true);
                    FillGrid();

                }
            }
            else
            {
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
              //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            }



        }

        protected void btnDeActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvCST.Rows.Count;
            string StateID = "";
            Label lblStateID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCST.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblStateID = (Label)gvCST.Rows[i].FindControl("lblStateID");
                    StateID += lblStateID.Text + ",";
                }
            }
            if (StateID != "")
            {
                StateID = StateID.Remove(StateID.Length - 1, 1);
                cstdto.StateID = StateID;
                cstdto.status = false;
                int flag = cstpresenter.ActivateDeactivate(cstdto);//ProductIDs, true
                if (flag == 1)
                {

                    FillGrid();
                    uscMsgBox1.AddMessage("deactivated Successfully", uscMsgBox.enmMessageType.Success);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('deactivated Successfully')", true);
                    FillGrid();

                }
            }
            else
            {
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);

               // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            }



        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("CSTMaster.aspx");
        }
    }
}