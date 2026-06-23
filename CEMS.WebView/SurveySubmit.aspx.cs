using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CEMS.DataAccess;
using CEMS.DTO;
using System.Configuration;
using CEMS.Utility.DataAccessUtility;

namespace CEMS.WebView
{
    public partial class SubmitSurvey : System.Web.UI.Page
    {
        SurveyListDataAccess SLDA = new SurveyListDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                if (Request.QueryString["Id"] != null)
                {
                    SetData(Request.QueryString["Id"].ToString());
                }
            }
        }

        protected void SetData(string SurveyId)
        {
            fillAssigntoddl(SurveyId);
            // fillStateddl();
        }



        private void fillAssigntoddl(string SurveyId)
        {
            DataSet ds = new DataSet();
            ds = SLDA.getSurveyAssignToList(SurveyId, "");
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                ddlAssignTo.DataSource = ds.Tables[0];
                ddlAssignTo.DataValueField = "AssignToId";
                ddlAssignTo.DataTextField = "AssignTo";
                ddlAssignTo.DataBind();
            }
            if (ds != null && ds.Tables[1].Rows.Count > 0)
            {
                ddlState.DataSource = ds.Tables[1];
                ddlState.DataValueField = "StateID";
                ddlState.DataTextField = "State";
                ddlState.DataBind();
            }
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlState.SelectedIndex > 0)
            {
                DataSet ds = new DataSet();
                ds = SLDA.getSurveyCity(ddlState.SelectedValue.ToString());

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    ddlcity.DataSource = ds.Tables[0];
                    ddlcity.DataValueField = "CityCode";
                    ddlcity.DataTextField = "Name";
                    ddlcity.DataBind();
                }
            }
        }

        protected void ddlAssignTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            string AssignTo = "";
            if (ddlAssignTo.SelectedIndex > 0)
            {
                AssignTo = ddlAssignTo.SelectedValue.ToString();
                ds = SLDA.getSurveyAssignToList(Request.QueryString["Id"].ToString(), AssignTo);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    ddlState.DataSource = ds.Tables[0];
                    ddlState.DataValueField = "StateID";
                    ddlState.DataTextField = "State";
                    ddlState.DataBind();
                }
            }
            else
            {

                ds = SLDA.getSurveyAssignToList(Request.QueryString["Id"].ToString(), "");
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    ddlAssignTo.DataSource = ds.Tables[0];
                    ddlAssignTo.DataValueField = "AssignToId";
                    ddlAssignTo.DataTextField = "AssignTo";
                    ddlAssignTo.DataBind();
                }
                if (ds != null && ds.Tables[1].Rows.Count > 0)
                {
                    ddlState.DataSource = ds.Tables[1];
                    ddlState.DataValueField = "StateID";
                    ddlState.DataTextField = "State";
                    ddlState.DataBind();
                }
            }

        }

        protected void btnGetAssginment_Click(object sender, EventArgs e)
        {
            DataSet dsDetails = new DataSet();
            string query = "";
            string wheretext = "";
            DataSet ds = new DataSet();
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            //if (ddlAssignTo.SelectedValue == "2")//Customer
            //{
            // //   ds = SLDA.getUsersCustomer(UID, ddlState.SelectedValue.ToString(),ddlcity.SelectedValue.ToString());

            //    wheretext = @" SE_OR_SSE= " + UID + " or asm= " + UID + " or rsm= " + UID + " or zsm= " + UID + " ";
            //    query = @"select CustomerMaster.CustomerID as id,CustomerMaster.CustomerName  as Name,CustomerMaster.Email, 'Customer' as Type from CustomerMaster 
            //                where CustomerMaster.DealerID in ( select dealerid from dealermaster where " + wheretext + @") ";

            //}
            //if (ddlAssignTo.SelectedValue == "3")//Dealer
            //{
            //    wheretext = @" SE_OR_SSE= " + UID + " or asm= " + UID + " or rsm= " + UID + " or zsm= " + UID + " "; 
            //    query = @"select dealermaster.DealerID as Id,dealermaster.DealerName as Name,dealermaster.Email,'Dealer' as Type from dealermaster 
            //                where " + wheretext ;
            //}
            //if (ddlAssignTo.SelectedValue == "4")//Employee
            //{
            //    query = @" select userid,usermaster.Name ,email,DesignationsMaster.Descripiton type from usermaster
            //                left join DesignationsMaster on DesignationsMaster.DesignationID=usermaster.DesignationID 
            //                where usermaster.DesignationID in 
            //                (
            //                select distinct DesignationID from DesignationsMaster
            //                left join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ParentDesignationID
            //                where ParentDesignationID= " + DID + @" and DesignationID!=" + DID + @"
            //                union
            //                select DesignationID from DesignationsMaster
            //                left join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ChildDesignationID
            //                where ParentDesignationID=" + DID + @" and DesignationID!=" + DID + @")";

            //}
            //if (ddlAssignTo.SelectedValue == "1" )//All
            //{

            //    wheretext = @" SE_OR_SSE= " + UID + " or asm= " + UID + " or rsm= " + UID + " or zsm= " + UID + " ";
            //    query = @"select dealermaster.DealerID as Id,dealermaster.DealerName as Name,dealermaster.Email,'Dealer' as Type from dealermaster 
            //            where " + wheretext +
            //            @"union
            //            select CustomerMaster.CustomerID as id,CustomerMaster.CustomerName  as Name,CustomerMaster.Email, 'Customer' as Type from CustomerMaster 
            //            where CustomerMaster.DealerID in ( select dealerid from dealermaster where " + wheretext + @")
            //            union 
            //            select userid,usermaster.Name ,email,DesignationsMaster.Descripiton type from usermaster
            //            left join DesignationsMaster on DesignationsMaster.DesignationID=usermaster.DesignationID 
            //            where usermaster.DesignationID in 
            //            (
            //            select distinct DesignationID from DesignationsMaster
            //            left join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ParentDesignationID
            //            where ParentDesignationID=" + DID + @" and DesignationID!=" + DID + @"
            //            union
            //            select DesignationID from DesignationsMaster
            //            left join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ChildDesignationID
            //            where ParentDesignationID=" + DID + @" and DesignationID!=" + DID + @")";

            //}

            if (ddlAssignTo.SelectedValue == "2")//Customer
            {
                //   ds = SLDA.getUsersCustomer(UID, ddlState.SelectedValue.ToString(),ddlcity.SelectedValue.ToString());
                if (DID == "1")
                {
                    query = @"select CustomerMaster.CustomerID as Id,CustomerMaster.CustomerName  as Name,CustomerMaster.Email, 'Customer' as Type from CustomerMaster ";
                }
                else
                {
                    wheretext = @" SE_OR_SSE= " + UID + " or asm= " + UID + " or rsm= " + UID + " or zsm= " + UID + " ";
                    query = @"select CustomerMaster.CustomerID as Id,CustomerMaster.CustomerName  as Name,CustomerMaster.Email, 'Customer' as Type from CustomerMaster 
                            where CustomerMaster.DealerID in ( select dealerid from dealermaster where " + wheretext + @") ";
                }

            }
            if (ddlAssignTo.SelectedValue == "3")//Dealer
            {
                if (DID == "1")
                {
                    query = @"select dealermaster.DealerID as Id,dealermaster.DealerName as Name,dealermaster.Email,'Dealer' as Type from dealermaster ";
                }
                else
                {
                    wheretext = @" SE_OR_SSE= " + UID + " or asm= " + UID + " or rsm= " + UID + " or zsm= " + UID + " ";
                    query = @"select dealermaster.DealerID as Id,dealermaster.DealerName as Name,dealermaster.Email,'Dealer' as Type from dealermaster 
                            where " + wheretext;
                }
            }
            if (ddlAssignTo.SelectedValue == "4")//Employee
            {
                if (DID == "1")
                {
                    query = @"   Select Userid as Id, name, email,'Employee' as Type from usermaster where dealerid = 1";
                }
                else
                {
                    query = @" select dealermaster.SE_OR_SSE as Id,usermaster.Name,'' as Email , '' type  from DesignattionHierarchy
                         join dealermaster on dealermaster.asm=DesignattionHierarchy.ParentDesignationID

                         join usermaster on usermaster.UserID=dealermaster.SE_OR_SSE

                        where DesignattionHierarchy.ChildDesignationID in 
                        (
                        select distinct DesignationID from DesignationsMaster
                         join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ParentDesignationID
                        where ParentDesignationID=" + DID + @" and DesignationID!=" + DID + @"
                        union
                        select DesignationID from DesignationsMaster
                         join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ChildDesignationID
                        where ParentDesignationID=" + DID + @" and DesignationID!=" + DID + @")
                        and ParentDesignationID=" + DID + @"
                        union 


                        select dm1.rsm as Id,um1.Name,'' as Email , '' type  from DesignattionHierarchy

                         join dealermaster dm1 on dm1.rsm=DesignattionHierarchy.ParentDesignationID


                         join usermaster um1 on um1.UserID=dm1.rsm

                        where DesignattionHierarchy.ChildDesignationID in 
                        (
                        select distinct DesignationID from DesignationsMaster
                         join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ParentDesignationID
                        where ParentDesignationID=" + DID + @" and DesignationID!=" + DID + @"
                        union
                        select DesignationID from DesignationsMaster
                         join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ChildDesignationID
                        where ParentDesignationID=" + DID + @" and DesignationID!=" + DID + @")
                        and ParentDesignationID=" + DID + @"

                        union 

                        select dm2.ZSM as Id,um2.Name'' as Email , '' type  from DesignattionHierarchy

                         join dealermaster dm2 on dm2.zsm=DesignattionHierarchy.ParentDesignationID

                         join usermaster um2  on um2.UserID=dm2.zsm
                        where DesignattionHierarchy.ChildDesignationID in 
                        (
                        select distinct DesignationID from DesignationsMaster
                         join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ParentDesignationID
                        where ParentDesignationID=" + DID + @" and DesignationID!=" + DID + @"
                        union
                        select DesignationID from DesignationsMaster
                         join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ChildDesignationID
                        where ParentDesignationID=" + DID + @" and DesignationID!=" + DID + @")
                        and ParentDesignationID=" + DID + @"



                        ";

                }

            }
            if (ddlAssignTo.SelectedValue == "1")//All
            {
                wheretext = @" SE_OR_SSE= " + UID + " or asm= " + UID + " or rsm= " + UID + " or zsm= " + UID + " ";
                if (DID == "1")
                {
                    query = @"select dealermaster.DealerID as Id,dealermaster.DealerName as Name,dealermaster.Email,'Dealer' as Type from dealermaster 
                              union
                              select CustomerMaster.CustomerID as Id,CustomerMaster.CustomerName  as Name,CustomerMaster.Email, 'Customer' as Type from CustomerMaster 
                              union 
                              Select Userid as Id,name,email,'Employee' as Type from usermaster where dealerid = 1 ";
                }
                else
                {
                    query = @"select dealermaster.DealerID as Id,dealermaster.DealerName as Name,dealermaster.Email,'Dealer' as Type from dealermaster 
                             where " + wheretext +
                            @"union
                             select CustomerMaster.CustomerID as Id,CustomerMaster.CustomerName  as Name,CustomerMaster.Email, 'Customer' as Type from CustomerMaster 
                             where CustomerMaster.DealerID in ( select dealerid from dealermaster where " + wheretext + @")
                             union 
                             select dealermaster.SE_OR_SSE as Id,usermaster.Name, '' as Email , '' type from DesignattionHierarchy
                             join dealermaster on dealermaster.asm=DesignattionHierarchy.ParentDesignationID
                             join usermaster on usermaster.UserID=dealermaster.SE_OR_SSE
                             where DesignattionHierarchy.ChildDesignationID in 
                            (
                             select distinct DesignationID from DesignationsMaster
                             join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ParentDesignationID
                             where ParentDesignationID=" + DID + @" and DesignationID!=" + DID + @"
                             union
                             select DesignationID from DesignationsMaster
                             join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ChildDesignationID
                             where ParentDesignationID=" + DID + @" and DesignationID!=" + DID + @")
                             and ParentDesignationID=" + DID + @"
                             union 
                             select dm1.rsm as Id,um1.Name,'' as Email , '' type  from DesignattionHierarchy

                 join dealermaster dm1 on dm1.rsm=DesignattionHierarchy.ParentDesignationID


                 join usermaster um1 on um1.UserID=dm1.rsm

                where DesignattionHierarchy.ChildDesignationID in 
                (
                select distinct DesignationID from DesignationsMaster
                 join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ParentDesignationID
                where ParentDesignationID=" + DID + @" and DesignationID!=" + DID + @"
                union
                select DesignationID from DesignationsMaster
                 join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ChildDesignationID
                where ParentDesignationID=" + DID + @" and DesignationID!=" + DID + @")
                and ParentDesignationID=" + DID + @"

                union 

                select dm2.ZSM as Id,um2.Name,'' as Email , '' type  from DesignattionHierarchy

                 join dealermaster dm2 on dm2.zsm=DesignattionHierarchy.ParentDesignationID

                 join usermaster um2  on um2.UserID=dm2.zsm
                where DesignattionHierarchy.ChildDesignationID in 
                (
                select distinct DesignationID from DesignationsMaster
                 join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ParentDesignationID
                where ParentDesignationID=" + DID + @" and DesignationID!=" + DID + @"
                union
                select DesignationID from DesignationsMaster
                 join DesignattionHierarchy on DesignationsMaster.DesignationID=DesignattionHierarchy.ChildDesignationID
                where ParentDesignationID=" + DID + @" and DesignationID!=" + DID + @")
                and ParentDesignationID=" + DID + @"
                ";

                }


            }
            if (ddlAssignTo.SelectedValue == "0")
            {
                gvAssinmentDetails.DataSource = null;
                gvAssinmentDetails.DataBind();
            }
            else
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, query);


                if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
                {
                    gvAssinmentDetails.DataSource = dsDetails;
                    gvAssinmentDetails.DataBind();
                    gvAssinmentDetails.UseAccessibleHeader = true;
                    gvAssinmentDetails.HeaderRow.TableSection = TableRowSection.TableHeader;
                }

                else
                {

                    gvAssinmentDetails.DataSource = null;
                    gvAssinmentDetails.DataBind();
                }
            }

        }

        protected void lnkbtnSubmit_Click(object sender, EventArgs e)
        {
            //Common.GetBaseURL() +
            LinkButton ctrl = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            Label lblID = (Label)grdvw.FindControl("lblUserId");
            string Url = "http://119.81.68.40:81/takesurvey/index.html#/takesurvey?id=" + Request.QueryString["Id"].ToString() + "&&userid=" + lblID.Text + "&assignedto=" + ddlAssignTo.SelectedValue.ToString();
           // string Url = "http://119.81.68.40:82/takesurvey/index.html#/takesurvey?id=" + Request.QueryString["Id"].ToString() + "&&userid=" + lblID.Text + "&assignedto=" + ddlAssignTo.SelectedValue.ToString();
            Response.Redirect(Url);

            //ScriptManager.RegisterStartupScript("<script>window.location = 'http://www.example.com';</script>");
            // ScriptManager.RegisterStartupScript(this, this.GetType(), "", "<script>window.location.href = '" + Url+"';</script>", true);
        }
    }
}