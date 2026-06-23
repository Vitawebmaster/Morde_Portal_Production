<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CustomerGroup.aspx.cs" Inherits="CEMS.WebView.CustomerGroup" EnableEventValidation="false" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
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
        <asp:HiddenField ID="hfCustomerGpId" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />

    <div class="wrapper" style="overflow-x: scroll">
        <div class="row">
            <div class="col-md-12">
                <div class="panel">
                    <header class="panel-heading">

                        <span class="tools pull-right">
                            <%--<button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>--%>
                            <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                           <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                            <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                        </span>
                        <br />
                    </header>


                    <%-- </div>--%>

                    <div class="panel-body collapse" id="collapseExample">
                       
                                <form role="form" class="forms-title">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Customer Group Name</label>
                                                <asp:TextBox class="TextBox" runat="server" ID="txtCustomerGroupName" CssClass="form-control" />
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Customer Name</label>
                                                <asp:TextBox class="TextBox" runat="server" ID="txtCustomerName" CssClass="form-control" />
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Mobile Number</label>
                                                <asp:TextBox class="TextBox" runat="server" ID="txtMobileNumber" CssClass="form-control" />
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Email ID</label>
                                                <asp:TextBox class="TextBox" runat="server" ID="txtEmailID" CssClass="form-control" />
                                            </div>
                                        </div>

                                    </div>
                                    <%--</div>--%>
                                </form>
                         
                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                        <div>
                        </div>

                    </div>

                    <%-- </div>--%>
                    <%--</div>--%>
                    <%--</div>--%>
                    <%-- </div>--%>
                    <%--</div>--%>
                </div>
            </div>
        </div>
        <%--</div>--%>
        <div class="row">
            <div class="col-md-12">
                <section class="panel">

                    <div class="panel-body">
                        <div class="adv-table">
                            <div class="chbSelAll">
                                <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                            </div>
                            <%--<asp:GridView ID="gvExpenseApproveReject" runat="server" BorderColor="#0073bf" HeaderStyle-Font-Size="Medium" Font-Size="Medium" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">--%>
                            <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvCustomerGroup" OnRowCommand="gvCustomerGroup_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                <PagerStyle CssClass="gvPagerCss" />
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


                                    <asp:TemplateField HeaderText="Customer Group ID" AccessibleHeaderText="Customer Group ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCustomerGroupID" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerGroupID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Customer Group Name" AccessibleHeaderText="Customer Group Name">

                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCustomerGroupName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerGroupName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Customer Name" AccessibleHeaderText="Customer Name">

                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Mobile Number" AccessibleHeaderText="Mobile Number">

                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblMobileNumber" Text='<%#DataBinder.Eval(Container.DataItem,"MobileNumber") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Email ID" AccessibleHeaderText="Email ID">

                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblEmailID" Text='<%#DataBinder.Eval(Container.DataItem,"EmailID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                        <ItemTemplate>

                                            <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                        <ItemTemplate>

                                            <asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server" />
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
    <script type="text/javascript">

        $(function () {
            //

            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#collapseExample").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#collapseExample").hide();

            }
        });


        $(function () {
            $(".no-print").hide();

            $("#ctl00_ContentPlaceHolder1_gvCustomerGroup").dataTable();

            $('#gvCustomerGroup').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        $("#collapseExample").hide();
        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $(this).val("Cancel");
                $("#collapseExample").show();
            }
            else {
                $(this).val("Add New");
                $("#collapseExample").hide();
            }

        });

    </script>
</asp:Content>
