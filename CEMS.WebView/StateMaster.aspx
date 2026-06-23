<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/CEMS.master" EnableEventValidation="false" CodeBehind="StateMaster.aspx.cs" Inherits="CEMS.WebView.StateMaster" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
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
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
         <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>

    <div class="wrapper" style="overflow-x: scroll">

        <asp:HiddenField runat="server" ID="hfStateID" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <div class="row">
            <div class="col-md-12">
                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
                    <ContentTemplate>
                        <section class="panel">

                            <header class="panel-heading">

                                <span class="tools pull-right">

                                   <%-- <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />--%>
                                </span>
                                <br />
                            </header>
                            <br />




                            <div class="panel-body collapseExample" id="divState">

                                <div role="form" class="forms-title">
                                    <div class="row">

                                        <div class="col-sm-3" aria-atomic="true">
                                            <div class="form-group">
                                                <label>State</label>
                                                <asp:TextBox ID="txtStateName" class="form-control" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtStateName"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Region Code(SAP code)</label>
                                                <asp:TextBox ID="txtRegioncode" class="form-control" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please fill in Region code" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtRegioncode"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                            </div>
                        </section>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>


        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
            <ContentTemplate>
                <div class="row">
                    <div class="col-md-12">
                        <section class="panel">
                            <header class="panel-heading">

                                <span class="tools pull-right">
                                    <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                    <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                                </span>
                                <br />
                            </header>
                            <div class="panel-body">
                                <div class="adv-table">
                                    <div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                    </div>

                                    <asp:GridView runat="server" Width="100%" CssClass="table table-striped table-bordered" ID="gvState" UseAccessibleHeader="true" AutoGenerateColumns="false" OnRowEditing="gvState_RowEditing">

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

                                            <asp:TemplateField HeaderText="State ID" AccessibleHeaderText="State ID">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblStateID" Text='<%#DataBinder.Eval(Container.DataItem,"StateID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="State Name" AccessibleHeaderText="State Name">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblStateName" Text='<%#DataBinder.Eval(Container.DataItem,"State") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Reason Code" Visible="false" AccessibleHeaderText="Reason Code">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" Visible="false" ID="lblReasonCode" Text='<%#DataBinder.Eval(Container.DataItem,"Region_Code") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblStateStatus" Text=' <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                                <ItemTemplate>
                                                    <%--<asp:Button CssClass="form-control" ID="lnkEdit" runat="server" CausesValidation="false" Text="Edit" CommandName="Edit"></asp:Button>--%>
                                                    <asp:LinkButton ID="imbtngvprospectus" Text="Edit" CommandName="Edit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server"></asp:LinkButton>
                                                    <%--  <asp:ImageButton ID="lnkEdit" CommandName="Edit" CausesValidation="false" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' class="fa fa-edit" runat="server" />--%>
                                                </ItemTemplate>
                                                <ItemStyle />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <%--</div>--%>
                            <%--</div>--%>
                        </section>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>

    </div>

    <script type="text/javascript">

        $("#collapseExample").hide();





        $(".addNew").click(function () {

            $(".panel-body collapse").stop().slideToggle();
            if ($(this).val() == "New") {
                $("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1"
                $(this).val("Cancel");
                $("#collapseExample").show();
            }
            else {
                $(this).val("New");
                $("#collapseExample").hide();
            }











        });


        if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
            $("#collapseExample").show();

            $("#btnAdd").val("Cancel");
        }

        else {
            $("#collapseExample").hide();

        }

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvState').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }




    </script>



</asp:Content>
