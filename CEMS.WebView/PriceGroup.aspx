<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="PriceGroup.aspx.cs" Inherits="CEMS.WebView.PriceGroup" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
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

        <asp:HiddenField ID="hfPriceId" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <!--body wrapper start-->
        <div class="wrapper">

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Price Group
                            <span class="title-tools pull-right">
                                <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                            </span>
                        </header>


                        <div class="panel-body collapse" id="collapseExample">
                            <div role="form" class="forms-title">
                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Price Group</label>


                                            <asp:TextBox class="form-control" runat="server" MaxLength="100" ID="txtPriceGroup" CssClass="form-control" />
                                            <asp:RequiredFieldValidator ID="rfvPriceGroup" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtPriceGroup" Text="**"></asp:RequiredFieldValidator>

                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Description</label>

                                            <asp:TextBox class="form-control" runat="server" MaxLength="100" ID="txtDescription" TextMode="MultiLine" />
                                            <asp:RequiredFieldValidator ID="rfvDescription" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtDescription" Text="**"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>

                                <%--<asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />--%>
                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                            </div>
                        </div>


                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Price Group List
                            <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>
                        </header>


                        <div class="panel-body">
                            <div class="adv-table">
                                <div class="display table table-striped" align="center">
                                    <div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                    </div>
                                    <asp:GridView Width="100%" CssClass="table table-bordered table-striped" runat="server" ID="gvPriceGroup" OnRowCommand="gvPriceGroup_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                        <PagerStyle CssClass="gvPagerCss" />
                                        <Columns>
                                            <%--<asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                            <ItemTemplate>
                                <div class="GridCheckBox">
                                    <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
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


                                            <asp:TemplateField HeaderText="Price Group ID" AccessibleHeaderText="Price Group ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblPriceGroupID" Text='<%#DataBinder.Eval(Container.DataItem,"PriceGroupID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Price Group" AccessibleHeaderText="Price Group">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblPriceGroup" Text='<%#DataBinder.Eval(Container.DataItem,"PriceGroup") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                                <ItemTemplate>

                                                    <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                                <ItemTemplate>
                                                    <asp:LinkButton ID="imbtngvprospectus" CommandName="cmdEdit" Text="Edit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server"></asp:LinkButton>
                                                    <%-- <asp:imagebutton id="imbtngvprospectus" commandname="cmdEdit" Text="Edit" commandargument="<%#((GridViewRow)Container).RowIndex %>"  runat="server" />--%>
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
        <%--</div>--%>
        <%--</div>--%>
    </section>

    <script type="text/javascript">
        $(function () {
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

            $("#ctl00_ContentPlaceHolder1_gvPriceGroup").dataTable();

            $('#gvPriceGroup').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });


        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1"
                $(this).val("Cancel");
                $("#collapseExample").show();
            }
            else {
                $(this).val("Add New");
                $("#collapseExample").hide();
            }

        });




        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvPriceGroup').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function ClearAll() {

            $("#<%=txtPriceGroup.ClientID %>").val("");
            $("#<%=txtDescription.ClientID %>").val("");

        }

    </script>

</asp:Content>
