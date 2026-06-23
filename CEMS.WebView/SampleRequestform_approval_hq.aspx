<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SampleRequestform_approval_hq.aspx.cs" Inherits="CEMS.WebView.SampleRequestform_approval_hq" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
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

        body {
            margin: 0;
            padding: 0;
            font-family: Arial;
        }



        .center {
            z-index: 1000;
            margin: 300px auto;
            padding: 10px;
            width: 130px;
            background-color: White;
            border-radius: 10px;
            filter: alpha(opacity=100);
            opacity: 1;
            -moz-opacity: 1;
        }

            .center img {
                height: 128px;
                width: 128px;
            }

        .GridHeader {
            text-align: center !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="scriptdebit" runat="server"></asp:ScriptManager>
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            <uc1:uscMsgBox ID="uscMsgBox2" runat="server" class="panel-heading" />
        </header>
    </div>
    <asp:UpdatePanel ID="dpe1" runat="server">
        <ContentTemplate>

            <section class="content" style="overflow-x: scroll">

                <div class="wrapper">

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">

                                <header class="panel-heading">
                                    <span class="title-tools pull-left">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="dpe1" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </span>
                                    <span class="title-tools pull-right">
                                        <asp:Button ID="btnback" runat="server" Visible="false" Text="Back" CssClass="btn btn-primary" />
                                    </span>
                                    <br />
                                </header>
                                <div class="panel-body">



                                    <div class="row">

                                        <asp:Button ID="btnassignToFactory" runat="server" Text="Assign To Factory" OnClick="btnassignToFactory_Click" CssClass="btn btn-primary pull-right" />

                                        <div class="panel-body">
                                            <div class="adv-table">



                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvSRListapproveSalesRep"
                                                    AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowDataBound="gvSRListapproveSalesRep_RowDataBound">
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <Columns>

                                                        <asp:TemplateField HeaderText="Select">
                                                            <HeaderTemplate>
                                                                <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkbox" runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="SampleRequestID" Visible="false" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="SampleRequestID">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblSampleRequestID" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="SampleRequestNo" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="SampleRequestNo">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblSampleRequestNo" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Description" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Description">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Customer Name" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="CustomerName">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Comment" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="DistributoreComment">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDistributoreComment" Text='<%#DataBinder.Eval(Container.DataItem,"DistributoreComment") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Sample Qty" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="SampleQty">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblSampleQty" Text='<%#DataBinder.Eval(Container.DataItem,"SampleQty") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Sample Size" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="samplesize">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblsamplesize" Text='<%#DataBinder.Eval(Container.DataItem,"samplesize") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="No Of Sample" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="NoOfSample">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblNoOfSample" Text='<%#DataBinder.Eval(Container.DataItem,"NoOfSample") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Approved Quantity Numbers" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Approved Quantity Numbers">
                                                            <ItemTemplate>
                                                                <asp:TextBox runat="server" ID="txtApprovedQty" CssClass="form-control"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <%--   <asp:TemplateField HeaderText="Assign to Factory" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Assign to Factory">
                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="AssigntoFactory"  CommandArgument='<%# Eval("SampleRequestID") %>' runat="server" CausesValidation="false" ID="lnkAssigntoFactory" Text="Assign to Factory" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>


                                    </div>
                                </div>




                            </div>


                        </div>
                    </div>


                </div>


            </section>
        </ContentTemplate>
    </asp:UpdatePanel>
     <script type="text/javascript">
      function selectall(chk) {
          $('#ctl00_ContentPlaceHolder1_gvSRListapproveSalesRep').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                    if (this.disabled) {
                        this.checked = false;
                    }
                }
            });
      }

      function selectall(chk) {
          $('#ctl00_ContentPlaceHolder1_gvSRListapproveSalesRep').find("input:checkbox").each(function () {
              if (this != chk) {
                  this.checked = chk.checked;
                  if (this.disabled) {
                      this.checked = false;
                  }
              }
          });
      }
    </script>
</asp:Content>
