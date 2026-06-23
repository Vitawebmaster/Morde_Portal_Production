using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DTO;
using CEMS.DataAccess;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using CEMS.WebView.UserControls;
using System.Web.Services;
using System.Text;


namespace CEMS.WebView
{
    public partial class NewsReader : System.Web.UI.Page
    {
        MFPLNewsDataAccess mfplDataacess = new MFPLNewsDataAccess();
        MFPLNewsDto mfpldto = new MFPLNewsDto();
        protected void Page_Load(object sender, EventArgs e)
        {
           // hypYoutube.NavigateUrl = "http://gmail.com";

            if (!Page.IsPostBack)
            {

                SetData();
                var Mnewsid = Convert.ToInt16(Request.QueryString["ID"]);
                Session["MFPLNewsID"] = Mnewsid;
                if (Mnewsid > 0)
                {
                    SetNewsReader(Mnewsid);

                    txtTitle.Enabled = false;
                    txtDescription.Enabled = false;
                    txtYoutudeLink.Enabled = false;
                    
                }

                string link = txtYoutudeLink.Text;
                this.Form.Target = "_blank";
            }
        }

        private void SetData()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "News";
        }
        private void SetNewsReader(int mnewsid)
        {
            mfpldto.Id = mnewsid.ToString();
            DataSet dsDetails = mfplDataacess.GETNewsRead(mnewsid);
            txtTitle.Text = dsDetails.Tables[0].Rows[0]["Title"].ToString();
            txtDescription.Text = dsDetails.Tables[0].Rows[0]["Description"].ToString();
            txtYoutudeLink.Text = dsDetails.Tables[0].Rows[0]["YoutubeLink"].ToString();
            lblgvPhotoooo.Text = dsDetails.Tables[0].Rows[0]["Photo"].ToString();
            hfVideoName.Value = dsDetails.Tables[0].Rows[0]["Video"].ToString();
            //btnYoutube.Text = txtYoutudeLink.Text;
            
            hypYoutube.NavigateUrl = "https://" + txtYoutudeLink.Text;// "http://gmail.com";


        }

        //private void DeleteNewsReader(string mid)
        // {
        //     int ds = mfplDataacess.DeleteNewsReader(mid);
        //     if (ds > 0)
        //     {

        //        uscMsgBox2.AddMessage1(" Deleted Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
        //         //FillGrid();
        //     }
        //     else
        //        uscMsgBox2.AddMessage("Some Error Occured!!!", uscMsgBox.enmMessageType.Error);
        //     //FillGrid();


        // }
        //  DataSet ds = mfplDataacess.DeleteNewsReader(mnewsid);

        protected void btnHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("MFPLNewsView.aspx");
        }

        //protected void btnYoutube_Click(object sender, EventArgs e)
        //{
        //    string Link = "www.google.co.in";
        //    //Page.ClientScript.RegisterStartupScript(this.GetType(), "OpenWindow", "window.open('"+ Link + "','_blank');", true);
        //    //Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", ""+Link+""));

        //    Response.Redirect("" + Link + "");
        //}

        protected void btnVideo_Click(object sender, EventArgs e)
        {

            //try
            //{
            //    //using (BinaryReader br = new BinaryReader(FileUpload1.PostedFile.InputStream))
            //    //{
            // //       byte[] bytes = br.ReadBytes((int)FileUpload1.PostedFile.InputStream.Length);
            //        hfVideoName.Value = FileUpload1.FileName;
            //        string filename = Path.GetFileName(hfVideoName.Value);
            //        FileUpload1.SaveAs(Server.MapPath("~/MFPLNewsVideo/") + filename);
            //        // Response.Write("file Upload Sucessfully");
            //    //}
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}

        }

        protected void btnPhoto_Click(object sender, EventArgs e)
        {
            try
            {
                imgvPhotoo.ImageUrl = "~/MFPLNewsImages/" + lblgvPhotoooo.Text;
                imgvPhotoo.Visible = true;

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        //protected void btnYoutube_Click(object sender, EventArgs e)
        //{

        //    hypYoutube.NavigateUrl = "http://gmail.com";
        //}
    }
}