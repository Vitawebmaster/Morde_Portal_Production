using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DataAccess;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;

namespace CEMS.WebView.UserControls
{
    public partial class ctrlMyMenu : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                int RoleId = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["RoleID"]);
                FillGrid(RoleId);
            }
        }

        private void BindChild(DataSet dsChild)
        {
            var parentId = 0;
            //loop parent Repeater
            foreach (RepeaterItem item in rptrMyMenu.Items)
            {
               
                //find child repeater
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                    var ctrlParentId = (HiddenField)item.FindControl("hdnParentId");
                    parentId = Convert.ToInt32(ctrlParentId.Value.Trim());
                    
                    var dv = dsChild.Tables[1].DefaultView;
                    dv.RowFilter = "ParentId=" + parentId.ToString();
                    var dt = dv.ToTable();
                    var child = (Repeater)item.FindControl("childRepeater");                                                      
                    child.DataSource = dt;
                    child.DataBind();
                }
            }
        }

        private void FillGrid(int RoleId)
        {
            WebForm1DataAccess webForm1DataAccess = new WebForm1DataAccess();
            DataSet ds = webForm1DataAccess.GetRoles(RoleId);
            rptrMyMenu.DataSource = ds.Tables[0];
            rptrMyMenu.DataBind();
            BindChild(ds);
        }
    }
}