<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ASMFeedBack.aspx.cs" Inherits="CEMS.WebView.ASMFeedBack" %>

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

        input {
            text-align: right;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="sccript" runat="server" EnablePageMethods="true"></asp:ScriptManager>
    <asp:HiddenField ID="hftarget" runat="server" />
    <asp:HiddenField ID="hfasmname" runat="server" />

    <asp:UpdatePanel runat="server" ID="upAsmTarget">
        <ContentTemplate>
            <div class="wrapper">

                <div class="row">
                    <div class="col-md-12">
                        <section class="panel">
                            <div class="panel-body">
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label>
                                                Target Name
                                            </label>
                                            <asp:TextBox runat="server" ID="txtId" Text="0" Visible="false" />

                                            <asp:DropDownList CssClass="form-control" runat="server" ID="ddlTargetName"></asp:DropDownList>
                                            <%-- <asp:RequiredFieldValidator ID="rfvTargetName" SetFocusOnError="true" ErrorMessage="**" ControlToValidate="ddlTargetName" runat="server" ValidationGroup="vgSubmit" />--%>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>From Month</label>
                                            <asp:DropDownList ID="ddlFromMonth" Enabled="false" runat="server" CssClass="form-control"></asp:DropDownList>

                                        </div>
                                    </div>

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>From Year</label>
                                            <asp:DropDownList CssClass="form-control" Enabled="false" runat="server" ID="ddlFromYear"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>To Month</label>
                                            <asp:DropDownList ID="ddlToMonth" runat="server" CssClass="form-control" Enabled="false"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>To Year</label>
                                            <asp:DropDownList CssClass="form-control" Enabled="false" runat="server" ID="ddlToYear"></asp:DropDownList>
                                        </div>
                                    </div>
                                        <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Level</label>

                                            <asp:DropDownList CssClass="form-control" runat="server" ID="ddlLevel"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>ASM Name</label>

                                            <asp:DropDownList CssClass="form-control" runat="server" ID="ddlAsm"></asp:DropDownList>
                                        </div>
                                    </div>

                                   
                                </div>

                                <div class="row">
                                     <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Status</label>
                                            <asp:DropDownList CssClass="form-control" runat="server" ID="ddlStatus"></asp:DropDownList>
                                        </div>
                                    </div>
                                



                                    <div class="col-md-1">
                                        <div class="form-group">
                                      
                                            <br />
                                            <asp:Button class="btn btn-primary" Text="ShowData" runat="server" ID="btnShowData" OnClick="btnShowData_Click" />
                                        </div>
                                    </div>

                                      <div class="col-md-1">
                                            <div class="form-group">
                                               
                                                <br />
                                                <asp:Button ID="btnSubmit" Visible="false" class="btn btn-primary" ValidationGroup="vgSubmit" Text="Save" OnClick="btnSubmit_Click" runat="server" />
                                            </div>
                                        </div>
                                </div>

                                <%--  <div class="row">
                                    <div class="col-md-1">
                                        <div class="form-group">
                                            <label>&nbsp</label>
                                            <br />
                                            <asp:Button ID="btnCheckIn" class="btn btn-primary" OnClick="btnCheckIn_Click" Text="CheckIn" runat="server" />
                                        </div>
                                    </div>

                                    <div class="col-md-1">
                                        <div class="form-group">
                                            <label>&nbsp</label>
                                            <br />
                                            <asp:Button class="btn btn-primary" Text="CheckOut" OnClick="btnCheckOut_Click" runat="server" ID="btnCheckOut" />
                                        </div>
                                    </div>
                                </div>--%>
                                <br />


                                <div class="row">

                                    <div class="adv-table" style="overflow-y: scroll;">

                                        <asp:Repeater runat="server" ID="rptAsmtarget" OnItemDataBound="rptAsmtarget_ItemDataBound">
                                            <HeaderTemplate>

                                                <table class="table table-bordered table-striped" id="Table1" cellspacing="0" rules="all" border="1" style="border-collapse: collapse;">
                                                    <thead>
                                                        <tr>

                                                            <th class="text-center"></th>
                                                            <th class="text-center"></th>
                                                            <th class="text-center"></th>


                                                            <th colspan="2" class="text-center">
                                                                <asp:Label ID="lblPrevious1" runat="server"></asp:Label></th>
                                                            <th colspan="2" class="text-center">
                                                                <asp:Label ID="lblPrevious2" runat="server"></asp:Label></th>
                                                            <th colspan="2" class="text-center">Current Year</th>

                                                            <th colspan="2" class="text-center">
                                                                <asp:Label ID="lblAsmname" runat="server"></asp:Label></th>

                                                            <th colspan="2" class="text-center">ASM FeedBack</th>

                                                            <th colspan="2" class="text-center">% Growth</th>
                                                        </tr>

                                                    </thead>
                                                    <thead>
                                                        <tr>

                                                            <th class="text-center">ItemID</th>

                                                            <th class="text-center" width="300px">Products</th>
                                                            <th class="text-center" width="200px">Product Code</th>

                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                            <%--      <th class="text-center">Balance %</th>
                                                            <th class="text-center">%</th>--%>
                                                            <th class="text-center">LYTonns</th>
                                                            <th class="text-center">LYRevenue</th>

                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>
                                                        </tr>

                                                    </thead>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <tbody>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblItemID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ProductID") %>' /></td>
                                                        <asp:Label runat="server" Visible="false" ID="lblItemID1" class="text-center" Text='<%#DataBinder.Eval(Container.DataItem,"ProductID") %>' />

                                                        <td class="text-center" width="300px">
                                                            <asp:Label ID="lblDescription" Width="300px" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' /></td>

                                                        <td class="text-center" width="200px">
                                                            <asp:Label ID="lblItemNo" Width="200px" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>' /></td>


                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblPrevious2Tonns" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Tonns2") %>' /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblPrevious2Revenue" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Revenue2") %>' /></td>

                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblPrevious1Tonns" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Tonns1") %>' /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblPrevious1Revenue" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Revenue1") %>' /></td>

                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblCurrentYearTonns" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CurrentTonns") %>' /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblCurrentYearRevenue" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CurrentRevenue") %>' /></td>


                                                        <%--                             <td class="text-align:right">
                                                            <asp:TextBox runat="server" size="5px" type="text" ID="txtBalancePercentage" Enabled="false" AutoPostBack="true" />

                                                        </td>--%>

                                                        <%--  <td class="text-align:right">

                                                            <asp:TextBox runat="server" size="5px" type="text" ID="txtPercentage" Enabled="false" AutoPostBack="true" />--%>

                                                        <%--<asp:TextBox runat="server" size="5px" type="text" ID="txtPercentage" Enabled="false" OnTextChanged="txtPercentage_TextChanged" AutoPostBack="true" />
                                                            <asp:CompareValidator runat="server" ID="cmpToyear" ControlToValidate="txtPercentage" ControlToCompare="txtBalancePercentage" Operator="GreaterThanEqual" Type="Integer" ErrorMessage="****" ValidationGroup="vgSubmit" /><br />
                                                        --%>    </td>


                                                        <td class="text-align:right">

                                                            <asp:Label ID="lblASMTonn" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ASMTonns") %>' /></td>
                                                        </td>

                                                        <td class="text-align:right">

                                                            <asp:Label ID="lblASMRevenue" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ASMRevenue") %>' /></td>
                                                        </td>


                                                        <td class="text-align:right">

                                                            <asp:TextBox runat="server" type="text" ID="txtASMFeedBackTonn" OnTextChanged="txtASMFeedBackTonn_TextChanged" AutoPostBack="true" /></td>

                                                        <td class="text-align:right">

                                                            <asp:TextBox runat="server" type="text" ID="txtASMFeedBackRevenue" Enabled="false" /></td>

                                                        <td style="text-align: right">
                                                            <asp:Label ID="lblGtonns" runat="server" /></td>

                                                        <td style="text-align: right">
                                                            <asp:Label ID="lblGRevenue" runat="server" /></td>

                                                    </tr>
                                                </tbody>

                                            </ItemTemplate>
                                            <FooterTemplate>
                                                </table>
                                            </FooterTemplate>

                                        </asp:Repeater>
                                    </div>

                                </div>
                            </div>


                            <br />
                            <br />
                            <div class="row">
                                <div class="col-md-12">
                                    <span class="pull-right">
                                      
                                    </span>
                                </div>

                            </div>
                    </div>
                    </section>
                </div>
            </div>

            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <script type="text/javascript">
        function ClientItemSelected(sender, e) {
            $get("<%=hftarget.ClientID %>").value = e.get_value();
        }
    </script>
</asp:Content>
