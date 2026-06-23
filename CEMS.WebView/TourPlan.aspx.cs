using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;
using CEMS.WebView.Model;

namespace CEMS.WebView
{
    public partial class TourPlan : System.Web.UI.Page
    {
        TourPlanViewModel sessionModel = new TourPlanViewModel();
        TourPlanDataAccess tpds = new TourPlanDataAccess();
        TourPlanDTO tpdto = new TourPlanDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            uscMsgBox2.MsgBoxAnswered += MessageAnswered1;
            if (!IsPostBack)
            {
                Session.Remove("TourPlan");
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Tour Plan";
                SetData();

                var TourId = Convert.ToInt32(Request.QueryString["id"]);



                if (TourId > 0)
                {


                    SetTourData(TourId);
                    if (Request.QueryString["CommandType"] == "View")
                    {
                        txtTourName.Enabled = false;
                        txtCutomerName.Enabled = false;
                        txtAgenda.Enabled = false;
                        txtStartDate.Enabled = false;
                        txtEndDate.Enabled = false;
                        txtLocation.Enabled = false;
                        txtgvAgenda.Enabled = false;
                        txtDate.Enabled = false;
                        txtStartTime.Enabled = false;
                        txtEndTime.Enabled = false;
                        btnCustomersubmit.Visible = false;
                        Button1.Visible = false;
                        foreach (GridViewRow row in gvTp.Rows)
                        {


                            LinkButton lnkEdit = (LinkButton)row.FindControl("lnkEdit");
                            lnkEdit.Visible = false;
                        }

                    }
                }

            }
        }
        private void SetData()
        {
            FillBindstateRegion();
            autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            //  SetInitialRow();
        }



        private void SetTourData(int id)
        {

            tpdto.HeaderId = id.ToString();
            Session["TpID"] = id.ToString();
            TourPlanViewModel viewModel = new TourPlanViewModel();
            viewModel.TourPlan = tpds.GetDetailsById(tpdto); ;//DLPQty
            Session["TourPlan"] = viewModel;

            var result = viewModel.TourPlan.Where(model => model.id == Request.QueryString["id"].ToString()).FirstOrDefault();


            //  DataSet ds1 = tpds.GetDetailsById1(tpdto);

            txtTourName.Text = result.TourName;
            //      txtCutomerName.Text = result.customername;
            var cust = result.Customerid;
            txtAgenda.Text = result.Agenda;
            txtStartDate.Text = result.StartDate;
            txtEndDate.Text = result.EndDate;
            txtLocation.Text = result.Location;
            Session["CustomerID"] = cust;
            FillBindstateRegion();

            ddlState.SelectedValue = result.state;
            FillBindCity();
            ddlCityCode.SelectedValue = result.city;

            gvTp.DataSource = viewModel.TourPlan;
            gvTp.DataBind();

            btnCustomersubmit.Text = "Update";

        }


        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@userid ", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetCustomers_Customer360", parameter);

            List<string> parts = new List<string>();
            string cName, Cid;

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                cName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());

                parts.Add(item);
            }
            return parts;
        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string Cid = hfcustomerID.Value;
                if (Cid != "")
                {
                    Session["CustomerID"] = Cid;
                }

            }
            catch
            {
            }
        }

        private void FillBindstateRegion()
        {
            DataSet ds = new DataSet();
            string uid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            ds = tpds.AllstateRegion();
            if (ds.Tables[0].Rows.Count > 0)
            {

                ddlState.DataSource = ds.Tables[0];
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

        private void FillBindChef()
        {
            DataSet ds = new DataSet();
            ds = tpds.AllChef();
            if (ds.Tables[0].Rows.Count > 0)
            {

                ddlChef.DataSource = ds.Tables[0]; ;
                ddlChef.DataTextField = "Name";
                ddlChef.DataValueField = "UserID";
                ddlChef.DataBind();


            }
            else
            {
                ddlChef.DataSource = null;
                ddlChef.DataBind();
            }
        }

        private void FillBindCity()
        {
            DataSet ds = new DataSet();

            tpdto.state = ddlState.SelectedValue.ToString();
            ds = tpds.AllcityRegion(tpdto);


            if (ds.Tables[1].Rows.Count > 0)
            {

                ddlCityCode.DataSource = ds.Tables[1]; ;
                ddlCityCode.DataTextField = "Name";
                ddlCityCode.DataValueField = "CityCode";
                ddlCityCode.DataBind();


            }
            else
            {
                ddlCityCode.DataSource = null;
                ddlCityCode.DataBind();
            }
        }
        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            if (btnCustomersubmit.Text == "Update")
            {
                {
                    int ds1 = 0;
                    var id = "";
                    string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                    tpdto.TourName = txtTourName.Text;
                    tpdto.Agenda = txtAgenda.Text;
                    tpdto.Location = txtLocation.Text;
                    tpdto.StartDate = txtStartDate.Text;
                    tpdto.EndDate = txtEndDate.Text;
                    //        tpdto.Customerid = Session["CustomerID"].ToString();
                    tpdto.UserID = UID;
                    tpdto.status = "0";
                    tpdto.state = ddlState.SelectedValue.ToString();
                    tpdto.city = ddlCityCode.SelectedValue.ToString();
                    tpdto.HeaderId = Session["TpID"].ToString();
                    try
                    {
                        int ds = tpds.FillTourplanup(tpdto);


                        foreach (GridViewRow row in gvTp.Rows)
                        {


                            Label lblFromDate = (Label)row.FindControl("lblFromDate");

                            Label lblAgenda = (Label)row.FindControl("lblAgenda");
                            Label lblStartTime = (Label)row.FindControl("lblStartTime");
                            Label lblEndTime = (Label)row.FindControl("lblEndTime");

                            Label lbldetailid = (Label)row.FindControl("lbldetailid");
                            Label lblChefRequired = (Label)row.FindControl("lblChefRequired");
                            Label lblChefName = (Label)row.FindControl("lblChefName");
                            tpdto.HeaderId = Session["TpID"].ToString();
                            tpdto.Location = txtLocation.Text;
                            tpdto.fromdate = lblFromDate.Text;
                            //    tpdto.todate = txtToDate.Text;
                            tpdto.Customerid = Session["CustomerID"].ToString();
                            tpdto.gvagenta = lblAgenda.Text;
                            tpdto.starttime = lblStartTime.Text;
                            tpdto.endtime = lblEndTime.Text;
                            tpdto.id = lbldetailid.Text;


                            ds1 = tpds.FillTourplanDetailsup(tpdto);
                            //if (ds1>0)
                            //{
                            //    if (ddlChefRequired.SelectedValue == "1")
                            //    {
                            //        tpdto.HeaderId = id;
                            //        tpdto.detailid = lbldetailid.Text;
                            //        tpdto.UserID = UID;
                            //        tpdto.ChefId = lblChefName.Text;
                            //        DataSet ds2 = tpds.FillChefHeader(tpdto);
                            //    }

                            //}
                        }
                        try
                        {

                            if (ds > 0 && ds1 > 0)
                            {
                                uscMsgBox1.AddMessage1("Record Updated Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                            }
                            else
                            {
                                uscMsgBox1.AddMessage("Some Error Occured!!!", uscMsgBox.enmMessageType.Error);
                            }
                        }
                        catch
                        {

                        }
                    }
                    catch
                    {

                    }

                }



            }
            else
            {
                int count = 0;
                int counter = 0;

                //if (txtDate.Text == "")
                //{
                //    uscMsgBox2.AddMessage("Date Cannot be Blank", uscMsgBox.enmMessageType.Attention);
                //}
                //else
                {
                    DataSet ds1 = new DataSet();
                    var id = "";
                    string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                    tpdto.TourName = txtTourName.Text;
                    tpdto.Agenda = txtAgenda.Text;
                    tpdto.Location = txtLocation.Text;
                    tpdto.StartDate = txtStartDate.Text;
                    tpdto.EndDate = txtEndDate.Text;
                    tpdto.Customerid = Session["CustomerID"].ToString();
                    tpdto.UserID = UID;
                    tpdto.status = "0";
                    tpdto.state = ddlState.SelectedValue.ToString();
                    tpdto.city = ddlCityCode.SelectedValue.ToString();
                    try
                    {
                        DataSet ds = tpds.FillTourplan(tpdto);
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            id = ds.Tables[0].Rows[0]["TourNameID"].ToString();
                        }

                        foreach (GridViewRow row in gvTp.Rows)
                        {


                            Label lblFromDate = (Label)row.FindControl("lblFromDate");

                            Label lblAgenda = (Label)row.FindControl("lblAgenda");
                            Label lblCustomer = (Label)row.FindControl("lblCustomer");
                            Label lblStartTime = (Label)row.FindControl("lblStartTime");
                            Label lblEndTime = (Label)row.FindControl("lblEndTime");

                            Label lblChefRequired = (Label)row.FindControl("lblChefRequired");
                            Label lblChefName = (Label)row.FindControl("lblChefName");

                            tpdto.HeaderId = id;
                            tpdto.Location = txtLocation.Text;
                            tpdto.fromdate = lblFromDate.Text;
                            //    tpdto.todate = txtToDate.Text;
                            tpdto.Customerid = lblCustomer.Text;
                            tpdto.gvagenta = lblAgenda.Text;
                            tpdto.starttime = lblStartTime.Text;
                            tpdto.endtime = lblEndTime.Text;
                            tpdto.ChefRequired = lblChefRequired.Text;
                            tpdto.ChefId = lblChefName.Text;



                            ds1 = tpds.FillTourplanDetails(tpdto);

                            if (ds1.Tables[0].Rows.Count > 0 && ds1 != null)
                            {
                                if (lblChefRequired.Text == "1")
                                {
                                    tpdto.HeaderId = id;
                                    tpdto.detailid = ds1.Tables[0].Rows[0]["TourNameID"].ToString();
                                    tpdto.UserID = UID;
                                    tpdto.ChefId = lblChefName.Text;
                                    DataSet ds2 = tpds.FillChefHeader(tpdto);
                                }

                            }
                        }
                        try
                        {

                            if (ds.Tables[0].Rows.Count > 0 && ds1.Tables[0].Rows.Count > 0)
                            {
                                uscMsgBox1.AddMessage1("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                            }
                            else
                            {
                                uscMsgBox1.AddMessage("Some Error Occured!!!", uscMsgBox.enmMessageType.Error);
                            }
                        }
                        catch
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        throw;

                    }

                }



            }


        }

        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("TourPlanlist.aspx");
            }

        }

        public void MessageAnswered1(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            //if (e.Answer == uscMsgBox.enmAnswer.OK)
            //{
            //    foreach (GridViewRow row in gvtourplan.Rows)
            //    {
            //        TextBox txtFromDate = (TextBox)row.FindControl("txtFromDate");
            //        txtFromDate.Text = "";
            //    }
            //}

        }

        //private void SetInitialRow()
        //{
        //    DataTable dt = new DataTable();
        //    DataRow dr = null;

        //    dt.Columns.Add(new DataColumn("Column1", typeof(string)));
        //    dt.Columns.Add(new DataColumn("Column2", typeof(string)));
        //    dt.Columns.Add(new DataColumn("Column3", typeof(string)));
        //    dt.Columns.Add(new DataColumn("Column4", typeof(string)));
        //    dt.Columns.Add(new DataColumn("Column5", typeof(string)));
        //    dr = dt.NewRow();

        //    dr["Column1"] = string.Empty;
        //    dr["Column2"] = string.Empty;
        //    dr["Column3"] = string.Empty;
        //    dr["Column4"] = string.Empty;
        //    dr["Column5"] = string.Empty;
        //    dt.Rows.Add(dr);

        //    ViewState["CurrentTable"] = dt;

        //    gvtourplan.DataSource = dt;
        //    gvtourplan.DataBind();
        //}

        //private void AddNewRowToGrid()
        //  {
        //      int rowIndex = 0;

        //      if (ViewState["CurrentTable"] != null)
        //      {
        //          DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
        //          DataRow drCurrentRow = null;
        //          if (dtCurrentTable.Rows.Count > 0)
        //          {
        //              for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
        //              {

        //                  TextBox box1 = (TextBox)gvtourplan.Rows[rowIndex].Cells[1].FindControl("txtFromDate");
        //                  TextBox box2 = (TextBox)gvtourplan.Rows[rowIndex].Cells[2].FindControl("txtToDate");
        //                  TextBox box3 = (TextBox)gvtourplan.Rows[rowIndex].Cells[3].FindControl("txtgvAgenda");
        //                  TextBox box4 = (TextBox)gvtourplan.Rows[rowIndex].Cells[4].FindControl("txtStartTime");
        //                  TextBox box5 = (TextBox)gvtourplan.Rows[rowIndex].Cells[5].FindControl("txtEndTime");

        //                  drCurrentRow = dtCurrentTable.NewRow();


        //                  dtCurrentTable.Rows[i - 1]["Column1"] = box1.Text;
        //                  dtCurrentTable.Rows[i - 1]["Column2"] = box2.Text;
        //                  dtCurrentTable.Rows[i - 1]["Column3"] = box3.Text;
        //                  dtCurrentTable.Rows[i - 1]["Column4"] = box4.Text;
        //                  dtCurrentTable.Rows[i - 1]["Column5"] = box5.Text;

        //                  rowIndex++;
        //              }
        //              dtCurrentTable.Rows.Add(drCurrentRow);
        //              ViewState["CurrentTable"] = dtCurrentTable;

        //              gvtourplan.DataSource = dtCurrentTable;
        //              gvtourplan.DataBind();
        //          }
        //      }
        //      else
        //      {
        //          Response.Write("ViewState is null");
        //      }


        //      SetPreviousData();
        //  }

        //private void SetPreviousData()
        //{
        //    int rowIndex = 0;
        //    if (ViewState["CurrentTable"] != null)
        //    {
        //        DataTable dt = (DataTable)ViewState["CurrentTable"];
        //        if (dt.Rows.Count > 0)
        //        {
        //            for (int i = 0; i < dt.Rows.Count; i++)
        //            {
        //                TextBox box1 = (TextBox)gvtourplan.Rows[rowIndex].Cells[1].FindControl("txtFromDate");
        //                TextBox box2 = (TextBox)gvtourplan.Rows[rowIndex].Cells[2].FindControl("txtToDate");
        //                TextBox box3 = (TextBox)gvtourplan.Rows[rowIndex].Cells[3].FindControl("txtgvAgenda");
        //                TextBox box4 = (TextBox)gvtourplan.Rows[rowIndex].Cells[4].FindControl("txtStartTime");
        //                TextBox box5 = (TextBox)gvtourplan.Rows[rowIndex].Cells[5].FindControl("txtEndTime");

        //                box1.Text = dt.Rows[i]["Column1"].ToString();
        //                box2.Text = dt.Rows[i]["Column2"].ToString();
        //                box3.Text = dt.Rows[i]["Column3"].ToString();
        //                box4.Text = dt.Rows[i]["Column4"].ToString();
        //                box5.Text = dt.Rows[i]["Column5"].ToString();

        //                rowIndex++;
        //            }
        //        }
        //    }
        //}
        //protected void ButtonAdd_Click(object sender, EventArgs e)

        //{
        //    AddNewRowToGrid();
        //}

        //protected void gvtourplan_RowDeleting(object sender, GridViewDeleteEventArgs e)
        //{
        //    DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
        //    DataRow drCurrentRow = null;
        //    if (dtCurrentTable.Rows.Count > 1)
        //    {

        //        dtCurrentTable.Rows.Remove(dtCurrentTable.Rows[Convert.ToInt16(drCurrentRow)]);
        //        drCurrentRow = dtCurrentTable.NewRow();
        //        ViewState["CurrentTable"] = dtCurrentTable;
        //        gvtourplan.DataSource = dtCurrentTable;
        //        gvtourplan.DataBind();


        //        for (int i = 0; i < gvtourplan.Rows.Count - 1; i++)
        //        {
        //            gvtourplan.Rows[i].Cells[0].Text = Convert.ToString(i + 1);
        //        }

        //    }
        //}

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("TourPlanList.aspx");
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {


                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    binddata(Convert.ToInt32(commandArgs));
                    break;


            }
        }

        private void binddata(int Index)
        {

            sessionModel = (TourPlanViewModel)Session["TourPlan"];
            var obj = sessionModel.TourPlan.SingleOrDefault(m => m.Index == Index);

            txtDate.Text = obj.fromdate;
            txtgvAgenda.Text = obj.gvagenta;
            txtStartTime.Text = obj.starttime;
            txtEndTime.Text = obj.endtime;
            Session["Index"] = obj.Index;
            txtCutomerName.Text = obj.customername;
            Session["CustomerID"] = obj.Customer;
            ddlChefRequired.SelectedValue = obj.ChefRequired;
            ddlChef.SelectedValue = obj.ChefId;
            if (obj.ChefRequired == "1")
            {
                FillBindChef();
                lblchef.Visible = true;
                ddlChef.Visible = true;
                ddlChefRequired.Visible = true;
            }
            else
            {
                lblchef.Visible = false;
                ddlChef.Visible = false;
                ddlChefRequired.Visible = false;
            }



        }

        protected void gvtourplan_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {


            if (Convert.ToDateTime(txtDate.Text) < Convert.ToDateTime(txtStartDate.Text))
            {
                uscMsgBox1.AddMessage("Not a valid Date", uscMsgBox.enmMessageType.Error);
                txtDate.Text = "";
            }
            else if (Convert.ToDateTime(txtDate.Text) > Convert.ToDateTime(txtEndDate.Text))
            {
                uscMsgBox1.AddMessage("Not a valid Date", uscMsgBox.enmMessageType.Error);
                txtDate.Text = "";
            }

            else
            {
                ManageSession(tpdto);
                TourPlanViewModel model = (TourPlanViewModel)Session["TourPlan"];

                BindItemGrid(model);

                clearfields();
            }

        }
        private void clearfields()
        {
            txtgvAgenda.Text = "";
            txtDate.Text = "";
            txtStartTime.Text = "";
            txtEndTime.Text = "";
            Session.Remove("Index");
            ddlChefRequired.SelectedValue = "0";
            ddlChef.Visible = false;
            txtCutomerName.Text = "";

        }
        private void BindItemGrid(TourPlanViewModel model)
        {
            gvTp.DataSource = model.TourPlan;
            gvTp.DataBind();
        }
        private bool IsItemExistInSession(TourPlanViewModel model, int Index)
        {
            return model.TourPlan.Any(m => m.Index == Index);
        }


        private void ManageSession(TourPlanDTO tpdto)
        {
            int Index = 0;

            List<TourPlanDTO> list = new List<TourPlanDTO>();


            if (Session["Index"] != null)
            {
                Index = Convert.ToInt32(Session["Index"].ToString());
            }
            try
            {

                if (Session["TourPlan"] == null)
                {
                    sessionModel.TourPlan = new List<TourPlanDTO>();

                    //value set


                    tpdto.gvagenta = txtgvAgenda.Text;
                    tpdto.fromdate = txtDate.Text;
                    tpdto.starttime = txtStartTime.Text;
                    tpdto.endtime = txtEndTime.Text;
                    tpdto.Customer = Session["CustomerID"].ToString();
                    tpdto.customername = txtCutomerName.Text;
                    tpdto.Index = 1;
                    tpdto.iddetail = "0";

                    if (ddlChefRequired.SelectedValue == "1")
                    {
                        tpdto.ChefRequired = "1"; // required
                        tpdto.chefreq_show = ddlChefRequired.SelectedItem.Text;
                        tpdto.ChefId = ddlChef.SelectedValue.ToString();
                        tpdto.ChefId_show = ddlChef.SelectedItem.Text;
                    }
                    else
                    {
                        tpdto.ChefRequired = "0";// not required
                    }



                    //insert into session
                    list.Add(tpdto);
                    sessionModel.TourPlan = list;

                    Session["TourPlan"] = sessionModel;

                }
                else
                {
                    //cast
                    sessionModel = (TourPlanViewModel)Session["TourPlan"];
                    ////value set    

                    if (IsItemExistInSession(sessionModel, Index))
                    {
                        var obj = sessionModel.TourPlan.SingleOrDefault(model => model.Index == Index);

                        obj.gvagenta = txtgvAgenda.Text;
                        obj.fromdate = txtDate.Text;
                        obj.starttime = txtStartTime.Text;
                        obj.endtime = txtEndTime.Text;
                        obj.Customer = Session["CustomerID"].ToString();
                        obj.customername = txtCutomerName.Text;
                        if (ddlChefRequired.SelectedValue == "1")
                        {
                            obj.ChefRequired = "1"; // required
                            obj.chefreq_show = ddlChefRequired.SelectedItem.Text;
                            obj.ChefId = ddlChef.SelectedValue.ToString();
                            obj.ChefId_show = ddlChef.SelectedItem.Text;
                        }
                        else
                        {
                            obj.ChefRequired = "0";// not required
                        }
                    }
                    else
                    {
                        //add new object into session
                        TourPlanDTO obj = new TourPlanDTO();


                        var cnt = sessionModel.TourPlan.Count;
                        if (sessionModel.TourPlan.Any(model => model.Index == cnt))
                        {
                            obj.Index = (sessionModel.TourPlan.Count + 1);
                        }
                        else
                        {
                            obj.Index = cnt;
                        }

                        obj.gvagenta = txtgvAgenda.Text;
                        obj.fromdate = txtDate.Text;
                        obj.starttime = txtStartTime.Text;
                        obj.endtime = txtEndTime.Text;
                        obj.Customer = Session["CustomerID"].ToString();
                        obj.customername = txtCutomerName.Text;
                        tpdto.iddetail = "0";

                        if (ddlChefRequired.SelectedValue == "1")
                        {
                            obj.ChefRequired = "1"; // required
                            obj.chefreq_show = ddlChefRequired.SelectedItem.Text;
                            obj.ChefId = ddlChef.SelectedValue.ToString();
                            obj.ChefId_show = ddlChef.SelectedItem.Text;
                        }
                        else
                        {
                            obj.ChefRequired = "0";// not required
                        }


                        sessionModel.TourPlan.Add(obj);

                        Session["TourPlan"] = sessionModel;
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void lnkEdit_Click(object sender, EventArgs e)
        {
            LinkButton ctrl = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            var id = (int)gvTp.DataKeys[grdvw.RowIndex].Value;

            binddata(id);
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillBindCity();
        }

        protected void ddlChefRequired_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlChefRequired.SelectedValue == "1")
            {
                FillBindChef();
                ddlChef.Visible = true;
                lblchef.Visible = true;
            }
            else
            {
                ddlChef.Visible = false;
                lblchef.Visible = false;
            }

        }
    }
}