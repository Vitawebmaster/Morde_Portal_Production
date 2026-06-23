<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="MFPLNews.aspx.cs" Inherits="CEMS.WebView.MFPLNews" %>


 <%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content"  style="overflow-x: scroll">
        <asp:ScriptManager runat="server"></asp:ScriptManager>
            <uc1:uscmsgbox id="uscMsgBox1" runat="server" class="panel-heading" />
             <uc1:uscmsgbox id="uscMsgBox2" runat="server" class="panel-heading" />
			 <uc1:uscMsgBox ID="uscMsgBox3" runat="server" class="panel-heading" />
        <asp:HiddenField ID="hfMFPLNewsID" runat="server" />
        <asp:HiddenField ID="hfEdit" runat="server" />
        <div class="wrapper">
            <!-- MFPL News -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            MFPL News
                            <span class="title-tools pull-right">
                                <button class="btn btn-new" visible="false" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add News</button>
                            </span>
                        </header>
                        <div class="panel-body">
                           <%-- <asp:UpdatePanel runat="server" ID="upMFPLNews">
                                <ContentTemplate>--%>
                            <div role="form" class="forms-title">
                                <div class="row">
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Assigned To</label>
                                            <asp:DropDownList ID="ddlAssignedTo" runat="server" CssClass="form-control"></asp:DropDownList>
                                            
                                            <asp:RequiredFieldValidator ID="rfvAssignTo" runat="server" SetFocusOnError="true" ErrorMessage="Please Select Value" InitialValue="0" ForeColor="Red" ControlToValidate="ddlAssignedTo" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Title</label>
                                            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvTitle" runat="server" SetFocusOnError="true" ErrorMessage="*" ForeColor="Red" ControlToValidate="txtTitle" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-md-5">
                                        <div class="form-group">
                                            <label>Description</label>
                                            <asp:TextBox TextMode="MultiLine" ID="txtDescription" runat="server" CssClass="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ErrorMessage="*" ControlToValidate="txtDescription" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Youtube Link</label>
                                            <asp:TextBox ID="txtYoutudeLink" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                   <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Photo</label>
                                            <asp:Label ID="lblUploadPhoto" runat="server" Text="Upload Image" Font-Bold="true"></asp:Label>
                                            <asp:FileUpload ID="FileUpload" runat="server" />
                                            <asp:Button ID="btnPhoto" runat="server" Text="Upload" CssClass="btn btn-primary" OnClick="btnPhoto_Click" />
                                        
                                            <asp:HiddenField runat="server"  ID="hfPhotoName" />
                                         
                                        </div>
                                    </div>
                                <div class="row">

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label></label>
                                            <asp:Label ID="lblUploadVideo" runat="server" Text="Upload" Visible="false" Font-Bold="true"></asp:Label>
                                            <asp:FileUpload ID="FileUpload1" runat="server" Visible="false" />
                                            <asp:Button ID="btnVideo"  runat="server" Text="Upload" CssClass="btn btn-primary" Visible="false" OnClick="btnVideo_Click" />
                                       <%--     <asp:DataList ID="DataList1" Visible="true" runat="server" AutoGenerateColumns="false"
                                                RepeatColumns="2" CellSpacing="5">
                                                <ItemTemplate>
                                                    <u>
                                                        <%# Eval("Name") %></u>
                                                    <hr />
                                                    <a class="player" style="height: 300px; width: 300px; display: block" href='<%# Eval("Video", "MFPLNews.ashx?Id={0}") %>'></a>
                                                </ItemTemplate>
                                            </asp:DataList>--%>
                                            <asp:HiddenField runat="server" ID="hfVideoName" />
                                        </div>
                                    </div>
                                 
                                </div>
                            </div>
                            <%--</ContentTemplate>
                            </asp:UpdatePanel>--%>
                            <asp:Button ID="btnSubmit" Text="Submit" ValidationGroup="vgSubmit" runat="server" OnClick="btnSubmit_Click" CssClass="btn btn-primary pull-right" />
                        </div>
                    </div>
                </div>
            </div>
            
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            MFPL News List
                            <%--<span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>--%>
                        </header>
                        <div class="panel-body">
                            <div class="adv-table">
                                <%--  <div class="display table table-striped" align="center">--%>
                                <div class="chbSelAll">
                                    <asp:CheckBox runat="server" Visible="False" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                </div>
                                <asp:GridView CssClass="table table-striped table-bordered" OnRowCommand="gvMFPLNews_RowCommand" ID="gvMFPLNews" runat="server" AutoGenerateColumns="false">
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
                                        <asp:TemplateField HeaderText="ID" AccessibleHeaderText="MFPLNewsID">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblMFPLNewsID" Text='<%#DataBinder.Eval(Container.DataItem,"MFPLNewsID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="AssignedTo" AccessibleHeaderText="AssignedTo"  Visible="false">

                                            <ItemTemplate>

                                                <asp:Label runat="server" Visible="false" ID="lblAssignedToID" Text='<%#DataBinder.Eval(Container.DataItem,"NewsAsssignmentID") %>'></asp:Label>
                                                <asp:Label runat="server" ID="lblAssignedTo" Text='<%#DataBinder.Eval(Container.DataItem,"NewsDescription") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Title" AccessibleHeaderText="Title">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblTitle" Text='<%#DataBinder.Eval(Container.DataItem,"Title")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                               <asp:TemplateField HeaderText="PublishedDate" AccessibleHeaderText="PublishedDate" SortExpression="IsActive">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblPDate" Text='<%#DataBinder.Eval(Container.DataItem,"WhenEntered") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                      

                                        <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDescription" Text='<%# DataBinder.Eval(Container.DataItem,"Description")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="YoutubeLink" AccessibleHeaderText="YoutubeLink"  Visible="false">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblYoutubeLink" Text='<%#DataBinder.Eval(Container.DataItem,"YoutubeLink") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Photo" AccessibleHeaderText="Photo"  Visible="false">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblPhoto" Text='<%#DataBinder.Eval(Container.DataItem,"Photo") %>'></asp:Label>
                                                <asp:HiddenField runat="server" ID="hfgvPhoto" Value='<%#DataBinder.Eval(Container.DataItem,"Photo") %>' />

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Video" AccessibleHeaderText="Video"  Visible="false">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblVideo" Text='<%#DataBinder.Eval(Container.DataItem,"Video") %>'></asp:Label>
                                                <asp:HiddenField runat="server" ID="hfgvVideo" Value='<%#DataBinder.Eval(Container.DataItem,"Video") %>' />

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                              <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                          <ItemTemplate>
                                            <asp:LinkButton  runat="server" ID="lnkEdit" Text="Edit" CommandName="cmdEdit" CausesValidation="false" CommandArgument='<%#DataBinder.Eval(Container.DataItem,"MFPLNewsID") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="View" AccessibleHeaderText="View">
                                        <ItemTemplate>
                                            <asp:LinkButton CommandName="cmdView" CommandArgument='<%#DataBinder.Eval(Container.DataItem,"MFPLNewsID") %>'   runat="server" CausesValidation="false" ID="lnkView"  Text="View" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Delete" AccessibleHeaderText="Delete">
                                            <ItemTemplate>
                                                 <asp:LinkButton CommandName="cmdDelete" CommandArgument='<%#DataBinder.Eval(Container.DataItem,"MFPLNewsID") %>' runat="server" CausesValidation="false" ID="lnkDelete" Text="Delete" />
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
    </section>
    <script type="text/javascript">
        $(".divCloseForm").click(function () {
            document.getElementById("ContentPlaceHolder1_imgPhoto").src = "";
            document.getElementById("Photo").value = "";
            document.getElementById("Video").value = "";
        });


        flowplayer("a.player", "FlowPlayer/flowplayer-3.2.16.swf", {
            plugins: {
                pseudo: { url: "FlowPlayer/flowplayer.pseudostreaming-3.2.12.swf" }
            },
            clip: { provider: 'pseudo', autoPlay: true },
        });


        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvMFPLNews').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>


</asp:Content>
