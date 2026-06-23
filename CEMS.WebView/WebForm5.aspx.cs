using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;
using System.Data;
using DataAccess;
using System.Web.Services;
using CEMS.WebView.Model;

namespace CEMS.WebView
{
    public partial class WebForm5 : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //hdnname.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                //double lat = Convert.ToDouble(hdnlat.Value);
                //double lng = Convert.ToDouble(hdnlng.Value);
                //getuserdata(lat, lng);
                //  this.BindDummyItem();
                //getuserdata(lat, lng);           

            }
        }
        //private void BindDummyItem()
        //{
        //    DataTable dummy = new DataTable();
        //    dummy.Columns.Add("CustomerName");
        //    //dummy.Columns.Add("ContactName");
        //    //dummy.Columns.Add("Country");
        //    //dummy.Columns.Add("City");
        //    //dummy.Columns.Add("PostalCode");
        //    //dummy.Columns.Add("Phone");
        //    //dummy.Columns.Add("Fax");
        //    dummy.Rows.Add();
        //    rptCustomers.DataSource = dummy;
        //    rptCustomers.DataBind();
        //}

        [WebMethod]


        public static List<NearestCustomerLatLongViewModel> FindNearestCustomer(double lattitude, double longitude)
        {

            getlanlngDataAccess Getlanlng = new getlanlngDataAccess();
            DataSet ds = Getlanlng.Getlaglngdetails(lattitude, longitude);

            List<NearestCustomerLatLongViewModel> list = new List<NearestCustomerLatLongViewModel>();
            string Locations = "";
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow r in ds.Tables[0].Rows)
                {
                    string latitude = r["Latitude"].ToString().Trim();
                    string Longitude = r["Longitude"].ToString().Trim();
                    string CustomerName = r["CustomerName"].ToString().Trim();
                    string Address1 = r["Address1"].ToString().Trim();
                    string City = r["City"].ToString().ToString().Trim();
                    list.Add(new NearestCustomerLatLongViewModel(Convert.ToDouble(r["Latitude"].ToString().Trim()), Convert.ToDouble(r["Longitude"].ToString().Trim()), (r["CustomerName"].ToString()), (r["Address1"].ToString()), (r["City"].ToString())));

                    Locations += Environment.NewLine + " map.addOverlay(new GMarker(new GLatLng(" + latitude + "," + Longitude + ")));";


                }
            }
            else
            {

            }
            return list;
        }

        protected void btnlatlng_Click(object sender, EventArgs e)
        {
            double lat = Convert.ToDouble(hdnlat.Value);
            double lng = Convert.ToDouble(hdnlng.Value);
            getuserdata(lat, lng);
        }

        private void getuserdata(double lat, double lng)
        {
            getlanlngDataAccess Getlanlng = new getlanlngDataAccess();
            DataSet ds = Getlanlng.showcustinfo(lat, lng);
            grvshowdata.RowStyle.VerticalAlign = VerticalAlign.Middle;
            grvshowdata.DataSource = ds;
            grvshowdata.DataBind();

            //  throw new NotImplementedException();

            //for(int i=0;i<ds.Tables[0].Rows.Count;i++)
            //{
            //    lblmsg.Visible = false;
            //    lblmsg.Text = "";
            //    System.Web.UI.HtmlControls.HtmlGenericControl dynDiv =
            // new System.Web.UI.HtmlControls.HtmlGenericControl("DIV");
            //dynDiv.ID = "dynDivCode";
            //dynDiv.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#b3d1ff");
            //    dynDiv.Style.Add(HtmlTextWriterStyle.BorderColor , "Red");
            //    dynDiv.Style.Add(HtmlTextWriterStyle.Height, "80px");
            //dynDiv.Style.Add(HtmlTextWriterStyle.Width, "400px");
            //    dynDiv.InnerHtml = ds.Tables[0].Rows[i]["CustomerName"].ToString()+ Environment.NewLine + ds.Tables[0].Rows[i]["Address1"].ToString()+ Environment.NewLine + ds.Tables[0].Rows[i]["Address2"].ToString()+ Environment.NewLine + ds.Tables[0].Rows[i]["Distance"].ToString();
            ////dynDiv.InnerHtml = ds.Tables[0].Rows[i]["Address1"].ToString();
            ////dynDiv.InnerHtml = ds.Tables[0].Rows[i]["Address2"].ToString();
            ////dynDiv.InnerHtml = ds.Tables[0].Rows[i]["Distance"].ToString(); 
            //    this.Controls.Add(dynDiv);
            //    //dynDiv.Style.Add(HtmlTextWriterStyle.BackgroundColor, "white");             
            //    //dynDiv.Style.Add(HtmlTextWriterStyle.Height, "10px");
            //    //dynDiv.Style.Add(HtmlTextWriterStyle.Width, "400px");

            //}

        }

        protected void grvshowdata_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = grvshowdata.SelectedRow;
            string varlat = row.Cells[2].Text;
            string varlong = row.Cells[3].Text;
            Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "info(i)(" + varlat + "," + varlong + ")", true);
        }
    }


}