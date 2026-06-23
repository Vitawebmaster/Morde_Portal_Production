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
using CEMS.WebView.UserControls;


public partial class PhysicalInventoryApprove : System.Web.UI.Page
{

    PhysicalInventoryApprovalDTO physicalinventoryapprovaldto = new PhysicalInventoryApprovalDTO();
    IPhysicalInventoryApprovalPresenter physicalinventoryapprovalPresenter = (new Resolver()).ResolverPhysicalInventoryApprovalPresenter();
    string approveby, Itemid, stock, status;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            SetData();
            if (Session["PIID"] != null)
            {
                FillSearchGrid(Session["PIID"].ToString());
                //  GetPIData(Session["PIID"].ToString());
            }
        }
    }



    private void SetData()
    {
        int UserId = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"]);
        FillPIDetailsNoDD(ddlPIDetailsNo, UserId);
    }

    private void FillPIDetailsNoDD(DropDownList ddl, int UserId)
    {

        physicalinventoryapprovaldto.UserID = UserId;
        DataSet ds = physicalinventoryapprovalPresenter.GetPIDetailsNo(physicalinventoryapprovaldto);

        if (Common.IsValidDataSet(ds))
        {

            ddl.DataSource = ds;
            ddl.DataValueField = "PIID";
            ddl.DataTextField = "PINO";
            ddl.DataBind();
        }
        else
        {
            ddl.DataSource = null;
            ddl.DataBind();
        }

        ddl.Items.Insert(0, "Select");
    }

    private void FillSearchGrid(string strSearch)
    {

        string status, Createdby;

        physicalinventoryapprovaldto.searchTearm = strSearch;
        DataSet dsDetails = physicalinventoryapprovalPresenter.GetSearchPIApprove(physicalinventoryapprovaldto);//strSearch
        if (Common.IsValidDataSet(dsDetails))
        {
            status = dsDetails.Tables[0].Rows[0]["PhyStatus"].ToString();
            Session["statusID"] = dsDetails.Tables[0].Rows[0]["Status"].ToString();
            // status = dsDetails.Tables[0].Rows[0]["Status"].ToString();
            Createdby = dsDetails.Tables[0].Rows[0]["Name"].ToString();

            DateTime Createddate = Convert.ToDateTime(dsDetails.Tables[0].Rows[0]["PIDetailDate"].ToString());
            txtDate.Text = Createddate.ToShortDateString();
            txtDate.Text = Createddate.ToString("dd/MM/yyyy");
            txtStatus.Text = status;
            txtCreatedBy.Text = Createdby;
            gvPIapprove.DataSource = dsDetails;
            gvPIapprove.DataBind();

            btnSubmit.Visible = true;
        }
        else
        {
            gvPIapprove.DataSource = null;
            gvPIapprove.DataBind();
            btnSubmit.Visible = false;
        }


    }


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string strSearch;

        strSearch = ddlPIDetailsNo.SelectedItem.Text;
        if (strSearch != "Select")
        {
            FillSearchGrid(strSearch);
        }
        else
        {
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select PI Detail No')", true);
            uscMsgBox1.AddMessage("Please Select PI Detail No.", uscMsgBox.enmMessageType.Attention);
        }
        btnSubmit.Visible = true;
    }



    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        string strSearch;


        int counter = 0;
        CheckBox chkbox = new CheckBox();
        int Rows = gvPIapprove.Rows.Count;
        int RowIndex = 0;
        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvPIapprove.Rows[i].FindControl("chboxGrid");

            if (chkbox.Checked)
            {
                RowIndex = i;
                counter++;

            }
        }

        if (counter < 1)
        {
            // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Checkbox')", true);
            uscMsgBox1.AddMessage("Please Select Checkbox", uscMsgBox.enmMessageType.Attention);
        }
        else
        {
            DataSet ds1 = new DataSet();
            DataSet ds = new DataSet();
            int count = 0;
            // int RowIndex = 0;
            approveby = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            CheckBox chk = new CheckBox();
            //int Rows = gvPIapprove.Rows.Count;

            physicalinventoryapprovaldto.Piid = Session["PIID"].ToString();
            physicalinventoryapprovaldto.approveby = approveby;

            ds1 = physicalinventoryapprovalPresenter.ApprovePIHDR(physicalinventoryapprovaldto);

            if (ds1 != null)
            {

            }


            foreach (GridViewRow gv in gvPIapprove.Rows)
            {

                CheckBox ck = (CheckBox)gv.FindControl("chboxGrid");

                if (ck.Checked == true)
                {

                    Label lblItemID = (Label)gv.Cells[0].FindControl("lblItemID");
                    TextBox txtCountQty = (TextBox)gv.Cells[0].FindControl("txtCountQty");
                    Label lblWHID = (Label)gv.Cells[0].FindControl("lblWHID");
                    Label lbldealerID = (Label)gv.Cells[0].FindControl("lbldealerID");
                    Label lblUOMID = (Label)gv.Cells[0].FindControl("lblUOMID");
                    Label lblDescription = (Label)gv.Cells[0].FindControl("lblDescription");

                    //Label lblItemID = (Label)gvPIapprove.Rows[i].FindControl("lblItemID");
                    //TextBox txtCountQty = (TextBox)gvPIapprove.Rows[i].FindControl("txtCountQty");
                    Itemid = lblItemID.Text;
                    stock = txtCountQty.Text;


                    physicalinventoryapprovaldto.Piid = Session["PIID"].ToString();
                    physicalinventoryapprovaldto.approveby = approveby;
                    physicalinventoryapprovaldto.Itemid = lblItemID.Text;
                    physicalinventoryapprovaldto.stock = txtCountQty.Text;
                    physicalinventoryapprovaldto.WHID = Convert.ToInt32(lblWHID.Text);
                    physicalinventoryapprovaldto.DealerID = Convert.ToInt32(lbldealerID.Text);
                    physicalinventoryapprovaldto.UOMID = Convert.ToInt32(lblUOMID.Text);
                    physicalinventoryapprovaldto.Description = lblDescription.Text;
                    ds = physicalinventoryapprovalPresenter.ApprovePIDetails(physicalinventoryapprovaldto);
                    DataSet ds3 = physicalinventoryapprovalPresenter.GETMAP(physicalinventoryapprovaldto);
                    if (ds != null)
                    {
                        string ProductIDs = "";
                        int Rows1 = gvPIapprove.Rows.Count;
                        string DealerIds = "";
                        Label lblDealerID = new Label();

                        for (int i = 0; i < Rows1; i++)
                        {
                            chkbox = (CheckBox)gvPIapprove.Rows[i].FindControl("chboxGrid");
                            if (chkbox.Checked)
                            {
                                RowIndex = i;
                                lblItemID = (Label)gvPIapprove.Rows[i].FindControl("lblItemID");
                                ProductIDs += lblItemID.Text + ",";

                            }
                        }

                        if (ProductIDs != "")
                        {
                            physicalinventoryapprovaldto.ItemID = ProductIDs.Remove(ProductIDs.Length - 1, 1);
                            physicalinventoryapprovaldto.StatusItem = true;
                            int flag = physicalinventoryapprovalPresenter.ActivateDeactivate(physicalinventoryapprovaldto);
                            if (flag == 1)
                            {
                                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Physical Inventory Approve succesfully!!!')", true);
                                uscMsgBox1.AddMessage("Physical Inventory approved successfuly", uscMsgBox.enmMessageType.Success);
                                gvPIapprove.DataSource = null;

                                btnSubmit.Visible = false;
                                txtCreatedBy.Text = "";
                                txtStatus.Text = "";
                                txtDate.Text = "";


                            }
                        }

                    }
                }

                else
                {
                    //     ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                    uscMsgBox1.AddMessage("No record selected", uscMsgBox.enmMessageType.Attention);
                }
            }
           // Session.RemoveAll();
            Session.Remove("PIID");
            Response.Redirect("PIAdvanceApproval.aspx");

        }
    }
}