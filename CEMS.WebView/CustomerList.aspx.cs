using CEMS.Utility.DataAccessUtility;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.IPresenter;
using CEMS.DTO;
using System.Configuration;
using CEMS.Presenter.Resolver;
using CEMS.WebView.ViewModel;
using System.Web.Services;
using CEMS.WebView.UserControls;
using CEMS.DataAccess;
using System.Net;
using System.IO;
using System.Text;
using System.Data.SqlClient;
using OfficeOpenXml;

namespace CEMS.WebView
{
    public partial class CustomerList : System.Web.UI.Page
    {
        CustomerMaster1DataAccess customerMaster1DataAccess = new CustomerMaster1DataAccess();
        CustomerMasterDTO customermasterDTO = new CustomerMasterDTO();
        ICustomerMasterPresenter customermasterPresenter = (new Resolver()).ResolverCustomerMasterPresenter();
        CustomerMasterDataAccess csm = new CustomerMasterDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetData();

            }
        }
        private void SetData()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Customer Master";
            FillCustomerGrid();
        }

        protected void gv_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            //try
            //{
            //    if (e.Row.RowType == DataControlRowType.DataRow)
            //    {
            //        HyperLink lnk = (HyperLink)e.Row.FindControl("lnkEdit");

            //        HiddenField hdnCutomerId = (HiddenField)e.Row.FindControl("hdnCustomerID");
            //        //Label lbl = (Label)e.Row.FindControl("lblStatus");
            //        //if (lbl.Text== "Active")
            //        //{
            //            lnk.NavigateUrl = "CustomerMaster.aspx?id=" + hdnCutomerId.Value;
            //     //   }

            //    //    else
            //    //    {
            //    //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Can not Edit !!!')", true);
            //    //    }


            //    }
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}



        }


        private void FillCustomerGrid()
        {
            string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            string did = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"].ToString();
            if (DealerId == "1")
            {
                if (did == "1")
                {
                    DataSet ds = csm.GetCustomerDetails1();
                    if (Common.IsValidDataSet(ds))
                    {
                        gvCustomer.DataSource = ds;
                        gvCustomer.DataBind();
                        gvCustomer.UseAccessibleHeader = true;
                        gvCustomer.HeaderRow.TableSection = TableRowSection.TableHeader;

                    }
                    else
                    {
                        gvCustomer.DataSource = null;
                        gvCustomer.DataBind();
                    }
                }
                else
                {
                    string uid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
                    customermasterDTO.UserID = uid;
                    DataSet ds = csm.GetCustomerDetails2(customermasterDTO);
                    if (Common.IsValidDataSet(ds))
                    {
                        gvCustomer.DataSource = ds;
                        gvCustomer.DataBind();
                        gvCustomer.UseAccessibleHeader = true;
                        gvCustomer.HeaderRow.TableSection = TableRowSection.TableHeader;

                    }
                    else
                    {
                        gvCustomer.DataSource = null;
                        gvCustomer.DataBind();
                    }
                }


            }
            else
            {
                customermasterDTO.DealerID = Convert.ToInt32(DealerId);
                DataSet ds = customermasterPresenter.GetCustomerDetails(customermasterDTO);
                if (Common.IsValidDataSet(ds))
                {
                    gvCustomer.DataSource = ds;
                    gvCustomer.DataBind();
                    gvCustomer.UseAccessibleHeader = true;
                    gvCustomer.HeaderRow.TableSection = TableRowSection.TableHeader;

                }
                else
                {
                    gvCustomer.DataSource = null;
                    gvCustomer.DataBind();
                }
            }

        }

        #region Manage Header Button
        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes("0");

            string NewCust = System.Convert.ToBase64String(plainTextBytes);
            Response.Redirect("CustomerMaster1.aspx?id="+ NewCust);
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";

            CheckBox chkbox = new CheckBox();
            int Rows = gvCustomer.Rows.Count;
            string CustomerIds = "";
            Label lblCustomerID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCustomer.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblCustomerID = (Label)gvCustomer.Rows[i].FindControl("lblCustomerID");
                    CustomerIds += lblCustomerID.Text + ",";

                }
            }

            if (CustomerIds != "")
            {
                customermasterDTO.CustomerID = CustomerIds.Remove(CustomerIds.Length - 1, 1);
                customermasterDTO.Status = true;
                int flag = customermasterPresenter.ActiDeacti(customermasterDTO);
                if (flag == 1)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillCustomerGrid();
                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!!", uscMsgBox.enmMessageType.Error);
            }
        }

        protected void btnDeActivate_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";
            CheckBox chkbox = new CheckBox();
            int Rows = gvCustomer.Rows.Count;
            string CustomerIds = "";
            Label lblCustomerID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCustomer.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblCustomerID = (Label)gvCustomer.Rows[i].FindControl("lblCustomerID");
                    CustomerIds += lblCustomerID.Text + ",";
                }
            }

            if (CustomerIds != "")
            {
                customermasterDTO.CustomerID = CustomerIds.Remove(CustomerIds.Length - 1, 1);
                customermasterDTO.CustomerID = CustomerIds;
                customermasterDTO.Status = false;
                int flag = customermasterPresenter.ActiDeacti(customermasterDTO);
                if (flag == 0)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records dectivated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records dectivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillCustomerGrid();
                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }
            FillCustomerGrid();
        }



        #endregion

        protected void gvCustomer_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
            string CustID = "";
            switch (e.CommandName)
            {
                case "View":
                    HiddenField lblId = (HiddenField)gvCustomer.FindControl("hdnCustomerID");
                    var plainTextBytes2 = System.Text.Encoding.UTF8.GetBytes(commandArgs);
                     CustID = System.Convert.ToBase64String(plainTextBytes2);
                    Response.Redirect("CustomerMaster1.aspx?id=" + CustID + "&CommandType=View");
                    break;

                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(commandArgs1);
                     CustID= System.Convert.ToBase64String(plainTextBytes);
                    Response.Redirect("CustomerMaster1.aspx?id=" + CustID);
                    break;

                case "AddContact":
                    string commandArgs2 = e.CommandArgument.ToString();
                    var plainTextBytes1 = System.Text.Encoding.UTF8.GetBytes(commandArgs2);
                     CustID = System.Convert.ToBase64String(plainTextBytes1);
                    Response.Redirect("ContactPerson.aspx?id=" + commandArgs2 + "&FromOtherPage=" + "true");
                    break;


            }


        }

        protected void btnSetLatLong_Click(object sender, EventArgs e)
        {
            DataSet ds = csm.SetCustomerLatLong();

            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                string[] array = new string[ds.Tables[0].Rows.Count];
                //string Custids = null;
                string CustName = null;
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    //array[i] = ds.Tables[0].Rows[i]["CustomerID"].ToString();
                    array[i] = ds.Tables[0].Rows[i]["CustomerName"].ToString();
                    string CustomerId = ds.Tables[0].Rows[i]["CustomerID"].ToString();
                    string Region = ds.Tables[0].Rows[i]["State"].ToString();
                    string PinCode = ds.Tables[0].Rows[i]["PinCode"].ToString();
                    string Address = "" + Region + "," + PinCode + "";
                    string lattitute = "";
                    string longitude = "";
                    CustName = CustName + array[i] + "  &  ";
                    //CustName = CustName + array[i] + "\n";
                    if (CustomerId != "" && Region != "" && PinCode != "")
                    {
                        string url = "http://maps.google.com/maps/api/geocode/xml?address=" + Address + "&sensor=false";
                        WebRequest request = WebRequest.Create(url);
                        using (WebResponse response = (HttpWebResponse)request.GetResponse())
                        {
                            using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                            {
                                DataSet dsResult = new DataSet();
                                dsResult.ReadXml(reader);
                                DataTable dtCoordinates = new DataTable();
                                dtCoordinates.Columns.AddRange(new DataColumn[4] { new DataColumn("Id", typeof(int)),
                        new DataColumn("Address", typeof(string)),
                        new DataColumn("Latitude",typeof(string)),
                        new DataColumn("Longitude",typeof(string)) });
                                foreach (DataRow row in dsResult.Tables["result"].Rows)
                                {
                                    string geometry_id = dsResult.Tables["geometry"].Select("result_id = " + row["result_id"].ToString())[0]["geometry_id"].ToString();
                                    DataRow location = dsResult.Tables["location"].Select("geometry_id = " + geometry_id)[0];
                                    dtCoordinates.Rows.Add(row["result_id"], row["formatted_address"], location["lat"], location["lng"]);
                                    lattitute = location["lat"].ToString();
                                    longitude = location["lng"].ToString();
                                }

                                if (dtCoordinates.Rows.Count > 0 && dtCoordinates != null)
                                {
                                    if (CustomerId != "")
                                    {
                                        bool result = customerMaster1DataAccess.UpdateLatLong(CustomerId, lattitute, longitude);
                                        if (result == false)
                                        {
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                string ids = CustName;
                string values = ids.Substring(0, ids.Length - 5);
                if (values != "")
                {
                    //uscMsgBox1.AddMessage("Lattitude and Longitude has been set below mentioned Customers  : " + values + " ", uscMsgBox.enmMessageType.Info);
                    uscMsgBox1.AddMessage("Lattitude and Longitude has been updated successfully.", uscMsgBox.enmMessageType.Success);
                }
            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found to set Lattitude and Longitude!!!", uscMsgBox.enmMessageType.Info);
            }

        }

        protected void btnDownloadExcel_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
           int DealerID= Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
            string strQuery = "Proc_CustomerExcel";
            SqlParameter[] spname = new SqlParameter[1];
            spname[0] = new SqlParameter("@DealerID", DealerID);
            ds = DBConnection.ExecuteDataSetSPDB(strQuery, spname);
            DownloadToExcel(ds, "CustomerMaster");
        }

        static String ISO_Date()
        {
            return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
        }

        private void DownloadToExcel(DataSet ds, string Worksheet)
        {
            if (Common.IsValidDataSet(ds))
            {
                var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + "CustomerMaster" + "_" + ISO_Date() + ".xlsx");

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
        //protected void lnkButton_Click(object sender, EventArgs e)
        //{
        //    Response.Redirect("ContactPerson.aspx?FromOtherPage=" + "true");
        //}
    }
}