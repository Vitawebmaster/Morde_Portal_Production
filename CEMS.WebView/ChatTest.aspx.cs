using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

namespace SampleChat
{
	public partial class ChatTest : System.Web.UI.Page
	{
		protected override void OnLoad(EventArgs e)
		{
			SessionWrapper session = new SessionWrapper(Session);
          
            if (Request.QueryString["roomid"]!=null  && Request.QueryString["roomid"].ToString()!="")
            {
                string Id = Request.QueryString["roomid"].ToString();
                hfRoomId.Value = Request.QueryString["roomid"].ToString();
            }

            else
            {
                string userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                string query = @"select top 1 roomid from ChatParticipants where ParticipantId= " + userid + @" Order by roomid desc ";

                SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
                DataSet ds = new DataSet();
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);


                string Id=  ds.Tables[0].Rows[0]["roomid"].ToString();

                hfRoomId.Value = ds.Tables[0].Rows[0]["roomid"].ToString();

                Response.Redirect("chattest.aspx?roomid=" + Id);

            }

            if (session.User == null)
			{
                //session.User = new SampleChat.Chat.SiteUser(Convert.ToInt32(Request["u"]), Request["n"]);
                string userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                string userName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                session.User = new SampleChat.Chat.SiteUser(Convert.ToInt32(userid), userName);
                
            }

			base.OnLoad(e);
		}
	}
}
