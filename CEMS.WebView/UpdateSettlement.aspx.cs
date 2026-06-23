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

namespace CEMS.WebView
{
    public partial class UpdateSettlement : System.Web.UI.Page
    {
        UpdateSettlementDTO allclaimsDTO = new UpdateSettlementDTO();
        UpdateSettlementDataAccess allclaimsDataAccess = new UpdateSettlementDataAccess();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                FillGrid();
                FillDropdown();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Update Sap Claim No";
            }
        }
        private void FillDropdown()
        {
            DataSet ds = allclaimsDataAccess.GetDropdown();

            if (Common.IsValidDataSet(ds))
            {
                ddlSettlementNo.DataSource = ds;
                ddlSettlementNo.DataValueField = "ID";
                ddlSettlementNo.DataTextField = "SettlementNo";
                ddlSettlementNo.DataBind();
            }
            else
            {
                ddlSettlementNo.DataSource = null;
                ddlSettlementNo.DataBind();
            }

            ddlSettlementNo.Items.Insert(0, "Select");
        }
        private void FillGrid()
        {
            DataSet ds1 = new DataSet();
            try
            {
                ds1 = allclaimsDataAccess.GetAllClaimsGrid();
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    gvALLClaims.DataSource = ds1;
                    gvALLClaims.DataBind();
                    gvALLClaims.UseAccessibleHeader = true;
                    gvALLClaims.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvALLClaims.DataSource = null;
                    gvALLClaims.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            int RowIndex = 0;
            int Rows = gvALLClaims.Rows.Count;
            allclaimsDTO.SAPClaimNo = txtSAPClaimNo.Text;
            allclaimsDTO.SettlementNo = ddlSettlementNo.SelectedItem.Text;
            allclaimsDTO.status = "Settled";
            DataSet result = allclaimsDataAccess.InsertSAP(allclaimsDTO);
            // Label lblSAPClaimNo = (Label)gvALLClaims.Rows[RowIndex].FindControl("lblSAPClaimNo");
            if (Common.IsValidDataSet(result))
            {
                //FillGrid();
                //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Invalid Settlement Number')", true); //SAP No Updated
                //DisplayMeassges("This SAP Claim No is already been inserted for diffrent Settlement No", "");
                uscMsgBox1.AddMessage("This SAP Claim No is already been inserted for diffrent Settlement No!!!", uscMsgBox.enmMessageType.Attention);
                FillGrid();
            }
            else
            {
                //FillGrid();
                //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('SAP No Updated')", true);
                //DisplayMeassges("SAP No Inserted", "SuccessMessage");
                uscMsgBox1.AddMessage("SAP No Inserted successfully!!!", uscMsgBox.enmMessageType.Success);
                FillGrid();
            }
            txtSAPClaimNo.Text = "";
            ddlSettlementNo.SelectedIndex = -1;
        }

        protected void btnAllClaims_Click(object sender, EventArgs e)
        {
            Response.Redirect("MFPLAllClaims.aspx?id=0");
        }

        protected void btnok_Click(object sender, EventArgs e)
        {
            Response.Redirect("UpdateSettlement.aspx");
        }
    }
}