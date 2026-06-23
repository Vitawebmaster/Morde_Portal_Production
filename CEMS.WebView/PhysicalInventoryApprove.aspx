<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="PhysicalInventoryApprove" CodeBehind="PhysicalInventoryApprove.aspx.cs" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:HiddenField ID="hfUserID" runat="server" />
    <asp:HiddenField ID="hfStatusID" runat="server" />
    <section class="content" style="overflow-x: scroll">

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
                            Physical Inventory Approve
                        </header>



                        <div class="panel-body">

                            <div class="row">
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Created By</label>
                                        <asp:TextBox ID="txtCreatedBy" CssClass="form-control" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Status</label>
                                        <asp:TextBox ID="txtStatus" CssClass="form-control" Enabled="false" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Created Date </label>
                                        <asp:TextBox ID="txtDate" Format="dd/MM/yyyy" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                    </div>
                                </div>



                                <div class="col-md-3 hidden">
                                    <div class="form-group">
                                        <label>Physical Inventory No</label>
                                        <asp:DropDownList ID="ddlPIDetailsNo" runat="server" CssClass="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="row  hidden">
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <asp:Button runat="server" CssClass="btn btn-primary pull-right" ID="btnSearch" Text="Search" OnClick="btnSearch_Click" />
                                    </div>
                                </div>
                            </div>


                        </div>
                    </div>

                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">

                        <header class="panel-heading">
                            List
                        </header>

                        <div class="panel-body">
                            <div class="adv-table">



                                <asp:GridView ID="gvPIapprove" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server">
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
                                        <asp:TemplateField HeaderText="PIDetail ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPIDetailID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PIDetailID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="WH ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblWHID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Dealer ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lbldealerID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"dealerID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ItemNo" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Description">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UOM Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUOM" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UOM ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUOMID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Stock" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStock" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Stock") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Count Qty">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCountQty" onkeydown="return (event.keyCode!=13);" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CountQty") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                    </Columns>
                                </asp:GridView>


                            </div>
                            <div class="row">
                                <div class="col-md-12 pull-right">
                                    <asp:Button ID="btnSubmit" runat="server" Visible="false" CssClass="btn btn-primary pull-right" Text="Approve" OnClick="btnSubmit_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <script>

        $(function () {
            $(':text').bind('keydown', function (e) {
                //on keydown for all textboxes
                if (e.target.className != "searchtextbox")
                    //excludes specific textbox like SearchTextBox
                {
                    if (e.keyCode == 13) { //if this is enter key
                        e.preventDefault();
                        return false;
                    }
                    else
                        return true;
                }
                else
                    return true;
            });
        });
        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvPIapprove').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>
</asp:Content>

