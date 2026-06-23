using CEMS.DataAccess;
using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class SampleRequest_ViewDistribution_HQ : System.Web.UI.Page
    {
        SampleRequestForSalesEmployeeDataAccess srds = new SampleRequestForSalesEmployeeDataAccess();
        SampleRequestForSalesEmployeeDTO srdto = new SampleRequestForSalesEmployeeDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                GetGrid1();
            }
        }

        private void GetGrid1()
        {
           
            DataSet ds = new DataSet();
            
            ds = srds.FillGridViewDistribution();
            
            try
            {
                if (ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0)
                {
                    gvViewDistribution_HQ.DataSource = ds.Tables[2];
                    gvViewDistribution_HQ.DataBind();
                    gvViewDistribution_HQ.UseAccessibleHeader = true;
                    gvViewDistribution_HQ.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvViewDistribution_HQ.DataSource = null;
                    gvViewDistribution_HQ.DataBind();
                }
            }
            catch
            {

            }

        }

        protected void btnback_Click(object sender, EventArgs e)
        {
            Response.Redirect("SampleRequestForSalesEmployeeApprovalList.aspx");
        }
    }
}