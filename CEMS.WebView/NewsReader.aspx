<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="NewsReader.aspx.cs" Inherits="CEMS.WebView.NewsReader" %>

 <%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
         <asp:ScriptManager runat="server"></asp:ScriptManager>

    

       <uc1:uscmsgbox id="uscMsgBox2" runat="server" class="panel-heading" />
       <div class="wrapper">

    <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            MFPL News
                            <span class="title-tools pull-right">
                               
                                <asp:Button ID="dsf" runat="server"  OnClick="btnHome_Click" Text="Back" CssClass="form-control" />
                            </span>
                        </header>
                        <div class="panel-body">
                            <asp:UpdatePanel runat="server" ID="upMFPLNews">
                                <ContentTemplate>

                            <div role="form" class="forms-title">
                              
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Title</label>
                                            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"></asp:TextBox>
                                          <%--  <asp:RequiredFieldValidator ID="rfvTitle" runat="server" SetFocusOnError="true" ErrorMessage="*" ForeColor="Red" ControlToValidate="txtTitle" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>--%>
                                        </div>
                                    </div>
                                     </div>
                                       <div class="row">
                                    <div class="col-md-5">
                                        <div class="form-group">
                                            <label>Description</label>
                                            <asp:TextBox TextMode="MultiLine" Height="250px" ID="txtDescription" runat="server" CssClass="form-control"></asp:TextBox>
                                           <%-- <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ErrorMessage="*" ControlToValidate="txtDescription" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>--%>
                                        </div>
                                    </div>
                                           </div>
                                           <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Youtube Link:</label>
                                            <%--<asp:Button ID="btnYoutube" Text="Play" OnClick="btnYoutube_Click" runat="server" />--%>
                                       <%--<asp:HyperLink id="hypYoutube" runat="server" />--%>
                                            <asp:HyperLink ID="hypYoutube"  runat="server"  Text="Click Here"></asp:HyperLink>
                                           <%-- <asp:Button ID="btnYoutube" Text="Play" runat="server" OnClick="btnYoutube_Click" />--%>
                                            <asp:TextBox ID="txtYoutudeLink" Visible="false" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                  <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Photo</label>
                                             <asp:Button ID="btnPhoto" runat="server" OnClick="btnPhoto_Click"  Text="View" CssClass="btn btn-primary"   />
                                            <asp:Image id="imgvPhotoo" Visible="false" runat="server" Width="100px" Height="100" />
                                            <asp:Label ID="lblgvPhotoooo" runat="server" Visible="false"></asp:Label>
                                                <asp:FileUpload ID="FileUpload" runat="server" Visible="false" />
                                            
                                            <asp:HiddenField runat="server"  ID="hfPhotoName" />
                                         
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label></label>
                                            <asp:Button ID="btnVideo" Visible="false"  OnClick="btnVideo_Click"  runat="server" Text="Play" CssClass="btn btn-primary"  />
                                                <asp:FileUpload ID="FileUpload1" runat="server"  Visible="false"/>
                                             <asp:HiddenField runat="server" ID="hfVideoName" />
                                        </div>
                                    </div>
                                
                                </div>
                            </div>
                            </ContentTemplate>
                            </asp:UpdatePanel>
                            
                        </div>
                    </div>
                </div>
            </div>

           

           </div>
   
</asp:Content>
