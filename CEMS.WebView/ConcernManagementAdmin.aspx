<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/CEMS.master" CodeBehind="ConcernManagementAdmin.aspx.cs" Inherits="CEMS.WebView.ConcernManagementAdmin" %>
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
    <asp:HiddenField runat="server" ID="hfchkEdit" />
    <asp:ScriptManager ID="scriptmanager1" runat="server"></asp:ScriptManager>
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <div class="wrapper" style="overflow-x: scroll">
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <header class="panel-heading">
                        <span class="tools pull-right">
                            <%--<asp:Button ID="btnBACK" Text=" Create Concern " OnClick="btnBACK_Click" CssClass="btn btn-primary  pull-left" runat="server" />--%>
                        </span>
                        <br />
                    </header>
                    <div class="panel-body">
                        <div class="adv-table">
                            <div class="checkbox">
                            </div>
                            <asp:GridView runat="server" OnRowCommand="gvConcernManagement_RowCommand" OnRowDataBound="gvConcernManagement_RowDataBound" UseAccessibleHeader="true" HeaderStyle-HorizontalAlign="Justify" CssClass="table table-striped table-bordered" ID="gvConcernManagement" AutoGenerateColumns="false" AllowSorting="true" PageSize="5">
                                <Columns>
                                    <asp:TemplateField ItemStyle-Width="40px" Visible="false">
                                        <HeaderTemplate >
                                            <asp:CheckBox onclick="selectall(this);" Visible="false" ID="chkboxSelectAll" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div class="GridCheckBox">
                                                <asp:CheckBox CssClass="allConcernManagement" Visible="false" runat="server" ID="chboxGrid" />
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>



                                    <asp:TemplateField HeaderText="Customer Name" AccessibleHeaderText="Customer Name">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <%--     <asp:TemplateField HeaderText="CreationDate" AccessibleHeaderText="CreationDate" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCreationDate" Text='<%#DataBinder.Eval(Container.DataItem,"CreationDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>


                                    <asp:TemplateField HeaderText="Creation Date" AccessibleHeaderText="Creation Date">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblDescriptionOfComplaint" Text='<%#DataBinder.Eval(Container.DataItem,"DescriptionOfComplaint") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <%--  <asp:TemplateField HeaderText="CRName" AccessibleHeaderText="CRName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCRName" Text='<%#DataBinder.Eval(Container.DataItem,"CRName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>

                                    <%--    <asp:TemplateField HeaderText="ContactNo" AccessibleHeaderText="ContactNo" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblContactNo" Text='<%#DataBinder.Eval(Container.DataItem,"ContactNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>


                                    <%--     <asp:TemplateField HeaderText="Email" AccessibleHeaderText="Email" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblEmail" Text='<%#DataBinder.Eval(Container.DataItem,"Email") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>

                                    <asp:TemplateField HeaderText="Product Name" AccessibleHeaderText="Product Name">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblProductName" Text='<%#DataBinder.Eval(Container.DataItem,"ProductName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <%--     <asp:TemplateField HeaderText="DistributorName" AccessibleHeaderText="DistributorName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblDistributorName" Text='<%#DataBinder.Eval(Container.DataItem,"DistributorName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                          <asp:TemplateField HeaderText="LotNo" AccessibleHeaderText="LotNo" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblLotNo" Text='<%#DataBinder.Eval(Container.DataItem,"LotNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                          <asp:TemplateField HeaderText="Shift" AccessibleHeaderText="Shift" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblShift" Text='<%#DataBinder.Eval(Container.DataItem,"Shift") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                          
                                          <asp:TemplateField HeaderText="ProductionDate" AccessibleHeaderText="ProductionDate" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblProductionDate" Text='<%#DataBinder.Eval(Container.DataItem,"ProductionDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                         <asp:TemplateField HeaderText="BBDate" AccessibleHeaderText="BBDate" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblBBDate" Text='<%#DataBinder.Eval(Container.DataItem,"BBDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                           <asp:TemplateField HeaderText="InvoiceNo" AccessibleHeaderText="InvoiceNo" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblInvoiceNo" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                           <asp:TemplateField HeaderText="InvoiceDate" AccessibleHeaderText="InvoiceDate" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblInvoiceDate" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                           <asp:TemplateField HeaderText="ReceiptDate" AccessibleHeaderText="ReceiptDate" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblReceiptDate" Text='<%#DataBinder.Eval(Container.DataItem,"ReceiptDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                           <asp:TemplateField HeaderText="TotProdQty" AccessibleHeaderText="TotProdQty" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblTotProdQty" Text='<%#DataBinder.Eval(Container.DataItem,"TotProdQty") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                           <asp:TemplateField HeaderText="AffProdQty" AccessibleHeaderText="AffProdQty" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblAffProdQty" Text='<%#DataBinder.Eval(Container.DataItem,"AffProdQty") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                           <asp:TemplateField HeaderText="StAreaTemp" AccessibleHeaderText="StAreaTemp" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblStAreaTemp" Text='<%#DataBinder.Eval(Container.DataItem,"StAreaTemp") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                           <asp:TemplateField HeaderText="RelHumdity" AccessibleHeaderText="RelHumdity" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblRelHumdity" Text='<%#DataBinder.Eval(Container.DataItem,"RelHumdity") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                           <asp:TemplateField HeaderText="Hygiene" AccessibleHeaderText="Hygiene" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblHygiene" Text='<%#DataBinder.Eval(Container.DataItem,"Hygiene") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>

                                    <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Created By" AccessibleHeaderText="Created By">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCreatedBy" Text='<%#DataBinder.Eval(Container.DataItem,"CreatedBy") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Assigned To" AccessibleHeaderText="Assigned To">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblAssignedTo" Text='<%#DataBinder.Eval(Container.DataItem,"AssignedTo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                        <ItemTemplate>
                                            <asp:LinkButton CommandName="Edit" CommandArgument='<%# Eval("ID") %>' runat="server" ID="lnkEdit" Text="Edit" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>

                            </asp:GridView>
                        </div>
                    </div>
                </section>
            </div>
        </div>
    </div>
</asp:Content>
<%--<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
  
    <style type="text/css">
        .auto-style1 {
            width: 372px;
            height: 238px;
        }
        </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager runat="server" ID="ScriptManager1"></asp:ScriptManager>
    <br />
    <asp:TextBox ID="txtNo" runat="server"></asp:TextBox>
    <asp:Button runat="server" ID="btnShow" Text="Show"  ></asp:Button><br />
    <br />
   <asp:Image ID="imgshow"  runat="server" />
  
    <video width="320" height="240" controls="controls" >
        <source id="vidshow"  src="ConcernVideos/Clip_480_5sec_6mbps_h264.mp4" type="video/mp4"  /> 
       
    </video >--%>
    
    
   

