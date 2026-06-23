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
using System.Configuration;
using System.Data.SqlClient;
using CEMS.WebView.ExtensionMethod;
namespace CEMS.WebView
{
    public partial class SampleRequestListaspx : System.Web.UI.Page
    {
        SampleRequestDTO samplerequestdto = new SampleRequestDTO();
        ISampleRequestPresenter samplerequestPresenter = (new Resolver()).ResolverSampleRequestPresenter();
        protected void Page_Load(object sender, EventArgs e)
        {
            fillSample();

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Sample Request List";
        }
        private void fillSample()
        {
            //var dealerId = CookieInformationExtesionMethod.GetCookieInfo().DealerId;
            string Dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            int UserId=0;
            string userid = "";
            string DID = "";
            try
            {
                UserId = CookieInformationExtesionMethod.GetCookieInfo().UserId;
                DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];

            }
            catch
            {
            }

            DataSet ds = new DataSet();

            try
            {
                if (DID == "1")
                {
                    userid = "";
                }
                else
                {
                    userid = UserId.ToString();
                }
                samplerequestdto.UserID = userid.ToString();
                samplerequestdto.DealerID = Dealerid;
                samplerequestdto.Designation = DID;
                ds = samplerequestPresenter.getSampleStockDisposeDispay(samplerequestdto);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvSampleSD.DataSource = ds.Tables[0];
                    gvSampleSD.DataBind();
                    gvSampleSD.UseAccessibleHeader = true;
                    gvSampleSD.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvSampleSD.DataSource = null;
                    gvSampleSD.DataBind();
                }

                ds = null;

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

     
        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("SampleRequest.aspx");
        }

        protected void gvSampleSD_RowCommand1(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmdView")
            {

                int RowIndex = Convert.ToInt32(e.CommandArgument);


                Label lblSampleRequestID = (Label)gvSampleSD.Rows[RowIndex].FindControl("lblSampleRequestID");
                try
                {
                    Response.Redirect("SampleRequest.aspx?SampleReqID=" + lblSampleRequestID.Text + "&CommandType=View");
                }

                catch
                {
                    throw;
                }

            }
        }
    }
}