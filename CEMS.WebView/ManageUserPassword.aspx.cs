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
using System.Web.UI.WebControls;
using CEMS.DataAccess;

namespace CEMS.WebView
{
    public partial class ManageUserPassword : System.Web.UI.Page
    {
        LoginDataAccess LDA = new LoginDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!Page.IsPostBack)
            {
                // if (txtNewPassword.focused) lblshow.Show("Your message.", "title of ur message box");
                
            }

            }
        

        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNewPassword.Text == txtConfirmPassword.Text)
                {
                    DateTime PasswordResetedOn = DateTime.Now;
                    bool result = LDA.ResetPassword(txtEmailID.Text, txtSecurityCode.Text, txtNewPassword.Text, PasswordResetedOn);
                    if (result == true)
                    {

                        Response.Redirect("NewLogin.aspx");
                        ClearFields();
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Securtity Code Expired')", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Your password does not match with confirmation password')", true);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void ClearFields()
        {
            txtEmailID.Text = "";
            txtSecurityCode.Text = "";
            txtNewPassword.Text = "";
            txtConfirmPassword.Text = "";
        }
    }
}