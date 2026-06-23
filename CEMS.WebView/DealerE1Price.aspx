<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DealerE1Price.aspx.cs" Inherits="CEMS.WebView.DealerE1Price" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
        }

        .invoice {
            background: #fff none repeat scroll 0 0;
            border: 1px solid #f4f4f4;
            width: 100%;
            position: relative;
            margin: 0;
        }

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
            width: 600px;
            height: 250px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="scriptdebit" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="dpe1" runat="server">
        <ContentTemplate>
    <section class="content" style="overflow-x: scroll">
        <asp:HiddenField ID="hfId" runat="server" />
        <asp:HiddenField ID="hfUserID" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
           <div align="center">
                <header class="panel-heading">
                    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                </header>
            </div>

        <div class="wrapper">
            <!-- Dealer E1 Margin form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Dealer E1 Price Detail
                                   
                            <span class="title-tools pull-right">
                                  <asp:Button runat="server" ID="Button2" Text="Back" CssClass="btn btn-primary pull-right" OnClick="Button2_Click" />
                                <%--<button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                                <%--<button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>--%>
                                <%--<button class="btn btn-new" type="button" data-toggle="collapse" runat="server" id="btnAdd" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                            </span>
                        </header>
                        <div class="panel-body">
                            <div class="row">

                                <div class="col-md-4">
                                    <div class="form-group">
                                        <asp:TextBox runat="server" ID="txtCustomerId" Text="0" Visible="false" />
                                        <asp:TextBox runat="server" ID="txtDealerE1PriceID" Text="0" Visible="false" />
                                        <label>Customer Name</label>

                                        <asp:TextBox class="form-control" runat="server" AutoPostBack="true" ID="txtCustomerName" OnTextChanged="txtCustomerName_TextChanged" CssClass="form-control" placeholder="CustomerName" />
                                        <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetCustomers"
                                            MinimumPrefixLength="1"
                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                            TargetControlID="txtCustomerName"
                                            UseContextKey="true"
                                            OnClientItemSelected="ClientItemSelected"
                                            CompletionListCssClass="completionList"
                                            CompletionListItemCssClass="listItem"
                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                        </cc1:AutoCompleteExtender>
                                         <asp:HiddenField ID="hfCustomerId" runat="server" />
                                        <asp:RequiredFieldValidator ID="rfvE1price" ErrorMessage="*" ControlToValidate="txtCustomerName" runat="server" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>
                                        <%-- <div class="Header">
                        <table class="table table-bordered table-striped">
                            <tr>
                                <div class="col-sm-12">
                                    <td>
                                        <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
                                        <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                        <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />

                                    </td>
                                </div>
                            </tr>

                        </table>
                    </div>--%>
                                    </div>
                                </div>
                                <br />
                                 <div class="col-md-1 pull-left">
                                 <asp:Button runat="server" ID="Button1" ValidationGroup="vgSubmit" Text="Search" CssClass="btn btn-primary" OnClick="Button1_Click" />
                            </div>
                                          <div class="col-md-1 pull-left">
                                            <asp:Button runat="server" ID="btnclear" Text="Clear" CssClass="btn btn-primary" OnClick="btnclear_Click" />
                                        </div>
                                 <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="dpe1" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                               

                            </div>
                             
                            <div class="row">
                                <div class="col-md-12">
                                    <section class="panel">
                                        <header class="panel-heading">
                                            Dealer E1 Price List
                                
                            <span class="tools pull-right">
                                
                                    <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit"  CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                                
                            </span>
                                        </header>
                                        <div class="panel-body">
                                            <div class="adv-table">

                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered"  runat="server" ID="gvDealerE1Price" AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowDataBound="gvDealerE1Price_RowDataBound">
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

                                                         <asp:TemplateField HeaderText="ID" Visible="false" AccessibleHeaderText="Item ID">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                       <asp:TemplateField HeaderText="Item ID" Visible="false" AccessibleHeaderText="Item ID">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblItemID" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="E1 Price ( Kg )" AccessibleHeaderText="E1 Price ( Kg )">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtE1Price" Style='text-align: right' runat="server" CssClass="form-control"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                           <asp:TemplateField HeaderText="Delete" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Delete">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkDelete" Visible="false" OnClick="lnkDelete_Click" Text="Delete" runat="server" />

                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                       <%-- <asp:TemplateField HeaderText="Start date" AccessibleHeaderText="Start date">

                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtStartdate" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="End Date" AccessibleHeaderText="End Date">

                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </section>
                                </div>
                            </div>
                        </div>

                        <div class="panel-body collapse" id="collapseExample" runat="server" visible="false">
                            <br />
                            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upBasicPrice">
                                <ContentTemplate>
                                    <div role="form" class="forms-title">
                                        <div class="row">

                                            <div class="col-md-4">
                                                <div class="form-group">

                                                    <%--<asp:DropDownList runat="server" ID="ddlCustomerName" OnTextChanged="ddlCustomerName_TextChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfCustomerName" ValidationGroup="vgSubmit" runat="server" ControlToValidate="ddlCustomerName" Text="**"></asp:RequiredFieldValidator>--%>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Product Description</label>
                                                    <asp:TextBox class="form-control" runat="server" ID="txtProductDescription" OnTextChanged="txtProductDescription_TextChanged" CssClass="form-control" placeholder="ProductDescription" />
                                                    <cc1:AutoCompleteExtender ID="autoProductDescription" runat="server" ServiceMethod="Getdescription"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtProductDescription"
                                                        UseContextKey="true"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>
                                                    <asp:RequiredFieldValidator ID="rfvProductDesc" ErrorMessage="*" ControlToValidate="txtProductDescription" runat="server" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>E1 Price</label>
                                                    <asp:TextBox runat="server" ID="txtE1Price" CssClass="form-control" placeholder="E1Price" onkeypress="return NumberOnly()" />
                                                    <%--<asp:RegularExpressionValidator ID="revE1Price" ErrorMessage="Only Numbers allowed" ControlToValidate="txtE1Price" ValidationExpression="\d+" runat="server"  Display="Static" EnableClientScript="true"></asp:RegularExpressionValidator>--%>
                                                    <%--<asp:RequiredFieldValidator ID="rfMarginPercentage" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtE1MarginPercentage" Text="**"></asp:RequiredFieldValidator>--%>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">

                                                    <label>Start Date</label>
                                                    <asp:TextBox ID="txtStartDate" AutoPostBack="true" runat="server" CssClass="form-control" placeholder="StartDate"></asp:TextBox>
                                                    <%--<cc1:CalendarExtender ID="txtStartDate_CalendarExtender" Enabled="true" TargetControlID="txtStartDate" runat="server" />--%>
                                                    <%--<asp:RequiredFieldValidator ID="rfvStartDate" ErrorMessage="*" ControlToValidate="txtStartDate" runat="server" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>--%>
                                                    <%--   <cc1:CalendarExtender ID="calInvDate" TargetControlID="txtStartDate" Format="dd/MM/yyyy" runat="server" />--%>
                                                </div>

                                            </div>

                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>End Date</label>
                                                    <asp:TextBox ID="txtEndDate" runat="server" AutoPostBack="true" CssClass="form-control" placeholder="EndDate"></asp:TextBox>
                                                    <%--<cc1:CalendarExtender ID="txtEndDate_CalendarExtender" Enabled="true" TargetControlID="txtEndDate" runat="server" />--%>
                                                    <%--<asp:CompareValidator ControlToCompare="txtStartDate" ControlToValidate="txtEndDate" Display="Dynamic" ErrorMessage="End Date must be greater than Start date" ID="cmpVal1" Operator="GreaterThanEqual" Type="Date" runat="server"  ValidationGroup="vgSubmit"></asp:CompareValidator>
                                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ErrorMessage="*" ControlToValidate="txtEndDate" runat="server" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>--%>
                                                    <%-- <cc1:CalendarExtender ID="Calendarextender1" TargetControlID="txtEndDate" Format="dd/MM/yyyy" runat="server" />--%>
                                                </div>
                                            </div>
                                        </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                      
                        <%--<asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />--%>
                    </div>


                </div>
            </div>
       
        </div>


    </section>
            </ContentTemplate>
    </asp:UpdatePanel>


    <%--    <script type="text/javascript">
 
        $(document).ready(function () {


            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });



        //function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDealerE1Margin').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        //}

       
        //$(function () {
       

            //if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
            //    $("#divDealerE1Margin").show();

            //    $("#btnAdd").val("Cancel");
            //}

            //else {
            //    $("#divDealerE1Margin").hide();

            //}
        //});



        //$(function () {
            $(".no-print").hide();

            $("#ctl00_ContentPlaceHolder1_gvDealerE1Margin").dataTable();

            $('#gvDealerE1Margin').dataTable({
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

        $(function () {

            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#collapseExample").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#collapseExample").hide();

            }
        });


  </script>--%>


    <script type="text/javascript">

        function pageLoad() {
            $("[id$=txtStartdate]").datepick({ dateFormat: 'dd M yyyy' });
            $("[id$=txtEndDate]").datepick({ dateFormat: 'dd M yyyy' });

        };

        $(document).ready(function () {
         
           

            $("#collapseExample").hide();

            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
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

            //function selectall(chk) {
            //    $('#ctl00_ContentPlaceHolder1_gvDealerE1Price').find("input:checkbox").each(function () {
            //        if (this != chk) {
            //            this.checked = chk.checked;
            //        }
            //    });
            //}



            $(function () {
                $(".no-print").hide();
                $("#ctl00_ContentPlaceHolder1_gvDealerE1Price").dataTable();
                $('#gvBasicSalesPrice').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });
            });

        });
        function ClientItemSelected(sender, e) {
            $get("<%=hfCustomerId.ClientID %>").value = e.get_value();
        }

        $(function () {

            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#collapseExample").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#collapseExample").hide();

            }
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDealerE1Price').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                    if (this.disabled) {
                        this.checked = false;
                    }
                }
            });
        }
        function NumberOnly() {
            var AsciiValue = event.keyCode
            if ((AsciiValue >= 48 && AsciiValue <= 57) || (AsciiValue == 8 || AsciiValue == 127))
                event.returnValue = true;
            else
                event.returnValue = false;
        }
        //cmpVal1.Validate()


    </script>


</asp:Content>
