<%@ Page Title="Physical Inventory Count" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="false" Inherits="PhysicalInventoryCount" CodeBehind="PhysicalInventoryCount.aspx.cs" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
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
            width: 500px;
            height: 200px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:UpdatePanel runat="server" ID="up2">
        <ContentTemplate>
            <section class="content" style="overflow-x: scroll">

                <asp:HiddenField ID="hfUserID" runat="server" />
                <asp:HiddenField ID="hfStatusID" runat="server" />

                <div class="wrapper">
                    <div align="center">
                        <header class="panel-heading">
                            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                            <span class="tools pull-right">
                                <div class="profile-pic pull-left">
                                    <%--<asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click" />--%>
                                </div>

                            </span>
                        </header>
                    </div>
                    <div role="form" class="forms-title">
                        <asp:UpdatePanel ID="up" UpdateMode="Conditional" runat="server">
                            <ContentTemplate>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    <span class="title-tools pull-right">
                                        <asp:Button runat="server" CssClass="btn btn-primary" ID="btnSearch" Text="Search" OnClick="btnSearch_Click" />
                                    </span>
                                    <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click" />


                                    <span class="tools pull-left">
                                        <div class="col-md-1 ">
                                            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="up2" DisplayAfter="0">
                                                <ProgressTemplate>

                                                    <img src="Images/ajax-loader.gif" />

                                                </ProgressTemplate>
                                            </asp:UpdateProgress>
                                        </div>
                                    </span>
                                    <br />
                                </header>

                                <div role="form" class="forms-title">
                                    <div class="panel-body">
                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Physical Inventory Document No</label>
                                                    <asp:DropDownList ID="ddlPINo" runat="server" CssClass="form-control">
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvWHID" runat="server" ControlToValidate="ddlPINo" ValidationGroup="btnSubmit"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <%-- <td>
                                                    <asp:Button runat="server" CssClass="btn btn-primary" ID="btnSearch" Text="Search" OnClick="btnSearch_Click" />
                                                </td>--%>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Created By</label>
                                                    <asp:TextBox ID="txtCreatedBy" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Status </label>
                                                    <asp:TextBox ID="txtStatus" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Created Date </label>
                                                    <asp:TextBox ID="txtDate" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>



                                <div class="panel-body">
                                    <div class="adv-table">
                                        <div class="checkbox">
                                        </div>

                                        <div class="divGridContainer">
                                            <asp:GridView ID="gvPIDetails" runat="server" EmptyDataText="No Stock is available" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" PageSize="5" OnRowDataBound="gvPIDetails_RowDataBound">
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

                                                    <asp:TemplateField HeaderText="PIID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPIID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PIID") %>' />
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

                                                    <asp:TemplateField HeaderText="UOM" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblUOM" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="UOM ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblUOMID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMID") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Warehoues Id" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblWhid" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHID") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Stock" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblStock" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Physical Qty">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtCountQty" onkeypress="return ValDigit(this);" MaxLength="10" runat="server" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                                            <%-- <asp:RequiredFieldValidator ID="rfvCountQty" runat="server" ControlToValidate="txtCountQty" ErrorMessage="*" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <br />
                                        <span class="title-tools pull-right">
                                            <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" ValidationGroup="vgSubmit" Text="Submit" OnClick="btnSubmit_Click" />
                                        </span>
                                    </div>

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
    <script>

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvPIDetails').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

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



        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }




        function ValDigit(val) {

            var keyCodeEntered = (event.which) ? event.which : (window.event.keyCode) ? window.event.keyCode : -1;

            if ((keyCodeEntered >= 48) && (keyCodeEntered <= 57)) {

                return true;

            }

            else if (keyCodeEntered == 46) {

                if ((val.value) && (val.value.indexOf('.') >= 0))

                    return false;

                else

                    return true;

            }



            return false;

        }

    </script>



</asp:Content>

