<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CreateNationalTarget.aspx.cs" Inherits="CEMS.WebView.CreateNationalTarget" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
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
    <asp:ScriptManager runat="server" ID="scriptManager1"></asp:ScriptManager>
       
    <asp:UpdatePanel runat="server" ID="upNationalTarget" UpdateMode="Conditional">
        <ContentTemplate>
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            <div class="wrapper">
                <div class="row">
                    <div class="col-md-12">
                        <section class="panel">
                            <div class="panel-body">

                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                         <label>Target Name</label>
                                            <asp:TextBox runat="server" ID="txtId" Text="0" Visible="false" />
                                            <asp:TextBox runat="server" ID="txtTargetName" CssClass="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" SetFocusOnError="true" ErrorMessage="**" ControlToValidate="txtTargetName" runat="server" ValidationGroup="vgSubmit" />
                                        </div>
                                    </div>
                                </div>
                              
                                <div class="row">
                                     <div class="col-md-2">
                                        <div class="form-group">
                                            <label>From Month</label>
                                            <asp:DropDownList ID="ddlFromMonth" runat="server" CssClass="form-control"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" SetFocusOnError="true" InitialValue="0" ErrorMessage="**" ControlToValidate="ddlFromYear" runat="server" ValidationGroup="vgSubmit" />
                                        </div>
                                    </div>

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>From Year</label>
                                            <asp:DropDownList ID="ddlFromYear" runat="server" CssClass="form-control"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" SetFocusOnError="true" InitialValue="0" ErrorMessage="**" ControlToValidate="ddlFromYear" runat="server" ValidationGroup="vgSubmit" />
                                        </div>
                                    </div>

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>To Month</label>
                                            <asp:DropDownList ID="ddlToMonth" runat="server" CssClass="form-control"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" SetFocusOnError="true" InitialValue="0" ErrorMessage="**" ControlToValidate="ddlFromYear" runat="server" ValidationGroup="vgSubmit" />
                                        </div>
                                    </div>

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>To Year</label>
                                            <asp:DropDownList ID="ddlToYear" runat="server" CssClass="form-control"></asp:DropDownList>
                                               <asp:RequiredFieldValidator ID="RequiredFieldValidator4" SetFocusOnError="true" InitialValue="0" ErrorMessage="**" ControlToValidate="ddlToYear" runat="server" ValidationGroup="vgSubmit" />
                                        </div>
                                    </div>
                                        <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Status</label>
                                            <asp:DropDownList ID="ddlMethod" runat="server" CssClass="form-control"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" SetFocusOnError="true" InitialValue="0" ErrorMessage="**" ControlToValidate="ddlMethod" runat="server" ValidationGroup="vgSubmit" />
                                        </div>
                                    </div>
                                        <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Level</label>
                                            <asp:DropDownList ID="ddlLevel" runat="server" CssClass="form-control"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" SetFocusOnError="true" InitialValue="0" ErrorMessage="**" ControlToValidate="ddlLevel" runat="server" ValidationGroup="vgSubmit" />
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                

                                

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Metric Ton</label><%--Last Year Tonn--%>
                                            <asp:TextBox ID="txtLastYearTonn" runat="server" CssClass="form-control"></asp:TextBox>

                                        </div>
                                    </div>


                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Target Metric Ton</label>
                                            <asp:TextBox ID="txtCurrentYearTonn" runat="server" OnTextChanged="txtCurrentYearTonn_TextChanged" AutoPostBack="true" CssClass="form-control"></asp:TextBox>
  </div>
                                    </div>
                                      <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Distributor Metric Ton<label><%--Modify Tonns--%>
                                            <asp:TextBox ID="txtModifyTonn" runat="server" CssClass="form-control"></asp:TextBox>

                                        </div>
                                    </div>
                                           <div class="col-md-1">
                                        <div class="form-group">
                                         
                                            <br />
                                            <asp:Button runat="server" CssClass="btn btn-primary" Text="Show Data" ID="ShowData" OnClick="ShowData_Click"></asp:Button>

                                        </div>
                                    </div>
                                                                          <div class="col-md-1">
                                                <div class="form-group">
                                                
                                                    <br />
                                                    <asp:Button ID="btnSubmit" CssClass="btn btn-primary" Visible ="false" Text="Save" runat="server" OnClick="btnSubmit_Click" ValidationGroup="vgSubmit" />
                                                </div>
                                            </div>
                                    <div class="col-md-1">
                                        <div class="form-group">
                                         
                                            <br />
                                            <asp:Button runat="server" CssClass="btn btn-primary" Visible="false" Text="CalculateLY" ID="btnLYPer" OnClick="btnLYPer_Click"></asp:Button>
                                        </div>
                                    </div>

  </div>
                              
                              
                             

                                <div class="row">
                                    <div class="col-md-12">
                                        <asp:Repeater runat="server" ID="rptMyCart" OnItemDataBound="rptMyCart_ItemDataBound">
                                            <HeaderTemplate>
                                                <table class="table table-bordered table-striped">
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
                                                            <th colspan="2" class="text-center">% Growth</th>
                                                        </tr>
                                                    </thead>
                                                    <thead>
                                                        <tr>
                                                            <th class="text-center">ItemID</th>

                                                            <th class="text-center">Products</th>
                                                            <th class="text-center">Product Code</th>
                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>
                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>
                                                            <th class="text-center" style="display:none;">LY %</th>
                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                             <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                        </tr>

                                                    </thead>
                                            </HeaderTemplate>
                                            <ItemTemplate>

                                                <tr>
                                                    <td class="text-center">
                                                        <asp:Label ID="lblItemID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ProductID") %>' /></td>
                                                    <asp:Label runat="server" Visible="false" ID="lblItemID1" class="text-center" Text='<%#DataBinder.Eval(Container.DataItem,"ProductID") %>' />
                                                    <td class="text-align:right""><%# DataBinder.Eval(Container, "DataItem.Description")%></td>
                                                    <td class="text-align:right""><%# DataBinder.Eval(Container, "DataItem.ItemNo")%></td>

                                                    <td class="text-align:right">
                                                        <asp:Label ID="lblPrevious2Tonns" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Tonns2") %>' /></td>

                                                    <td class="text-align:right">

                                                        <asp:Label ID="lblPrevious2Revenue" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Revenue2") %>' /></td>

                                                    <td class="text-align:right">
                                                        <asp:Label ID="lblPrevious1Tonns" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Tonns1") %>' /></td>

                                                    <td class="text-align:right">
                                                        <asp:Label ID="lblPrevious1Revenue" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Revenue1") %>' /></td>

                                                    <%--<td class="text-right"><%# DataBinder.Eval(Container, "DataItem.Tonns2")%></td>
                                                    --%>

                                                    <td style="text-align: right;display:none;">
                                                        <asp:Label ID="lblLastYear" Visible="false" runat="server" /></td>

                                                    <td style="text-align: right">
                                                        <asp:TextBox runat="server" type="text" ID="txtTonns"  OnTextChanged="txtTonns_TextChanged" AutoPostBack="true" Style="text-align: right" /></td>


                                                    <td style="text-align: right">
                                                        <asp:TextBox runat="server" type="text" ID="txtRevenue" Enabled="false" Style="text-align: right" /></td>


                                                     <td style="text-align: right">
                                                        <asp:Label ID="lblGtonns" runat="server" /></td>

                                                     <td style="text-align: right">
                                                        <asp:Label ID="lblGRevenue" runat="server" /></td>

                                                </tr>

                                            </ItemTemplate>

                                            <FooterTemplate>
                                                </table>
                                            </FooterTemplate>

                                        </asp:Repeater>

                                        <br />
                                    </div>
                                </div>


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

        $(document).ready(function () {


        });

    </script>

</asp:Content>
