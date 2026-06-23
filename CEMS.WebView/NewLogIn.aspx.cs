using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using CEMS.DataAccess;
using System.Web.UI.WebControls;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Drawing;
using System.IO;
using System.Xml;
using System.Collections.Specialized;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class NewLogIn : System.Web.UI.Page
    {
       
        public ILoginPresenter loginPresenter = (new Resolver()).ResolveLogInPresenter();
        LoginDataAccess logindataAccess = new LoginDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            Form.DefaultButton = FindControl("btnLogin").UniqueID;
            if (!Page.IsPostBack)
            {
                uscMsgBox1.MsgBoxAnswered += MessageAnswered;
                CheckCookie();
                imgCaptcha.ImageUrl = "~/CreateCaptcha.aspx?New=1";
                           
            }
        }

        private void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("NewLogIn.aspx");
            }
          
        }

        public string GetMACAddress()
        {
            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
            String sMacAddress = string.Empty;
            foreach (NetworkInterface adapter in nics)
            {
                if (sMacAddress == String.Empty)// only return MAC Address from first card  
                {
                    IPInterfaceProperties properties = adapter.GetIPProperties();
                    sMacAddress = adapter.GetPhysicalAddress().ToString();
                }
            }
            return sMacAddress;


        }
        

        private void CheckCookie()
        {
            if (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"]] != null && (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"] != null && (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"] != null)))
            {
                Response.Redirect("LandingPage1.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string Country = hdnfCountryCode.Value;
            string IP = hdnfIP.Value;
            string City = hdnfCity.Value;

            int differenceInDays = 0;

            imgCaptcha.ImageUrl = "~/CreateCaptcha.aspx?New=0";
            lblMessage.Text = "";
            
            //if ("India" == Country)
            //{
            if (Session["CaptchaCode"] != null && txtCaptcha.Text == Session["CaptchaCode"].ToString())
                {
                    lblMessage.Text = "";
                    DateTime todaydate = DateTime.Now;
                    //  DateTime weekdate = DateTime.Now;
                    LoginDTO loginDTO = new LoginDTO();
                    loginDTO.UserName = txtEmailID.Text;
                    loginDTO.Password = txtPassword.Text;
                    DataSet ds = logindataAccess.GetAdminMAC();
                    DataSet dsLogin = loginPresenter.GetUserLogin(loginDTO);
                    if (Common.IsValidDataSet(dsLogin))
                    {
                        HttpCookie UserLoginCookie = new HttpCookie(ConfigurationManager.AppSettings["UserLoginCookieName"]);
                        UserLoginCookie.Values.Add("UserID", dsLogin.Tables[0].Rows[0]["UserID"].ToString());
                        UserLoginCookie.Values.Add("Name", dsLogin.Tables[0].Rows[0]["Name"].ToString());
                        UserLoginCookie.Values.Add("RoleID", dsLogin.Tables[0].Rows[0]["RoleID"].ToString());
                        UserLoginCookie.Values.Add("DealerID", dsLogin.Tables[0].Rows[0]["DealerID"].ToString());
                        UserLoginCookie.Values.Add("DealerCity", dsLogin.Tables[0].Rows[0]["DealerCity"].ToString());
                        UserLoginCookie.Values.Add("PriceGroup", dsLogin.Tables[0].Rows[0]["PriceGroup"].ToString());
                        UserLoginCookie.Values.Add("DealerStateID", dsLogin.Tables[0].Rows[0]["RegionStateId"].ToString());
                        UserLoginCookie.Values.Add("RoleName", dsLogin.Tables[0].Rows[0]["RoleName"].ToString());
                        UserLoginCookie.Values.Add("ParentMenuId", "0");
                        UserLoginCookie.Values.Add("Designation", dsLogin.Tables[0].Rows[0]["DesignationID"].ToString());
                     
                        Session["UserID"] = dsLogin.Tables[0].Rows[0]["UserID"].ToString();
                        loginDTO.id =Convert.ToInt32( Session["UserID"]);
                        Session["UserName"] = dsLogin.Tables[0].Rows[0]["Name"].ToString();
                      
                        loginDTO.IPAddress = IP;
                        loginDTO.City = City;
                        loginDTO.Country = Country;
                        loginDTO.logintime = DateTime.Now;


                        //DateTime dt1 = Convert.ToDateTime(dsLogin.Tables[0].Rows[0]["PasswordResetedOn"].ToString());
                        //TimeSpan ts = todaydate - dt1;
                        //differenceInDays = ts.Days;


                       
                        //if (differenceInDays > 60)
                        //    {
                        //        lblMessage.ForeColor = System.Drawing.Color.Red;
                        //        lblMessage.Text = "Please change your password";

                        //    }
                        //    else
                        //    {
                                if (ChkRememberMe.Checked)
                                {
                                    UserLoginCookie.Expires = DateTime.Now.AddYears(1);
                                }
                                Response.AppendCookie(UserLoginCookie);
                                DataSet dsinsertlog = logindataAccess.insertMaclog(loginDTO);
                                Response.Redirect("LandingPage1.aspx");
                           // }
                                                  
                            
                    }

                    else
                    {
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Text = "You Enter Invalid Credentials";
                    }

                }
                else
                {
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "You Enter wrong Captcha!!";
                    imgCaptcha.ImageUrl = "~/CreateCaptcha.aspx?New=1";
                }
            //}
            //else
            //{
            //    lblMessage.ForeColor = Color.Red;
            //    lblMessage.Text = "Out Of India";
            //}

        }

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            imgCaptcha.ImageUrl = "~/CreateCaptcha.aspx?New=1";
        }
       

        protected void lbForgorPassword_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            LoginDTO loginDTO = new LoginDTO();
            loginDTO.UserName = txtEmail.Text;
            loginDTO.MobileNumber = txtMobileNumber.Text;
            ds = logindataAccess.CheckUser(loginDTO);
            if (Common.IsValidDataSet(ds))
            {
                Random generator = new Random();
                string UserCode = generator.Next(0, 1000000).ToString("D6");

                int result = logindataAccess.UpdateUserCode(loginDTO, UserCode);
                if (result == 1)
                {
                    SendEmailUsingGmail(loginDTO.UserName, UserCode);
                    uscMsgBox1.AddMessage1("Password Reset code has been shared with your registored email id..Please reset your password", uscMsgBox.enmMessageType.Success, true, "");
                }
               
            }
          

        }

        private void SendEmailUsingGmail(string userName, string userCode)
        {
            try
            {
                string urlPath = Common.GetBaseURL() + "/ManageUserPassword.aspx";
                StringBuilder str = new StringBuilder();
                str.Append("<html>");
                str.Append("<div>");
                str.Append("<br><br> Hello " + userName + "  Please Click On Below Link to Reset your password </br></br>");
                str.Append("<br><br>URL :" + urlPath + "</br></br> ");
                //str.Append("<br><br>URL : http://dev4.copia21.com/ManageUserPassword.aspx</br></br> ");
                str.Append("<br><br>Email ID " + userName + "</br></br>");
                str.Append("<br><br>Password Reset Code: " + userCode + "</br></br>");

                str.Append("</div>");
                str.Append("<html>");
                SmtpClient smtp = new SmtpClient();

                smtp.Credentials = new NetworkCredential("cds@morde.in", "Mfpl@1234");
                smtp.Port = 25;
                smtp.Host = "smtpauth.morde.in";
                smtp.EnableSsl = false;
                MailMessage message = new MailMessage();
                message.IsBodyHtml = true;

                message.From = new MailAddress("cds@morde.in");
                message.To.Add(userName);
                message.Subject = "Customer Credential";
                message.Body = str.ToString();

                smtp.Send(message);

            }
            catch (Exception ex)
            {

            }
        }

        [WebMethod]
        public static bool DoLogin(string userName, string password)
        {
            ILoginPresenter loginPresenter = (new Resolver()).ResolveLogInPresenter();
            LoginDTO loginDTO = new LoginDTO();
            loginDTO.UserName = userName;
            loginDTO.Password = password;
            DataSet dsLogin = loginPresenter.GetUserLogin(loginDTO);
            if (Common.IsValidDataSet(dsLogin))
            {
                HttpCookie UserLoginCookie = new HttpCookie(ConfigurationManager.AppSettings["UserLoginCookieName"]);
                UserLoginCookie.Values.Add("UserID", dsLogin.Tables[0].Rows[0]["UserID"].ToString());
                UserLoginCookie.Values.Add("Name", dsLogin.Tables[0].Rows[0]["Name"].ToString());
                UserLoginCookie.Values.Add("RoleID", dsLogin.Tables[0].Rows[0]["RoleID"].ToString());
                HttpContext.Current.Response.AppendCookie(UserLoginCookie);
                HttpContext.Current.Session["IsAuthenticated"] = true;
                return true;
            }

            return false;
        }
        
    }
}