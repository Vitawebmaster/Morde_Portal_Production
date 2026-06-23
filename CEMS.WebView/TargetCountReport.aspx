<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="TargetCountReport.aspx.cs" Inherits="CEMS.WebView.TargetCountReport" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }

        .completionList {
            border: solid 1px Gray;
            margin: 0px;
            padding: 3px;
            height: 200px;
            overflow: auto;
            background-color: #FFFFFF;
        }

        .listItem {
            color: #191919;
        }

        .itemHighlighted {
            background-color: #ADD6FF;
        }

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
    <div class="wrapper">
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <asp:ScriptManager ID="ScriptManager1" runat="server" />

                    <div align="center">
                        <header class="panel-heading">
                            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                        </header>
                    </div>
                    <asp:UpdatePanel ID="upBL" runat="server">
                        <ContentTemplate>
                            <div class="panel-body">

                                <div class="row">
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <asp:Label ID="lblTemplateName" runat="server" Text="Target Name"></asp:Label>
                                            <asp:DropDownList ID="ddlTargetName" runat="server" CssClass="form-control"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ErrorMessage="**" ControlToValidate="ddlTargetName" runat="server" ValidationGroup="vgSubmit" />
                                        </div>
                                    </div>

                                    <div class="col-md-2" id="asm" runat="server">
                                        <div class="form-group">
                                            <asp:Label ID="lblASMName" runat="server" Text="ASM Name"></asp:Label>
                                            <asp:DropDownList ID="ddlASMName" runat="server" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-2" id="Distributor" runat="server">
                                        <div class="form-group">
                                            <asp:Label ID="lblDistributor" runat="server" Text="Distributor Name"></asp:Label>
                                            <asp:DropDownList ID="ddlDistributor" runat="server" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <br />
                                            <asp:Button ID="btnSubmit" CssClass="btn btn-primary" ValidationGroup="vgSubmit" runat="server" Text="View" OnClick="btnSubmit_Click" />
                                            &nbsp;
                                              <asp:Button ID="btnClear" CssClass="btn btn-primary" runat="server" Text="Clear" OnClick="btnClear_Click" />
                                        </div>
                                    </div>
                                </div>


                                <div class="row">
                                    <div class="col-md-12">
                                        <section class="panel">
                                            <div>
                                                <header class="panel-heading">

                                                    <asp:Label class="text-center" ID="Label1" Text="Template Name" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp
                                                   
                                                    <asp:Label class="text-center" ID="lblTitle" runat="server"></asp:Label><br />


                                                    <asp:Label class="text-center" ID="Label2" Text="ASM Name" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp
                                                  
                                                    <asp:Label class="text-center" ID="lblASMTitle" runat="server"></asp:Label><br />


                                                    <asp:Label class="text-center" ID="Label3" Text="Distributor Name" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp
                                                  
                                                   <asp:Label class="text-center" ID="lblDistributorTitle" runat="server"></asp:Label>
                                            </div>


                                            <div class="col-md-1 pull-right">
                                                <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upBL" DisplayAfter="0">
                                                    <ProgressTemplate>

                                                        <img src="Images/ajax-loader.gif" />

                                                    </ProgressTemplate>
                                                </asp:UpdateProgress>
                                            </div>

                                            </header>

                                            <div class="panel-body">
                                                <div class="adv-table">
                                                    <div style="overflow: auto">
                                                        <asp:GridView runat="server" Width="100%" EmptyDataText="There Is No Record" CssClass="table table-striped table-bordered gvv" ID="gvTarget" AutoGenerateColumns="false" UseAccessibleHeader="true" AllowPaging="True" OnPageIndexChanging="gvTarget_PageIndexChanging" OnRowDatabound="gvTarget_RowDataBound">
                                                            <PagerStyle CssClass="gvPagerCss" />
                                                            <Columns>

                                                                <asp:TemplateField Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblTargetID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                                                    </ItemTemplate>

                                                                    <HeaderTemplate>
                                                                        <asp:Label ID="lblTargetID" runat="server" Font-Bold="true" HeaderStyle-CssClass="text-center" Visible="false" />
                                                                    </HeaderTemplate>
                                                                </asp:TemplateField>


                                                                <%-- <asp:TemplateField Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblTemplateID" Text='<%#DataBinder.Eval(Container.DataItem,"TemplateID") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderTemplate>
                                                                        <asp:Label ID="lblHeaderTemplateID" runat="server" Font-Bold="true" HeaderStyle-CssClass="text-center" Visible="false" />
                                                                    </HeaderTemplate>
                                                                </asp:TemplateField>--%>



                                                                <asp:TemplateField HeaderText="TargetName" HeaderStyle-CssClass="text-center" SortExpression="TargetName" AccessibleHeaderText="TargetName">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblTargetName" Text='<%#DataBinder.Eval(Container.DataItem,"TargetName") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Product Name" HeaderStyle-CssClass="text-center" SortExpression="Product Name" AccessibleHeaderText="Product Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblProductName" Text='<%#DataBinder.Eval(Container.DataItem,"ProductName") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="Dealer Name" HeaderStyle-CssClass="text-center" SortExpression="Dealer Name" AccessibleHeaderText="Dealer Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="ASM Name" HeaderStyle-CssClass="text-center" SortExpression="ASM Name" AccessibleHeaderText="ASM Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblASMName" Text='<%#DataBinder.Eval(Container.DataItem,"ASMName") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <%--   <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="text-center" SortExpression="Status" AccessibleHeaderText="Status">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>--%>



                                                                <asp:TemplateField HeaderText="Jan" HeaderStyle-CssClass="text-center">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblJanQty" Text='<%#DataBinder.Eval(Container.DataItem,"JanQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>





                                                                <asp:TemplateField HeaderText="Feb" HeaderStyle-CssClass="text-center">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblFebQty" Text='<%#DataBinder.Eval(Container.DataItem,"FebQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>



                                                                <asp:TemplateField HeaderText="March" HeaderStyle-CssClass="text-center">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblMarchQty" Text='<%#DataBinder.Eval(Container.DataItem,"MarchQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="April" HeaderStyle-CssClass="text-center">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblAprilQty" Text='<%#DataBinder.Eval(Container.DataItem,"AprilQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="June" HeaderStyle-CssClass="text-center">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblJuneQty" Text='<%#DataBinder.Eval(Container.DataItem,"JuneQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>








                                                                <asp:TemplateField HeaderText="July" HeaderStyle-CssClass="text-center">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblJulyQty" Text='<%#DataBinder.Eval(Container.DataItem,"JulyQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Aug" HeaderStyle-CssClass="text-center">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblAugQty" Text='<%#DataBinder.Eval(Container.DataItem,"AugQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="Sep" HeaderStyle-CssClass="text-center">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblSepQty" Text='<%#DataBinder.Eval(Container.DataItem,"SepQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="Oct" HeaderStyle-CssClass="text-center">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblOctQty" Text='<%#DataBinder.Eval(Container.DataItem,"OctQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>



                                                                <asp:TemplateField HeaderText="Nov" HeaderStyle-CssClass="text-center">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblNovQty" Text='<%#DataBinder.Eval(Container.DataItem,"NovQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="Dec" HeaderStyle-CssClass="text-center">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblDecQty" Text='<%#DataBinder.Eval(Container.DataItem,"DecQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>



                                                                <asp:TemplateField HeaderText="MonthlyTotal" HeaderStyle-CssClass="text-center">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblTotal"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>

                                            </div>
                                        </section>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </section>
            </div>
        </div>
    </div>
</asp:Content>
