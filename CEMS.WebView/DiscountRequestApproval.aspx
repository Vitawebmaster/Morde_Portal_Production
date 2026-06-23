<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DiscountRequestApproval.aspx.cs" Inherits="CEMS.WebView.DiscountRequestApproval" %>



<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
            width: 500px;
            height: 200px;
        }

        body {
            margin: 0;
            padding: 0;
            font-family: Arial;
        }



        .center {
            z-index: 1000;
            margin: 300px auto;
            padding: 10px;
            width: 130px;
            background-color: White;
            border-radius: 10px;
            filter: alpha(opacity=100);
            opacity: 1;
            -moz-opacity: 1;
        }

            .center img {
                height: 128px;
                width: 128px;
            }

        .GridHeader {
            text-align: center !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="scriptdebit" runat="server"></asp:ScriptManager>
    <asp:HiddenField runat="server" ID="hfcustomerID" />
    <asp:HiddenField runat="server" ID="hfItemID" />
    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
    <asp:UpdatePanel ID="dpe1" runat="server">
        <ContentTemplate>

            <section class="content" style="overflow-x: scroll">

                <div class="wrapper">

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">

                                <header class="panel-heading">
                                    <span class="title-tools pull-left">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="dpe1" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </span>

                                    <br />
                                </header>

                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="panel">
                                            <header class="panel-heading">
                                                MFPL Discount Matrix
                            <span class="title-tools pull-right">
                                <div class="col-md-1 ">
                                    <%-- <asp:UpdateProgress ID="UpdateProgress2" runat="server" AssociatedUpdatePanelID="UpdatePanel2" DisplayAfter="0">
                                        <ProgressTemplate>

                                            <img src="Images/ajax-loader.gif" />

                                       </ProgressTemplate>
                                    </asp:UpdateProgress>--%>
                                </div>
                                <%-- <button class="btn btn-addNew" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                                <%--<button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>--%>
                                <%--   <asp:Button Text="Home" ID="btnHome" CssClass="btn btn-primary" OnClick="btnHome_Click" ValidationGroup="false" runat="server" />--%>

                            </span>
                                            </header>


                                            <asp:TextBox runat="server" ID="txtDiscountId" Text="0" Visible="false" />
                                            <div class="panel-body">
                                                <div role="form" class="forms-title">
                                                    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                                                        <ContentTemplate>
                                                            <div class="row">
                                                                <div class="col-md-4">
                                                                    <div class="form-group">
                                                                        <h4>
                                                                            <label>Discount Name</label></h4>
                                                                        <asp:TextBox ID="txtDiscountName" runat="server" class="form-control" placeholder="Discount Name"></asp:TextBox>
                                                                        <asp:RequiredFieldValidator ID="rfvDiscountName" ErrorMessage="*" ControlToValidate="txtDiscountName" runat="server" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col-md-4">
                                                                    <div class="form-group">
                                                                        <h4>
                                                                            <label>Product Code</label>
                                                                            <asp:TextBox ID="txtProductCode" runat="server" class="form-control" Font-Size="X-Large" OnTextChanged="txtProductCode_TextChanged" placeholder="Product Code" Height="50px" AutoPostBack="true"></asp:TextBox></h4>
                                                                        <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetItems"
                                                                            MinimumPrefixLength="1"
                                                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                                            TargetControlID="txtProductCode"
                                                                            CompletionListCssClass="completionList"
                                                                            CompletionListItemCssClass="listItem"
                                                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                                                        </cc1:AutoCompleteExtender>
                                                                    </div>
                                                                </div>
                                                                <div class="col-md-6">
                                                                    <div class="form-group">
                                                                        <h4>
                                                                            <label>Product Description</label>
                                                                            <asp:TextBox ID="txtProductDescription" Enabled="false" runat="server" class="form-control" Font-Size="X-Large" OnTextChanged="txtProductDescription_TextChanged" AutoPostBack="true" placeholder="Product Description" Height="50px"></asp:TextBox></h4>
                                                                        <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                                                            MinimumPrefixLength="1"
                                                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                                            TargetControlID="txtProductDescription"
                                                                            UseContextKey="true"
                                                                            CompletionListCssClass="completionList"
                                                                            CompletionListItemCssClass="listItem"
                                                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                                                        </cc1:AutoCompleteExtender>
                                                                        <asp:RequiredFieldValidator ID="rfvProductDescription" ErrorMessage="*" ControlToValidate="txtProductDescription" runat="server" ValidationGroup="vgSubmit">
                                                                        </asp:RequiredFieldValidator>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <br />
                                                            <div class="row">


                                                                <div class="col-md-3">
                                                                    <div class="form-group">
                                                                        <label>Discount Type</label>
                                                                        <asp:DropDownList runat="server" ID="ddlDiscountType" class="form-control"></asp:DropDownList>
                                                                        <asp:RequiredFieldValidator ID="rfvDiscountType" ErrorMessage="*" ControlToValidate="ddlDiscountType" runat="server" ValidationGroup="vgSubmit" InitialValue="0"></asp:RequiredFieldValidator>
                                                                    </div>
                                                                </div>
                                                                <div class="col-md-3">
                                                                    <div class="form-group">
                                                                        <label>Discount Value</label>
                                                                        <asp:TextBox ID="txtDiscountValue" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);" onkeypress="return ValDigit(this);" runat="server" class="form-control" placeholder="Discount Value"></asp:TextBox>
                                                                        <asp:RequiredFieldValidator ID="rfvDiscountValue" ErrorMessage="*" ControlToValidate="txtDiscountValue" runat="server" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>
                                                                    </div>
                                                                </div>
                                                                <div class="col-md-2">
                                                                    <div class="form-group">
                                                                        <label>Discount Category</label>
                                                                        <asp:DropDownList runat="server" ID="ddlDiscountCategory" OnSelectedIndexChanged="ddlDiscountCategory_SelectedIndexChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>
                                                                        <asp:RequiredFieldValidator ID="rfvAssignTo" ErrorMessage="*" ControlToValidate="ddlDiscountCategory" runat="server" ValidationGroup="vgSubmit" InitialValue="0"></asp:RequiredFieldValidator>
                                                                    </div>
                                                                </div>
                                                                <div class="col-md-2">
                                                                    <div class="form-group">
                                                                        <label>Start Date</label>

                                                                        <asp:TextBox runat="server" ID="txtStartdate" class="form-control"></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                                <div class="col-md-2">
                                                                    <div class="form-group">
                                                                        <label>End Date</label>

                                                                        <asp:TextBox runat="server" ID="txtEndDate" class="form-control" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <%--<div class="col-md-4">
                                                <div class="form-group">--%>
                                                            <%-- <label>Discount By</label>--%>
                                                            <asp:DropDownList runat="server" ID="ddlDiscountBy" OnSelectedIndexChanged="ddlDiscountBy_SelectedIndexChanged" AutoPostBack="true" class="form-control" Visible="false"></asp:DropDownList>
                                                            <%--</div>
                                            </div>--%>
                                                            <div class="row">

                                                                <div class="col-md-2">
                                                                    <div class="form-group">
                                                                        <label>Assign To</label>
                                                                        <asp:DropDownList runat="server" ID="ddlAssignTo" AutoPostBack="true" OnSelectedIndexChanged="ddlAssignTo_SelectedIndexChanged" class="form-control"></asp:DropDownList>
                                                                    </div>
                                                                </div>
                                                                <%--</div>
                                        <div class="row">--%>

                                                                <div class="col-md-3">
                                                                    <div class="form-group">
                                                                        <label>Segment2</label>
                                                                        <asp:DropDownList runat="server" ID="ddlSegment2" class="form-control"></asp:DropDownList>
                                                                    </div>
                                                                </div>

                                                                <div class="col-md-3">
                                                                    <div class="form-group">
                                                                        <label>Segment1</label>
                                                                        <asp:DropDownList runat="server" ID="ddlSegment1" class="form-control"></asp:DropDownList>

                                                                    </div>
                                                                </div>
                                                                <div class="col-md-3">
                                                                    <div class="form-group">
                                                                        <label>CPC Group</label>
                                                                        <asp:DropDownList runat="server" ID="ddlCPCGroup" class="form-control"></asp:DropDownList>
                                                                    </div>
                                                                </div>
                                                            </div>



                                                            <%-- </div>--%>



                                                            <div class="row">

                                                                <div class="col-md-3">
                                                                    <div class="form-group">
                                                                        <label>Dealer Name</label>
                                                                        <asp:DropDownList runat="server" ID="ddlCustomerName" AutoPostBack="true" class="form-control"></asp:DropDownList>

                                                                    </div>
                                                                </div>



                                                                <div class="col-md-3">
                                                                    <div class="form-group">
                                                                        <label>Dealer's Customer</label>
                                                                        <%--<asp:TextBox ID="txtDealersCustomer" runat="server" class="form-control" placeholder="Product Code" AutoPostBack="true"></asp:TextBox>--%>
                                                                        <asp:DropDownList runat="server" ID="ddlDealersCustomer" class="form-control"></asp:DropDownList>
                                                                        <%--<cc1:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetDealersCustomer"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtDealersCustomer"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>--%>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <header class="panel-heading">
                                                                Pass Consumption
                                           
                                                            </header>
                                                            <div class="row">

                                                                <div class="col-md-2">
                                                                    <div class="form-group">
                                                                        <label>From Date</label>
                                                                        <asp:TextBox runat="server" ID="TextBox1" CssClass="form-control"></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                                <div class="col-md-2">
                                                                    <div class="form-group">
                                                                        <label>To Date</label>
                                                                        <asp:TextBox runat="server" ID="TextBox2" CssClass="form-control"></asp:TextBox>
                                                                    </div>
                                                                </div>

                                                                <div class="col-md-1">
                                                                    <div class="form-group">
                                                                        <br />
                                                                        <asp:Button ID="btnView" OnClick="btnView_Click" runat="server" Text="View" CssClass="btn btn-primary" />

                                                                    </div>
                                                                </div>
                                                              

                                                            </div>





                                                            <%--<div class="row">
                                           
                                            <div class="col-md-4">
                                                <div class="form-group">--%>
                                                            <%-- <label>Claim Generation</label>--%>
                                                            <asp:TextBox ID="txtClaimGeneration" runat="server" class="form-control" placeholder="Claim Generation" Visible="false"></asp:TextBox>
                                                            <%-- </div>
                                            </div>
                                        </div>--%>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>


                                                      <asp:Panel ID="pngv" runat="server" ScrollBars="Both">
                                                                    <asp:GridView runat="server" UseAccessibleHeader="true" HeaderStyle-HorizontalAlign="Justify" CssClass="table table-striped table-bordered" ID="gvViewGrid" AutoGenerateColumns="false" AllowSorting="true" PageSize="5">

                                                                        <Columns>
                                                                            <asp:TemplateField HeaderText="CustomerID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" AccessibleHeaderText="CustomerID">
                                                                                <ItemTemplate>
                                                                                    <asp:Label runat="server" ID="lblCustomerID" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerID") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderText="CustomerName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" AccessibleHeaderText="CustomerName">
                                                                                <ItemTemplate>
                                                                                    <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderText="ModelID" AccessibleHeaderText="ModelID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                                <ItemTemplate>
                                                                                    <asp:Label runat="server" ID="lblQuotationNo" Text='<%#DataBinder.Eval(Container.DataItem,"ModelID") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderText="Quantity" AccessibleHeaderText="Quantity">
                                                                                <ItemTemplate>
                                                                                    <asp:Label runat="server" ID="lblQuantity" Text='<%#DataBinder.Eval(Container.DataItem,"Quantity") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>



                                                                            <asp:TemplateField HeaderText="NetAmountPerUnit" AccessibleHeaderText="NetAmountPerUnit">
                                                                                <ItemTemplate>
                                                                                    <asp:Label runat="server" ID="lblNetAmountPerUnit" Text=' <%# DataBinder.Eval(Container.DataItem,"NetAmountPerUnit") %>'></asp:Label>

                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>



                                                                            <asp:TemplateField HeaderText="average consumption" AccessibleHeaderText="average consumption">
                                                                                <ItemTemplate>
                                                                                    <asp:Label runat="server" ID="lblaverageconsumption" Text=' <%# DataBinder.Eval(Container.DataItem,"average consumption") %>'></asp:Label>

                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>




                                                                        </Columns>
                                                                    </asp:GridView>
                                                                </asp:Panel>
                                                    <br />
                                                    <asp:Button runat="server" ID="btnSubmit" OnClick="btnSubmit_Click" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" />


                                                </div>
                                            </div>
                                        </div>


                                    </div>
                                </div>

                                 <header class="panel-heading">
                                    Competetors Data   Gridview    
                                </header>


                                <asp:Panel ID="Panel1" runat="server" ScrollBars="Both">
                                    <asp:GridView runat="server" UseAccessibleHeader="true" HeaderStyle-HorizontalAlign="Justify" CssClass="table table-striped table-bordered" ID="gvComsumtion" AutoGenerateColumns="false" AllowSorting="true" PageSize="5">

                                        <Columns>


                                            <asp:TemplateField HeaderText="Dealer Name" AccessibleHeaderText="Dealer Name">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDealerName" Text='<%# DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>

                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Customer ID" AccessibleHeaderText="Customer ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblCustomerID" Text=' <%# DataBinder.Eval(Container.DataItem,"CustomerID") %>'></asp:Label>

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Price" AccessibleHeaderText="Price">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblPrice" Text=' <%# DataBinder.Eval(Container.DataItem,"Price") %>'></asp:Label>

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Vat" AccessibleHeaderText="Vat">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblVat" Text=' <%# DataBinder.Eval(Container.DataItem,"VAT") %>'></asp:Label>

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Volume" AccessibleHeaderText="Volume">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblVolume" Text=' <%# DataBinder.Eval(Container.DataItem,"Volume") %>'></asp:Label>

                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Product Name" AccessibleHeaderText="Product Name" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblProductName" Text=' <%# DataBinder.Eval(Container.DataItem,"ProductName") %>'></asp:Label>

                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>

                                <div class="panel-body">



                                    <div class="row">



                                        <div class="panel-body">
                                            <div class="adv-table">

                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" Visible="false" runat="server" ID="gvDiscountRequestApprovalList"
                                                    AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowCommand="gvDiscountRequestApprovalList_RowCommand" OnRowDataBound="gvDiscountRequestApprovalList_RowDataBound">
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Id" SortExpression="Id" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Id">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblId" Text='<%#DataBinder.Eval(Container.DataItem,"Id") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Customer Name" SortExpression="Customer Name" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Customer Name">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Description" SortExpression="Description" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Description">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Discount Name" SortExpression="Discount Name" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Discount Name">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDiscountName" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Discount Type" SortExpression="Discount Type" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Discount Type">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDiscountType" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountType") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Discount Value" SortExpression="Discount Value" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="Discount Value">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDiscountValue" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountValue") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="From Date" SortExpression="From Date" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="From Date">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblFromDate" Text='<%#DataBinder.Eval(Container.DataItem,"FromDate") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="To Date" SortExpression="To Date" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="To Date">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblToDate" Text='<%#DataBinder.Eval(Container.DataItem,"ToDate") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Status" SortExpression="Status" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="Status">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Approve" SortExpression="Approve" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="Approve">
                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="Approve" CommandArgument='<%# Eval("Id") %>' CausesValidation="false" runat="server" Visible="false" ID="lnkApprove" Text="Approve"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Reject" SortExpression="Reject" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="Reject">
                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="Reject" CommandArgument='<%# Eval("Id") %>' runat="server" Visible="false" CausesValidation="false" ID="lnkReject" Text="Reject"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>
                                                </asp:GridView>

                                                </script>
                                            </div>
                                        </div>



                                    </div>
                                </div>




                            </div>


                        </div>
                    </div>


                </div>


            </section>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">

        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtStartdate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_TextBox1").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_TextBox2").datepick({ dateFormat: 'dd M yyyy' });

        };
        function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();

        }
        function ItemSelected(sender, e) {
            $get("<%=hfItemID.ClientID %>").value = e.get_value();
        }

    </script>

</asp:Content>


