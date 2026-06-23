<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DealerProductAllocation.aspx.cs" Inherits="CEMS.WebView.DealerProductAllocation" %>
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
    <section class="content" style="overflow-x: scroll">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        
        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>

        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
            <ContentTemplate>
                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                     <span class="tools pull-left">
                                          <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                         </span>

                                    <div class="col-md-1 pull-right">

                                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" OnClick="btnSubmit_Click" Text="Allocate" CssClass="btn btn-primary" />
                                        </div>
                                   
                                      <div class="col-md-1 pull-right">

                                        <asp:Button runat="server" ID="btndeallocate" ValidationGroup="vgsubmit" OnClick="btnDeallocate_Click" Text="Deallocate" CssClass="btn btn-primary" />


                                  </div>
                                    <br />
                                
                                </header>








                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Select the State</label>
                                                <asp:DropDownList runat="server" ID="ddlState" OnSelectedIndexChanged="ddlState_SelectedIndexChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ErrorMessage="**" ControlToValidate="ddlState" runat="server" InitialValue="0" ValidationGroup="vgSubmit" />
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label id="lblstate" runat="server">Dealer Name</label>
                                                <asp:DropDownList runat="server" ID="ddlDealer" OnSelectedIndexChanged="ddlDealer_SelectedIndexChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ErrorMessage="**" ControlToValidate="ddlDealer" runat="server" InitialValue="0" ValidationGroup="vgSubmit" />
                                            </div>
                                        </div>

                                        <div class="col-md-3 pull-right">
                                            <div class="form-group">
                                                <label id="lblStatus1" runat="server">Search By Status</label>
                                                <asp:DropDownList runat="server" ID="ddlStatus" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true" class="form-control">
                                                    <asp:ListItem Text="Select" Value="0" />
                                                    <asp:ListItem Text="Allocated" Value="1" />
                                                    <asp:ListItem Text="Deallocated" Value="2" />
                                                    <asp:ListItem Text="All" Value="3" />
                                                </asp:DropDownList>


                                            </div>
                                        </div>

                                        <div class="panel-body">
                                            <div class="adv-table">

                                                <div class="display table table-striped" align="center">
                                                    <asp:GridView runat="server" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" ID="gvDPAllocation" OnRowDataBound="gvDPAllocation_RowDataBound" AutoGenerateColumns="false">

                                                        <Columns>
                                                            <asp:TemplateField ItemStyle-Width="40px"  HeaderText="" AccessibleHeaderText="">

                                                                <HeaderTemplate>
                                                                    <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                                </HeaderTemplate>

                                                                <ItemTemplate>
                                                                    <div class="GridCheckBox">
                                                                        <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                                    </div>
                                                                </ItemTemplate>

                                                            </asp:TemplateField>
                                                            <%--        <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">

                                                                        <ItemTemplate>
                                                                            <div class="GridCheckBox">
                                                                                <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                                                            </div>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>--%>





                                                            <asp:TemplateField HeaderText="Material code" AccessibleHeaderText="Material code" Visible="false">
                                                                <ItemTemplate>

                                                                    <asp:Label runat="server" ID="lblProductID" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>'></asp:Label>
                                                                    <asp:Label runat="server" ID="lblMaterialcode" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Material Description" AccessibleHeaderText="Material Description">
                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblMaterialDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>



                                                            <asp:TemplateField HeaderText="Brand" AccessibleHeaderText="Brand">
                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblBrand" Text='<%#DataBinder.Eval(Container.DataItem,"Brand") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>



                                    </div>
                                </div>


                            </section>

                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>


    </section>
    <script type="text/javascript">


        $(document).ready(function () {



            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvDPAllocation").dataTable();
            $('#gvUser').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDPAllocation').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }




    </script>

</asp:Content>
