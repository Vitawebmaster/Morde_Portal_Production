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
using CEMS.WebView.UserControls;
using System.IO;
using OfficeOpenXml;
using System.Data.SqlClient;
using System.Configuration;

public partial class WareHouseMaster : System.Web.UI.Page
{
    WareHouseMasterDTO wareHouseMasterDTO = new WareHouseMasterDTO();
    IWareHouseMasterPresenter iWareHouseMasterPresenter = (new Resolver()).ResolverWareHouseMasterPresenter();
    //string Warehousename, WarehouseAddress, wareHouseNo, State, District, Pincoad;
    //int warehouseNo;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            FillWareHouse();
            FillStateNameDD();
            //fillDistrictDD(wareHouseMasterDTO.stateID);
            FillDealerDD();
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Warehouse Master";
        }
    }
    private void FillStateNameDD()
    {

        DataSet ds = iWareHouseMasterPresenter.GetStateName();
        if (Common.IsValidDataSet(ds))
        {
            ddlState.DataSource = ds;
            ddlState.DataTextField = "State";
            ddlState.DataValueField = "StateID";
            ddlState.DataBind();
        }
        else
        {
            ddlState.DataSource = null;
            ddlState.DataBind();
        }
        //   ddlState.Items.Insert(0, "Select");
    }



    private void FillDealerDD()
    {
        DataSet ds = iWareHouseMasterPresenter.GetDealerName();
        if (Common.IsValidDataSet(ds))
        {
            ddlDealerName.DataSource = ds;
            ddlDealerName.DataTextField = "DealerName";
            ddlDealerName.DataValueField = "DealerID";
            ddlDealerName.DataBind();
        }
        else
        {
            ddlDealerName.DataSource = null;
            ddlDealerName.DataBind();
        }
        // ddlDealerName.Items.Insert(0, "Select");
    }

    private void fillDistrictDD(string stateID)
    {

        wareHouseMasterDTO.stateID = stateID;
        DataSet ds = iWareHouseMasterPresenter.GetDistrictName(wareHouseMasterDTO);
        if (Common.IsValidDataSet(ds))
        {
            ddlDistrict.DataSource = ds;
            ddlDistrict.DataTextField = "DistrictName";
            ddlDistrict.DataValueField = "DistrictID";
            ddlDistrict.DataBind();
        }
        else
        {
            ddlDistrict.DataSource = null;
            ddlDistrict.DataBind();
        }
        // ddlDistrict.Items.Insert(0, "Select");
    }

    private void FillWareHouse()
    {
        //WareHouseManager obj = new WareHouseManager();
        DataSet ds = iWareHouseMasterPresenter.getWareHouse1();
        if (Common.IsValidDataSet(ds))
        {
            gvwarehouse.DataSource = ds;
            gvwarehouse.DataBind();
            gvwarehouse.UseAccessibleHeader = true;
            gvwarehouse.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        else
        {
            gvwarehouse.DataSource = null;
            gvwarehouse.DataBind();
        }

    }

    protected void gvwarehouse_RowEditing(object sender, GridViewEditEventArgs e)
    {
        FillStateNameDD();

        FillDealerDD();
        hfchkEdit.Value = "1";

        gvwarehouse.EditIndex = e.NewEditIndex;
        // Label lblWareHouseID = (Label)gvwarehouse.Rows[e.NewEditIndex].FindControl("lblWareHouseWHNO");
        Label lblDealerID = (Label)gvwarehouse.Rows[e.NewEditIndex].FindControl("lblDealerID");
        Label lblDealerName = (Label)gvwarehouse.Rows[e.NewEditIndex].FindControl("lblDealerName");
        Label lblWarehouseName = (Label)gvwarehouse.Rows[e.NewEditIndex].FindControl("lblwarehouseName");
        Label lblWareHouseAddress = (Label)gvwarehouse.Rows[e.NewEditIndex].FindControl("lblWareHouseAddress");
        Label lblStateID = (Label)gvwarehouse.Rows[e.NewEditIndex].FindControl("lblStateID");
        Label lblState = (Label)gvwarehouse.Rows[e.NewEditIndex].FindControl("lblState");
        Label lblDistrictID = (Label)gvwarehouse.Rows[e.NewEditIndex].FindControl("lblDistrictID");
        Label lblDistrict = (Label)gvwarehouse.Rows[e.NewEditIndex].FindControl("lblDistrict");
        Label lblWarehousePincode = (Label)gvwarehouse.Rows[e.NewEditIndex].FindControl("lblPincode");
        Label lblWareHouseWHNO = (Label)gvwarehouse.Rows[e.NewEditIndex].FindControl("lblWareHouseWHNO");

        //txtWareHouseNo.Text = lblWareHouseID.Text;

        txtwarehouseName.Text = lblWarehouseName.Text;
        txtWarehouseAddress.Text = lblWareHouseAddress.Text;
        // fillDistrictDD(hfStateID.Value);
        fillDistrictDD(lblStateID.Text);
        try
        {
            ddlState.SelectedValue = lblStateID.Text;
        }
        catch
        {
           // throw;
        }
        //fillDistrictDD(ddlState.SelectedValue.ToString());
        try
        {
            ddlDistrict.SelectedValue = lblDistrictID.Text;
        }
        catch
        {
           // throw;
        }
        txtWPincode.Text = lblWarehousePincode.Text;
        hfWarehouseNo.Value = lblWareHouseWHNO.Text;
        hfDealerID.Value = lblDealerID.Text;
        hfStateID.Value = lblStateID.Text;


        hfDistrictID.Value = lblDistrictID.Text;

        try
        {
            ddlDealerName.SelectedValue = hfDealerID.Value;
         //   ddlState.SelectedValue = hfStateID.Value;

            //ddlDistrict.SelectedValue = hfDistrictID.Value;
        }
        catch
        {

        }
        //hfWarehouseNo.Value = lblWareHouseID.Text;
        btnSubmit.Text = "Update";
        UpdatePanel1.Update();
    }
    protected void gvwarehouse_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        hfchkEdit.Value = "0";
        wareHouseMasterDTO.DealerName = ddlDealerName.SelectedValue.ToString();
        wareHouseMasterDTO.Warehousename = txtwarehouseName.Text;
        wareHouseMasterDTO.WarehouseAddress = txtWarehouseAddress.Text;
        wareHouseMasterDTO.p1 = ddlState.SelectedValue.ToString();
        wareHouseMasterDTO.p2 = ddlDistrict.SelectedValue.ToString();
        wareHouseMasterDTO.Pincoad = txtWPincode.Text;
        wareHouseMasterDTO.wareHouseNo = hfWarehouseNo.Value;
        wareHouseMasterDTO.DealerId = ddlDealerName.SelectedValue.ToString();
        // wareHouseMasterDTO.DealerId = hfDealerID.Value;
        //wareHouseMasterDTO.stateID = hfStateID.Value;
        //wareHouseMasterDTO.DistrictID = hfDistrictID.Value;
        wareHouseMasterDTO.stateID = hfStateID.Value;
        wareHouseMasterDTO.DistrictID = hfDistrictID.Value;
        if (btnSubmit.Text == "Submit")
        {
            bool result = iWareHouseMasterPresenter.InsertWareHouse(wareHouseMasterDTO);//wareHouseNo, Warehousename, WarehouseAddress, ddlState.SelectedValue, ddlDistrict.SelectedValue, Pincoad

            if (result == true)
            {
                ClearFields();
                FillWareHouse();
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
            }
            else
            {
                FillWareHouse();
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
            }
        }
        else
        {
            //wareHouseMasterDTO.DealerName = ddlDealerName.SelectedValue.ToString();
            //wareHouseMasterDTO.Warehousename = txtwarehouseName.Text;
            //wareHouseMasterDTO.WarehouseAddress = txtWarehouseAddress.Text;
            //wareHouseMasterDTO.State = ddlState.Text;
            //wareHouseMasterDTO.District = ddlDistrict.Text;
            //wareHouseMasterDTO.Pincoad = txtWPincode.Text;
            //wareHouseMasterDTO.wareHouseNo = hfWarehouseNo.Value;
            //wareHouseMasterDTO.DealerId = hfDealerID.Value;
            //wareHouseMasterDTO.stateID = hfStateID.Value;
            //wareHouseMasterDTO.DistrictID = hfDistrictID.Value;
            ////warehouseNo = Convert.ToInt32(hfWarehouseNo.Value);
            wareHouseMasterDTO.DealerId = ddlDealerName.SelectedValue.ToString();
            wareHouseMasterDTO.stateID = ddlState.SelectedValue.ToString();
            wareHouseMasterDTO.DistrictID = ddlDistrict.SelectedValue.ToString();
            bool result = iWareHouseMasterPresenter.UpdateWarehouse(wareHouseMasterDTO);//warehouseNo, Warehousename, WarehouseAddress
            if (result == true)
            {
                //ShowSuccessToast("Record updated Successfully");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                ClearFields();
                ddlState.SelectedIndex = -1;
                FillWareHouse();
                
                //upRM.Update();
            }
            else
            {

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                uscMsgBox1.AddMessage("Oops some error occured!!!!", uscMsgBox.enmMessageType.Error);
            }
            hfchkEdit.Value = "0";
            UpdatePanel1.Update();
        }
    }

    private void ClearFields()
    {
        ddlDealerName.SelectedIndex = -1;
        txtwarehouseName.Text = "";
        txtWarehouseAddress.Text = "";
        //ddlState.SelectedIndex = -1;
        FillStateNameDD();
        ddlDistrict.Items.Remove(ddlDistrict.SelectedItem.Text);
        ddlDistrict.Items.Insert(0, "Select");
        txtWPincode.Text = "";

        ddlDistrict.DataSource = null;
        ddlDistrict.DataBind();
        //fillDistrictDD(ddlState.SelectedValue.ToString());

    }
    protected void btnActivate_Click(object sender, EventArgs e)
    {
        // WareHouseManager objWarehouse = new WareHouseManager();
        CheckBox chkbox = new CheckBox();
        int Rows = gvwarehouse.Rows.Count;
        string WarehouseIds = "";
        Label lblWarehouse = new Label();
        int RowIndex = 0;

        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvwarehouse.Rows[i].FindControl("chboxGrid");

            if (chkbox.Checked)
            {
                RowIndex = i;
                lblWarehouse = (Label)gvwarehouse.Rows[i].FindControl("lblWareHouseWHNO");
                WarehouseIds += lblWarehouse.Text + ",";
            }
        }
        if (WarehouseIds != "")
        {
            WarehouseIds = WarehouseIds.Remove(WarehouseIds.Length - 1, 1);
            wareHouseMasterDTO.WareHouseID = WarehouseIds;
            wareHouseMasterDTO.status = true;
            bool flag = iWareHouseMasterPresenter.ActivateDeactivate(wareHouseMasterDTO);
            if (flag == true)
            {
                hfchkEdit.Value = "0";
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activate successfully!!!')", true);
                uscMsgBox1.AddMessage("Records Activate successfully!!", uscMsgBox.enmMessageType.Success);
                FillWareHouse();
            }
        }
        else
        {

            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            uscMsgBox1.AddMessage("No Record Selected!!!!", uscMsgBox.enmMessageType.Error);

        }
        hfchkEdit.Value = "0";
        FillWareHouse();
    }
    protected void btnDeactivate_Click(object sender, EventArgs e)
    {
        //  WareHouseManager objWarehouse = new WareHouseManager();
        CheckBox chkbox = new CheckBox();
        int Rows = gvwarehouse.Rows.Count;
        string WarehouseIds = "";
        Label lblWarehouse = new Label();
        int RowIndex = 0;

        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvwarehouse.Rows[i].FindControl("chboxGrid");

            if (chkbox.Checked)
            {
                RowIndex = i;
                lblWarehouse = (Label)gvwarehouse.Rows[i].FindControl("lblWareHouseWHNO");
                WarehouseIds += lblWarehouse.Text + ",";
            }
        }
        if (WarehouseIds != "")
        {
            WarehouseIds = WarehouseIds.Remove(WarehouseIds.Length - 1, 1);
            wareHouseMasterDTO.WareHouseID = WarehouseIds;
            wareHouseMasterDTO.status = false;
            bool flag = iWareHouseMasterPresenter.ActivateDeactivate(wareHouseMasterDTO);
            if (flag == true)
            {
                hfchkEdit.Value = "0";
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivate successfully!!!')", true);
                uscMsgBox1.AddMessage("Records Deactivate successfully!!!", uscMsgBox.enmMessageType.Success);
                FillWareHouse();
            }
        }
        else
        {
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
        }
        hfchkEdit.Value = "0";
        FillWareHouse();
    }
    protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlDistrict.DataSource = null;
        ddlDistrict.DataBind();
        fillDistrictDD(ddlState.SelectedValue.ToString());
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {

        ddlDealerName.SelectedIndex = -1;
        txtwarehouseName.Text = "";
        txtWarehouseAddress.Text = "";
        ddlState.SelectedIndex = -1;
        ddlDistrict.SelectedIndex = -1;
        txtWPincode.Text = "";
        btnSubmit.Text = "Sumbit";
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        ClearFields();
    }

    protected void btnDownloadExcel_Click(object sender, EventArgs e)
    {
        DataSet ds = new DataSet();
        int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
        string strQuery = "Proc_WarehouseDownloadExcel";
        SqlParameter[] spname = new SqlParameter[0];
        //spname[0] = new SqlParameter("@DealerID", DealerID);
        ds = DBConnection.ExecuteDataSetSPDB(strQuery, spname);
        DownloadToExcel(ds, "WarehouseMaster");
    }
    static String ISO_Date()
    {
        return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
    }

    private void DownloadToExcel(DataSet ds, string Worksheet)
    {
        if (Common.IsValidDataSet(ds))
        {
            var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + "WarehouseMaster" + "_" + ISO_Date() + ".xlsx");

            using (var xls = new ExcelPackage(fileInfo))
            {
                ExcelWorksheet worksheet;

                try
                {
                    worksheet = xls.Workbook.Worksheets.Add(Worksheet);
                }
                catch (Exception)
                {
                    xls.Workbook.Worksheets.Delete(Worksheet);
                    worksheet = xls.Workbook.Worksheets.Add(Worksheet);
                }

                foreach (DataTable table in ds.Tables)
                {
                    //Add a new worksheet to workbook with the Datatable name
                    for (int i = 1; i < table.Columns.Count + 1; i++)
                    {
                        worksheet.Cells[1, i].Value = table.Columns[i - 1].ColumnName;
                    }

                    for (int j = 0; j < table.Rows.Count; j++)
                    {
                        for (int k = 0; k < table.Columns.Count; k++)
                        {
                            worksheet.Cells[j + 2, k + 1].Value = table.Rows[j].ItemArray[k].ToString();
                        }
                    }
                }

                xls.Save();
            }

            Response.Clear();
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileInfo.Name);
            Response.WriteFile(fileInfo.FullName);
            Response.Flush();

            if (fileInfo.Exists)
                fileInfo.Delete();

        }
        else
        {
            // ClientScript.RegisterStartupScript(this.GetType(), "script", "alert('No Data Found');", true);
        }
    }
}