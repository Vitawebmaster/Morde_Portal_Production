<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="CityMaster.aspx.cs" Inherits="CEMS.WebView.CityMaster" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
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

   
    <style type="text/css">
        .auto-style1 {
            height: 39px;
        }
    </style>
 
   
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:HiddenField runat="server" ID="hfCityId" />
    <asp:HiddenField runat="server" ID="hfchkEdit" />
               <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
    <div class="wrapper"  style="overflow-x: scroll">
        <div class="row">
            <div class="col-md-12">
                <div class="panel">

                    <%-- <section class="content">--%>
                    <%--<div class="row" style="margin: 0; padding: 0;">--%>
                    <%-- <div class="box box-primary">--%>
                    <%--<div class="box-header">--%>
                    <%-- <div>--%>


                    <%--<div class="col-lg-12">--%>
                    <!-- Bill to Start -->
                    <%-- <div class="col-sm-4">
                                <div class="form-group">
                                    <asp:Label ID="lblCityMaster" runat="server" Text="City Master" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                                </div>
                            </div>--%>

                    <header class="panel-heading">

                        <span class="tools pull-right">



                            <%-- <div class="col-sm-12">--%>
                            <%--<div class="box box-primary">--%>

                            <%--<div class="box-footer col-sm-2">--%>
                            <%--<a data-toggle="collapse" data-parent="#accordion" href="#collapseTwo">
                                     <asp:Button runat="server" class="btn btn-primary" ID="btnAdd" Text="Add New" OnClientClick="return CheckSelection(this.id)" />
                                         </a>--%>
                            <%--<input type="button" value="Add New" id="btnAdd" class="btn btn-new" />--%>
                            <%--</div>--%>
                           <%-- <button class="btn btn-new" type="button" data-toggle="collapse" runat="server" id="btnAdd" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                             <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>




                            <%--<div class="form-group">
                                        &nbsp;
                                       
                                    </div>--%>
                            <%--<div class="form-group">
                                        &nbsp;
                                       
                                    </div>--%>
                            <%--</div>--%>
                            <%--</div>--%>
                        </span>
                        <br />
                    </header>


                    <%-- </div>--%>



                    <%--<div id="divCity">--%>
                    <div class="panel-body collapse" id="collapseExample">
                        <%--class="container_order"--%>

                        <asp:UpdatePanel runat="server"  ID="upRM">
                            <ContentTemplate>
                                <%--<div class="box-body">--%>
                                <form role="form" class="forms-title">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>State</label>

                                                <asp:DropDownList runat="server" AutoPostBack="true" ID="ddlState" class="form-control" OnSelectedIndexChanged="ddlState_SelectedIndexChanged"></asp:DropDownList>
                                                <%--<cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetName"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="ddlState"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>--%>

                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" SetFocusOnError="true" ErrorMessage="**" InitialValue="Select" ControlToValidate="ddlState"  runat="server" ValidationGroup="vgSubmit" />
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>State SAP ID</label>

                                                <asp:TextBox class="TextBox" Enabled="false" runat="server" ID="txtStateSAPID" CssClass="form-control" />
                                                 
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>City Name</label>

                                                <asp:TextBox class="TextBox" runat="server" ID="txtCityName" CssClass="form-control" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" SetFocusOnError="true" ErrorMessage="**" ControlToValidate="txtCityName"  runat="server" ValidationGroup="vgSubmit" />
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>City SAP ID</label>

                                                <asp:TextBox class="TextBox" runat="server" ID="txtCityID" CssClass="form-control" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" SetFocusOnError="true" ErrorMessage="**" ControlToValidate="txtCityID"  runat="server" ValidationGroup="vgSubmit" />
                                            </div>
                                        </div>

                                    </div>
                                    <%--</div>--%>
                                </form>
                            </ContentTemplate>
                        </asp:UpdatePanel>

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
                            <%--<asp:GridView ID="gvExpenseApproveReject" runat="server" BorderColor="#0073bf" HeaderStyle-Font-Size="Medium" Font-Size="Medium" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">--%>
                            <asp:GridView runat="server" Width="100%" CssClass="table table-bordered table-striped " ID="gvCity" OnRowCommand="gvCity_RowCommand" UseAccessibleHeader="true" AutoGenerateColumns="false">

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



                                    <asp:TemplateField HeaderText="Id" AccessibleHeaderText="Id" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblId" Text='<%#DataBinder.Eval(Container.DataItem,"Id") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="State Name" AccessibleHeaderText="StateName">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblStateName" Text='<%#DataBinder.Eval(Container.DataItem,"StateName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Region Code" AccessibleHeaderText="Region Code">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblRegionCode" Text='<%#DataBinder.Eval(Container.DataItem,"RegionCode") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="City Code" AccessibleHeaderText="CityCode">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCityCode" Text='<%#DataBinder.Eval(Container.DataItem,"CityCode") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="City Name" AccessibleHeaderText="CityName">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCityName" Text='<%#DataBinder.Eval(Container.DataItem,"CityName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblStateStatus" Text=' <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkEdit" CommandName="cmdEdit" Text="Edit" CausesValidation="false" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' runat="server"></asp:LinkButton>
                                            <%--<asp:ImageButton ID="lnkEdit" CommandName="cmdEdit" CausesValidation="false" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' class="fa fa-edit" runat="server" />--%>
                                        </ItemTemplate>
                                        <ItemStyle />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </section>
            </div>
        </div>
    </div>

    <%--</div>--%>

    <script type="text/javascript">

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

            



            $(function () {

                $(".no-print").hide();
                // $(".stepwizard").hide(); ///use for hide the stepwizard
                $("#ctl00_ContentPlaceHolder1_gvCity").dataTable();
                //$("#example1").dataTable();
                $('#gvCity').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });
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
            $('#ctl00_ContentPlaceHolder1_gvCity').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
      
    </script>


</asp:Content>

