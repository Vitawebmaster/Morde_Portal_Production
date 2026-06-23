<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SOUpload.aspx.cs" Inherits="CEMS.WebView.SOUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hfUserID" runat="server" />
    <div class="row" style="margin: 0; padding: 0; overflow-x: scroll">
        <div class="box box-primary">
            <div class="box-header">


                <div class="col-lg-12">
                    <div class="col-sm-4">
                        <div class="form-group">
                            <asp:Label ID="lblSO" runat="server" Text="Sales Order Upload" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                        </div>
                    </div>

                </div>

                <div class="col-sm-12">
                    <div class="box box-primary">
                        <div class="col-sm-4">
                            <div class="form-group">
                                <label>User Name</label>
                                <asp:TextBox ID="txtName" runat="server" CssClass="form-control" Enabled="false"> </asp:TextBox>
                            </div>
                        </div>
                    </div>


                    <div class="col-sm-4">
                        <div class="form-group">
                            <label>Upload  Excel :</label>
                            <asp:FileUpload ID="FileUpload1" runat="server" />
                        </div>
                    </div>


                    <div class="col-sm-4">
                        <div class="form-group">
                            <label>&nbsp</label>
                            <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-primary" OnClick="btnClear_Click" />
                        </div>
                    </div>




                </div>

                <div class="col-xs-12">
                    <div class="box box-primary ">
                        <div class="table table-responsive ">
                            <asp:GridView ID="GridView1" runat="server">
                            </asp:GridView>
                        </div>
                    </div>
                </div>

            </div>

        </div>
    </div>
</asp:Content>
