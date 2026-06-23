<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="WeekWiseSplit.aspx.cs" Inherits="CEMS.WebView.WeekWiseSplit" %>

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
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>

    <div class="wrapper">
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <div class="panel-body">

                        <div class="row">
                            <div class="col-md-4">
                                <div class="form-group">
                                    <strong>
                                        <asp:Label ID="lblTemplateName" runat="server" Text="Template Name"></asp:Label>
                                    </strong>
                                    <asp:DropDownList ID="ddlTemplateName" runat="server" CssClass="form-control" Enabled="false"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-md-4">
                                <div class="form-group">
                                    <strong>
                                        <asp:Label ID="lblMonthName" runat="server" Text="Month Name"></asp:Label>
                                    </strong>
                                    <asp:DropDownList ID="ddlMonthName" CssClass="form-control" runat="server" Enabled="false"></asp:DropDownList>
                                </div>
                            </div>

                        </div>

                        <div class="row">
                            <div class="col-md-4">
                                <div class="form-group">
                                    <%-- <asp:TextBox runat="server" ID="txtId" Text="0" Visible="false" />--%>
                                    <strong>
                                        <asp:Label ID="lblProductName" runat="server" Text="Product Name"></asp:Label>
                                    </strong>
                                    <asp:DropDownList ID="ddlProductName" runat="server" CssClass="form-control" Enabled="false"></asp:DropDownList>

                                </div>
                            </div>

                            <div class="col-md-4">
                                <div class="form-group">

                                    <strong>
                                        <asp:Label ID="lblQuantity" runat="server" Text="Quantity"></asp:Label>
                                    </strong>
                                    <asp:DropDownList ID="ddlQuantity" runat="server" CssClass="form-control" Enabled="false"></asp:DropDownList>

                                </div>
                            </div>
                        </div>

                        <br />

                        <div class="adv-table">
                            <asp:Repeater runat="server" ID="rptWeekwise" OnItemDataBound="rptWeekwise_ItemDataBound" OnItemCommand="rptWeekwise_ItemCommand" >
                                <HeaderTemplate>

                                    <table class="table table-bordered table-striped" id="Table1" cellspacing="0" rules="all" border="1" style="border-collapse: collapse;">
                                        <thead>
                                            <th class="text-center">
                                                <strong>
                                                    <asp:Label ID="lblW1" runat="server" />

                                                </strong></th>
                                            <th class="text-center">
                                                <strong>
                                                    <asp:Label ID="lblW2" runat="server" />

                                                </strong></th>

                                            <th class="text-center">
                                                <strong>
                                                    <asp:Label ID="lblW3" runat="server" />

                                                </strong></th>


                                            <th class="text-center">
                                                <strong>
                                                    <asp:Label ID="lblW4" runat="server" />

                                                </strong></th>

                                            <th class="text-center">
                                                <strong>
                                                    <asp:Label ID="lblW5" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WeekNo") %>' />
                                                </strong></th>

                                            <th class="text-center">
                                                <strong>
                                                    <label>Edit</label>
                                                </strong>
                                            </th>
                                        </thead>
                                </HeaderTemplate>


                                <ItemTemplate>
                                    <tbody>
                                        <tr>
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
                                            <td>
                                                <asp:LinkButton CommandName="Edit" runat="server" ID="lnkEdit" Text="Edit" /></td>

                                        </tr>
                                    </tbody>
                                </ItemTemplate>
                                <FooterTemplate>
                                    </table>
                                </FooterTemplate>
                            </asp:Repeater>

                            <div class="col-md-2">
                                <div class="form-group">
                                    <br />
                                    <asp:Button runat="server" CssClass="btn btn-primary" ID="btnSave" Text="Save" OnClick="btnSave_Click" />
                                </div>
                            </div>
                        </div>

                        <%-- <div class="adv-table">
                            <table class="table table-bordered">
                                <tr>
                                    <thead>
                                        <th class="text-center">W1</th>
                                        <th class="text-center">W2</th>
                                        <th class="text-center">W3</th>
                                        <th class="text-center">W4</th>
                                        <th class="text-center">W5</th>
                                    </thead>
                                </tr>
                                <tr>
                                    <td>
                                        <input type="text" class="form-control"></td>
                                    <td>
                                        <input type="text" class="form-control"></td>
                                    <td>
                                        <input type="text" class="form-control"></td>
                                    <td>
                                        <input type="text" class="form-control"></td>
                                    <td>
                                        <input type="text" class="form-control"></td>
                                </tr>

                            </table>
                            <br />

                            <div class="col-md-2">
                                <div class="form-group">
                                    <br />
                                    <asp:Button runat="server" CssClass="btn btn-primary" ID="btnSave" Text="Save" />
                                </div>
                            </div>

                        </div>--%>
                    </div>
                </section>

            </div>
        </div>
    </div>

</asp:Content>
