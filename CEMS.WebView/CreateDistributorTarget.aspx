<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CreateDistributorTarget.aspx.cs" Inherits="CEMS.WebView.CreateDistributorTarget" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        input {
            text-align: right;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="script1" runat="server"></asp:ScriptManager>

    <asp:HiddenField runat="server" ID="hftarget" />
    <asp:HiddenField runat="server" ID="hfDistributor" />
            <asp:UpdatePanel ID="up1" runat="server">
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
                                    <asp:DropDownList CssClass="form-control" runat="server" ID="ddlTargetName" OnSelectedIndexChanged="ddlTargetName_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                </div>
                            </div>
                        </div>


                        <div class="row">

                            <div class="col-md-2">
                                <div class="form-group">
                                    <label>From Month</label>
                                    <asp:DropDownList ID="ddlFromMonth" runat="server" CssClass="form-control" Enabled="false"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-md-2">
                                <div class="form-group">
                                    <label>From Year</label>
                                    <asp:DropDownList CssClass="form-control" runat="server" ID="ddlFromYear" Enabled="false"></asp:DropDownList>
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
                                    <asp:DropDownList CssClass="form-control" runat="server" ID="ddlToYear" Enabled="false"></asp:DropDownList>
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
                                    <asp:DropDownList CssClass="form-control" runat="server" ID="ddlAsmName"></asp:DropDownList>
                                </div>
                            </div>
                        </div>


                        <div class="row">

                        

                            <div class="col-md-2">
                                <div class="form-group">
                                    <label>Distributor</label>
                                    <asp:DropDownList CssClass="form-control" runat="server" ID="ddlDistributorName"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-md-2">
                                <div class="form-group">
                                    <label>Status</label>
                                    <asp:DropDownList CssClass="form-control" runat="server" ID="ddlStatus"></asp:DropDownList>
                                </div>
                            </div>



                            <div class="col-md-1">
                                <div class="form-group">
                                    <label>&nbsp</label>
                                    <br />
                                    <asp:Button class="btn btn-primary" Text="ShowData" runat="server" ID="btnShowData" OnClick="btnShowData_Click" />
                                </div>
                            </div>
                              <div class="col-md-1">
                                                <div class="form-group">
                                                    <label>&nbsp</label>
                                                    <br />
                                                    <asp:Button ID="btnSubmit" Visible="false" class="btn btn-primary" Text="Save" OnClick="btnSubmit_Click" runat="server" ValidationGroup="vgSubmit" />
                                                </div>
                                            </div>

                        </div>
                        <br />

                
                                <div class="row">
                                    <div class="col-md-12">
                                        <%--<div class="adv-table" style="height: 600px; overflow-y: scroll;">--%>
                                        <div class="adv-table" style="overflow-y: scroll;">
                                            <asp:Repeater runat="server" ID="rptDistributortarget" OnItemDataBound="rptDistributortarget_ItemDataBound">
                                                <HeaderTemplate>

                                                    <table class="table table-bordered table-striped" id="example">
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

                                                                <th colspan="2" class="text-center">Distributor Lastyear</th>

                                                                <th colspan="2" class="text-center">
                                                                    <asp:Label ID="lblDistributorname" runat="server"></asp:Label></th>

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


                                                                <%--    <th class="text-center">%</th>--%>
                                                                <th class="text-center">Tonns</th>
                                                                <th class="text-center">Revenue</th>

                                                                <th class="text-center">Tonns</th>
                                                                <th class="text-center">Revenue</th>

                                                                <%--    <th class="text-center">Balance %</th>
                                                                <th class="text-center">%</th>--%>
                                                                <th class="text-center">LYTonns</th>
                                                                <th class="text-center">LYRevenue</th>


                                                                <th class="text-center">Tonns</th>
                                                                <th class="text-center">Revenue</th>

                                                            </tr>

                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tbody>
                                                        <tr>
                                                            <td class="text-center">
                                                                <asp:Label ID="lblItemID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ProductID") %>' /></td>
                                                            <asp:Label runat="server" Visible="false" ID="lblItemID1" class="text-center" Text='<%#DataBinder.Eval(Container.DataItem,"ProductID") %>' />

                                                            <td class="text-center" width="300px">
                                                                <asp:Label ID="lblDescription" Width="300px" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' /></td>

                                                            <td class="text-center" width="200px">
                                                                <asp:Label ID="lblItemNo" Width="200px" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>' /></td>



                                                            <td class="text-right">
                                                                <asp:Label ID="lblPrevious2Tonns" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Tonns2") %>' /></td>
                                                            <td class="text-right">
                                                                <asp:Label ID="lblPrevious2Revenue" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Revenue2") %>' /></td>

                                                            <td class="text-right">
                                                                <asp:Label ID="lblPrevious1Tonns" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Tonns1") %>' /></td>
                                                            <td class="text-right">
                                                                <asp:Label ID="lblPrevious1Revenue" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Revenue1") %>' /></td>
                                                            <%--  <td class="text-right">
                                                                <asp:Label ID="lblAsmPercentage" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Percentage") %>' /></td>--%>

                                                            <td class="text-right">
                                                                <asp:Label ID="lblCurrentYearTonns" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CurrentTonns") %>' /></td>
                                                            <td class="text-right">
                                                                <asp:Label ID="lblCurrentYearRevenue" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CurrentRevenue") %>' /></td>


                                                            <td class="text-right">
                                                                <asp:Label ID="lblDistributorlytonns" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DistributorLastyearTonns") %>' /></td>
                                                            <td class="text-right">
                                                                <asp:Label ID="lblDistributorlyrevenue" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DistributorLastyearRevenue") %>' /></td>


                                                            <%--  <td class="text-right">
                                                                <asp:TextBox runat="server" size="5px" type="text" ID="txtBalancePercentage" Enabled="false" /></td>

                                                            <td class="text-align:right">

                                                                <asp:TextBox runat="server" size="5px" type="text" ID="txtPercentage" OnTextChanged="txtPercentage_TextChanged" AutoPostBack="true" /></td>--%>

                                                            <td class="text-align:right">

                                                                <asp:TextBox runat="server" type="text" ID="txtTonns" OnTextChanged="txtTonns_TextChanged" AutoPostBack="true" /></td>

                                                            <td class="text-align:right">

                                                                <asp:TextBox runat="server" type="text" ID="txtRevenue" Enabled="false" /></td>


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
                                        <%--</div>--%>
                                    </div>
                                </div>

                                <br />
                                <br />
                          

                     
                    </div>
                </section>




            </div>
        </div>


    </div>
           </ContentTemplate>
                        </asp:UpdatePanel>
</asp:Content>
