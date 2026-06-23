<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ProvisionForOldPrice.aspx.cs" Inherits="CEMS.WebView.ProvisionForOldPrice" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-md-12">
            <section class="panel">
                <asp:ScriptManager ID="ScriptManager1" runat="server" />

                <div align="center">
                    <header class="panel-heading">
                        <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />

                    </header>
                </div>
                <header class="panel-heading">

                    <span class="tools pull-right">
                        <asp:Button Text="Save" runat="server" ID="btnSubmit" OnClick="btnSubmit_Click"  CssClass="btn btn-primary" />

                    </span>
                    <br />
                </header>

                <div class="panel-body">
                    <div class="adv-table">

                        <asp:GridView runat="server" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" ID="gvDealer" OnRowDataBound="gvDealer_RowDataBound" AutoGenerateColumns="false">

                            <Columns>


                                <asp:TemplateField ItemStyle-Width="40px">

                                   <%-- <HeaderTemplate>
                                        <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                    </HeaderTemplate>--%>

                                    <ItemTemplate>
                                        <div class="GridCheckBox">
                                            <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                        </div>
                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="DealerID" AccessibleHeaderText="DealerID" >
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblDealerID" Text='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="DealerName" AccessibleHeaderText="DealerName">
                                    <ItemTemplate>
                                       <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="From Date" AccessibleHeaderText="From Date">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtFromDate"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="To Date" AccessibleHeaderText="To Date">
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="txtToDate"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                              
                                <asp:TemplateField HeaderText="PO" AccessibleHeaderText="PO">
                                    <ItemTemplate>
                                        <asp:CheckBox runat="server" ID="chkPO"></asp:CheckBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="SO" AccessibleHeaderText="SO">
                                    <ItemTemplate>
                                        <asp:CheckBox runat="server" ID="chkSO"></asp:CheckBox>
                                    </ItemTemplate>
                                </asp:TemplateField>







                            </Columns>
                        </asp:GridView>

                    </div>
                </div>

            </section>
        </div>
    </div>
     <script>
         //function selectall(chk) {
         //    $("[id$=gvDealer]").find("input:checkbox").each(function () {
         //        if (this != chk) {

         //            this.checked = chk.checked;
         //        }
         //    });
         //}
        function pageLoad() {
            //$("[id$=divPrint]")

            $("[id$=txtFromDate]").datepick({ dateFormat: 'dd M yyyy' });
            $("[id$=txtToDate]").datepick({ dateFormat: 'dd M yyyy' });
        };
    </script>

</asp:Content>
