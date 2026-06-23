using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using SampleChat.Chat.Data;
using CEMS.Utility.DataAccessUtility;
using CEMS.DataAccess;

namespace SampleChat
{
    public partial class _Default : System.Web.UI.Page
    {
        MasterDataAccess masterDataAccess = new MasterDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                FillOnlineUsers();
                FillStatus();
                GetCussrentStatus(UID);
            }
        }

        private void GetCussrentStatus(string uid)
        {
            DataSet ds = new DataSet();
            ds = masterDataAccess.GetCussrentStatus(uid);
            if(ds.Tables[0].Rows.Count > 0 && ds != null)
            {
                string id = ds.Tables[0].Rows[0]["ChatStatusId"].ToString();
                DDlstatus.SelectedValue = id;
            }
        }

        //private void FillGrid()
        //{
        //    DataSet ds1 = new DataSet();
        //    try
        //    {
        //        ds1 = masterDataAccess.GetOnlineUsers();

        //        if (Common.IsValidDataSet(ds1))
        //        {
        //            gvOnlineusers.DataSource = ds1;
        //            gvOnlineusers.DataBind();
        //            gvOnlineusers.UseAccessibleHeader = true;
        //            gvOnlineusers.HeaderRow.TableSection = TableRowSection.TableHeader;
        //        }
        //        else
        //        {
        //            gvOnlineusers.DataSource = null;
        //            gvOnlineusers.DataBind();
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //}

        private void FillOnlineUsers()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DataSet ds = masterDataAccess.GetOnlineUsers(UID);
            if (Common.IsValidDataSet(ds))
            {
                try
                {
                    childRepeater.DataSource = ds;
                    childRepeater.DataBind();

                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                childRepeater.DataSource = null;
                childRepeater.DataBind();
            }
        }

        protected void hyperlink1_Click(object sender, EventArgs e)
        {

        }

        protected void childRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            String ParticipantID = e.CommandArgument.ToString();
            DataSet ds = masterDataAccess.CreateRoomForChat(UID, ParticipantID);

        
            if (ds.Tables[0].Rows.Count > 0 && ds !=null)
            {
                string roomid = ds.Tables[0].Rows[0]["roomid"].ToString();
                Response.Redirect("ChatTest.aspx?roomid=" + roomid);
            }
                
        }

        private void FillStatus()
        {

            DataSet ds = new DataSet();
            ds = masterDataAccess.FillStatus();

            if(ds.Tables[0].Rows.Count > 0 && ds != null)
            {
                DDlstatus.DataSource = ds.Tables[0];
                DDlstatus.DataTextField = "status";
                DDlstatus.DataValueField = "id";
                DDlstatus.DataBind();
            }
           
          
        }

        protected void DDlstatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            int ds = 0;
            ds = masterDataAccess.Updatestatus(UID,DDlstatus.SelectedValue.ToString());
          
        }
    }
}
