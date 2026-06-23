<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="CEMS.WebView.IncoTerms" Codebehind="IncoTerms.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <%-- <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.11.0/jquery.min.js"></script>--%>

    <style type="text/css">
        .auto-style1 {
            height: 39px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
         <asp:ScriptManager runat="server" />
<%--   <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
        <ContentTemplate>--%>
            <asp:HiddenField runat="server" ID="hfIncoId" />
    <div class="wrapper" style="overflow-x: scroll">
            <div class="divFilterContainer">
                <div class="divSearch">
                    Filter By
                   
                      <select id="cboSearch" runat="server" class="DropDown">
                          <option value="select">Select</option>
                          <option value="IncoID">Inco ID</option>
                          <option value="IncoType">Inco Type</option>
                          <option value="IncoTerm">Inco Term</option>
                          <option value="Description">Description</option>
                          <option value="Status">Status</option>

                      </select>


                </div>
                <div class="divSearch">

                    <asp:TextBox ID="txtSearchTerm" PlaceHolder="Filter Value" CssClass="TextBox" runat="server" />

                </div>



                <div class="divSearch">
                    <asp:Button runat="server" class="Button" ID="btnSearch" Text="Search" OnClientClick="return CheckSelection(this.id)" OnClick="btnSearch_Click" />
                    <asp:Button runat="server" class="Button" ID="btnClear" Text="Clear" OnClientClick="return CheckSelection(this.id)" OnClick="btnClear_Click" />
            
                </div>
                <div class="divStatus Loader">
                    <%--<asp:UpdateProgress runat="server" AssociatedUpdatePanelID="upRM" DisplayAfter="0">
                        <ProgressTemplate>
                            <img src="Images/ajax-loader.gif" />
                        </ProgressTemplate>
                    </asp:UpdateProgress>--%>
                </div>


                <div class="divCreateButtonContainer">

                    <input type="button" class="Button" title="Add New" id="btnCreateLead" value="Add New" />
                    <asp:Button runat="server" CssClass="Button" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                    <asp:Button runat="server" CssClass="Button" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                    <asp:Label runat="server" ID="lblMessage" CssClass="divMessageBox"></asp:Label>

                </div>
                <div class="divSuccessToast"></div>
                <div class="divUnSuccessToast"></div>
            </div>


            <%--Overlay Div--%>
            <div class="divOverlay"></div>

            <%--Form Container--%>
            <div class="divFormContainer divFormContainerVL">

                <div class="divFormHeader divFormHeaderVL">

                    <div class="divFormTitle">
                        <h3>Inco Terms</h3>
                        <div class="divLoader">
                            <asp:UpdateProgress runat="server" AssociatedUpdatePanelID="DivisionData" DisplayAfter="0">
                                <ProgressTemplate>
                                    <img src="Images/ajax-loader.gif" />
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </div>
                    </div>

                    <div class="divCloseForm"></div>

                </div>

                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="DivisionData">
                    <ContentTemplate>

                        <div class="divForm divFormVL">

                            <table width="100%" id="tblIncoTerms">
                                <tr>
                                    <td valign="top">Inco Type

                                    </td>
                                    <td>
                                        <asp:TextBox class="TextBox" runat="server" MaxLength="100" ID="txtIncotype" />
                                        <div class="divError">
                                            <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="*" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtIncotype"></asp:RequiredFieldValidator>
                                        </div>
                                    </td>
                                </tr>


                                <tr>
                                    <td valign="top">Inco Term

                                    </td>
                                    <td>
                                        <asp:TextBox class="TextBox" runat="server" MaxLength="100" ID="txtIncoterm" TextMode="MultiLine" />
                                        <div class="divError">
                                            <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ErrorMessage="*" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtIncoterm"></asp:RequiredFieldValidator>
                                        </div>
                                    </td>
                                </tr>

                                
                                <tr>
                                    <td valign="top">Description

                                    </td>
                                    <td>
                                        <asp:TextBox class="TextBox" runat="server" MaxLength="100" ID="txtDescription" TextMode="MultiLine" />
                                        <div class="divError">
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtDescription"></asp:RequiredFieldValidator>
                                        </div>
                                    </td>
                                </tr>


                            </table>

                        </div>

                        <div class="divFormHeader divFormHeaderVL">
                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="Button" OnClick="btnSubmit_Click" />
                        </div>

                    </ContentTemplate>
                </asp:UpdatePanel>

            </div>


            <div class="divGridContainer">
                <div class="chbSelAll">
                    <asp:CheckBox runat="server" ID="chkboxSelectAll" Visible="false" />
                </div>
                <asp:GridView Width="100%" class="mGrid" runat="server" ID="gvIncoTerms" AutoGenerateColumns="false" AllowPaging="true" PageSize="10" OnRowCommand="gvIncoTerms_RowCommand" OnPageIndexChanging="gvIncoTerms_PageIndexChanging" AllowSorting="true">
                    <PagerStyle CssClass="gvPagerCss" />
                    <Columns>
                        <asp:TemplateField HeaderText="Select">
                            <ItemTemplate>
                                <div class="GridCheckBox">
                                    <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <HeaderTemplate>
                             Inco ID
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblIncoID" Text='<%#DataBinder.Eval(Container.DataItem,"IncoID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField>
                            <HeaderTemplate>
                                Inco Type
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblIncoType" Text='<%#DataBinder.Eval(Container.DataItem,"IncoType") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                         <asp:TemplateField>
                            <HeaderTemplate>
                               Inco Term
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblPaymentTerm" Text='<%#DataBinder.Eval(Container.DataItem,"IncoTerm") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField>
                            <HeaderTemplate>
                                 Description
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField>
                            <HeaderTemplate>
                                Status
                            </HeaderTemplate>
                            <ItemTemplate>

                                <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                           
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField>
                            <HeaderTemplate>
                                Edit
                            </HeaderTemplate>
                            <ItemTemplate>

                                <asp:ImageButton ID="imbtngvProspectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/Images/icon-edit.png" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>

            </div>
        </div>
<%--       </ContentTemplate>
    </asp:UpdatePanel>--%>


    <script type="text/javascript">


        $(document).ready(function () {

            function ClearAll() {
                $("#<%=txtIncotype.ClientID%>").val("");
                $("#<%=txtIncoterm.ClientID%>").val("");
                $("#<%=txtDescription.ClientID%>").val("");
                $("#<%=btnSubmit.ClientID%>").val("Submit");
            }
            var TotalChkBx;
            var Counter;

            window.onload = function () {
                //Get total no. of CheckBoxes in side the GridView.
                TotalChkBx = parseInt('<%= this.gvIncoTerms.Rows.Count %>');

                //Get total no. of checked CheckBoxes in side the GridView.
                Counter = 0;

                //alert(TotalChkBx);
            }
        });
        function CheckSelection(Button) {
            if (Button == "ctl00_ContentPlaceHolder1_btnChange") {

                if (Counter <= 0 || Counter > 1) {
                    alert("Please select any one record");
                    return false;
                }
                else {
                    //var result = ConfirmDelete();
                    return result;
                }
            }
            else if (Button == "ctl00_ContentPlaceHolder1_btnActivate" || Button == "ctl00_ContentPlaceHolder1_btnDeactivate") {
                if (Counter <= 0) {
                    alert("Please select any record");
                    return false;
                }
                else {
                    return result;
                }
            }

        }

        function ConfirmDelete() {
            var result = confirm("Are you sure you want to remove this product from the cart?");
            return result;
        }

        function HeaderClick(CheckBox) {
            //alert(TotalChkBx);
            if (TotalChkBx > 0) {
                //Get target base & child control.
                // alert(CheckBox);
                //alert("Hello");
                var TargetBaseControl = document.getElementById('<%= this.gvIncoTerms.ClientID %>');
                var TargetChildControl = "chboxGrid";

                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControl.getElementsByTagName("input");

                //Checked/Unchecked all the checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' &&
                Inputs[n].id.indexOf(TargetChildControl, 0) >= 0)
                        Inputs[n].checked = CheckBox.checked;

                //Reset Counter
                Counter = CheckBox.checked ? TotalChkBx : 0;
            }
            else {
                CheckBox.checked = false;
                //alert("No Pending Assignment founds...");
            }
        }






        function ChildClick(CheckBox) {
            //get target control.
            //alert("Hi how ru..?");
            var HeaderCheckBox = document.getElementById('<%=chkboxSelectAll.ClientID%>');


            //Modifiy Counter; 
            if (CheckBox.checked && Counter < TotalChkBx)
                Counter++;
            else if (Counter > 0)
                Counter--;

            //Change state of the header CheckBox.
            if (Counter < TotalChkBx)
                HeaderCheckBox.checked = false;
            else if (Counter == TotalChkBx)
                HeaderCheckBox.checked = true;
        }

    </script>
</asp:Content>

