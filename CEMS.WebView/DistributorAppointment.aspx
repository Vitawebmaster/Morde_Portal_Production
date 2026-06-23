<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DistributorAppointment.aspx.cs" Inherits="CEMS.WebView.DistributorAppointment" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="script" runat="server"></asp:ScriptManager>
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <section class="content" style="overflow-x: scroll">
                <div class="wrapper">
                    <!-- Customer list start -->
                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">

                                <!-- General information form start -->
                                <header class="panel-heading" style="font-size: 20px">
                                    General Information
                                </header>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>Name Of Applicant</label>
                                                <asp:TextBox ID="txtNameOfApplicant" runat="server" class="form-control error" placeholder="Enter Name Of Applicant"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvNameofApplicant" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="txtNameOfApplicant" Text="**"></asp:RequiredFieldValidator>
                                                <%--<input type="text" class="form-control error" placeholder="Enter Name Of Applicant" required>--%>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-5">
                                            <div class="form-group">
                                                <label>Address </label>
                                                <asp:TextBox ID="txtAddress" Height="75px" runat="server" class="form-control" placeholder="Enter Address "></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>State</label>
                                                <asp:DropDownList ID="ddlMainState" AutoPostBack="true" OnSelectedIndexChanged="ddlMainState_SelectedIndexChanged" runat="server" CssClass="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="ddlMainState" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>District</label>
                                                <asp:DropDownList ID="ddlMainDistrict" runat="server" CssClass="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="ddlMainDistrict" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Pincode</label>

                                                <asp:TextBox ID="txtPincode" MaxLength="6" runat="server" onkeypress="return onlyNumbers(this);" class="form-control error" placeholder="Pincode"></asp:TextBox>

                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ValidationExpression="\\d{5}(-\\d{4})?$" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="txtPincode" Text="**"></asp:RequiredFieldValidator>
                                            </div>


                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Population ( As per last Census)</label>
                                                <asp:TextBox ID="txtPopulation" runat="server" MaxLength="15" onkeypress="return onlyNumbers(this);" class="form-control" placeholder="Population"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" validationexpression="^[0-9]{12}$" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="txtNameOfApplicant" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Custumer Universe - </label>
                                                <asp:TextBox ID="txtCustomer" runat="server" class="form-control" placeholder="Customer Universe"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Telephone</label>
                                                <asp:TextBox ID="txtTelephone" onkeypress="return onlyNumbers(this);" runat="server" MaxLength="12" class="form-control" placeholder="(with area code)"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Mobile No</label>
                                                <asp:TextBox ID="txtMobileNo" MaxLength="10" onkeypress="return onlyNumbers(this);" runat="server" class="form-control" placeholder="Mobile No"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" validationexpression="^[0-9]{10}$" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="txtMobileNo" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Details of Proprietor/Partner</label>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Please Select</label>
                                                <asp:DropDownList ID="ddlBType" AutoPostBack="true" OnSelectedIndexChanged="ddlBType_SelectedIndexChanged" runat="server" CssClass="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="ddlBType" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                </br>
                                <asp:Button ID="btnPartnerAdd" runat="server" Text="+ Add" OnClick="btnPartnerAdd_Click" CssClass="btn btn-primary" />
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Name</label>
                                                <asp:TextBox ID="txtPName" runat="server" class="form-control error" placeholder="Name"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Residential Address - </label>
                                                <asp:TextBox ID="TxtPRAddress" runat="server" class="form-control" placeholder="Address"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>% Share in Firm -</label>
                                                <asp:TextBox ID="txtPShare" runat="server" class="form-control" placeholder=" % Share in Firm -"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Age</label>
                                                <asp:TextBox ID="txtPAge" onkeypress="return onlyNumbers(this);" runat="server" class="form-control error" placeholder="Age"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>

                                    

                                </div>


                                <asp:UpdatePanel ID="upTempTable" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <div class="panel-body">
                                                        <div class="adv-table">
                                                            <div class="box-body table-responsive no-padding" align="center">
                                                                <div class="chbSelAll">
                                                                    <asp:CheckBox runat="server" ID="CheckBox1" Visible="false" />
                                                                </div>
                                                                <asp:Repeater runat="server" ID="rptMyCart" OnItemCommand="rptMyCart_ItemCommand" >
                                                                    <HeaderTemplate>
                                                                        <table class="table table-bordered table-striped">
                                                                            <thead>
                                                                                <tr>
                                                                                    <th class="text-center">Name</th>
                                                                                    <th class="text-center">Residential Address </th>
                                                                                    <th class="text-center">Share in Firm </th>
                                                                                    <th class="text-center">Age</th>
                                                                                </tr>
                                                                            </thead>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <%--<tbody>
                                                                            <tr>
                                                                                <td>
                                                                                    <asp:Label ID="lblPName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PName") %>'></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:Label ID="lblPAddress" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ResidentialAddress") %>'></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:Label ID="lblShare" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Shares") %>'></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:Label ID="lblAge" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Age") %>'></asp:Label>
                                                                                </td>
                                                                            </tr>
                                                                        </tbody>--%>
                                                                        </table>
                                                                    </ItemTemplate>
                                                                </asp:Repeater>
                                                                <%--<asp:Button runat="server" ID="btnSubmit" Visible="true" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />--%>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>  
                                        </ContentTemplate>
                                    </asp:UpdatePanel>


                                <!-- Address details form start -->
                                <header class="panel-heading" style="font-size: 20px">
                                    Area Information:
                                </header>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Region :</label>
                                                <asp:TextBox ID="txtReagion" runat="server" class="form-control" placeholder="Region"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>State</label>
                                                <asp:DropDownList ID="ddlState" class="form-control" runat="server"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="ddlState" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Town :</label>
                                                <asp:TextBox ID="txtTown" runat="server" class="form-control" placeholder="Enter Location"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Supplied from : </label>
                                                <label>Company Depot</label>
                                                <asp:DropDownList ID="ddlCompany" class="form-control" runat="server">
                                                    <asp:ListItem Value="1" Selected="True">Yes</asp:ListItem>
                                                    <asp:ListItem Value="0">No</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="ddlCompany" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>C&FA Location : </label>
                                                <asp:TextBox ID="txtCFAloc" runat="server" class="form-control" placeholder="C&FA Location :"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Distance from Depot : </label>
                                                <asp:TextBox ID="txtDistanceFromDepo" runat="server" onkeyup="javascript:this.value=Comma(this.value);" class="form-control" placeholder="Distance from Depot : "></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator9" validationexpression="^[0-9]{4}$" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="txtDistanceFromDepo" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <header class="panel-heading" style="font-size: 20px">
                                    Reason 
                                </header>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Reason for Appointment:</label>
                                                <asp:DropDownList ID="ddlReason" class="form-control" runat="server"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="ddlReason" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-5">
                                            <div class="form-group">
                                                <label>Resignation from Existing Distributor Enclosed:</label>
                                                <asp:DropDownList ID="ddlResignation" class="form-control" runat="server">
                                                    <asp:ListItem Value="1" Selected="True">Yes</asp:ListItem>
                                                    <asp:ListItem Value="0">No</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator11" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="ddlResignation" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-5">
                                            <div class="form-group">
                                                <label>Nil Claim Certificate of the Distributor being replaced enclosed</label>
                                                <asp:DropDownList ID="ddlnil" class="form-control" runat="server">
                                                    <asp:ListItem Value="1" Selected="True">Yes</asp:ListItem>
                                                    <asp:ListItem Value="0">No</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator12" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="ddlnil" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!-- Address details form end -->
                                <header class="panel-heading" style="font-size: 20px">
                                    Payment Terms:
                                </header>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Advance Draft</label>
                                                <asp:TextBox ID="txtAdvance" runat="server" class="form-control" placeholder="Advance Draft"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>RTGS</label>
                                                <asp:TextBox ID="txtRTGs" runat="server" class="form-control" placeholder="RTGS : "></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Advance PDCs</label>
                                                <asp:TextBox ID="txtAdvancePDCs" runat="server" class="form-control error" placeholder="Advance PDCs : "></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <!-- Tax details form start -->
                                <header class="panel-heading" style="font-size: 20px">
                                    Source of Funds for Morde business:
                                </header>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Required Rs. L. :</label>
                                                <asp:TextBox ID="txtRequired" onkeyup="javascript:this.value=Comma(this.value);" runat="server" class="form-control error" placeholder="In Lakhs :: "></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator13" ValidationExpression="[0-9]*\.?[0-9]*" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="txtRequired" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Available Rs. L.</label>
                                                <asp:TextBox ID="txtAvaliable" onkeyup="javascript:this.value=Comma(this.value);" runat="server" class="form-control " placeholder="In Lakhs  : "></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator14" ValidationExpression="[0-9]*\.?[0-9]*" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="txtAvaliable" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Source :</label>

                                                <asp:TextBox ID="txtSource" runat="server" class="form-control " placeholder="Enter Source  "></asp:TextBox>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Personal</label>
                                                <asp:RequiredFieldValidator onkeyup="javascript:this.value=Comma(this.value);" ID="RequiredFieldValidator15" ValidationExpression="[0-9]*\.?[0-9]*" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="txtDistanceFromDepo" Text="**"></asp:RequiredFieldValidator>
                                                <asp:TextBox ID="txtPersonal" runat="server" class="form-control" placeholder="Personal Amount"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Borrowed</label>


                                                <asp:TextBox ID="txtBorrowed" onkeyup="javascript:this.value=Comma(this.value);" runat="server" class="form-control error" placeholder="Borrowed : "></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator16" ValidationExpression="[0-9]*\.?[0-9]*" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="txtBorrowed" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Other Source</label>
                                                <asp:TextBox ID="txtOtherSource" TextMode="MultiLine" runat="server" class="form-control error" placeholder="Other Source required"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-5">
                                            <div class="form-group">
                                                <label>Explain -</label>
                                                <asp:TextBox ID="txtExplain" placeholder="Explain" Height="105px" TextMode="MultiLine" runat="server" class="form-control error"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!-- Tax details form end -->

                                <!-- Bank details form start -->
                                <header class="panel-heading" style="font-size: 20px">
                                    Bank Details
                                </header>
                                <div class="panel-body">
                                    <div class="row">

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Name of the Bank :</label>
                                                <asp:TextBox ID="txtNameOfBank" runat="server" class="form-control error" placeholder="Enter Name of the Bank : "></asp:TextBox>
                                            </div>
                                        </div>


                                    </div>

                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Name of Account Holder :  </label>
                                                <asp:TextBox ID="txtNameAccount" runat="server" class="form-control error" placeholder="Enter Name of Account Holder "></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Bank Branch</label>
                                                <asp:TextBox ID="txtBBranch" runat="server" class="form-control error" placeholder="Enter Name of the Bank : "></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Bank A/c No</label>
                                                <asp:TextBox ID="txtBankAcNo" runat="server" MaxLength="12" onkeypress="return onlyNumbers(this);" class="form-control error" placeholder="Enter Bank A/c No : "></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Tel. No :</label>
                                                <asp:TextBox ID="txtTel" runat="server" MaxLength="12" onkeypress="return onlyNumbers(this);" class="form-control error" placeholder="Enter tel of the Bank : "></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Credit Limit :</label>
                                                <asp:TextBox ID="txtCreadit" runat="server" class="form-control error" placeholder="Enter Creadit Limit : "></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <!-- Bank details form end -->
                                <!-- Contact details form start -->
                                <header class="panel-heading" style="font-size: 20px">
                                    Infrastructue available for Morde business:
                                </header>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Shop/Office :</label>
                                                <label>Available</label><br>
                                                <asp:DropDownList ID="ddlShop" CssClass="form-control" runat="server">
                                                    <asp:ListItem Selected="True" Value="1">Yes</asp:ListItem>
                                                    <asp:ListItem Value="0">No</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="ddlResignation" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Sq. Ft. :</label>
                                                <asp:TextBox runat="server" onkeyup="javascript:this.value=Comma(this.value);" ID="txtSqFt" class="form-control" placeholder="Enter Sq. Ft."></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Godown/Storage Space:</label>
                                                <label>Available</label><br>
                                                <asp:DropDownList ID="ddlGodown" class="form-control" runat="server">
                                                    <asp:ListItem Selected="True" Value="1">Yes</asp:ListItem>
                                                    <asp:ListItem Value="0">No</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator18" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="ddlResignation" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Sq. Ft. :</label>
                                                <asp:TextBox runat="server" onkeyup="javascript:this.value=Comma(this.value);" ID="txtGodtown" class="form-control error" placeholder="Enter Sq. Ft."></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Vehicle :</label>
                                                <label>Available</label><br>
                                                <asp:DropDownList ID="ddlVehical" class="form-control" runat="server">
                                                    <asp:ListItem Selected="True" Value="1">Yes</asp:ListItem>
                                                    <asp:ListItem Value="0">No</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator19" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="ddlResignation" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Type</label>
                                                <asp:DropDownList ID="ddlVehicalType" class="form-control" runat="server">
                                                    <asp:ListItem Selected="True" Value="1">Two Wheeler</asp:ListItem>
                                                    <asp:ListItem Value="0">Four Wheeler</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Number:</label>
                                                <asp:TextBox runat="server" onkeypress="return onlyNumbers(this);" ID="txtNumber" class="form-control error" placeholder="Enter Number"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Dedicated Salesman</label>
                                                <asp:DropDownList ID="ddlDedicated" class="form-control" runat="server">
                                                    <asp:ListItem Selected="True" Value="1">Yes</asp:ListItem>
                                                    <asp:ListItem Value="0">No</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator20" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="ddlResignation" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Expected Turnover :</label>
                                                <asp:TextBox runat="server" ID="txtExpected" class="form-control error" placeholder="Enter Expected Turn Over"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Value :</label>
                                                <asp:TextBox runat="server" ID="txtValue" class="form-control error" placeholder="Enter Value"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Volume:</label>
                                                <asp:TextBox runat="server" ID="txtVolume" class="form-control error" placeholder="Enter volume"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!-- Contact details form end -->

                                <header class="panel-heading" style="font-size: 20px">
                                    Background of the Applicant :
                                </header>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Name of the Company</label>
                                                <asp:TextBox runat="server" ID="txtCompany" class="form-control error" placeholder="Enter Name Of the Company"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Since When</label>
                                                <asp:TextBox runat="server" ID="txtWhenStart" class="form-control error" placeholder="Enter volume"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Turn over</label>
                                                <asp:TextBox runat="server" ID="txtTurn" class="form-control error" placeholder="Enter Turn Over"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <asp:Button ID="btnCompanyAdd" runat="server" Text="+Add" OnClick="btnCompanyAdd_Click" CssClass="btn btn-primary" />
                                        </div>
                                    </div>


                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="panel-body">
                                                <div class="adv-table">
                                                    <div class="box-body table-responsive no-padding" align="center">
                                                        <div class="chbSelAll">
                                                            <asp:CheckBox runat="server" ID="CheckBox2" Visible="false" />
                                                        </div>
                                                        <asp:Repeater runat="server" ID="rptCompCart" OnItemCommand="rptCompCart_ItemCommand">
                                                            <HeaderTemplate>
                                                                <table class="table table-bordered table-striped">
                                                                    <thead>
                                                                        <tr>
                                                                            <th class="text-center">Name of the Company</th>
                                                                            <th class="text-center">Since When  </th>
                                                                            <th class="text-center">Turn over</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <%--    <tbody>--%>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblCName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CName") %>'></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:Label ID="lblSince" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SinceWhen") %>'></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:Label ID="lblTurnOver" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"TurnOver") %>'></asp:Label>
                                                                    </td>

                                                                </tr>
                                                                <%--   </tbody>--%>
                                                        </table>
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                        <%--<asp:Button runat="server" ID="btnSubmit" Visible="true" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />--%>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-5">
                                            <div class="form-group">
                                                <label>Any criminal prosecution/civil litigation pending against the applicant</label>
                                                <asp:DropDownList ID="ddlCriminal" class="form-control error" runat="server">
                                                    <asp:ListItem Value="0" Selected="True">Yes</asp:ListItem>
                                                    <asp:ListItem Value="1">No</asp:ListItem>
                                                </asp:DropDownList>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                            </div>
                                            If Yes provide details -
							 <asp:TextBox runat="server" ID="txtCriminalDetails" TextMode="MultiLine" class="form-control error" Width="500px" Height="50px" placeholder="Enter Criminal Details"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <header class="panel-heading" style="font-size: 20px">
                                    Documents to be enclosed with application:
                                </header>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-5">
                                            <div class="form-group">
                                                <label>1.Application for distributorship on firm letterhead with date and stamp/signature of applicant or all partners.</label>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-5">
                                            <div class="form-group">

                                                <label>2.Licenses and registration</label>
                                                <asp:TextBox ID="txtLicence" class="form-control error" runat="server"></asp:TextBox>

                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-5">
                                            <div class="form-group">
                                                <label>FSSAI Certificate</label>
                                                <asp:TextBox ID="txtFSSAI" class="form-control error" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-5">
                                            <div class="form-group">
                                                <label>Firm registration certificate (with registrar of firms)</label>
                                                <asp:TextBox ID="txtxFirmRegistration" class="form-control error" runat="server" placeholder="Firm registration certificate (with registrar of firms)"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-5">
                                            <div class="form-group">
                                                <label>Income Tax No. (PAN)</label>
                                                <asp:TextBox ID="txtIncome" runat="server" class="form-control error" placeholder="Income Tax No. (PAN)"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-5">
                                            <div class="form-group">
                                                <label>Sales Tax registration certificate (local & central)</label>
                                                <asp:TextBox ID="txtSales" runat="server" class="form-control error" placeholder="Sales Tax registration certificate (local & central)"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Shops and establishment Act</label>
                                                <asp:TextBox ID="txtShops" runat="server" class="form-control error" placeholder="Shops and establishment Act"></asp:TextBox>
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
                                                            <label>Town :       </label>
                                                            <asp:TextBox ID="txtGeneralTown" CssClass="form-control" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Status </label>
                                                            <asp:DropDownList ID="ddlStatus" CssClass="form-control" runat="server"></asp:DropDownList>
                                                            <%-- <select class="form-control m-bot15">
                                                    <option selected>Select</option>

                                                    <option selected>Distributor</option>

                                                    <option>Other</option>
                                                </select>--%>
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


                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>
                                                    Proprietor :</label>
                                                <asp:TextBox ID="txtProprietor" CssClass="form-control" runat="server" placeholder="Proprietor "></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>
                                                    M/S :</label>
                                                <asp:TextBox ID="txtMS" CssClass="form-control" runat="server" placeholder="M/S"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>
                                                    Address :</label>
                                                <asp:TextBox ID="txtGeneralAddress" CssClass="form-control" runat="server" TextMode="MultiLine" placeholder="Address" cols="70" Rows="5" Width="500px" Height="50px"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>


                                    <div class="row">
                                        <div class="col-md-12">
                                            <span class="pull-right">
                                                <asp:Button ID="btnSubmit" OnClick="btnSubmit_Click" ValidationGroup="vgSubmit" runat="server" class="btn btn-primary" Text="Submit" />
                                            </span>
                                        </div>
                                    </div>
                                </div>
                            </section>
                        </div>
                        <!-- Customer list end -->
                    </div>

                </div>

            </section>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">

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


