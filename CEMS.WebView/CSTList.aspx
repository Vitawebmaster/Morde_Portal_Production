<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CSTList.aspx.cs" Inherits="CEMS.WebView.CSTList" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
          <asp:UpdatePanel runat="server" ID="up1">
                                    <ContentTemplate>
    <section class="content" style="overflow-x: scroll">
        <%-- <div class="box">--%>
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <%--<div class="col-xs-12">--%>
        <%--<div class="box box-primary">--%>
        <%--<div class="box-header">
                        <h3>CST </h3>
                    </div>--%>
        <div class="wrapper">
             <div align="center">
                <header class="panel-heading">
                    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                </header>
            </div>
            <!-- Dealer replenisment form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                     <span class="tools pull-left">
                                 <div class="col-md-1 ">
                                     <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="up1" DisplayAfter="0">
                                         <ProgressTemplate>

                                             <img src="Images/ajax-loader.gif" />

                                         </ProgressTemplate>
                                     </asp:UpdateProgress>
                                 </div>
                                    </span>
                            <span class="title-tools pull-right">
                          
                                        <%-- <div class="box-body">--%>
                                        <%--<table class="table table-bordered table-striped">
                                    <div class="col-sm-12">
                                        <tr>
                                            <td>--%>
                                        <asp:Button Text="Add New" ID="btnAddNew" OnClick="btnAddNew_Click" CssClass="btn btn-new" runat="server" />

                                        <%-- </td>
                                        </tr>--%>

                                        <%--</div>--%>


                                        <%-- </div>--%>
                            
                            </span>
                            <br />
                        </header>
                        <%--</div>--%>
                        <%--</div>--%>
                    </div>
                </div>
            </div>
             
            <div class="row">

                <div class="col-md-12">
                    <section class="panel">
                          <div class="panel-body">
                        <div class="table table-responsive">
                            <asp:GridView ID="gvCST" CssClass="table table-bordered table-striped" UseAccessibleHeader="true" AutoGenerateColumns="false" runat="server">
                                <Columns>
                             
                                    <asp:TemplateField HeaderText="State" AccessibleHeaderText="State">
                                        <ItemTemplate>
                                            <asp:Label ID="lblState" Text='<%#DataBinder.Eval(Container.DataItem,"State") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="StateID" AccessibleHeaderText="StateID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStateID" Text='<%#DataBinder.Eval(Container.DataItem,"StateID") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="CST %" AccessibleHeaderText="CST %">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCST" Text='<%#DataBinder.Eval(Container.DataItem,"CST") %>' runat="server"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="CST % With CForm" AccessibleHeaderText="CST % With CForm">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCSTWithCForm" Text='<%#DataBinder.Eval(Container.DataItem,"CSTWithCForm") %>' runat="server"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>



                                    <asp:TemplateField HeaderText="Start Date" AccessibleHeaderText="Start Date">
                                        <ItemTemplate>

                                            <asp:Label ID="lblStartDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"StartDate").ToString()).ToString("dd MMM yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="End Date" AccessibleHeaderText="End Date">
                                        <ItemTemplate>

                                            <asp:Label ID="lblENDDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"ENDDate").ToString()).ToString("dd MMM yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="IsActive" Visible="false" AccessibleHeaderText="IsActive">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIsActive" Text='<%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>' runat="server"></asp:Label>
                                        </ItemTemplate>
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
    </section>
                                                </ContentTemplate>
                                </asp:UpdatePanel>
    <script type="text/javascript">

        $(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvCST").dataTable();
            $('#gvCST').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvCST').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


    </script>
</asp:Content>
