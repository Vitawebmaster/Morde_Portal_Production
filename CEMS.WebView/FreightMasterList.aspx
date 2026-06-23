<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="FreightMasterList.aspx.cs" Inherits="CEMS.WebView.FreightMasterList" %>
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



    <div class="wrapper" style="overflow-x: scroll">
        <section class="content">
            <asp:ScriptManager ID="ScriptManager1" runat="server" />
                    <div align="center">
            <header class="panel-heading">
                <uc1:uscmsgbox id="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Freight Master
                        <span class="title-tools pull-right">
                            <asp:Button ID="Button1" Text="Add New" OnClick="btnAddNew_Click" runat="server" CssClass="btn btn-new" />
                            <%--<asp:Button ID="Button2" Text="Activate" OnClick="btnActivate_Click" runat="server" CssClass="btn btn-primary" />
                        <asp:Button ID="Button3" Text="Deactivate" OnClick="btnDeActivate_Click" runat="server" CssClass="btn btn-primary"/>--%>
                        </span>
                        </header>
                    </div>
                </div>
            </div>
        </section>

        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <header class="panel-heading">
                        Freight Master List
                         <span class="tools pull-right">
                             <asp:Button ID="Button2" Text="Activate" OnClick="btnActivate_Click" runat="server" CssClass="btn btn-primary" />
                             <asp:Button ID="Button3" Text="Deactivate" OnClick="btnDeActivate_Click" runat="server" CssClass="btn btn-primary" />
                         </span>
                    </header>
                    <div class="panel-body">
                        <div class="adv-table">
                            <div class="display table table-striped" align="center">
                              <%--  <div class="chbSelAll">
                                    <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                </div>--%>

                                <asp:GridView ID="gvFreight" OnRowDataBound="gv_RowDataBound" OnRowCommand="gvProduct_RowCommand" CssClass="table table-bordered table-striped" UseAccessibleHeader="true" AutoGenerateColumns="false" runat="server">

                                    <Columns>

                                        <asp:TemplateField ItemStyle-Width="40px">

                                            <HeaderTemplate>
                                                <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                            </HeaderTemplate>

                                            <ItemTemplate>
                                                <div class="GridCheckBox">
                                                    <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                </div>
                                            </ItemTemplate>

                                        </asp:TemplateField>


                                 <%--       <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                            <ItemTemplate>
                                                <div class="GridCheckBox">
                                                    <asp:CheckBox runat="server" ID="chkboxSelectAll" onclick="javascript:ChildClick(this);" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID" Visible="false" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                       
                                        <asp:TemplateField HeaderText="PriceGroup" AccessibleHeaderText="PriceGroup">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPriceGroup" Text='<%#DataBinder.Eval(Container.DataItem,"PriceGroup") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="State" AccessibleHeaderText="State">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRegion_StateID" Text='<%#DataBinder.Eval(Container.DataItem,"State") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="City" AccessibleHeaderText="City">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCity" Text='<%#DataBinder.Eval(Container.DataItem,"City") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Freight" AccessibleHeaderText="Freight">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFreight" Text='<%#DataBinder.Eval(Container.DataItem,"Freight") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Start Date" AccessibleHeaderText="Start Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStartDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"start_date").ToString()).ToString("dd MMM yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="End Date" AccessibleHeaderText="End Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblENDDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"end_date").ToString()).ToString("dd MMM yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="IsActive" AccessibleHeaderText="IsActive">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIsActive" Text='<%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                            <ItemTemplate>
                                                <asp:HyperLink NavigateUrl="#" runat="server" ID="lnkEdit" Text="Edit" />
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="View" AccessibleHeaderText="View">

                                            <ItemTemplate>
                                                <asp:LinkButton CommandName="View" CommandArgument='<%# Eval("ID") %>' runat="server" CausesValidation="false" ID="lnkView" Text="View" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>


                                </asp:GridView>

                                <%--</div>--%>
                            </div>
                        </div>
                    </div>
                </section>
            </div>
        </div>

    </div>





    <script type="text/javascript">

        $(function () {
            $(".no-print").hide();
            $("ctl00_ContentPlaceHolder1_gvFreight").dataTable();
            $('#gvFreight').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });
      

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvFreight').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

       
    </script>
</asp:Content>
