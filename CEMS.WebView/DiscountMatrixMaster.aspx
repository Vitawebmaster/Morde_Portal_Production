<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DiscountMatrixMaster.aspx.cs" Inherits="CEMS.WebView.DiscountMatrixMaster" EnableEventValidation="false" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>

    <section class="content" style="overflow-x: scroll">

        <asp:HiddenField runat="server" ID="hfDiscountID" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <asp:HiddenField runat="server" ID="hfItemID" />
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
                            MFPL Discount Matrix
                            <span class="title-tools pull-right">
                                <div class="col-md-1 ">
                                    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel2" DisplayAfter="0">
                                        <ProgressTemplate>

                                            <img src="Images/ajax-loader.gif" />

                                        </ProgressTemplate>
                                    </asp:UpdateProgress>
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
                                                        <asp:TextBox ID="txtProductCode" runat="server" class="form-control" Font-Size="X-Large" placeholder="Product Code" OnTextChanged="txtProductCode_TextChanged" Height="50px" AutoPostBack="true"></asp:TextBox></h4>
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
                                                        <asp:TextBox ID="txtProductDescription" Enabled="false" runat="server" class="form-control" Font-Size="X-Large" OnTextChanged="txtDiscription_TextChanged" AutoPostBack="true" placeholder="Product Description" Height="50px"></asp:TextBox></h4>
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
                                                    <asp:DropDownList runat="server" ID="ddlSegment2" OnSelectedIndexChanged="ddlSegment2_SelectedIndexChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>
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
                                                    <asp:DropDownList runat="server" ID="ddlCustomerName" AutoPostBack="true" class="form-control" OnSelectedIndexChanged="ddlCustomerName_SelectedIndexChanged"></asp:DropDownList>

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




                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />


                            </div>
                        </div>
                    </div>


                </div>
            </div>


            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <%--<header class="panel-heading">
                            MFPL Discount Matrix List
                            <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>
                        </header>--%>


                        <div class="panel-body">
                            <div class="adv-table">

                                <div class="display table table-striped" align="center" style="overflow: auto">
                                    <%--  <div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                    </div>--%>
                                    <asp:Panel ID="panel1" runat="server" ScrollBars="Both">
                                        <asp:GridView runat="server" CssClass="table table-striped table-bordered" ID="gvDiscount" AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowCommand="gvDiscount_RowCommand">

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


                                                <asp:TemplateField HeaderText="Discount ID" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Discount ID">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDiscountID" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>



                                                <asp:TemplateField HeaderText="Discount By" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Discount By">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                        <asp:HiddenField runat="server" ID="hfDiscountBy" Value='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:HiddenField>
                                                        <asp:Label runat="server" Visible="false" ID="lblDiscountBy" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountBy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Discount Category" HeaderStyle-CssClass="text-center"  AccessibleHeaderText="Discount Category">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfDiscountCategory" Value='<%#DataBinder.Eval(Container.DataItem,"DiscountCategoryID") %>'></asp:HiddenField>
                                                        <asp:Label runat="server" ID="lblDiscountCategory" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountCategory") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Product Code" HeaderStyle-CssClass="text-center"  AccessibleHeaderText="Product Code">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfItemID" Value='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>'></asp:HiddenField>
                                                        <asp:Label runat="server" ID="lblProductCode" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Product Discription" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Product Discription">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblProductDiscription" Text='<%#DataBinder.Eval(Container.DataItem,"ProductDescription") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Discount Name" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Discount Name">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDiscountName" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Discount Type" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Discount Type">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfDiscountType" Value='<%#DataBinder.Eval(Container.DataItem,"DiscountTypeID") %>'></asp:HiddenField>
                                                        <asp:Label runat="server" ID="lblDiscountType" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountType") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Discount Value" ItemStyle-CssClass="text-right" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Discount Value">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDiscountValue" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountValue") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Assign To" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Assign To">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfAssignTo" Value='<%#DataBinder.Eval(Container.DataItem,"AssignToID") %>'></asp:HiddenField>
                                                        <asp:Label runat="server" ID="lblAssignTo" Text='<%#DataBinder.Eval(Container.DataItem,"AssignTo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Assignment Value" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Assignment Value">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblAssignmentValue" Text='<%#DataBinder.Eval(Container.DataItem,"AssignmentValue") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Claim Generation" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Claim Generation">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblClaimGeneration" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimGeneration") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Start Date" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Start Date">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblStartdate" Text='<%#DataBinder.Eval(Container.DataItem,"Startdate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="End Date" HeaderStyle-CssClass="text-center" AccessibleHeaderText="End Date">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblEndDate" Text='<%#DataBinder.Eval(Container.DataItem,"EndDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Status">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblRegionStatus" Text=' <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Edit">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="imbtngvProspectus" CommandName="cmdEdit" CausesValidation="false" Text="Edit" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' ImageUrl="~/Images/icon-edit.png" runat="server"></asp:LinkButton>
                                                        <%--<asp:ImageButton ID="imbtngvProspectus" CommandName="cmdEdit" CausesValidation="false" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' ImageUrl="~/Images/icon-edit.png" runat="server" />--%>
                                                    </ItemTemplate>
                                                    <ItemStyle />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>

                    </section>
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

        };
        $("#collapseExample").hide();

        $(document).ready(function () {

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





            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvDiscount").dataTable();
            $('#gvUser').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });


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

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDiscount').find("input:checkbox").each(function () {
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

        function Comma(Num) { //function to add commas to textboxes
            Num += '';
            Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
            Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
            x = Num.split('.');
            x1 = x[0];
            x2 = x.length > 1 ? '.' + x[1] : '';
            var rgx = /(\d+)(\d{3})/;
            while (rgx.test(x1))
                x1 = x1.replace(rgx, '$1' + ',' + '$2');
            return x1 + x2;
        }

    </script>

    <%--<script type="text/javascript">
        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtStartdate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });

        };

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDiscount').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        $(document).ready(function () {



            $("#divDiscount").hide();


            $("#ctl00_ContentPlaceHolder1_txtStartdate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });


            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#divDiscount").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#divDiscount").hide();

            }
        });

        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $(this).val("Cancel");
                $("#divDiscount").show();
            }
            else {
                $(this).val("Add New");
                $("#divDiscount").hide();
            }

        });




        $(".no-print").hide();
        $("#ctl00_ContentPlaceHolder1_gvDiscount").dataTable();
        $('#gvUser').dataTable({
            "bPaginate": true,
            "bLengthChange": false,
            "bFilter": false,
            "bSort": true,
            "bInfo": true,
            "bAutoWidth": false
        });




    </script>--%>
</asp:Content>
