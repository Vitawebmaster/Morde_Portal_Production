using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;
namespace CEMS.WebView
{
    public partial class SEGMENT : System.Web.UI.Page
    {

        ISEGMENTPresenter sEGMENTPresenter = (new Resolver()).ResolverISEGMENTPresenter();
        SEGMENTDTO sEGMENTDTO = new SEGMENTDTO();


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                cpccus1();
                FillDropDown();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Segment 1";
            }

        }

        private void FillDropDown()
        {
            DataSet ds = sEGMENTPresenter.FillDD();

            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlSegment2.DataSource = ds.Tables[0];
                ddlSegment2.DataValueField = "ID";
                ddlSegment2.DataTextField = "Segment";
                ddlSegment2.DataBind();
            }
        }
        private void cpccus1()
        {
            DataSet ds = sEGMENTPresenter.cpccus1();
            if (Common.IsValidDataSet(ds))
            {
                gvCpcCust.DataSource = ds;
                gvCpcCust.DataBind();
                gvCpcCust.UseAccessibleHeader = true;
                gvCpcCust.HeaderRow.TableSection = TableRowSection.TableHeader;
                //gvCpcCust.FooterRow.TableSection= TableRowSection.TableHeader;

            }
            else
            {
                gvCpcCust.DataSource = null;
                gvCpcCust.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

                bool result;
                //bool result = obj.InsertUOM(txtUOMName.Text, txtUOMDescription.Text);

                sEGMENTDTO.Segment = txtSegment.Text;
                sEGMENTDTO.Description = txtDiscription.Text;
                sEGMENTDTO.Segment2 = ddlSegment2.SelectedItem.Text;
                sEGMENTDTO.Segment2ID = Convert.ToInt32(ddlSegment2.SelectedValue);

            if (btnSubmit.Text == "Submit")
            {
                result = sEGMENTPresenter.INSERTSEGMENT(sEGMENTDTO);//txtUOMName.Text, txtUOMDescription.Text
                if (result == true)
                {
                    //ShowSuccessToast("Record Inserted Successfully");
                    uscMsgBox1.AddMessage("Record Inserted Successfully", uscMsgBox.enmMessageType.Success);
                  //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    cpccus1();
                    hfchkEdit.Value = "0";
                    ClearData();
                }
                else
                {
                    //ShowUnSuccessTost("Oops some error occured");
                    uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Error);
                  //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    cpccus1();
                    ClearData();
                }
            }
            else
            {
                sEGMENTDTO.ID = ID.Value;
                result = sEGMENTPresenter.Update(sEGMENTDTO);
                if (result == true)
                {
                    //ShowSuccessToast("Record Inserted Successfully");
                    ClearData();
                    uscMsgBox1.AddMessage("Record Updated Successfully", uscMsgBox.enmMessageType.Success);
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Updated Successfully!!!')", true);
                    cpccus1();
                   
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";

                }
                else
                {
                    //ShowUnSuccessTost("Oops some error occured");
                    uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Error);
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    cpccus1();
                    ClearData();
                }
            }
          


        }
        public void ClearData()
        {
            txtSegment.Text = "";
            txtDiscription.Text = "";
            ddlSegment2.SelectedIndex = -1;
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvCpcCust.Rows.Count;
            string ID = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCpcCust.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvCpcCust.Rows[i].FindControl("lblID");
                    ID += lblID.Text + ",";
                }
            }

            if (ID != "")
            {
                ID = ID.Remove(ID.Length - 1, 1);
                sEGMENTDTO.ID = ID;
                sEGMENTDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, true);
                bool flag = sEGMENTPresenter.ActivateDeactivate(sEGMENTDTO);//UOMIds, true
                if (flag == true)
                {
                    //ShowSuccessToast("Records Activated successfully.");
                    uscMsgBox1.AddMessage("Records Activated successfully", uscMsgBox.enmMessageType.Success);
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    cpccus1();
                    ClearData();
                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
               // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }

        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            //UOMManager obj = new UOMManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvCpcCust.Rows.Count;
            string ID = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCpcCust.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvCpcCust.Rows[i].FindControl("lblID");
                    ID += lblID.Text + ",";
                }
            }

            if (ID != "")
            {
                ID = ID.Remove(ID.Length - 1, 1);
                sEGMENTDTO.ID = ID;
                sEGMENTDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = sEGMENTPresenter.ActivateDeactivate(sEGMENTDTO);//UOMIds, false
                if (flag == true)
                {
                    //ShowSuccessToast("Records deactivated successfully.");
                    uscMsgBox1.AddMessage("Records deactivated successfully", uscMsgBox.enmMessageType.Success);
                  //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records deactivated successfully!!!')", true);
                    cpccus1();
                    ClearData();
                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
              //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }
        }
        protected void gvUOM_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvCpcCust.PageIndex = e.NewPageIndex;
            cpccus1();
        }

        protected void gvCpcCust_RowCommand1(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            FillDropDown();
           
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); 
                int pageSize = gvCpcCust.PageSize;
                int pageIndex = gvCpcCust.PageIndex;
                int pageAdder = pageSize * pageIndex;
                LinkButton lnkbtn = (LinkButton)gvCpcCust.Rows[RowIndex].FindControl("imbtngvProspectus");
                //UpdatePanel1.Triggers.Add(new PostBackTrigger { ControlID = lnkbtn.UniqueID });

                CheckBox chkbox = new CheckBox();
                int Rows = gvCpcCust.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvCpcCust.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblID = (Label)gvCpcCust.Rows[RowIndex].FindControl("lblID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblSegment = (Label)gvCpcCust.Rows[RowIndex].FindControl("lblSegment");
                Label lblDescription = (Label)gvCpcCust.Rows[RowIndex].FindControl("lblDescription");
                Label Segment2Name = (Label)gvCpcCust.Rows[RowIndex].FindControl("lblSegment2");
                HiddenField SegmentID2 = (HiddenField)gvCpcCust.Rows[RowIndex].FindControl("SegmentID2");

                ID.Value = lblID.Text;
                txtSegment.Text = lblSegment.Text;
                txtDiscription.Text = lblDescription.Text;
                //ddlSegment2.SelectedItem.Text = Segment2Name.Text;
                ddlSegment2.SelectedValue = SegmentID2.Value;
                Session["SegmentID2"] = SegmentID2.Value;
                int SegID2 = Convert.ToInt32(Session["SegmentID2"].ToString());
                btnSubmit.Text = "Update";
            }
            
        }
    }
}
