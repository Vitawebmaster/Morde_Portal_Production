<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DistributorAppointmentNew.aspx.cs" Inherits="CEMS.WebView.DistributorAppointmentNew" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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

    <asp:HiddenField ID="hfdisid" runat="server" />
    <asp:HiddenField runat="server" ID="hfUserID" />

    <asp:ScriptManager ID="script" runat="server"></asp:ScriptManager>
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="panel-body">
                <section class="content" style="overflow-x: scroll">

                    <div class="wrapper">

                        <div class="row">
                            <div class="col-md-12">
                                <section class="panel">
                                    <header class="panel-heading">
                                        General Information
                                        <span class="tools pull-right">
                                            <asp:Button ID="btnBACK" Text="Home" OnClick="btnBACK_Click" CssClass="btn btn-primary  pull-left" runat="server" />

                                        </span>
                                        <br />
                                    </header>
                                    <br />
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="col-md-12">
                                                <div class="row">
                                                    <div class="col-md-6">
                                                        <div class="form-group">
                                                            <label>Name Of Applicant</label>
                                                            <asp:TextBox ID="txtNameOfApplication" runat="server" class="form-control error" placeholder="Enter Name Of Application"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="rfvNameOfApplication" SetFocusOnError="true" ValidationGroup="Submit" runat="server" ControlToValidate="txtNameOfApplication" Text="**"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-2 pull-right">
                                                        <div class="form-group">
                                                            <label>Creation Date:</label>

                                                            <asp:Label ID="txtCreationDate" runat="server" OnLoad="txtCreationDate_Load"> </asp:Label>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-md-6">
                                                        <div class="form-group">
                                                            <label>Address </label>
                                                            <asp:TextBox ID="txtAddress" Height="60px" runat="server" class="form-control" placeholder="Enter the Address "></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>State</label>
                                                    <asp:DropDownList ID="ddlState" AutoPostBack="true" OnSelectedIndexChanged="ddlState_SelectedIndexChanged" runat="server" CssClass="form-control"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvState" ValidationGroup="Submit" SetFocusOnError="true" runat="server" InitialValue="0" ControlToValidate="ddlState" Text="**"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>District</label>
                                                    <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-control"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvDistrict" ValidationGroup="Submit" SetFocusOnError="true" runat="server" InitialValue="0" ControlToValidate="ddlDistrict" Text="**"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Pincode</label>

                                                    <asp:TextBox ID="txtPincode" MaxLength="6" runat="server" onkeypress="return onlyNumbers(this);" CssClass="form-control" placeholder=" Enter the Pincode"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvPincode" ValidationGroup="Submit" SetFocusOnError="true" runat="server" ControlToValidate="txtPincode" Text="**"></asp:RequiredFieldValidator>

                                                </div>


                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Population ( As per last Census)</label>
                                                    <asp:TextBox ID="txtPopulation" runat="server" MaxLength="15" class="form-control" placeholder=" Enter the Population"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvPopulation" SetFocusOnError="true" ValidationGroup="Submit" runat="server" ControlToValidate="txtPopulation" Text="**"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Custumer Universe - </label>
                                                    <asp:TextBox ID="txtCustomerUniverse" runat="server" class="form-control" placeholder=" Enter Customer Universe"></asp:TextBox>

                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Telephone No</label>
                                                    <asp:TextBox ID="txtTelephoneNo" MaxLength="12" runat="server" onkeypress="return onlyNumbers(this);" class="form-control" placeholder=" Enter with area code"></asp:TextBox>

                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Mobile No</label>
                                                    <asp:TextBox ID="txtMobileNo" MaxLength="13" onkeypress="return onlyNumbers(this);" runat="server" class="form-control" placeholder="Mobile No"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvMobileNo" SetFocusOnError="true" ValidationGroup="Submit" runat="server" ControlToValidate="txtMobileNo" Text="**"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                        </div>
                                    </div>


                                    <header class="panel-heading" style="font-size: 20px">
                                        Details of Proprietor/Partner:
                                    </header>
                                    <div class="col-md-12">

                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Please Select</label>
                                                    <asp:DropDownList ID="ddlOptionId" runat="server" CssClass="form-control"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvOptionId" ValidationGroup="Submit" SetFocusOnError="true" runat="server" InitialValue="0" ControlToValidate="ddlOptionId" Text="**"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Residential Address - </label>
                                                    <asp:TextBox ID="txtResidentialAddress" runat="server" class="form-control" placeholder=" Enter Residential Address"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvResidentialAddress" ValidationGroup="Submit" SetFocusOnError="true" runat="server" ControlToValidate="txtResidentialAddress" Text="**"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>% Share in Firm -</label>
                                                    <asp:TextBox ID="txtShareinFirm" runat="server" class="form-control" placeholder=" % Share in Firm -"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvtxtShareinFirm" ValidationGroup="Submit" SetFocusOnError="true" runat="server" ControlToValidate="txtShareinFirm" Text="**"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Age</label>
                                                    <asp:TextBox ID="txtAge" MaxLength="3" runat="server" onkeypress="return onlyNumbers(this);" class="form-control error" placeholder=" Enter the Age"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvAge" ValidationGroup="Submit" SetFocusOnError="true" runat="server" ControlToValidate="txtAge" Text="**"></asp:RequiredFieldValidator>

                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="form-group">
                                                    <asp:Button ID="btnAddDetails" runat="server" Text="+ Add" OnClick="btnAddDetails_Click" CssClass="btn btn-primary pull-right" />
                                                </div>
                                            </div>
                                        </div>



                                    </div>

                                    <asp:Panel ID="Panel1" runat="server" ScrollBars="Both" Height="200%" Width="100%">
                                        <div class="box-body table-responsive">
                                            <table class="display table table-striped" id="dynamic-table-other">
                                                <thead>
                                                    <tr>
                                                        <td>
                                                            <asp:GridView ID="gvTempAddGrid1" runat="server" DataKeyNames="ID" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" BorderColor="#0073bf" RowStyle-Width="100px">
                                                                <Columns>
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblDissaId" runat="server" Text="<%# Container.DataItemIndex+1 %>">
                                                                            </asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:BoundField DataField="OptionId" Visible="false" HeaderText="OptionId" />
                                                                    <asp:BoundField DataField="Option" HeaderText="Option" />
                                                                    <asp:BoundField DataField="ResidentialAddress" HeaderText="ResidentialAddress" />
                                                                    <asp:BoundField DataField="ShareInFirm" HeaderText="ShareInFirm" />
                                                                    <asp:BoundField DataField="Age" HeaderText="Age" />


                                                                    <asp:TemplateField HeaderText="Delete">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="lnkDelete" Text="Delete" OnClick="lnkDelete_Click" runat="server"></asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>

                                                        </td>

                                                    </tr>
                                                </thead>
                                            </table>
                                        </div>
                                    </asp:Panel>



                                         <br />

                                    <header class="panel-heading" style="font-size: 20px">
                                        Area Information:
                                    </header>
                                              <div class="panel-body">
                                    <div class="col-lg-12">
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Region :</label>
                                                    <asp:DropDownList ID="ddlRegion" runat="server" class="form-control"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>State</label>
                                                    <asp:DropDownList ID="ddlAreaState" class="form-control" runat="server"></asp:DropDownList>

                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Town :</label>
                                                    <asp:TextBox ID="txtTown" runat="server" class="form-control" placeholder="Enter the Town"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-lg-12">
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">

                                                    <label>Company Depot</label>
                                                    <asp:DropDownList ID="ddlCompanyDepot" class="form-control" runat="server">
                                                        <asp:ListItem Value="1" Selected="True">Yes</asp:ListItem>
                                                        <asp:ListItem Value="0">No</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvCompanyDepot" ValidationGroup="Submit" SetFocusOnError="true" runat="server" InitialValue="0" ControlToValidate="ddlCompanyDepot" Text="**"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>C&FA Location : </label>
                                                    <asp:TextBox ID="txtCFAlocation" runat="server" class="form-control" placeholder="Enter C&FA Location :"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Distance from Depot : </label>
                                                    <asp:TextBox ID="txtDistanceFromDepot" runat="server" class="form-control" placeholder=" Enter Distance from Depot : "></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvDistanceFromDepot" ValidationGroup="Submit" SetFocusOnError="true" runat="server" InitialValue="0" ControlToValidate="txtDistanceFromDepot" Text="**"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                                </div>

                                    <header class="panel-heading" style="font-size: 20px">
                                        Reason 
                                    </header>
                                 <div class="panel-body">
                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Reason for Appointment:</label>
                                                        <asp:DropDownList ID="ddlReasonforAppointment" class="form-control" runat="server"></asp:DropDownList>

                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-5">
                                                    <div class="form-group">
                                                        <label>Resignation from Existing Distributor Enclosed:</label>
                                                        <asp:DropDownList ID="ddlResignationFromexdisEnc" class="form-control" runat="server">
                                                            <asp:ListItem Value="1" Selected="True">Yes</asp:ListItem>
                                                            <asp:ListItem Value="0">No</asp:ListItem>
                                                        </asp:DropDownList>

                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-5">
                                                    <div class="form-group">
                                                        <label>Nil Claim Certificate of the Distributor being replaced enclosed</label>
                                                        <asp:DropDownList ID="ddlnilClaim" class="form-control" runat="server">
                                                            <asp:ListItem Value="1" Selected="True">Yes</asp:ListItem>
                                                            <asp:ListItem Value="0">No</asp:ListItem>
                                                        </asp:DropDownList>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                  
                                     </div>
                                    <header class="panel-heading" style="font-size: 20px">
                                        Payment Terms:
                                    </header>
                                    <div class="panel-body">
                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Advance Draft</label>
                                                        <asp:TextBox ID="txtAdvanceDraft" runat="server" class="form-control" placeholder=" Enter the Advance Draft"></asp:TextBox>

                                                    </div>
                                                </div>
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>RTGS</label>
                                                        <asp:TextBox ID="txtRTGs" runat="server" class="form-control" placeholder=" Enter the RTGS : "></asp:TextBox>

                                                    </div>
                                                </div>
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Advance PDCs</label>
                                                        <asp:TextBox ID="txtAdvancePDCs" runat="server" class="form-control error" placeholder=" Enter Advance PDCs : "></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>


                                    <header class="panel-heading" style="font-size: 20px">
                                        Source of Funds for Morde business:
                                    </header>
                                    <div class="panel-body">
                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Required Amount. L. :</label>
                                                        <asp:TextBox ID="txtRequiredAmount" onkeypress="return onlyNumbers(this);" runat="server" class="form-control error" placeholder="Enter the Requried Amount"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvRequiredAmount" ValidationGroup="Submit" SetFocusOnError="true" runat="server" ControlToValidate="txtRequiredAmount" Text="**"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Available Amount. L.</label>
                                                        <asp:TextBox ID="txtAvaliableAmount" onkeypress="return onlyNumbers(this);" runat="server" class="form-control " placeholder="Enter the Avaliable Amount  "></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvAvaliableAmoun" ValidationGroup="Submit" SetFocusOnError="true" runat="server" ControlToValidate="txtAvaliableAmount" Text="**"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Source Amount :</label>

                                                        <asp:TextBox ID="txtSourceAmount" onkeypress="return onlyNumbers(this);" runat="server" class="form-control " placeholder="Enter  the Source  Amount "></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvSourceAmount" ValidationGroup="Submit" SetFocusOnError="true" runat="server" ControlToValidate="txtSourceAmount" Text="**"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Personal Amount</label>
                                                        <asp:TextBox ID="txtPersonalAmount" onkeypress="return onlyNumbers(this);" runat="server" class="form-control" placeholder=" Enter the Personal Amount"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvPersonalAmount" ValidationGroup="Submit" SetFocusOnError="true" runat="server" ControlToValidate="txtPersonalAmount" Text="**"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Borrowed</label>
                                                        <asp:TextBox ID="txtBorrowed" onkeypress="return onlyNumbers(this);" runat="server" class="form-control error" placeholder=" Enter the Borrowed : "></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvBorrowed" ValidationGroup="Submit" SetFocusOnError="true" runat="server" ControlToValidate="txtBorrowed" Text="**"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Other Source</label>
                                                        <asp:TextBox ID="txtOtherSource" TextMode="MultiLine" runat="server" class="form-control error" placeholder=" Enter Other Source required"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>


                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-6">
                                                    <div class="form-group">
                                                        <label>Comment -</label>
                                                        <asp:TextBox ID="txtComment" placeholder="Enter the Comment" Height="80px" TextMode="MultiLine" runat="server" class="form-control error"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <header class="panel-heading" style="font-size: 20px">
                                        Bank Details
                                    </header>
                                    <div class="panel-body">
                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Name of the Bank :</label>
                                                        <asp:TextBox ID="txtNameOfBank" runat="server" class="form-control error" placeholder="Enter Name of the Bank : "></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Name of Account Holder :  </label>
                                                        <asp:TextBox ID="txtNameofAccountHolder" runat="server" class="form-control error" placeholder="Enter the Name of Account Holder "></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Bank Branch</label>
                                                        <asp:TextBox ID="txtBankBranch" runat="server" class="form-control error" placeholder="Enter the Name of the Bank Banch:"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Bank A/c No</label>
                                                        <asp:TextBox ID="txtBankAcNo" runat="server" class="form-control error" placeholder="Enter the Bank A/c No : "></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Bank Telephone No :</label>
                                                        <asp:TextBox ID="txtBankTelephoneNo" onkeypress="return onlyNumbers(this);" runat="server" class="form-control error" placeholder="Enter the Bank of telephone No"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Credit Limit :</label>
                                                        <asp:TextBox ID="txtCreaditLimits" onkeypress="return onlyNumbers(this);" runat="server" class="form-control error" placeholder="Enter the Creadit Limits : "></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvCreaditLimits" ValidationGroup="Submit" SetFocusOnError="true" runat="server" ControlToValidate="txtCreaditLimits" Text="**"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                    </div>

                                    <header class="panel-heading" style="font-size: 20px">
                                        Infrastructue available for Morde business:
                                    </header>


                                    <div class="panel-body">
                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Shop/Office :</label>
                                                        <%--<label>Available</label><br>--%>
                                                        <asp:DropDownList ID="ddlShopOffice" CssClass="form-control" runat="server">
                                                            <asp:ListItem Selected="True" Value="1">Yes</asp:ListItem>
                                                            <asp:ListItem Value="0">No</asp:ListItem>
                                                        </asp:DropDownList>

                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Shop Sq. Ft. :</label>
                                                        <asp:TextBox ID="txtShopSqFt" runat="server" class="form-control" placeholder="Enter the Shop Sq. Ft."></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Godown/Storage Space:</label>
                                                        <%--<label>Available</label><br>--%>
                                                        <asp:DropDownList ID="ddlGodown" class="form-control" runat="server">
                                                            <asp:ListItem Selected="True" Value="1">Yes</asp:ListItem>
                                                            <asp:ListItem Value="0">No</asp:ListItem>
                                                        </asp:DropDownList>

                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Godown Sq. Ft. :</label>
                                                        <asp:TextBox ID="txtGodtownSqft" runat="server" class="form-control error" placeholder="Enter the Sq. Ft."></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Vehicle :</label>
                                                        <%-- <label>Available</label><br>--%>
                                                        <asp:DropDownList ID="ddlVehical" class="form-control" runat="server">
                                                            <asp:ListItem Selected="True" Value="1">Yes</asp:ListItem>
                                                            <asp:ListItem Value="0">No</asp:ListItem>
                                                        </asp:DropDownList>

                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Type</label>
                                                        <asp:DropDownList ID="ddlVehicalType" class="form-control" runat="server">
                                                            <asp:ListItem Selected="True" Value="1">Two Wheeler</asp:ListItem>
                                                            <asp:ListItem Value="0">Four Wheeler</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Number:</label>
                                                        <asp:TextBox ID="txtVehicalNumber" runat="server" class="form-control error" placeholder="Enter the Vehical Number"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>


                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Dedicated Salesman</label>
                                                        <asp:DropDownList ID="ddlDedicatedSalesman" class="form-control" runat="server">
                                                            <asp:ListItem Selected="True" Value="1">Yes</asp:ListItem>
                                                            <asp:ListItem Value="0">No</asp:ListItem>
                                                        </asp:DropDownList>

                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Expected Turnover :</label>
                                                        <asp:TextBox runat="server" ID="txtExpectedTurnover" class="form-control error" placeholder="Enter the Expected Turn Over"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Value :</label>
                                                        <asp:TextBox ID="txtValue" runat="server" class="form-control error" placeholder="Enter the Value"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Volume:</label>
                                                        <asp:TextBox ID="txtVolume" runat="server" class="form-control error" placeholder="Enter the volume"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>




                                    <header class="panel-heading" style="font-size: 20px">
                                        Background of the Applicant :
                                    </header>

                                    <div class="panel-body">
                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Name of the Company</label>
                                                        <asp:TextBox runat="server" ID="txtNameofCompany" class="form-control error" placeholder="Enter the Name Of the Company"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvNameofCompany" ValidationGroup="Submit" SetFocusOnError="true" runat="server" ControlToValidate="txtNameofCompany" Text="**"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>When Started</label>
                                                        <asp:TextBox runat="server" ID="txtWhenStarted" class="form-control error" placeholder="Enter the Name Of Company Started"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvWhenStarted" ValidationGroup="Submit" SetFocusOnError="true" runat="server" ControlToValidate="txtWhenStarted" Text="**"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Turn over</label>
                                                        <asp:TextBox ID="txtTurnover" runat="server" class="form-control error" placeholder="Enter the Turn Over"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvTurnover" ValidationGroup="Submit" SetFocusOnError="true" runat="server" ControlToValidate="txtTurnover" Text="**"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                                <div class="col-md-2">
                                                    <asp:Button ID="btnCompanyAdd" runat="server" Text="+Add" OnClick="btnCompanyAdd_Click" CssClass="btn btn-primary pull-left" />
                                                </div>
                                            </div>
                                        </div>

                                        <asp:Panel ID="P1" runat="server" ScrollBars="Both" Height="200%" Width="100%">
                                            <div class="box-body table-responsive">
                                                <table class="display table table-striped" id="dynamic-table-other">
                                                    <thead>
                                                        <tr>
                                                            <td>
                                                                <asp:GridView ID="gvTempAddGrid" runat="server" DataKeyNames="ID" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" BorderColor="#0073bf" RowStyle-Width="100px">
                                                                    <Columns>
                                                                        <asp:TemplateField>
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblDisId" runat="server" Text="<%# Container.DataItemIndex+1 %>">
                                                                                </asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:BoundField DataField="NameofCompany" HeaderText="NameofCompany" />
                                                                        <asp:BoundField DataField="WhenStarted" HeaderText="WhenStarted" />
                                                                        <asp:BoundField DataField="TurnOver" HeaderText="TurnOver" />

                                                                        <asp:TemplateField HeaderText="Delete">
                                                                            <ItemTemplate>
                                                                                <asp:LinkButton ID="lnkDelete" OnClick="lnkDelete_Click1" Text="Delete" runat="server"></asp:LinkButton>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>

                                                            </td>

                                                        </tr>
                                                    </thead>
                                                </table>
                                            </div>
                                        </asp:Panel>


                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-5">
                                                    <div class="form-group">
                                                        <label>Any criminal prosecution/civil litigation pending against the applicant</label>
                                                        <asp:DropDownList ID="ddlCriminalprosecutionDetails" class="form-control error" runat="server">
                                                            <asp:ListItem Value="0" Selected="True">Yes</asp:ListItem>
                                                            <asp:ListItem Value="1">No</asp:ListItem>
                                                        </asp:DropDownList>

                                                    </div>
                                                </div>

                                            </div>
                                        </div>
                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                    </div>
                                                    If Yes provide details -
							                  <asp:TextBox runat="server" ID="txtCriminalDetails" TextMode="MultiLine" class="form-control error" Width="500px" Height="50px" placeholder="Enter the Criminal Details"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>


                                    <header class="panel-heading" style="font-size: 20px">
                                        Documents to be enclosed with application:
                                    </header>



                                    <div class="panel-body">
                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-5">
                                                    <div class="form-group">
                                                        <label>1.Application for distributorship on firm letterhead with date and stamp/signature of applicant or all partners.</label>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-5">
                                                    <div class="form-group">

                                                        <label>2.Licenses and registration</label>
                                                        <asp:TextBox ID="txtLicence" class="form-control error" runat="server"></asp:TextBox>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>



                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-5">
                                                    <div class="form-group">
                                                        <label>FSSAI Certificate</label>
                                                        <asp:TextBox ID="txtFSSAICertificate" placeholder="Enter the FSSAI Certificate" class="form-control error" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>


                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-5">
                                                    <div class="form-group">
                                                        <label>Firm registration certificate (with registrar of firms)</label>
                                                        <asp:TextBox ID="txtxFirmRegistrationCertificate" class="form-control error" runat="server" placeholder="Firm registration certificate (with registrar of firms)"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>



                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-5">
                                                    <div class="form-group">
                                                        <label>Income Tax No. (PANCard)</label>
                                                        <asp:TextBox ID="txtIncomeTaxNo" runat="server" class="form-control error" placeholder=" Enter the Income Tax No. (PANCard)"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>



                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-5">
                                                    <div class="form-group">
                                                        <label>Sales Tax registration certificate (local & central)</label>
                                                        <asp:TextBox ID="txtSalestaxregCerti" runat="server" class="form-control error" placeholder=" Enter the Sales Tax registration certificate (local & central)"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>


                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-5">
                                                    <div class="form-group">
                                                        <label>Shops and establishment Act</label>
                                                        <asp:TextBox ID="txtShopsEstablish" runat="server" class="form-control error" placeholder=" Enter the Shops and establishment Act"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                    </div>


                                    <header class="panel-heading" style="font-size: 20px">
                                        General Terms:
                                    </header>
                                    <div class="panel-body">

                                        <div class="col-md-12">
                                            <div class="col-md-12">
                                                <div class="form-group">
                                                    <label>
                                                        a) Any goods of competitive nature in Cocoa & Chocolate Category cannot be sold during the tenure of distributorship of Morde. Nor, the
								     distributor is allowed to work for competition using any of his business associate.</label>
                                                </div>
                                            </div>
                                            <br>
                                            <div class="col-md-12">
                                                <div class="form-group">
                                                    <label>
                                                        b) Distributor margins to be benchmarked at 10% to maintain UCP.  Claim amount will be adjusted against excess collection over & above 
								   10% margin earned. 
                                                    </label>
                                                </div>
                                            </div>
                                            <div class="col-md-12">
                                                <div class="form-group">
                                                    <label>
                                                        c) Any deficit below 6% margin for the “sale to End Users” will be reimbursed through secondary claims. Traders, Sub Distributors, 
								     Industrial Clients & Large Institutional clients will be an exception and not covered under the plan.  
                                                    </label>
                                                </div>
                                            </div>

                                            <div class="col-md-12">
                                                <div class="form-group">
                                                    <label>
                                                        d) Distributors are expected to provide proper customer service and coverage within allotted geography only . Infiltration of  stock to 
								     another distributor's geography is not allowed. Distributors are expected to protect Morde's business interest by avoiding unnesessary 
									      issues in the market. Business growth in alloted geography should be given Top Priority.
                            	
                                                    </label>
                                                </div>
                                            </div>
                                            <div class="col-md-12">
                                                <div class="form-group">
                                                    <label>
                                                        e) Secondary Sales data & Stock & Sale Statement and other business reports  shall be provided by the distributor in the given format.
                                                    </label>
                                                </div>
                                            </div>
                                            <div class="col-md-12">
                                                <div class="form-group">
                                                    <label>
                                                        f) We mutually agree that in future course of business, market or business dynamics may demand having a second distributor. 
								     During such time Morde shall have the right to appoint a distributor. However, Morde shall conduct such appointment with due 
									      discussinos with you.
                                                    </label>
                                                </div>
                                            </div>
                                            <div class="col-md-12">
                                                <div class="form-group">
                                                    <label>g) Payments to be given in advance through RTGS</label>
                                                    <div class="row">
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label>Territory : </label>
                                                                <asp:TextBox ID="txtTerritory" CssClass="form-control" runat="server"></asp:TextBox>

                                                            </div>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label>Gereral Town :</label>
                                                                <asp:TextBox ID="txtGeneralTown" CssClass="form-control" runat="server"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label>Status </label>
                                                                <asp:DropDownList ID="ddlStatus" CssClass="form-control" runat="server"></asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvStatus" ValidationGroup="Submit" SetFocusOnError="true" InitialValue="0" runat="server" ControlToValidate="ddlStatus" Text="**"></asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label>Margins – 10% </label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-md-12">
                                                <div class="form-group">
                                                    <label>
                                                        h) Outside main city limits we shall appoint sub distributors under you with advance payment terms. Your service fee for such  
			sub-distributors despatches will be at 3% (e.g :  & others)   
			Billing to such sub-distributors be done by you on your landed cost and secondary freight from your point to their locations shalll be
			paid by sub-distributors.
			Company shall be free to remove the sub distributor status of a particular town to make it a direct distributor catered by the company. 
                                                    </label>
                                                </div>
                                            </div>
                                            <div class="col-md-12">
                                                <div class="form-group">
                                                    <label>
                                                        i) Company reserves the right of :<br>
                                                        direct supply to industrial clients & some specific large institutional clients, where there is no scope for accommodating distributor 
								margin  & revise the terms & conditions of working with mutual discussion. 
                                                    </label>
                                                </div>
                                            </div>
                                        </div>



                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label><strong>Declaration :</strong></label>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-10">
                                                <div class="form-group">
                                                    <label>We hereby confirm that declaration diven in the application for appointment are true and correct according to our knowledge </label>
                                                    and belief.</label>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Proprietor :</label>
                                                        <asp:TextBox ID="txtProprietor" CssClass="form-control" runat="server" placeholder=" Enter the Proprietor "></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>M/S :</label>
                                                        <asp:TextBox ID="txtMS" CssClass="form-control" runat="server" placeholder=" Enter the M/S"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-6">
                                                    <div class="form-group">
                                                        <label>General  Address :</label>
                                                        <asp:TextBox ID="txtGeneralAddress" CssClass="form-control" runat="server" TextMode="MultiLine" placeholder=" Enter the General Address" cols="70" Rows="5" Width="500px" Height="50px"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>


                                    <div class="panel-body" id="divRecommendationforappointment" runat="server" visible="false">
                                        <header class="panel-heading" style="font-size: 20px">
                                            Recommendation for appointment:
                                        </header>
                                        <br />


                                        <div class="col-lg-16">
                                            <h5 class="pull-left">
                                                <strong>Contacted By :
                                                <asp:Label ID="txtContactedBy" runat="server"> </asp:Label>
                                                </strong>
                                            </h5>

                                        </div>
                                        <div class="col-lg-16">
                                            <h5 class="pull-right">
                                                <strong>Creation Date:
                                                <asp:Label ID="txtCreationDdate" OnLoad="txtCreationDdate_Load" runat="server"> </asp:Label>
                                                </strong>
                                            </h5>

                                        </div>
                                        <br />



                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-6">
                                                    <div class="form-group">
                                                        <label>History</label>
                                                        <asp:TextBox ID="txtHistory" Enabled="false" Height="100" TextMode="MultiLine" runat="server" class="form-control error" placeholder="Enter the History"></asp:TextBox>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-6">
                                                    <div class="form-group">
                                                        <label>Comment</label>
                                                        <asp:TextBox ID="txtRecommendationforappointmentComment" Height="60" runat="server" class="form-control error" placeholder="Enter the Comment"></asp:TextBox>

                                                    </div>
                                                </div>


                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Manager Status</label>

                                                        <asp:DropDownList ID="ddlmstatus" runat="server" class="form-control error" placeholder="Enter the Comment"></asp:DropDownList>

                                                    </div>
                                                </div>
                                            </div>

                                        </div>
                                        <%--    <div class="col-lg-12">
                                     <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>Signatures with Full name in Capital</label>
                                                <asp:TextBox ID="txtSignatures" Height="40" runat="server" class="form-control error" placeholder="Enter the Signatures with Full name in Capital"></asp:TextBox>
                                               
                                            </div>
                                        </div>
                                    </div>
                                    
                                    </div>
                                    <div class="col-lg-12">
                                     <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Sales Executive Name</label>
                                                <asp:TextBox ID="txtSalesExecutiveName"  runat="server" class="form-control error" placeholder="Enter the Sales Executive Name"></asp:TextBox>
                                               
                                            </div>

                                        </div>
                                         <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Approved by</label>
                                                <asp:TextBox ID="txtSalesExecutiveApprovedby"  runat="server" class="form-control error" placeholder="Enter the Sales Executive Approved by"></asp:TextBox>
                                               
                                            </div>
                                        </div>


                                         <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Date</label>
                                                <asp:TextBox ID="txtSDate" Visible="false" runat="server" class="form-control error" ></asp:TextBox>
                                               
                                            </div>
                                        </div>
                                    </div> 
                                    </div>
                                    <div class="col-lg-12">
                                     <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>ASM Name</label>
                                                <asp:TextBox ID="txtASMName"  runat="server" class="form-control error" placeholder="Enter the ASM Name"></asp:TextBox>
                                               
                                            </div>

                                        </div>
                                         <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Approved by</label>
                                                <asp:TextBox ID="txtapprovedby"  runat="server" class="form-control error" placeholder="Enter the ASM Approved by"></asp:TextBox>
                                               
                                            </div>
                                        </div>


                                         <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Date</label>
                                                <asp:TextBox ID="txtAdate" Visible="false" runat="server" class="form-control error" ></asp:TextBox>
                                               
                                            </div>
                                        </div>
                                    </div> 
                                    </div>
                                    <div class="col-lg-12">
                                     <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>ZSM Name</label>
                                                <asp:TextBox ID="txtZSMName"  runat="server" class="form-control error" placeholder="Enter the ZSM Name"></asp:TextBox>
                                               
                                            </div>

                                        </div>
                                         <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Approved by</label>
                                                <asp:TextBox ID="txtZsmApproved"  runat="server" class="form-control error" placeholder="Enter the ZSM Approved by"></asp:TextBox>
                                               
                                            </div>
                                        </div>


                                         <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Date</label>
                                                <asp:TextBox ID="txtZdate" Visible="false" runat="server" class="form-control error" ></asp:TextBox>
                                               
                                            </div>
                                        </div>
                                    </div> 
                                    </div>
                                    <div class="col-lg-12">
                                     <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>Approved for Appointment</label>
                                                <asp:TextBox ID="txtApprovedforAppointment" Height="40" runat="server" class="form-control error" placeholder="Enter the Approved for Appointment"></asp:TextBox>
                                               
                                            </div>
                                        </div>
                                    </div>
                                    
                                    </div>
                                    <div class="col-lg-12">
                                     <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Country Head:</label>
                                                <br />
                                                <label>RAKESH KUMAR </label>
                                               
                                            </div>
                                        </div>
                                         <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Approved by</label>
                                                <asp:TextBox ID="txtcApprovedBy" Visible="false"  runat="server" class="form-control error" placeholder="Enter the Country Head Approved by"></asp:TextBox>
                                               
                                            </div>
                                        </div>
                                          <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Date</label>
                                                <asp:TextBox ID="txtCdate" Visible="false" runat="server" class="form-control error" ></asp:TextBox>
                                               
                                            </div>
                                        </div>


                                         
                                    </div>
                                         </div>
                                    <div class="col-lg-12">
                                     <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Director:</label>
                                                <br />
                                                <label>HARSHAL MORDE </label>
                                               
                                            </div>
                                        </div>
                                         <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Approved by</label>
                                                <asp:TextBox ID="txtddApprovedby" Visible="false"  runat="server" class="form-control error" placeholder="Enter the Country Head Approved by"></asp:TextBox>
                                               
                                            </div>
                                        </div>
                                          <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Date</label>
                                                <asp:TextBox ID="txtdddate" Visible="false" runat="server" class="form-control error" ></asp:TextBox>
                                               
                                            </div>
                                        </div>        
                                    </div>
                                         </div>--%>
                                    </div>


                                    <div class="row">
                                        <div class="col-md-12">
                                            <span class="pull-right">
                                                <asp:Button ID="btnSubmit" ValidationGroup="Submit" OnClick="btnSubmit_Click" runat="server" class="btn btn-primary" Text="Submit" />
                                            </span>
                                        </div>
                                    </div>


                                </section>
                            </div>



                        </div>
                    </div>
            </div>
            </section>
            </div>
            
            
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">
        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtWhenStarted").datepick({ dateFormat: 'dd M yyyy' });

        };


        function ValDigit(val) {

            var keyCodeEntered = (event.which) ? event.which : (window.event.keyCode) ? window.event.keyCode : -1;

            if ((keyCodeEntered >= 48) && (keyCodeEntered <= 57)) {

                return true;

            }

            else if (keyCodeEntered == 46) {

                if ((val.value) && (val.value.indexOf('.') >= 0))

                    return false;

                else

                    return true;

            }



            return false;

        }
        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }
    </script>

</asp:Content>


