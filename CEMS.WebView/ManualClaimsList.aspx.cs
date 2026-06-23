using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class ManualClaimsList : System.Web.UI.Page
    {
        ClaimsDTO claimsDTO = new ClaimsDTO();
        IClaimsPresenter claimsPresenter = (new Resolver()).ResolverClaimsPresenter();
        public static string DealerID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                FillGrid();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Manual Claims";
                DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            }
                 
    }
        private void FillGrid()
        {

            //string ProdNo = txtSearchProd.Text;
            DataSet ds1 = new DataSet();
            try
            {
                //purchaseorderDTO.ProdNo = ProdNo;
                DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                claimsDTO.DealerID = DealerID;
                ds1 = claimsPresenter.GetClaimGrid(claimsDTO);//ProdNo
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    gvClaims.DataSource = ds1;
                    gvClaims.DataBind();
                    gvClaims.UseAccessibleHeader = true;
                    gvClaims.HeaderRow.TableSection = TableRowSection.TableHeader;
                    gvClaims.FooterRow.TableSection = TableRowSection.TableFooter;
                }
                else
                {
                    gvClaims.DataSource = null;
                    gvClaims.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void btnAllClaims_Click(object sender, EventArgs e)
        {
            Response.Redirect("Claims.aspx");
        }
    }
}