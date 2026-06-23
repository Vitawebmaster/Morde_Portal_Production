<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="GoodsIssueReversal" Codebehind="GoodsIssueReversal.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
        <ContentTemplate>
            <asp:HiddenField runat="server" ID="hfDeliveryType" />
            <div class="wrapper" style="overflow-x: scroll">
            <div class="divFilterContainer">
                <div class="divSearch">
                    Search By
                    <select id="cboSearchDeliveryID" runat="server" class="DropDown Auto">
                        <option value="select">Select</option>
                        <option value="Delivery ID">Delivery ID</option>
                        <%--<option value="Purchase Order">Purchase Order</option>--%>
                        <%--<option value="Description">Description</option>--%>
                        <%--<option value="Status">Status</option>--%>
                    </select>
                </div>
                <div class="divSearch">
                    <%--<asp:TextBox ID="txtSearchTerm" PlaceHolder="Filter Value" CssClass="TextBox" runat="server" />--%>
                    <%--<asp:Button runat="server" class="Button" ID="btnShow" Text="Show" OnClick="btnShow_Click" />
                    
                    <%-- <asp:TextBox runat="server" ID="txtRegionSearch" PlaceHolder="Search by region name" CssClass="TextBox"></asp:TextBox>--%>
                </div>
                <div class="divSearch">
                   
                    <asp:TextBox ID="txtDeliveryID" CssClass="TextBox" runat="server" ToolTip="Delivery ID"></asp:TextBox>
                    <asp:Button runat="server" class="Button" ID="btnSearch" Text="Search" OnClick="btnSearch_Click" />
                    <asp:CompareValidator ID="cvtxtDeliveryID" runat="server" ControlToValidate="txtDeliveryID"
                        Type="Integer" Operator="DataTypeCheck" ErrorMessage="Value must be in Numeric Format!"></asp:CompareValidator>
                    <%--<asp:Button runat="server" class="Button" ID="btnClear" Text="Clear" OnClick="btnClear_Click" />--%>
                    
                </div>
                
                <div class="divStatus Loader">
                    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upRM"
                        DisplayAfter="0">
                        <ProgressTemplate>
                            <img src="Images/ajax-loader.gif" />
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                </div>
                <div class="divCreateButtonContainer">
                    <asp:Label runat="server" ID="lblMessage" CssClass="divMessageBox"></asp:Label>
                </div>
                <div class="divSuccessToast">
                </div>
                <div class="divUnSuccessToast">
                </div>
            </div>
            <%--Overlay Div--%>
            <div class="divOverlay">
            </div>
            <%--Form Container--%>
            <div class="divFormContainer">
                <div class="divFormHeader ">
                    <div class="divFormTitle">
                        <h3>
                            Goods Issue Reversal</h3>
                        <div class="divLoader">
                            <asp:UpdateProgress ID="UpdateProgress2" runat="server" AssociatedUpdatePanelID="DivisionData"
                                DisplayAfter="0">
                                <ProgressTemplate>
                                    <img src="Images/ajax-loader.gif" />
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </div>
                    </div>
                    <div class="divCloseForm">
                    </div>
                </div>
                <%----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------%>
                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="DivisionData">
                    <ContentTemplate>
                        <div class="divForm">
                            <div class="divCustomerDetails">
                                
                                <div class="divGridContainer">
                                    <table>
                                        <tr>
                                            <td>
                                                <div class="chbSelAll">
                                                    <asp:CheckBox runat="server" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);"
                                                        Visible="false" />
                                                </div>
                                                <asp:GridView CssClass="mGrid Auto" runat="server" ID="gvGIReversal" AutoGenerateColumns="false"
                                                    AllowPaging="true" PageSize="10">
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <ItemTemplate>
                                                                <div class="GridCheckBox">
                                                                    <asp:CheckBox ID="chboxGrid" runat="server" />
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderTemplate>
                                                                Delivery ID
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDeliveryID" Text='<%#DataBinder.Eval(Container.DataItem,"DeliveryID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderTemplate>
                                                                Part Number
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblPartNumber" Text='<%#DataBinder.Eval(Container.DataItem,"PartNumber") %>'></asp:Label>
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
                                                                UOM
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblUOM" Text='<%#DataBinder.Eval(Container.DataItem,"UOM") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderTemplate>
                                                                Issue Qty
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblIssueQty" Text='<%#DataBinder.Eval(Container.DataItem,"Issue Qty") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                         <asp:TemplateField>
                                                            <HeaderTemplate>
                                                                Total Reverse Qty
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblTotalReverseQty" Text='<%#DataBinder.Eval(Container.DataItem,"Total Reverse Qty") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField>
                                                        <HeaderTemplate>
                                                        Reverse Qty
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                        <asp:TextBox ID="txtReverseQty" runat="server"></asp:TextBox>
                                                        </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField>
                                                        <HeaderTemplate>
                                                        Goods Reverse
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelectReverse" Text="Reverse" runat="server"/>
                                                        </ItemTemplate>
                                                        </asp:TemplateField>
                                                        

                                                        <%--<asp:TemplateField>
                        <HeaderTemplate>
                            Action
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Button CssClass="GridButton" runat="server" ID="btnEdit" Text="Edit" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" />
                           <asp:Button CssClass="GridButton" ID="btnIsActive" runat="server" CommandName="cmdIsActive" CommandArgument='<%#((GridViewRow)Container).RowIndex%>' Text='<%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Deactivate":"Activate" %>' />
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                                                        <%--<asp:TemplateField>
                            <HeaderTemplate>
                                Status
                            </HeaderTemplate>
                            <ItemTemplate>--%>
                                                        <%--<%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>--%>
                                                        <%--<asp:Button CssClass="GridButton" runat="server" ID="btnEdit" Text="Edit" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" />
                        <asp:Button CssClass="GridButton" ID="btnIsActive" runat="server" CommandName="cmdIsActive" CommandArgument='<%#((GridViewRow)Container).RowIndex%>' Text='<%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Deactivate":"Activate" %>' />--%>
                                                        <%--</ItemTemplate>
                        </asp:TemplateField>--%>
                                                    </Columns>
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                        <%--<asp:TextBox ID="txtSalesOderNo" runat="server"></asp:TextBox>--%>
                                    </table>
                                </div>
                            </div>
                            <table>
                                <tr>
                                    <td>
                                        <asp:Button runat="server" ID="btnSubmit" Text="Submit" CssClass="Button" OnClick="btnSubmit_Click" />
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <%----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------%>
            </div>
            <%-- </div>--%>
                </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">

        //$(".addNew").click(function () {

        //    $(".table").stop().slideToggle();
        //    if ($(this).val() == "Cancel") {
        //        $(this).val("Add New");
        //    }
        //    else {
        //        $(this).val("Cancel");
        //    }

        //});

        var TotalChkBx;
        var Counter;

        window.onload = function () {
            //Get total no. of CheckBoxes in side the GridView.
            TotalChkBx = parseInt('<%= this.gvGIReversal.Rows.Count %>');

            //Get total no. of checked CheckBoxes in side the GridView.
            Counter = 0;

            //alert(TotalChkBx);
        }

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
                var TargetBaseControl = document.getElementById('<%= this.gvGIReversal.ClientID %>');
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

        function allowOnlyNumber(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }

    </script>
</asp:Content>
