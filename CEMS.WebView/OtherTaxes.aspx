<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/CEMS.master" EnableEventValidation="false" CodeBehind="OtherTaxes.aspx.cs" Inherits="CEMS.WebView.OtherTaxes" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <%-- <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.11.0/jquery.min.js"></script>--%>

    <style type="text/css">
        .auto-style1 {
            height: 39px;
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

    <section class="content" style="overflow-x: scroll">

        <div class="wrapper">
            <asp:UpdatePanel runat="server" ID="upBasicPrice">
                <ContentTemplate>
                    <asp:ScriptManager ID="ScriptManager1" runat="server" />
                    <asp:HiddenField runat="server" ID="hfRoleID" />
                    <asp:HiddenField runat="server" ID="hfchkEdit" />
                    <div align="center">
                        <header class="panel-heading">
                            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                        </header>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">

                                <div class="panel-body">
                                    <div role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Select State</label>
                                                    <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvDealerName" ValidationGroup="vgSubmit" InitialValue="0" runat="server" ControlToValidate="ddlState" Text="**"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Tax In %</label>
                                                    <asp:TextBox ID="txtTaxPercent" runat="server" onkeypress="return ValDigit(this);" CssClass="form-control"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvTaxPercent" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtTaxPercent" Text="**"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Start Date</label>
                                                    <asp:TextBox ID="txtStartDate" AutoPostBack="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtStartDate" Text="**"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>End Date</label>
                                                    <asp:TextBox ID="txtEndDate" runat="server" AutoPostBack="true" OnTextChanged="txtEndDate_TextChanged" CssClass="form-control"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtEndDate" Text="**"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                        </div>



                                        <%--<button type="submit" class="btn btn-primary pull-right">Submit</button>--%>
                                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                <ContentTemplate>
                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">



                                <div class="panel-body">
                                    <span class="tools pull-right">
                                        <asp:Button runat="server" CssClass="btn btn-primary" ID="btnActivate" Text="Activate" OnClick="btnActivate_Click" OnClientClick="return CheckSelection(this.id)" />
                                        <%--<button class="btn btn-primary" type="button">Deactive</button>--%>
                                        <asp:Button runat="server" CssClass="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClick="btnDeactivate_Click" OnClientClick="return CheckSelection(this.id)" />
                                    </span>
                                    <div class="adv-table">

                                        <asp:GridView runat="server" UseAccessibleHeader="true" OnPreRender="gvOtherTaxes_PreRender" CssClass="table table-bordered table-striped" ID="gvOtherTaxes" AutoGenerateColumns="false">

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

                                                <asp:TemplateField HeaderText="ID" Visible="false" AccessibleHeaderText="ID">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="State" AccessibleHeaderText="State">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblState" Text='<%#DataBinder.Eval(Container.DataItem,"State") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tax" AccessibleHeaderText="Tax">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblTax" Text='<%#DataBinder.Eval(Container.DataItem,"Tax") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Start Date" AccessibleHeaderText="Start Date">
                                                    <ItemTemplate>
                                                        <%--<asp:HiddenField runat="server" ID="hfDealerID" Value='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:HiddenField>--%>
                                                        <asp:Label runat="server" ID="lblStart_Date" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"Start_Date").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="End Date" AccessibleHeaderText="End Date">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblEnd_Date" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"End_Date").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblStatus" Text=' <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>

                                    </div>
                                </div>
                            </section>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnSubmit" />
                </Triggers>

            </asp:UpdatePanel>
        </div>


    </section>
    <script type="text/javascript">

        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });

        };



        $(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvOtherTaxes").dataTable();
            $('#gvOtherTaxes').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });




        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvOtherTaxes').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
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
