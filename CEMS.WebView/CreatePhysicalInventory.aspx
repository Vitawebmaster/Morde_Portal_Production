<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="CreatePhysicalInventory.aspx.cs" Inherits="CEMS.WebView.CreatePhysicalInventory" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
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
            width: 600px;
            height: 250px;
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager runat="server" EnablePageMethods="True"></asp:ScriptManager>
    <asp:UpdatePanel runat="server" ID="up1">
        <ContentTemplate>
            <section class="content">

                <asp:HiddenField ID="hfUserID" runat="server" />
                <asp:HiddenField ID="hfStatusID" runat="server" />

                <div align="center">
                    <header class="panel-heading">
                        <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />

                    </header>
                </div>
                <div class="wrapper">

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">

                                    <span class="title-tools pull-right">
                                        <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click" />
                                    </span>


                                    <div class="col-md-1 ">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="up1" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </div>
                                    <br />
                                </header>

                                <div role="form" class="forms-title">
                                    <div class="row">
                                        <div class="panel-body">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>WareHouse Name</label>
                                                    <asp:DropDownList ID="ddlWarehouse" runat="server" CssClass="form-control">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label></label>
                                                    <br />
                                                    <asp:Button runat="server" CssClass="btn btn-primary" ID="btnSearch" OnClick="btnSearch_Click" Text="Search" CausesValidation="false" />
                                                    <asp:Button runat="server" CssClass="btn btn-primary" ID="btnClear" OnClick="btnClear_Click" Text="Clear" />

                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                            </div>

                                            <%--</div>--%>
                                        </div>
                                    </div>

                                </div>



                                <div class="panel-body">

                                    <div class="adv-table">
                                        <div class="checkbox">
                                        </div>
                                        <asp:Panel runat="server" Visible="false" CssClass="alert alert-danger" ID="panelfailure">
                                            <a href="#" class="close" data-dismiss="alert">&times;</a>
                                            <asp:Label ID="lblFailureMessage" runat="server"></asp:Label>
                                        </asp:Panel>
                                        <asp:LinkButton ID="lnkAddbtn" runat="server" CausesValidation="false" Text="Add Item" Visible="false" OnClick="lnkAddbtn_Click"></asp:LinkButton>
                                        <div class="row" id="rowaddNew" runat="server" visible="false">
                                            <div class="panel-body">
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Description</label>
                                                        <asp:TextBox ID="txtDesc" runat="server" CssClass="form-control" OnTextChanged="txtDesc_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                        <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="Getdescription"
                                                            MinimumPrefixLength="1"
                                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                            TargetControlID="txtDesc"
                                                            CompletionListCssClass="completionList"
                                                            CompletionListItemCssClass="listItem"
                                                            UseContextKey="true"
                                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                                        </cc1:AutoCompleteExtender>
                                                        <asp:RequiredFieldValidator ID="rfvtxtDesc" runat="server" ErrorMessage="Please fill in Description" ControlToValidate="txtDesc"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>

                                                <div class="col-md-4" runat="server" visible="false">
                                                    <div class="form-group">
                                                        <label>UOM</label>
                                                        <asp:TextBox ID="txtUOM" runat="server" CssClass="form-control"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please fill in UOM" ControlToValidate="txtUOM"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                                <br />
                                                <asp:Button ID="btnAddtoCart" runat="server" Text="Add Item" OnClick="btnAddtoCart_Click" class="btn btn-primary"></asp:Button>
                                                <asp:Button runat="server" class="btn btn-primary" Text="Cancle" ID="btnCancle" data-dismiss="modal" OnClick="btnCancle_Click" />
                                            </div>
                                        </div>
                                        <asp:GridView ID="gvPI" runat="server" EmptyDataText="No Stock is available" ShowFooter="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" PageSize="5">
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

                                                <asp:TemplateField HeaderText="ItemID" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItemID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Description">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="UOMID" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblUOMID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMID") %>' />
                                                    </ItemTemplate>

                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="UOM" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblUOM" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="ItemCode" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItemCode" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>

                                        </asp:GridView>

                                        <asp:GridView ID="gvPIDetails" runat="server" EmptyDataText="No Stock is available" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" PageSize="5">
                                            <Columns>
                                                <asp:TemplateField HeaderText="PI Document No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPINO" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PINo") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Description">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="UOM">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblUOM" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Qty">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CountQty") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Status">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PhyStatus") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>

                                        <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" Visible="false" OnClick="btnSubmit_Click" Text="Submit" />

                                    </div>
                                    <%--</div>--%>
                                </div>



                            </div>
                        </div>
                    </div>
                </div>
            </section>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="imgHelp" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">


        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvPI').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>

</asp:Content>

