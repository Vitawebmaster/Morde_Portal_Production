using System;
using CEMS.DataAccess;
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
    public partial class PurchaseOrderItemList : System.Web.UI.Page
    {
        PurchaseOrderItemListDTO purchaseOrderItemListDTO = new PurchaseOrderItemListDTO();

        PurchaseOrderItemListDataAccess purchaseOrderItemListDataAccess = new PurchaseOrderItemListDataAccess();
        string searchval;

        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            if (!IsPostBack)
            {

                //txtFromDate.Text = DateTime.Now.AddDays(-7).ToString("dd MMM yyyy");
                //txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy");
                FillStatus();
                GetDealerName();
                fillReasonforRejection(ddlReasonRejection);
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Purchase Order Item List";
            }
        }

        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
               
                FilterValues();
            }

        }

        private void FillStatus()
        {

            DataSet ds1 = new DataSet();
            ds1 = purchaseOrderItemListDataAccess.GetPoStatus();
            if (ds1.Tables[0].Rows.Count > 0 && ds1 != null)
            {
                ddlPOStatus1.DataSource = ds1;
                ddlPOStatus1.DataTextField = "POStatus";
                ddlPOStatus1.DataValueField = "POStatusID";
                ddlPOStatus1.DataBind();
            }
            else
            {
                ddlPOStatus1.DataSource = null;
                ddlPOStatus1.DataBind();
            }


        }

        private void GetDealerName()
        {
            Dealer_360DataAccess d360ds = new Dealer_360DataAccess();
            Dealer_360DTO d360DTO = new Dealer_360DTO();

            d360DTO.UserId = "";

            DataSet ds = d360ds.FillDealerName(d360DTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlDistributorName.DataSource = ds;
                    ddlDistributorName.DataTextField = "DealerName";
                    ddlDistributorName.DataValueField = "DealerID";
                    ddlDistributorName.DataBind();
                }
                else
                {
                    ddlDistributorName.DataSource = null;
                    ddlDistributorName.DataBind();
                }
            }
            catch
            {

            }


        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            FilterValues();
        }

        private void FilterValues()
        {
            string WhereText = "";
            DataSet dsDetails = new DataSet();


            if (ddlDistributorName.SelectedIndex > 0)
            {

                WhereText += " and DealerMaster.DealerID = '" + ddlDistributorName.SelectedValue.ToString() + "'";



            }
            if (ddlPOStatus1.SelectedIndex > 0)
            {

                WhereText += " and POStatusMaster.POStatusID = '" + ddlPOStatus1.SelectedValue.ToString() + "'";



            }

            if (txtPoNo.Text != "")
            {

                WhereText += " and PurchaseOrder.PONumber ='" + txtPoNo.Text + "'";



            }

            if (txtdesc.Text != "")
            {

                WhereText += " and ItemMaster.itemid ='" + Session["PartNumber"].ToString() + "'";


            }



            string str = @" select distinct PurchaseOrderItem.POItemID,PurchaseOrder.PONumber,ItemMaster.Description, 
                            PurchaseOrderItem.Qty,isnull(sum(invoicedetailmaster.invoiceqty),0) as invoiceqty,(PurchaseOrderItem.Qty-isnull(sum(invoicedetailmaster.invoiceqty),0)) as [Balabceqty],DealerMaster.DealerName,
                            PurchaseOrderItem.SapItemNo,POStatusMaster.POStatus from PurchaseOrderItem 
                            left join PurchaseOrder on PurchaseOrderItem.POID = PurchaseOrder.POID 
                            left join ItemMaster on ItemMaster.ItemID = PurchaseOrderItem.ModelID 
                            left join POStatusMaster on POStatusMaster.POStatusID=PurchaseOrderItem.ItemStatusID 
                            left join DealerMaster on DealerMaster.DealerID = PurchaseOrder.DealerID
                            left join invoicehdr on invoicehdr.poportalid=PurchaseOrder.poid
                            left join invoicedetailmaster on invoicehdr.invoiceid=invoicedetailmaster.invoiceid and itemmaster.itemno=invoicedetailmaster.itemid
                            where  POStatusMaster.POStatusID in (1,2) " + WhereText +
                            @" group by PurchaseOrderItem.POItemID,PurchaseOrder.PONumber,ItemMaster.Description, 
                                PurchaseOrderItem.Qty,DealerMaster.DealerName,
                                PurchaseOrderItem.SapItemNo,POStatusMaster.POStatus 
                                having  (PurchaseOrderItem.Qty-isnull(sum(invoicedetailmaster.invoiceqty),0)>0)
                                order by ponumber 
                                 ";


            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);

            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvPOItemList.DataSource = dsDetails;
                gvPOItemList.DataBind();
            }
            else
            {
                gvPOItemList.DataSource = null;
                gvPOItemList.DataBind();


            }

        }

        protected void txtdesc_TextChanged(object sender, EventArgs e)
        {

            if (txtdesc.Text != "")
            {
                DataSet ds = new DataSet();
                string Cid = hfitemid.Value;

                ds = purchaseOrderItemListDataAccess.getitemdescription(Cid);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    Session["PartNumber"] = ds.Tables[0].Rows[0]["ItemID"].ToString();
                    txtdesc.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                }
            }
            else
            {
                Session.Remove("PartNumber");
            }

        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {


            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);

            parameter[2] = new SqlParameter("@itemno", "");

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProducts_samplerequest", parameter);
            List<string> Desc = new List<string>();
            string des, Cid;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();

                Cid = row["ItemID"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["Description"].ToString(), row["ItemID"].ToString());
                Desc.Add(des);


            }

            return Desc;

        }

        protected void btnPreClose_Click(object sender, EventArgs e)
        {
            int counter = 0;
            int count = 0;
            int Rows = gvPOItemList.Rows.Count;
            CheckBox chkbox = new CheckBox();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvPOItemList.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    counter++;
                }
            }
            if (counter == 0)
            {
                uscMsgBox1.AddMessage1("Please Select the Checkbox", uscMsgBox.enmMessageType.Attention, true, "");
            }
            else
            {
                foreach (GridViewRow gv in gvPOItemList.Rows)
                {
                    CheckBox ck = (CheckBox)gv.FindControl("chboxGrid");
                    if (ck.Checked == true)
                    {
                        Label lblPOItemID = (Label)gv.FindControl("lblPOItemID");

                        purchaseOrderItemListDTO.Status = "7";//7 means preclosed
                        purchaseOrderItemListDTO.POItemID = lblPOItemID.Text;
                        purchaseOrderItemListDTO.ReasonOfRejection = ddlReasonRejection.SelectedValue.ToString();
                        int ds = purchaseOrderItemListDataAccess.PreClosePoItem(purchaseOrderItemListDTO);
                        if(ds > 0)
                        {
                            count++;
                        }

                    }
                }
                if(count!=0)
                {
                    uscMsgBox1.AddMessage1("Selected Item are Closed", uscMsgBox.enmMessageType.Attention, true, "");
                }
            }
        }

        private void fillReasonforRejection(DropDownList ddl)
        {
            DataSet ds1 = new DataSet();
            ds1 = purchaseOrderItemListDataAccess.fillReasonforRejection();
            if (Common.IsValidDataSet(ds1))
            {
                ddl.DataSource = ds1.Tables[0];
                ddl.DataTextField = "Reason";
                ddl.DataValueField = "Id";
                ddl.DataBind();
            }
            // throw new NotImplementedException();
        }
    }
}

