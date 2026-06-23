<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="DistributorTargetMonthlyBreakup2.aspx.cs" Inherits="CEMS.WebView.DistributorTargetMonthlyBreakup2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        input {
            text-align: right;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField runat="server" ID="hfTarget" />
    <asp:HiddenField runat="server" ID="hfCurrentyearid" />
    <asp:HiddenField runat="server" ID="hfDealerID" />
    <div class="wrapper">
        <asp:ScriptManager runat="server" />
        <asp:UpdatePanel runat="server">
            <ContentTemplate>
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
                                            <asp:DropDownList runat="server" class="form-control" ID="ddlTargetName" OnSelectedIndexChanged="ddlTargetName_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                       <div class="col-md-2">
                                        <div class="form-group">
                                            <label>From Month</label>
                                            <asp:DropDownList ID="ddlFromMonth" runat="server" CssClass="form-control" ></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>From Year</label>
                                            <asp:DropDownList runat="server" class="form-control" ID="ddlFromYear"></asp:DropDownList>
                                        </div>
                                    </div>

                                      <div class="col-md-2">
                                        <div class="form-group">
                                            <label>To Month</label>
                                            <asp:DropDownList ID="ddlToMonth" runat="server" CssClass="form-control" ></asp:DropDownList>
                                       </div>
                                    </div>

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>To Year</label>
                                            <asp:DropDownList runat="server" class="form-control" ID="ddlToYear" ></asp:DropDownList>
                                        </div>
                                    </div>


                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Level</label>
                                            <asp:DropDownList runat="server" class="form-control" ID="ddlLevel"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>

                             

                                <div class="row">
                                    <div class="col-md-12">
                                        <span class="title-tools pull-right">
                                            <%--<button class="btn btn-primary" type="button" data-toggle="collapse" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample">Show</button>--%>
                                            <asp:Button runat="server" ID="btnShowData" CssClass="btn btn-primary" Text="ShowData" OnClick="btnShowData_Click" />

                                        </span>
                                    </div>
                                </div>
                            </div>



                            <div class="row">
                                <div class="col-md-12">
                                    <div class="adv-table" style="overflow-y: scroll;">
                                        <asp:Repeater runat="server" ID="rptDistributorTargetMonthlyBreakup" OnItemDataBound="rptDistributorTargetMonthlyBreakup_ItemDataBound" OnItemCommand="rptDistributorTargetMonthlyBreakup_ItemCommand">
                                            <HeaderTemplate>

                                                <table class="table table-bordered table-striped" id="example">
                                                    <thead>
                                                        <tr>

                                                            <th colspan="3" class="text-center">Monthly Break Up</th>


                                                            <th colspan="2" class="text-center">Total</th>
                                                            <th colspan="2" class="text-center">Jan</th>
                                                            <th colspan="2" class="text-center">Feb</th>
                                                            <th colspan="2" class="text-center">Mar</th>
                                                            <th colspan="2" class="text-center">Apr</th>
                                                            <th colspan="2" class="text-center">May</th>
                                                            <th colspan="2" class="text-center">Jun</th>
                                                            <th colspan="2" class="text-center">Jul</th>
                                                            <th colspan="2" class="text-center">Aug</th>
                                                            <th colspan="2" class="text-center">Sep</th>
                                                            <th colspan="2" class="text-center">Oct</th>
                                                            <th colspan="2" class="text-center">Nov</th>
                                                            <th colspan="2" class="text-center">Dec</th>
                                                        </tr>

                                                    </thead>
                                                    <thead>
                                                        <tr>

                                                            <th class="text-center">ItemID</th>

                                                            <th class="text-center">Products</th>


                                                            <th class="text-center">Year</th>



                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

                                                            <th class="text-center">Tonns</th>
                                                            <th class="text-center">Revenue</th>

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
                                                        <td class="text-center">
                                                            <asp:Label ID="lblItemID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ProductID") %>' /></td>

                                                        <td class="text-center" size="10px">
                                                            <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' /></td>

                                                        <td class="text-center">
                                                            <asp:Label ID="lblCurrentYear" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CurrentYear") %>' /></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblTotalTonns" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Tonns") %>' /></td>
                                                        </td>
                                                    <td class="text-right">
                                                        <asp:Label ID="lblTotalRevenue" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Revenue") %>' /></td>
                                                        </td>

                                                    <%--------------------------------------------------------------------------------%>

                                                        <td class="text-align:right">
                                                            <asp:TextBox size="5px" ID="txtJanTonns" OnTextChanged="txtJanTonns_TextChanged" AutoPostBack="true" runat="server" /></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblJanRevenue" runat="server" /></td>


                                                        <td class="text-align:right">
                                                            <asp:TextBox size="5px" ID="txtFebTonns" OnTextChanged="txtFebTonns_TextChanged" AutoPostBack="true" runat="server" /></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblFebRevenue" runat="server" /></td>



                                                        <td class="text-align:right">
                                                            <asp:TextBox size="5px" ID="txtMarTonns" OnTextChanged="txtMarTonns_TextChanged" AutoPostBack="true" runat="server" /></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblMarRevenue" runat="server" /></td>


                                                        <td class="text-align:right">
                                                            <asp:TextBox size="5px" ID="txtAprilTonns" OnTextChanged="txtAprilTonns_TextChanged" AutoPostBack="true" runat="server" /></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblAprilRevenue" runat="server" /></td>

                                                        <td class="text-align:right">
                                                            <asp:TextBox size="5px" ID="txtMayTonns" OnTextChanged="txtMayTonns_TextChanged" AutoPostBack="true" runat="server" /></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblMayRevenue" runat="server" /></td>

                                                        <td class="text-align:right">
                                                            <asp:TextBox size="5px" ID="txtJuneTonns" OnTextChanged="txtJuneTonns_TextChanged" AutoPostBack="true" runat="server" /></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblJuneRevenue" runat="server" /></td>



                                                        <td class="text-align:right">
                                                            <asp:TextBox size="5px" ID="txtJulyTonns" OnTextChanged="txtJulyTonns_TextChanged" AutoPostBack="true" runat="server" /></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblJulyRevenue" runat="server" /></td>


                                                        <td class="text-align:right">
                                                            <asp:TextBox size="5px" ID="txtAugTonns" OnTextChanged="txtAugTonns_TextChanged" AutoPostBack="true" runat="server" /></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblAugRevenue" runat="server" /></td>

                                                        <td class="text-align:right">
                                                            <asp:TextBox size="5px" ID="txtSepTonns" OnTextChanged="txtSepTonns_TextChanged" AutoPostBack="true" runat="server" /></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblSepRevenue" runat="server" /></td>

                                                        <td class="text-align:right">
                                                            <asp:TextBox size="5px" ID="txtOctTonns" OnTextChanged="txtOctTonns_TextChanged" runat="server" /></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblOctRevenue" runat="server" /></td>

                                                        <td class="text-align:right">
                                                            <asp:TextBox size="5px" ID="txtNovTonns" OnTextChanged="txtNovTonns_TextChanged" AutoPostBack="true" runat="server" /></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblNovRevenue" runat="server" /></td>

                                                        <td class="text-align:right">
                                                            <asp:TextBox size="5px" ID="txtDecTonns" OnTextChanged="txtDecTonns_TextChanged" AutoPostBack="true" runat="server" /></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblDecRevenue" runat="server" /></td>

                                                    </tr>


                                                    <tr>
                                                        <%--------%>
                                                        <td class="text-align:right"></td>
                                                        <td class="text-align:right"></td>
                                                        <td class="text-align:right"">
                                                            <asp:Label ID="lblPreviousYear" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Previousyear1") %>'></asp:Label></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblPreviousYearTonns" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Tonns1") %>'></asp:Label></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblPreviousYearRevenue" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Revenue1") %>'></asp:Label></td>


                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblJanTonn1" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblJanRevenue1" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblFebTonn1" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblFebRevenue1" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblMarTonn1" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblMarRevenue1" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblAprilTonn1" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblAprilRevenue1" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblMayTonn1" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblMayRevenue1" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblJuneTonn1" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblJuneRevenue1" runat="server" /></td>

                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblJulyTonn1" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblJulyRevenue1" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblAugTonn1" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblAugRevenue1" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblSepTonn1" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblSepRevenue1" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblOctTonn1" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblOctRevenue1" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblNovTonn1" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblNovRevenue1" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblDecTonn1" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblDecRevenue1" runat="server" /></td>

                                                    </tr>


                                                    <tr>
                                                        <td class="text-align:right"></td>
                                                        <td class="text-align:right"></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblLasttoPreviousYear" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Previousyear2") %>'></asp:Label></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblLasttoPreviousYearTonns" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Tonns2") %>'></asp:Label></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblLasttoPreviousYearRevenue" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Revenue2") %>'></asp:Label></td>

                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblJanTonn2" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblJanRevenue2" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblFebTonn2" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblFebRevenue2" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblMarTonn2" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblMarRevenue2" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblAprilTonn2" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblAprilRevenue2" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblMayTonn2" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblMayRevenue2" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblJuneTonn2" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblJuneRevenue2" runat="server" /></td>

                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblJulyTonn2" runat="server" /></td>

                                                        <td class="text-right">
                                                            <asp:Label ID="lblJulyRevenue2" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblAugTonn2" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblAugRevenue2" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblSepTonn2" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblSepRevenue2" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblOctTonn2" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblOctRevenue2" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblNovTonn2" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblNovRevenue2" runat="server" /></td>
                                                        <td class="text-align:right">
                                                            <asp:Label ID="lblDecTonn2" runat="server" /></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblDecRevenue2" runat="server" /></td>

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
                                        <div class="col-md-1">
                                            <div class="form-group">
                                                <label>&nbsp</label>
                                                <br />
                                                  <asp:Button ID="btnSubmit" class="btn btn-primary" Text="Save" OnClick="btnSubmit_Click" runat="server" ValidationGroup="vgSubmit" />

                                             </div>
                                        </div>
                                </div>
 </div>
                    </div>

                        </section>

                    </div>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
