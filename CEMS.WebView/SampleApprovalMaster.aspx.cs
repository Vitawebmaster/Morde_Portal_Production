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
using System.Drawing;
using System.Data.SqlClient;
using System.Configuration;
using CEMS.WebView.ExtensionMethod;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{

    public partial class SampleApprovalMaster : System.Web.UI.Page
    {
        //static string ItemID;

        SampleApprovalDTO sampleApprovalDTO = new SampleApprovalDTO();
        ISampleApprovalPresenter sampleApprovalPresenter = (new Resolver()).ResolverSampleApprovalPresenter();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Approve Samples";
                FillStatus();

                if (Session["SampleRequestID"] != null)
                {
                    Setdata(Convert.ToInt32(Session["SampleRequestID"].ToString()));
                }


            }
        }



        private void FillStatus()
        {

            DataSet ds = new DataSet();
            string cmd = "select statusID,StatusName from StatusMaster where  StatusName <>'Created'";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, cmd);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlStatus.DataSource = ds;
                    ddlStatus.DataTextField = "StatusName";
                    ddlStatus.DataValueField = "statusID";
                    ddlStatus.DataBind();

                }
                else
                {
                    ddlStatus.DataSource = null;
                    ddlStatus.DataBind();
                }
                ddlStatus.Items.Insert(0, "Select");

            }
            catch (Exception ex)
            {
                throw ex;

            }


        }


        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            DataSet resultppr = new DataSet();
            string status, ApproveComment, Qty;
            status = ddlStatus.SelectedValue;
            ApproveComment = txtApRejStatus.Text;
            sampleApprovalDTO.sampleSize = txtSamplesize.Text;
            sampleApprovalDTO.SampleQty = txtSampleQty.Text;
            Qty = txtQty.Text;
            if (status != "")
            {
                sampleApprovalDTO.status = status;
            }
            else
            {
                uscMsgBox1.AddMessage("Please Select Status", uscMsgBox.enmMessageType.Attention);
               // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Status')", true);
            }
            if (txtApRejStatus.Text != "")
            {
                sampleApprovalDTO.ApproveComment = txtApRejStatus.Text;
            }
            else
            {
                uscMsgBox1.AddMessage("Please Enter Approve Comment", uscMsgBox.enmMessageType.Attention);
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Enter Approve Comment')", true);
            }
            if (txtQty.Text != "")
            {
                sampleApprovalDTO.NoOfSample = Convert.ToInt32(txtQty.Text);
            }
            else
            {
                uscMsgBox1.AddMessage("Please Enter Approve Comment", uscMsgBox.enmMessageType.Attention);
               // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Enter Approve Comment')", true);
            }

            sampleApprovalDTO.ItemID = Convert.ToInt32(Session["ItemID"].ToString());
            sampleApprovalDTO.SampleRequestID = Convert.ToInt32(Session["SampleRequestID"].ToString());

            resultppr = sampleApprovalPresenter.SampleApproveReject(sampleApprovalDTO);
            if (resultppr != null)
            {
                uscMsgBox1.AddMessage("Done", uscMsgBox.enmMessageType.Success);
         //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Done')", true);
                //fillSampleGrid();
             
                ClearFields();

            }


        }

        private void ClearFields()
        {
            txtWHName.Text = "";
            txtItemNo.Text = "";
            txtdesc.Text = "";
            txtQty.Text = "";
            txtUOM.Text = "";
            txtRequestDate.Text = "";
            ddlStatus.SelectedIndex = 0;
            txtApRejStatus.Text = "";
        }





        protected void txtQty_TextChanged(object sender, EventArgs e)
        {
            int sampleQty;
            sampleQty = (Convert.ToInt32(txtSamplesize.Text) * Convert.ToInt32(txtQty.Text) / 1000);
            txtSampleQty.Text = (sampleQty + "Kg".ToString());
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("SampleApprovalNew.aspx");
        }


        private void Setdata(int id)
        {
            // var samplerquestid = Convert.ToInt32(Request.QueryString["id"]);
            
            int samplerquestid = Convert.ToInt32(Session["SampleRequestID"]);
            DataSet ds = sampleApprovalPresenter.GetSampleDetailsById(samplerquestid);
            txtRequestDate.Text = ds.Tables[0].Rows[0]["RequestDate"].ToString();
            //txtWHName.Text = ds.Tables[0].Rows[0]["WHName"].ToString();
            txtCustomername.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
            txtdesc.Text = ds.Tables[0].Rows[0]["Description"].ToString();
            txtUOM.Text = ds.Tables[0].Rows[0]["UOMName"].ToString();
            txtSamplesize.Text = ds.Tables[0].Rows[0]["Samplesize"].ToString();
            txtBaseUOM.Text = ds.Tables[0].Rows[0]["BaseUnit"].ToString();
            txtQty.Text = ds.Tables[0].Rows[0]["NoOfSample"].ToString();
            txtSampleQty.Text = ds.Tables[0].Rows[0]["SampleQty"].ToString();
            txtApRejStatus.Text = ds.Tables[0].Rows[0]["DistributoreComment"].ToString();
            Session["ItemID"] = ds.Tables[0].Rows[0]["ItemID"].ToString();

        }

    }
}