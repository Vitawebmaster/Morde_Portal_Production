<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CreateSalesTeamForecast.aspx.cs" Inherits="CEMS.WebView.CreateSalesTeamForecast" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .modalBackground {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }

        .modalPopup {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 500px;
            height: 200px;
            
         .header-fixed
        {
            position: fixed;
            top: 0px;
            display: none;
            background-color: white;
        }
    </style>

     


    }
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <asp:HiddenField ID="hfTemplateID" runat="server" />
    <div class="wrapper">
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <div class="panel-body">
                        <div class="row">
                            <div class="col-md-2">
                                <asp:Button runat="server" ID="btnBack" CssClass="btn btn-primary" Text="GoToList" OnClick="btnBack_Click" />

                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:TextBox runat="server" ID="txtId" Text="0" Visible="false" />
                                    <asp:Label ID="lblTemplateName" runat="server" Text="RSF Template Name"></asp:Label>
                                    <asp:DropDownList ID="ddlTemplateName" runat="server" CssClass="form-control error" OnSelectedIndexChanged="ddlTemplateName_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                </div>

                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-2">
                                <div class="form-group">
                                    <label>From Month</label>
                                    <asp:DropDownList ID="ddlFromMonth" CssClass="form-control" runat="server" Enabled="false"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-md-2">
                                <div class="form-group">
                                    <label>From Year</label>
                                    <asp:DropDownList ID="ddlFromYear" CssClass="form-control" runat="server" Enabled="false"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-md-2">
                                <div class="form-group">
                                    <label>To Month</label>
                                    <asp:DropDownList ID="ddlToMonth" runat="server" CssClass="form-control" Enabled="false"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-md-2">
                                <div class="form-group">
                                    <label>To Year</label>
                                    <asp:DropDownList ID="ddlToYear" runat="server" CssClass="form-control" Enabled="false"></asp:DropDownList>
                                </div>
                            </div>

                            <br />
                        </div>

                        <div class="row">
                            <div class="col-md-2">
                                <div class="form-group">
                                    <label>Distributor Name</label>
                                    <asp:DropDownList ID="ddlDistributor" runat="server" CssClass="form-control"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="form-group">
                                    <asp:Label ID="lblStatus" runat="server" Visible="false" Text="Distributor Forecast Status"></asp:Label>
                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-md-2">
                                <div class="form-group">
                                    <br />
                                    <asp:Button runat="server" ID="btnGo" Text="GO" CssClass="btn btn-primary" OnClick="btnGo_Click" />
                                </div>
                            </div>

                            <div class="col-md-2">
                                <div class="form-group">
                                    <br />
                                    <asp:Button runat="server" ID="btnSubmit" Text="Save" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
                                </div>
                            </div>
                        </div>
                        <br />
                        <div style="height: 500px; overflow-y: auto">
                            <asp:Repeater runat="server" ID="rptForecast" OnItemDataBound="rptForecast_ItemDataBound" OnItemCommand="rptForecast_ItemCommand">
                                <HeaderTemplate>
                                    <table class="table table-bordered table-striped" id="header-fixed" cellspacing="0" rules="all" border="1" style="border-collapse: collapse;">
                                        <thead>
                                            <tr>
                                                <th width="10%">Product Name</th>
                                                <th class="text-center" width="10%">Year</th>

                                                <th class="text-center" width="10%">
                                                    <asp:Label ID="lblStartmonth" runat="server"></asp:Label>
                                                    <asp:Label ID="lblStartmonthid" Visible="false" runat="server"></asp:Label>
                                                </th>

                                                <th class="text-center" width="10%">
                                                    <asp:Label runat="server" ID="lblBetweenmonth"></asp:Label>
                                                    <asp:Label runat="server" ID="lblBetweenmonthid" Visible="false"></asp:Label>
                                                </th>

                                                <th class="text-center" width="10%">
                                                    <asp:Label runat="server" ID="lblEndmonth"></asp:Label>
                                                    <asp:Label runat="server" ID="lblEndmonthid" Visible="false"></asp:Label>
                                                </th>
                                                <th class="text-center" width="10%" id="W1">
                                                    <asp:Label runat="server" ID="labelOne" Text="Week One"></asp:Label>
                                                </th>
                                                <th class="text-center" width="10%">
                                                    <asp:Label runat="server" ID="labelTwo" Text="Week Two"></asp:Label>
                                                </th>
                                                <th class="text-center" width="10%">
                                                    <asp:Label runat="server" ID="labelThree" Text="Week Three"></asp:Label>
                                                </th>
                                                <th class="text-center" width="10%">
                                                    <asp:Label runat="server" ID="labelFour" Text="Week Four"></asp:Label>
                                                </th>
                                                <th class="text-center" width="10%">
                                                    <asp:Label runat="server" ID="labelFive" Text="Week Five"></asp:Label>
                                                </th>

                                            </tr>
                                        </thead>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tbody>

                                        <tr>
                                            <td>
                                                <strong>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' /></strong>

                                                <asp:Label ID="lblProductid" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ProductID") %>' />
                                            </td>
                                            <td rowspan="1" class="text-center"><strong>
                                                <asp:Label ID="lblPrevious2Year" runat="server"></asp:Label></strong></td>

                                            <td class="text-center">
                                                <asp:Label ID="lblPrevious2Startmonth" Enabled="false" runat="server" CssClass="form-control"></asp:Label></td>

                                            <td class="text-center">
                                                <asp:Label ID="lblPrevious2Betweenmonth" Enabled="false" runat="server" CssClass="form-control"></asp:Label></td>

                                            <td class="text-center">
                                                <asp:Label ID="lblPrevious2Endmonth" Enabled="false" runat="server" CssClass="form-control"></asp:Label></td>




                                            <%-- <td  class="text-center">
                                                <asp:LinkButton CommandName="Split" runat="server" CommandArgument='<%# Eval("ProductID") %>' ID="lnkSplit" Text="Split" /></td>--%>
                                        </tr>



                                        <tr>
                                            <td></td>
                                            <td rowspan="1" class="text-center"><strong>
                                                <asp:Label ID="lblPrevious1Year" runat="server"></asp:Label></strong></td>

                                            <td class="text-center">
                                                <asp:Label ID="lblPrevious1Startmonth" Enabled="false" runat="server" CssClass="form-control"></asp:Label></td>

                                            <td class="text-center">
                                                <asp:Label ID="lblPrevious1Betweenmonth" Enabled="false" runat="server" CssClass="form-control"></asp:Label></td>

                                            <td class="text-center">
                                                <asp:Label ID="lblPrevious1Endmonth" Enabled="false" runat="server" CssClass="form-control"></asp:Label></td>





                                            <%--     <td></td>--%>
                                        </tr>


                                        <tr>
                                            <%--  <td>
                                                <strong>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' /></strong>

                                                <asp:Label ID="lblProductid" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ProductID") %>' />
                                            </td>--%>
                                            <td></td>
                                            <td class="text-center">
                                                <asp:Label ID="lblFromYear" runat="server"></asp:Label></td>

                                            <td class="text-center">
                                                <asp:TextBox ID="txtStartmonth" runat="server" CssClass="form-control"></asp:TextBox>
                                            </td>

                                            <td class="text-center">
                                                <asp:TextBox ID="txtBetweenmonth" runat="server" CssClass="form-control"></asp:TextBox>
                                            </td>

                                            <td class="text-center">
                                                <asp:TextBox ID="txtEndmonth" runat="server" CssClass="form-control"></asp:TextBox>
                                            </td>

                                            <td>
                                                <asp:TextBox ID="txtWeekonequantity" runat="server" class="form-control"></asp:TextBox>

                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtWeektwoquantity" runat="server" class="form-control"></asp:TextBox>

                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtWeekthreequantity" runat="server" class="form-control"></asp:TextBox>

                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtWeekfourquantity" runat="server" class="form-control"></asp:TextBox>

                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtWeekfivequnatity" runat="server" class="form-control"></asp:TextBox>

                                            </td>

                                            <%-- <td rowspan="3" class="text-center">
                                                <asp:LinkButton CommandName="Split" runat="server" CommandArgument='<%# Eval("ProductID") %>' ID="lnkSplit" Text="Split" /></td>
                                            --%>
                                            <%--        <td></td>--%>
                                        </tr>

                                        <tr>
                                    </tbody>
                                </ItemTemplate>
                                <FooterTemplate>
                                    </table>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>





                    </div>

                </section>
            </div>
        </div>
    </div>
   <Script>
       var tableOffset = $("#table-1").offset().top;
       var $header = $("#table-1 > thead").clone();
       var $fixedHeader = $("#header-fixed").append($header);

       $(window).bind("scroll", function () {
           var offset = $(this).scrollTop();

           if (offset >= tableOffset && $fixedHeader.is(":hidden")) {
               $fixedHeader.show();
           }
           else if (offset < tableOffset) {
               $fixedHeader.hide();
           }
       });

    </Script>
</asp:Content>
