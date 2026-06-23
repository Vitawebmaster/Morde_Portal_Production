<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ShipToList.aspx.cs" Inherits="CEMS.WebView.ShipToList" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/tempStyleSheet.css" rel="stylesheet">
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

        .modalBackground {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }

        .listItem {
            color: #191919;
        }

        .itemHighlighted {
            background-color: #ADD6FF;
        }

        .modalPopup {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 550px;
            height: 250px;
        }

        .completionList {
            border: solid 1px Gray;
            margin: 0px;
            padding: 3px;
            height: 200px;
            overflow: auto;
            background-color: #FFFFFF;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="shipto" runat="server"></asp:ScriptManager>
     <section class="content" style="overflow-x:scroll !important;">
    <div class="wrapper">
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <header class="panel-heading">
                        Ship To List                    
            <span class="tools pull-right">
                <asp:Button runat="server" ID="btnAdd" Text="+Add New" class="btn btn-primary" OnClick="btnAdd_Click" />
                <asp:Button runat="server" ID="btnDelete" ValidationGroup="vgSubmit" Text="Delete" CssClass="btn btn-primary" OnClick="btnDelete_Click" />
            </span>
                    </header>
                    <div class="panel-body">
                        <div class="adv-table">
                            <div class="display table table-striped" align="center">
                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvShiptTo" OnRowCommand="gvShiptTo_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true">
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
                                        <asp:TemplateField HeaderText="Ship To ID" AccessibleHeaderText="Ship To ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblShipTOID" Text='<%#DataBinder.Eval(Container.DataItem,"ShipTOID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Customer ID" AccessibleHeaderText="Customer ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblCustomerID" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ship To Name" AccessibleHeaderText="Ship To Name">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblShipToName" Text='<%#DataBinder.Eval(Container.DataItem,"ShipToName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Customer Name" AccessibleHeaderText="CustomerName">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Address1" AccessibleHeaderText="Address1">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAddress1" Text='<%#DataBinder.Eval(Container.DataItem,"Address1") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Address2" AccessibleHeaderText="Address2">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAddress2" Text='<%#DataBinder.Eval(Container.DataItem,"Address2") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Location" AccessibleHeaderText="Location">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblLocation" Text='<%#DataBinder.Eval(Container.DataItem,"Location") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="StateID" AccessibleHeaderText="StateID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblStateID" Text='<%#DataBinder.Eval(Container.DataItem,"StateID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="State" AccessibleHeaderText="State">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblState" Text='<%#DataBinder.Eval(Container.DataItem,"State") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="District ID" AccessibleHeaderText="District ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDistrictID" Text='<%#DataBinder.Eval(Container.DataItem,"DistrictID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="District" AccessibleHeaderText="District">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblname" Text='<%#DataBinder.Eval(Container.DataItem,"name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Mobile No" AccessibleHeaderText="Mobile No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblMobilNo" Text='<%#DataBinder.Eval(Container.DataItem,"MobilNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="Phone No" AccessibleHeaderText="Phone No" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblPhonNo" Text='<%#DataBinder.Eval(Container.DataItem,"PhonNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                            <ItemTemplate>
                                                <asp:LinkButton CommandName="Edit" CommandArgument='<%# Eval("ShipTOID") %>' runat="server" CausesValidation="false" ID="lnkEdit" Text="Edit" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                    </div>
                    <asp:Panel ID="pnlParts" runat="server"
                    CssClass="modalPopup" align="center" Style="display: block">
                    <div
                        style="margin-left: auto; margin-right: 10px; margin-bottom: 10px; text-align: left">
                        <table
                            style="border: thin 1px black; width: 100%; height: 100%; margin: 0 auto;">

                            <tr>

                                <td>

                                    <div class="modal-body">

                                        <h3>

                                            <p>ShipTo Record Deleted Successfully done</p>

                                        </h3>

                                    </div>

                                    <div class="modal-footer">

                                        <asp:Button runat="server" class="btn btn-primary"
                                            Text="OK" ID="btnok" data-dismiss="modal"
                                            OnClick="btnok_Click" />

                                    </div>

                                </td>

                            </tr>

                        </table>
                    </div>
                </asp:Panel>
                <asp:Button ID="btnShow" runat="server" Text="Show Modal Popup" CssClass="hideGridColumn" />

                <!-- ModalPopupExtender -->
                <cc1:ModalPopupExtender ID="mp1" runat="server" PopupControlID="pnlParts" TargetControlID="btnShow"
                    BackgroundCssClass="modalBackground">
                </cc1:ModalPopupExtender>
                </section>
            </div>
        </div>
    </div>
         </section>
    <script type="text/javascript">

        $(function () {
            $(".no-print").hide();
            // $(".stepwizard").hide(); ///use for hide the stepwizard
            $("#ctl00_ContentPlaceHolder1_gvShiptTo").dataTable();
            //$("#example1").dataTable();
            $('#gvShiptTo').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });


        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvShiptTo').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        if (document.layers) {
            //Capture the MouseDown event.
            document.captureEvents(Event.MOUSEDOWN);

            //Disable the OnMouseDown event handler.
            $(document).mousedown(function () {
                return false;
            });
        }
        else {
            //Disable the OnMouseUp event handler.
            $(document).mouseup(function (e) {
                if (e != null && e.type == "mouseup") {
                    //Check the Mouse Button which is clicked.
                    if (e.which == 2 || e.which == 3) {
                        //If the Button is middle or right then disable.
                        return false;
                    }
                }
            });
        }

        if (document.layers) {
            //Capture the MouseDown event.
            document.captureEvents(Event.MOUSEDOWN);

            //Disable the OnMouseDown event handler.
            $(document).mousedown(function () {
                return false;
            });
        }
        else {
            //Disable the OnMouseUp event handler.
            $(document).mouseup(function (e) {
                if (e != null && e.type == "mouseup") {
                    //Check the Mouse Button which is clicked.
                    if (e.which == 2 || e.which == 3) {
                        //If the Button is middle or right then disable.
                        return false;
                    }
                }
            });
        }


    </script>
</asp:Content>
