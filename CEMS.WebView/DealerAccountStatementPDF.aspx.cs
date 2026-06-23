using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CEMS.DTO;
using System.IO;
using System.Text;
using System.Data.SqlClient;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using CEMS.DataAccess;

namespace CEMS.WebView
{
    public partial class DealerAccountStatementPDF : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                DataSet ds = (DataSet)Session["abc"];
                //if (Request.QueryString["id"] != null)
                //{
                //    var id = Request.QueryString["id"].ToString();

                //}
            }
        }
        private void GenerateHeader()
        {
           // DataSet ds = new DataSet();

        }
    }
}