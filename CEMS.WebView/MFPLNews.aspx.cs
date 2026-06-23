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

namespace CEMS.WebView
{
    public partial class MFPLNews : System.Web.UI.Page
    {
        MFPLNewsDto mfplnewsdto = new MFPLNewsDto();
        MFPLNewsDataAccess mfplnewsDataAccess = new MFPLNewsDataAccess();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetData();
                FillGrid();
                FillDropDown();
            }
        }

        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "MFPLNews";
        }

        public void ClearData()
        {
            ddlAssignedTo.SelectedIndex = -1;
            txtTitle.Text = "";
            txtDescription.Text = "";
            txtYoutudeLink.Text = "";

        }
        public void FillDropDown()
        {
            DataSet ds = mfplnewsDataAccess.FillDD();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlAssignedTo.DataSource = ds.Tables[0];
                ddlAssignedTo.DataValueField = "NewsAsssignmentID";
                ddlAssignedTo.DataTextField = "NewsDescription";
                ddlAssignedTo.DataBind();
            }
        }
        public void FillGrid()
        {

            DataSet ds = mfplnewsDataAccess.FillGrid();
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvMFPLNews.DataSource = ds;
                    gvMFPLNews.DataBind();
                    gvMFPLNews.UseAccessibleHeader = true;
                    gvMFPLNews.HeaderRow.TableSection = TableRowSection.TableHeader;

                }
                else
                {
                    gvMFPLNews.DataSource = null;
                    gvMFPLNews.DataBind();
                }
            }
            catch { }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //hfMFPLNewsID.Value = "0";
            string photo = "";
            bool result;
            if (btnSubmit.Text == "Submit")
            {
                if(Session["PhotoName"]!=null)
                {
                     photo = Session["PhotoName"].ToString();
                }
                else
                {
                    photo = "";
                }
                
                hfPhotoName.Value =FileUpload.FileName;
                hfVideoName.Value = FileUpload1.FileName;
                mfplnewsdto.Title = txtTitle.Text;
                mfplnewsdto.Description = txtDescription.Text;
                mfplnewsdto.YoutubeLink = txtYoutudeLink.Text;
                mfplnewsdto.AssignedTo = ddlAssignedTo.SelectedValue;
                mfplnewsdto.Photo = photo;
                mfplnewsdto.Video = hfVideoName.Value.Split(':')[0]; ;
                result = mfplnewsDataAccess.InsertMfplNews(mfplnewsdto);

                if (result == true)
                {
                    uscMsgBox2.AddMessage2("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                     FillGrid();
                    ClearData();
                    hfEdit.Value = "0";
                }
                else
                {
                    uscMsgBox2.AddMessage2("Some Error Occured", uscMsgBox.enmMessageType.Success, true, "");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    FillGrid();
                    ClearData();
                }

            }
            else
            {
                mfplnewsdto.MFPLNewsID = Session["commandArgs1"].ToString();
                mfplnewsdto.Title = txtTitle.Text;
                mfplnewsdto.Description = txtDescription.Text;
                mfplnewsdto.YoutubeLink = txtYoutudeLink.Text;
                mfplnewsdto.AssignedTo = ddlAssignedTo.SelectedValue;
                mfplnewsdto.Video = hfPhotoName.Value.Split(':')[0];
                mfplnewsdto.Photo = hfVideoName.Value.Split(':')[0];
                result = mfplnewsDataAccess.UpdateMfplNews(mfplnewsdto);
                if (result == true)
                {
                    uscMsgBox1.AddMessage1(" Updated Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Updated Successfully!!!')", true);
                    FillGrid();
                    ClearData();
                    hfEdit.Value = "0";
                }
                else
                {
                    uscMsgBox1.AddMessage("Some Error Occured!!!", uscMsgBox.enmMessageType.Error);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    FillGrid();
                    ClearData();
                }
            }
        }

        protected void gvMFPLNews_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
          //  hfEdit.Value = "1";
            switch (e.CommandName)
            {
                case "cmdEdit":

                    string commandArgs1 = e.CommandArgument.ToString();
                    Session["commandArgs1"] = commandArgs1;
                    MFPLNewsEdit(commandArgs1);
                    break;

                case "cmdView":
                    string commandArgs2= e.CommandArgument.ToString();
                    MFPLNewsEdit(commandArgs2);
                    ddlAssignedTo.Enabled = false;
                    txtTitle.Enabled = false;
                    txtDescription.Enabled = false;
                    txtYoutudeLink.Enabled = false;
                    btnPhoto.Enabled= false;
                    btnVideo.Enabled= false;
                    btnSubmit.Visible = false;
                    FileUpload.Visible = false;
                    FileUpload1.Visible = false;
                    break;

                case "cmdDelete":
                  
                    string commandArgs3 = e.CommandArgument.ToString();
                    Session["commandArgs3"] = commandArgs3;
                    MFPLNewsDelete(commandArgs3);
                    break;

            }

        }

        private void MFPLNewsEdit(string MID)
        {

            DataSet ds = mfplnewsDataAccess.GETdatatoedit(MID);

            if(ds != null &&ds.Tables[0].Rows.Count >0 )
            {
                ddlAssignedTo.SelectedValue = ds.Tables[0].Rows[0]["AssignedTo"].ToString();
                txtTitle.Text = ds.Tables[0].Rows[0]["Title"].ToString();
                txtDescription.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                txtYoutudeLink.Text = ds.Tables[0].Rows[0]["YoutubeLink"].ToString();
                hfPhotoName.Value = ds.Tables[0].Rows[0]["Photo"].ToString();
                hfVideoName.Value = ds.Tables[0].Rows[0]["Video"].ToString();
                btnSubmit.Text = "Update";
            }

        }

        private void MFPLNewsDelete(string mid)
        {
            int ds = mfplnewsDataAccess.DeleteNews(mid);
            if (ds > 0)
            {
               
                uscMsgBox3.AddMessage1(" Deleted Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                FillGrid();
            }
            else
                uscMsgBox3.AddMessage("Some Error Occured!!!", uscMsgBox.enmMessageType.Error);
            FillGrid();
           

        }
        protected void btnVideo_Click(object sender, EventArgs e)
        {
            if (FileUpload1.HasFile)
            {
                try
                {
                    using (BinaryReader br = new BinaryReader(FileUpload1.PostedFile.InputStream))
                    {
                        //byte[] bytes = br.ReadBytes((int)FileUpload1.PostedFile.InputStream.Length);
                        hfVideoName.Value = FileUpload1.FileName;
                        string filename = Path.GetFileName(hfVideoName.Value);
                        FileUpload1.SaveAs(Server.MapPath("~/MFPLNewsVideo/") + filename);

                        // Response.Write("file Upload Sucessfully");
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        protected void btnPhoto_Click(object sender, EventArgs e)
        {
            if (FileUpload.HasFile)
            {
                try
                {
                    using (BinaryReader br = new BinaryReader(FileUpload.PostedFile.InputStream))
                    {
                        byte[] bytes = br.ReadBytes((int)FileUpload.PostedFile.InputStream.Length);
                       hfPhotoName.Value = FileUpload.FileName;
                        string FileName = Path.GetFileName(hfPhotoName.Value);
                        FileUpload.SaveAs(Server.MapPath("~/MFPLNewsImages/") + FileName);
                        Session["PhotoName"] = FileName;
                        // response.write("file upload sucessfully");
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
       
       
    }
}
