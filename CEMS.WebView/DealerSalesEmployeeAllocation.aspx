<%@ Page Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DealerSalesEmployeeAllocation.aspx.cs" Inherits="CEMS.WebView.DealerSalesEmployeeAllocation" %>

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
    <section class="content" style="overflow-x: scroll">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>

        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
            <ContentTemplate>
                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    <span class="tools pull-right">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                            <ProgressTemplate>
                                                <img src="Images/ajax-loader.gif" />
                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </span>

                                    <div class="col-md-1 pull-right">

                                        <%--<asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" OnClick="btnSubmit_Click" Text="Allocate" CssClass="btn btn-primary" />--%>
                                    </div>

                                    <div class="col-md-1 pull-right">

                                        <%--<asp:Button runat="server" ID="btndeallocate" ValidationGroup="vgsubmit" OnClick="btnDeallocate_Click" Text="Deallocate" CssClass="btn btn-primary" />--%>
                                    </div>
                                    <br />

                                </header>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3" style="width: 32%">
                                            <div class="form-group">
                                                <label>Dealer Name</label>
                                                <asp:DropDownList runat="server" ID="ddlDealer" class="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ErrorMessage="**" ControlToValidate="ddlDealer" runat="server" InitialValue="0" ValidationGroup="vgSave" />
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label id="lblstate">User Name</label>
                                                <asp:DropDownList runat="server" ID="ddlUser" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlUser_SelectedIndexChanged"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ErrorMessage="**" ControlToValidate="ddlUser" runat="server" InitialValue="0" ValidationGroup="vgSave" />
                                            </div>
                                        </div>
                                        <div style="margin-top: 3%">
                                            <div class="form-group">
                                                <asp:CheckBox Text="IsApproval"  Enabled="false" runat="server" ID="cbapprove" />
                                            </div>
                                        </div>
                                        <div style="margin-top: 0.5%;margin-left:1.5%">
                                            <br />
                                            <asp:Button runat="server" ID="btnView" Text="View" OnClick="btnView_Click" CssClass="btn btn-primary" />&nbsp;&nbsp;
                                        <asp:Button runat="server" OnClick="btnRemove_Click" ID="btnRemove" ValidationGroup="vgSave" Text="Remove" CssClass="btn btn-primary" />&nbsp;&nbsp;
                                            <asp:Button runat="server" OnClick="btnSave_Click" ID="Button1" ValidationGroup="vgSave" Text="Save" CssClass="btn btn-primary" />

                                        </div>
                                    </div>
                                </div>


                                <%--</section>

                        </div>
                    </div>
                </div>
                </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdatePanel runat="server">
            <ContentTemplate>--%>
                                <div style="margin-left: 1%; margin-right: 1%">
                                    <asp:GridView runat="server" CssClass="table table-striped table-bordered" ID="gvShowAlloUser" EmptyDataText="No Records Found" UseAccessibleHeader="true" AutoGenerateColumns="false">
                                        <Columns>

                                            <asp:TemplateField HeaderText="Dealer ID" AccessibleHeaderText="Dealer ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDealerID" Text='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Dealer Name" AccessibleHeaderText="Dealer Name">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="User ID" AccessibleHeaderText="User ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblUserID" Text='<%#DataBinder.Eval(Container.DataItem,"UserID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="User Name" AccessibleHeaderText="User Name">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblUserName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </section>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </section>
    <script type="text/javascript">


        $(document).ready(function () {



            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvDPAllocation").dataTable();
            $('#gvUser').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDPAllocation').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }




    </script>

</asp:Content>

