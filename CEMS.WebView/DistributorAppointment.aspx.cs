using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DTO;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using System.Configuration;
using CEMS.WebView.UserControls;
using DataAccess;
using System.Web.Services;
using System.Text;
namespace CEMS.WebView
{
    public partial class DistributorAppointment : System.Web.UI.Page
    {
        DistributorAppointmentDTO distributorDto = new DistributorAppointmentDTO();
        DistributorAppointmentDataAccess distributorDataAccess = new DistributorAppointmentDataAccess();
        DataTable dtPart = new DataTable();
        DataTable dtPart2 = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session.Remove("CreateTable1");
                Session.Remove("CreateTable2");
                //Session["UID"] = UID.ToString();
                // FillGrid(Session["UID"].ToString());
                FillBussinessType();
                FillState();
                FillReason();
                fillStatus();
                FillSState();
            }

        }

        public void FillDistrict(string RID)
        {
            DataSet ds = distributorDataAccess.GetDistrict(RID);
            // distributorDto.StateID = Convert.ToInt32(RID);

            if (Common.IsValidDataSet(ds))
            {
                ddlMainDistrict.DataSource = ds;
                ddlMainDistrict.DataTextField = "Name";
                ddlMainDistrict.DataValueField = "RegionCode";
                ddlMainDistrict.DataBind();
            }
            else
            {
                ddlMainDistrict.DataSource = null;
                ddlMainDistrict.DataBind();
            }

        }

        public void FillBussinessType()
        {
            DataSet ds = distributorDataAccess.GetBussinessType();
            if (Common.IsValidDataSet(ds))
            {

                ddlBType.DataSource = ds;
                ddlBType.DataTextField = "BussinessType";
                ddlBType.DataValueField = "ID";
                ddlBType.DataBind();
            }
            else
            {
                ddlBType.DataSource = null;
                ddlBType.DataBind();
            }
        }

        public void FillSState()
        {

            DataSet ds = distributorDataAccess.GetSState();

            if (Common.IsValidDataSet(ds))
            {

                ddlState.DataSource = ds;
                ddlState.DataTextField = "State";
                ddlState.DataValueField = "Region_Code";
                ddlState.DataBind();
            }
            else
            {
                ddlState.DataSource = null;
                ddlState.DataBind();
            }
        }

        public void FillState()
        {

            DataSet ds = distributorDataAccess.GetState();

            if (Common.IsValidDataSet(ds))
            {

                ddlMainState.DataSource = ds;
                ddlMainState.DataTextField = "State";
                ddlMainState.DataValueField = "Region_Code";
                ddlMainState.DataBind();
            }
            else
            {
                ddlMainState.DataSource = null;
                ddlMainState.DataBind();
            }
        }

        public void fillStatus()
        {
            DataSet ds = distributorDataAccess.GetStatus();
            if (Common.IsValidDataSet(ds))
            {
                ddlStatus.DataSource = ds;
                ddlStatus.DataTextField = "StatusName";
                ddlStatus.DataValueField = "ID";
                ddlStatus.DataBind();
            }
            else
            {
                ddlStatus.DataSource = null;
                ddlStatus.DataBind();
            }
        }

        public void FillReason()
        {
            DataSet ds = distributorDataAccess.GetReason();
            if (Common.IsValidDataSet(ds))
            {
                ddlReason.DataSource = ds;
                ddlReason.DataTextField = "Reason";
                ddlReason.DataValueField = "ID";
                ddlReason.DataBind();
            }
            else
            {
                ddlReason.DataSource = null;
                ddlReason.DataBind();
            }

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //int resultppr = 0, count = 0;
            //string AppointmentNo = "";
            //DataSet ds = new DataSet();
            //if (btnSubmit.Text == "Submit")
            //{
            //    if (rptMyCart.Items.Count > 0 && Session["CreateTable1"] != null)
            //    {
            //       // distributorDto.SampleRequestDate = txtRequestDate.Text;
            //      //  distributorDto.DealerID = DealerID;
            //        DataSet dsDistributor= distributorDataAccess.InsertAppointment(distributorDto);
            //        if (dsDistributor != null)
            //        {
            //            AppointmentNo = Convert.ToInt32(dsDistributor.Tables[0].Rows[0]["ID"].ToString());
            //            AppointmentNo = dsDistributor.Tables[0].Rows[0]["AppointmentNo"].ToString();

            //        }
            //        else
            //        {
            //            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Ooops!!! Some Issue Occured!!!!')", true);
            //            uscMsgBox1.AddMessage("Ooops!!! Some Issue Occured!!!", uscMsgBox.enmMessageType.Error);
            //        }
            //    }
            distributorDto.ApplicantName = txtNameOfApplicant.Text;
            distributorDto.OptionID = ddlBType.SelectedIndex;
            distributorDto.DistrictID = ddlMainDistrict.SelectedIndex;
            distributorDto.StateID = ddlMainState.SelectedIndex;
            distributorDto.Address = txtAddress.Text;
            distributorDto.Pincode = Convert.ToInt32(txtPincode.Text);
            distributorDto.Population = Convert.ToInt32(txtPopulation.Text);
            distributorDto.CustomerUniverse = txtCustomer.Text;
            distributorDto.TelephoneNo = txtTelephone.Text;
            distributorDto.MobileNo = txtMobileNo.Text;
            distributorDto.Town = txtTown.Text;
            distributorDto.Reagion = txtReagion.Text;
            distributorDto.State = ddlState.SelectedIndex;
            distributorDto.CompanyDepo = ddlCompany.SelectedValue;
            distributorDto.CFALocation = txtCFAloc.Text;
            distributorDto.DistanceFromDepo = txtDistanceFromDepo.Text;
            distributorDto.AppointmentReasonID = ddlReason.SelectedValue.ToString();
            distributorDto.IsResignationOfExistingDistributorEnclosed = ddlResignation.SelectedValue;
            distributorDto.IsNilClaimCertificateOfExistingDistributorEnclosed = ddlnil.SelectedValue;
            distributorDto.AdvanceDraft = txtAdvance.Text;
            distributorDto.RTGs = txtRTGs.Text;
            distributorDto.AdvancePDCs = txtAdvancePDCs.Text;
            distributorDto.RequiredAmount = txtRequired.Text;
            distributorDto.AvaliableAmount = txtAvaliable.Text;
            distributorDto.AmountScource = txtSource.Text;
            distributorDto.PersonalAmount = txtPersonal.Text;
            distributorDto.BorrowedAmount = txtBorrowed.Text;
            distributorDto.OtherScourceOfAmount = txtOtherSource.Text;
            distributorDto.Comment = txtExplain.Text;
            distributorDto.BankName = txtNameOfBank.Text;
            distributorDto.BranchName = txtBBranch.Text;
            distributorDto.AccountNo = txtBankAcNo.Text;
            distributorDto.AccountHolderName = txtNameOfApplicant.Text;
            distributorDto.BankTelephoneNo = txtTel.Text;
            distributorDto.CreditLimit = txtCreadit.Text;
            distributorDto.IsShopOrOfficeAvaliable = ddlShop.SelectedValue;
            distributorDto.ShopArea = txtSqFt.Text;
            distributorDto.GodDown = ddlGodown.SelectedValue;
            distributorDto.GodDownArea = txtGodtown.Text;
            distributorDto.IsVechicalAvaliable = ddlVehical.SelectedValue;
            distributorDto.TypeOfVechical = ddlVehicalType.SelectedValue;
            distributorDto.VechicalNumber = txtNumber.Text;
            distributorDto.DedicatedSalesman = ddlDedicated.SelectedValue;
            distributorDto.ExpectedTurnOver = txtExpected.Text;
            distributorDto.Value = txtValue.Text;
            distributorDto.Volume = txtVolume.Text;
            distributorDto.CompanyName = txtCompany.Text;
            distributorDto.WhenStarted = txtWhenStart.Text;
            distributorDto.TurnOver = txtTurn.Text;
            distributorDto.IsAnycriminalProsecution = ddlCriminal.SelectedValue;
            distributorDto.CriminalProsecutionDetails = txtCriminalDetails.Text;
            distributorDto.LicensesandRegistrationNumber = txtLicence.Text;
            distributorDto.FSSAICertificateNumber = txtFSSAI.Text;
            distributorDto.FirmRegistrationCertificateNumber = txtxFirmRegistration.Text;
            distributorDto.IncomeTaxNo = txtIncome.Text;
            distributorDto.SalesTaxRegistration = txtSales.Text;
            distributorDto.EstablishmentAct = txtShops.Text;
            distributorDto.Territory = txtTerritory.Text;
            distributorDto.GeneralTown = txtGeneralTown.Text;
            distributorDto.Status = ddlStatus.SelectedValue.ToString();
            distributorDto.Proprietor = txtProprietor.Text;
            distributorDto.GeneralAddress = txtGeneralAddress.Text;
            distributorDto.UserID = Session["UID"].ToString();
            bool result = distributorDataAccess.InsertAppointment(distributorDto);

            if (result == true)
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                //uscMsgBox1.AddMessage("Record Inserted Successfully!!!'", uscMsgBox.enmMessageType.Success);
                // FillGrid();

                // ClearData();


            }
            //if (btnSubmit.Text == "Submit")
            //{
            //    bool result = false;
            //    int Count = 0;
            //    if (Count > 0)
            //    {
            //        if (result == false)
            //        {
            //            result =distributorDataAccess.InsertAppointment(distributorDto);
            //        }
            //    }
            //    else
            //    {
            //      //  uscMsgBox1.AddMessage("Please select at least one user to assign task!!! ", uscMsgBox.enmMessageType.Attention);
            //    }
            //}

            // }
        }

        protected void ddlMainState_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDistrict(ddlMainState.SelectedValue);
        }

        protected void ddlBType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnPartnerAdd_Click(object sender, EventArgs e)
        {
            btnSubmit.Visible = true;
            insertTemp();
            txtPName.Text = "";
            TxtPRAddress.Text = "";
            txtPShare.Text = "";
            txtPAge.Text = "";
            upTempTable.Update();
        }
        //private void insertTemp()
        //{
        //    if (txtPName.Text != null && TxtPRAddress.Text != null && txtPShare.Text != null && txtPAge.Text!=null)
        //    {

        //        ViewState["PName"] = txtPName.Text + "|";
        //    ViewState["ResidentialAddress"] = TxtPRAddress.Text + "|";
        //    ViewState["Shares"] = txtPShare.Text + "|";
        //    ViewState["Age"] = txtPAge.Text;
        //    CreateTablePart();
        //     }

        //}
        //public void CreateTablePart()
        //{
        //    string[] sb = ViewState["PName"].ToString().Split('|');
        //    string[] sc = ViewState["ResidentialAddress"].ToString().Split('|');
        //    string[] sd = ViewState["Shares"].ToString().Split('|');
        //    string[] se = ViewState["Age"].ToString().Split('|');

        //    int recordnum = sb.Length;
        //    int count = 0;
        //    dtPart = (DataTable)Session["CreateTable1"];
        //    if (dtPart != null)
        //    {

        //        count = dtPart.Rows.Count;
        //    }

        //    else
        //    {
        //        createTableForPart();
        //    }


        //    for (int j = 0; j < recordnum - 1; j++)
        //    {
        //        DataRow dr = dtPart.NewRow();
        //        dr["ID"] = Guid.NewGuid();
        //        dr["PName"] = sb[j].ToString();
        //        dr["ResidentialAddress"] = sc[j].ToString();
        //        dr["Shares"] = sd[j].ToString();
        //        dr["Age"] = se[j].ToString();
        //        dtPart.Rows.Add(dr);
        //    }
        //    Session["CreateTable1"] = dtPart;

        // //   BindParts();
        //    rptMyCart.DataSource = dtPart;
        //    rptMyCart.DataBind();


        //}

        //public DataTable createTableForPart()
        //{
        //    dtPart = new DataTable();
        //    dtPart.Columns.Add("ID");
        //    dtPart.Columns.Add("PName");
        //    dtPart.Columns.Add("ResidentialAddress");
        //    dtPart.Columns.Add("Shares");
        //    dtPart.Columns.Add("Age");
        //    dtPart.AcceptChanges();
        //    return dtPart;
        //}


        private void insertTemp()
        {

            if (txtPName.Text != null && TxtPRAddress.Text != null && txtPShare.Text != null && txtPAge.Text != null)
            {
                ViewState["PName"] = txtPName.Text + "|";
                ViewState["ResidentialAddress"] = TxtPRAddress.Text + "|";
                ViewState["Shares"] = txtPShare.Text + "|";
                ViewState["Age"] = txtPAge.Text;
                CreateTablePart();
            }
            else
            {

            }
        }



        public void CreateTablePart()
        {
            string[] sb = ViewState["PName"].ToString().Split('|');
            string[] sc = ViewState["ResidentialAddress"].ToString().Split('|');
            string[] sd = ViewState["Shares"].ToString().Split('|');
            string[] se = ViewState["Age"].ToString().Split('|');
            int recordnum = sb.Length;
            int count = 0;
            dtPart = (DataTable)Session["CreateTable1"];
            if (dtPart != null)
            {

                count = dtPart.Rows.Count;
            }

            else
            {
                createTableForPart();
            }


            for (int j = 0; j < recordnum - 1; j++)
            {
                DataRow dr = dtPart.NewRow();
                dr["ID"] = Guid.NewGuid();
                dr["PName"] = sb[j].ToString();
                dr["ResidentialAddress"] = sc[j].ToString();
                dr["Shares"] = sd[j].ToString();
                dr["Age"] = se[j].ToString();
                dtPart.Rows.Add(dr);
            }
            Session["CreateTable1"] = dtPart;
            rptMyCart.DataSource = dtPart;
            rptMyCart.DataBind();
        }

        public DataTable createTableForPart()
        {
            dtPart = new DataTable();
            dtPart.Columns.Add("ID");
            dtPart.Columns.Add("PName");
            dtPart.Columns.Add("ResidentialAddress");
            dtPart.Columns.Add("Shares");
            dtPart.Columns.Add("Age");
            dtPart.AcceptChanges();
            return dtPart;
        }

        protected void rptMyCart_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string command = e.CommandName;

            string itemId = e.CommandArgument.ToString();
            if (command == "Delete")
            {
                var index = e.CommandArgument;
                DataTable dt1 = (DataTable)Session["CreateTable1"];
                List<DataRow> rows_to_remove = new List<DataRow>();
                foreach (DataRow row in dt1.Rows)
                {
                    if (row["ID"].ToString() == index.ToString())
                    {
                        rows_to_remove.Add(row);
                    }
                }

                foreach (DataRow row in rows_to_remove)
                {
                    dt1.Rows.Remove(row);
                    dt1.AcceptChanges();
                }

                Session["CreateTable1"] = dt1;
                BindParts();

            }

        }
        private void BindParts()
        {
            DataTable dt = (DataTable)Session["ItemsRecord"];
            rptMyCart.DataSource = dt;
            rptMyCart.DataBind();
        }
        protected void btnCompanyAdd_Click(object sender, EventArgs e)
        {
            btnSubmit.Visible = true;
            insertCompTemp();
            txtCompany.Text = "";
            txtWhenStart.Text = "";
            txtTurn.Text = "";

        }
        private void insertCompTemp()
        {
            ViewState["CName"] = txtCompany.Text + "|";
            ViewState["SinceWhen"] = txtWhenStart.Text + "|";
            ViewState["TurnOver"] = txtTurn.Text + "|";
            CreateCompTablePart();
        }
        public void CreateCompTablePart()
        {
            string[] sb = ViewState["CName"].ToString().Split('|');
            string[] sc = ViewState["SinceWhen"].ToString().Split('|');
            string[] sd = ViewState["TurnOver"].ToString().Split('|');
         
            int recordnum = sb.Length;
            int count = 0;
            dtPart2 = (DataTable)Session["CreateTable2"];
            if (dtPart2 != null)
            {

                count = dtPart2.Rows.Count;
            }

            else
            {
                createCompTableForPart();
            }


            for (int j = 0; j < recordnum - 1; j++)
            {
                DataRow dr = dtPart2.NewRow();
                dr["ID"] = Guid.NewGuid();
                dr["CName"] = sb[j].ToString();
                dr["SinceWhen"] = sc[j].ToString();
                dr["TurnOver"] = sd[j].ToString();
                dtPart2.Rows.Add(dr);
            }
            Session["CreateTable2"] = dtPart2;
            rptCompCart.DataSource = dtPart2;
            rptCompCart.DataBind();


        }
        public DataTable createCompTableForPart()
        {
            dtPart2 = new DataTable();
            dtPart2.Columns.Add("ID");
            dtPart2.Columns.Add("CName");
            dtPart2.Columns.Add("SinceWhen");
            dtPart2.Columns.Add("TurnOver");
            // dtPart.Columns.Add("Age");
            dtPart2.AcceptChanges();
            return dtPart2;
        }

        protected void rptCompCart_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string command = e.CommandName;

            string itemId = e.CommandArgument.ToString();
            if (command == "Delete")
            {
                var index = e.CommandArgument;
                DataTable dt2 = (DataTable)Session["CreateTable2"];
                List<DataRow> rows_to_remove = new List<DataRow>();
                foreach (DataRow row in dt2.Rows)
                {
                    if (row["ID"].ToString() == index.ToString())
                    {
                        rows_to_remove.Add(row);
                    }
                }

                foreach (DataRow row in rows_to_remove)
                {
                    dt2.Rows.Remove(row);
                    dt2.AcceptChanges();
                }

                Session["CreateTable2"] = dt2;
                BindCParts();

            }

        }
        private void BindCParts()
        {
            DataTable dt = (DataTable)Session["ItemsRecord"];
            rptCompCart.DataSource = dt;
            rptCompCart.DataBind();
        }

    }
}