<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ChefDemoApproval.aspx.cs" Inherits="CEMS.WebView.ChefDemoApproval" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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

    <section class="content" style="overflow-x: scroll">
        <asp:UpdatePanel ID="dpe1" runat="server">
            <ContentTemplate>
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
                                    <br />
                                </header>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="panel-body">
                                            <div class="adv-table">
                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" OnRowCommand="gvChefDemoApproval_RowCommand" runat="server" ID="gvChefDemoApproval"
                                                    AutoGenerateColumns="false" UseAccessibleHeader="true">
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="ChefDemoHdrId" AccessibleHeaderText="ChefDemoHdrId">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblChefDemoHdrId" Text='<%#DataBinder.Eval(Container.DataItem,"id") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="TourName" AccessibleHeaderText="TourName">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblTourName" Text='<%#DataBinder.Eval(Container.DataItem,"TourName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Demo Type Name" AccessibleHeaderText="Demo Type Name">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDemoTypeName" Text='<%#DataBinder.Eval(Container.DataItem,"DemoTypeName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Requested By" AccessibleHeaderText="Requested By">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblRequestedBy" Text='<%#DataBinder.Eval(Container.DataItem,"[Requested By]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Requested For" AccessibleHeaderText="Requested For">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblRequestedFor" Text='<%#DataBinder.Eval(Container.DataItem,"[Requested For]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Approve" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Approve">
                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="Approve" CommandArgument='<%# Eval("id") %>' runat="server" CausesValidation="false" ID="lnkApprove" Text="Approve" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Reject" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Reject">
                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="Reject" CommandArgument='<%# Eval("id") %>' runat="server" CausesValidation="false" ID="lnkReject" Text="Reject" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Details" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Details">
                                                            <ItemTemplate>
                                                                <asp:HyperLink NavigateUrl="#" data-toggle="modal" data-target="#MyDetails" onclick='<%# string.Format("javascript:DisplayInfo(\"{0}\")",Eval("id")) %>' runat="server" ID="lnkDetails" Text="Details" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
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
            </ContentTemplate>
        </asp:UpdatePanel>
    </section>

    <div aria-hidden="true" aria-labelledby="myModalLabel" role="dialog" tabindex="-1" id="MyDetails" class="modal fade">
    </div>

    <script type="text/javascript">

        $("[id*=btnModalPopup]").live("click", function () {
            $("#modal_dialog").dialog({
                title: "jQuery Modal Dialog Popup",
                buttons: {
                    Close: function () {
                        $(this).dialog('close');
                    }
                },
                modal: true
            });
            return false;
        });

        function openpopup() {
            
            setTimeout(function () {
                $("#popupopen").click();
            }, 1000);

        }


        function DisplayInfo(id) {
            

            var input = {
                "id": id
            };
            console.log(input);
            $.ajax({
                type: "POST",
                url: "ChefDemoApproval.aspx/DisplayInformation",
                data: JSON.stringify({
                    "id": id
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    console.log(data.d);
                    $("#MyDetails").html(data.d);
                }
            });
        }


    </script>


</asp:Content>



