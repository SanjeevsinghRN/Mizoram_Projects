<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HospitalEmpanelmentReqPrint.aspx.cs" Inherits="LabSync_HospitalEmpanelmentReqPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Entity Empanellment Management </title>
    <link rel="stylesheet" href="../stylesync.css" type="text/css" id="hConStyle" />
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
</head>
<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server">

        <table class="content" width="795px">
            <tr>
                <td colspan="2">
                    <img alt="" src="" runat="server" id="payerlogo" />
                </td>
                <td colspan="2">
                    <asp:Label ID="lblPayerName" runat="server" Font-Size="16px"></asp:Label><br />
                    <asp:Label ID="LblPayerAddress" runat="server" Font-Size="11px"></asp:Label><br />
                    <asp:Label ID="LblCityStatePin" runat="server" Font-Size="11px"></asp:Label>
                </td>
            </tr>
            <tr class="card-header">
                <td colspan="4" class="form-label small">Hospital Empanelment Request 

Ref ID: &nbsp;
                    <asp:Label ID="LblRfno" runat="server" CssClass="form-label small"></asp:Label>
                </td>

            </tr>
            <tr>
                <td colspan="4" class="card-header">
                    <asp:Label ID="LblMsg" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="contentField" style="width: 25%">Payer</td>
                <td style="width: 25%">
                    <asp:Label ID="txtPayerName" runat="server"></asp:Label></td>
                <td class="contentField" style="width: 25%">Payer Scheme</td>
                <td style="width: 25%">
                    <asp:Label ID="TxtPayerScheme" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td class="contentField">Provider Entity Name</td>
                <td>
                    <asp:Label ID="TxtEntityname" runat="server"></asp:Label>
                </td>
                <td class="contentField" runat="server" id="TDempId">Hospital/Provider Ownership</td>
                <td>
                    <asp:Label ID="DdlProvOwnership" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td class="contentField">Hospital Speciality</td>
                <td>
                    <asp:Label ID="lblHospSpeciality" runat="server"></asp:Label>
                    <asp:Label ID="DdlHospitalNew" runat="server" Visible="false"></asp:Label></td>

                <td class="contentField">Hospital/Diagnostic Center/Autism Treating Center</td>
                <td>
                    <asp:Label ID="DdlHospitaltype" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td class="contentField">NABH/GOI Standard</td>
                <td>
                    <asp:Label ID="lblNABH_GOI_Standard" runat="server"></asp:Label></td>

                <td class="contentField">Hospital Type</td>
                <td>
                    <asp:Label ID="lblHospSubType" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td class="contentField">Address (Site, Street, Area)
                </td>
                <td>
                    <asp:Label ID="TxtAddress" runat="server"></asp:Label></td>
                <td class="contentField">City/Location</td>
                <td>
                    <asp:Label ID="TxtCity" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td class="contentField">Pincode</td>
                <td>
                    <asp:Label ID="Txtpincode" runat="server"></asp:Label></td>
                <td class="contentField">District</td>
                <td>
                    <asp:Label ID="TxtDistrict" runat="server"></asp:Label></td>

            </tr>
            <tr>
                <td class="contentField">Landmark</td>
                <td>
                    <asp:Label ID="TxtLandmark" runat="server"></asp:Label></td>
                <td class="contentField">State
                </td>
                <td>
                    <asp:Label ID="Txtstate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="contentField">Country</td>
                <td>
                    <asp:Label ID="Txtcountry" runat="server"></asp:Label></td>
                <td class="contentField">Telephone</td>
                <td>
                    <asp:Label ID="TxtEntityphone" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td class="contentField">Mobile</td>
                <td>
                    <asp:Label ID="TxtEntitymobile" runat="server"></asp:Label></td>
                <td class="contentField">Fax</td>
                <td>
                    <asp:Label ID="TxtEntityfax" runat="server" Visible="false"></asp:Label></td>
            </tr>
            <tr>
                <td class="contentField">Email</td>
                <td>
                    <asp:Label ID="TxtEntityemail" runat="server"></asp:Label></td>
                <td class="contentField">Alternate Contact No.</td>
                <td>
                    <asp:Label ID="TxtAltContactno" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td class="contentField">Alternate Email Id</td>
                <td>
                    <asp:Label ID="TxtAltEmail" runat="server"></asp:Label></td>
                <td class="contentField">Alternate Communication Address</td>
                <td>
                    <asp:Label ID="TxtAltAddress" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="contentField">Web Address</td>
                <td colspan="3">
                    <asp:Label ID="TxtWeb" runat="server"></asp:Label></td>
            </tr>

            <tr>
                <td class="contentField">MD/CEO</td>
                <td>
                    <asp:Label ID="lblMD_CEO" runat="server"></asp:Label></td>
                <td class="contentField">MD Department</td>
                <td>
                    <asp:Label ID="lblMDDepartment" runat="server"></asp:Label>
                </td>
            </tr>

            <tr>
                <td class="contentField">MD/CEO Name</td>
                <td>
                    <asp:Label ID="TxtMDName" runat="server"></asp:Label></td>
                <td class="contentField">Mobile</td>
                <td>
                    <asp:Label ID="TxtMobileMD" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="contentField">MD/CEO Email</td>
                <td>
                    <asp:Label ID="TxtMDEmail" runat="server"></asp:Label></td>
                <td class="contentField">Fax</td>
                <td>
                    <asp:Label ID="TxtMDFax" runat="server"></asp:Label></td>
            </tr>


            <tr style="display: none">
                <td class="card-header" colspan="4">Medical Care Establishment Registration Details</td>
            </tr>
            <tr class="card-header" style="display: none">
                <td>Registration Number</td>
                <td>Registration Date </td>
                <td>Expiry Date</td>
                <td>Registration Doc (PDF/DOC/JPG)</td>
            </tr>
            <tr style="display: none">
                <td>
                    <asp:Label ID="TxtHospRegNo" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="TxtRegDate" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="TxtRegExpiryDate" runat="server"></asp:Label></td>
                <td>
                    <asp:LinkButton ID="FileRegDoc" runat="server" OnClick="LBDownloadRegDoc_Click"></asp:LinkButton></td>
            </tr>
            <tr class="card-header" style="display: none">
                <td>Declaration form (PDF/DOC/JPG)</td>
                <td>Hospital Photo (PDF/DOC/JPG)</td>
                <td></td>
                <td></td>
            </tr>
            <tr style="display: none">
                <td>
                    <asp:LinkButton ID="FileDeclarationForm" runat="server" OnClick="LBDeclarationDoc_Click"></asp:LinkButton></td>
                <td>
                    <asp:LinkButton ID="FileHospitalPhoto" runat="server" OnClick="LBHospitalPhoto_Click"></asp:LinkButton>
                </td>
                <td></td>
                <td></td>
            </tr>

            <tr class="card-header">
                <td colspan="4" class="form-label small">Employee Details</td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_Employee" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="REFNO,HID">
                        <Columns>
                            <asp:BoundField DataField="Column1" HeaderText="Designation"></asp:BoundField>
                            <asp:BoundField DataField="Column2" HeaderText="Department"></asp:BoundField>
                            <asp:BoundField DataField="Column3" HeaderText="Name"></asp:BoundField>
                            <asp:BoundField DataField="Column4" HeaderText="Mobile"></asp:BoundField>
                            <asp:BoundField DataField="Column5" HeaderText="Email"></asp:BoundField>
                            <asp:BoundField DataField="Column6" HeaderText="Fax"></asp:BoundField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="GhostWhite" />
                    </asp:GridView>
                </td>
            </tr>

            <tr style="display: none">
                <td class="card-header" colspan="4">ACCREDITATIONS AND CERTIFICATIONS</td>
            </tr>
            <tr style="display: none">
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_Accreditation" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                        CaptionAlign="Left" DataKeyNames="REFNO,HID" OnRowCommand="GV_Accreditation_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Accreditation or Certification Type" />
                            <asp:BoundField DataField="EFFECTIVE_DATE" HeaderText="Effective Date" />
                            <asp:TemplateField HeaderText="Uploaded File">
                                <ItemTemplate>
                                    <asp:LinkButton ID="LBApprovalLetter" runat="server" CommandName="Download" CommandArgument='<%# Eval("UPLOAD_FILE")%>' Text='<%# Eval("UPLOAD_FILE")%>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="GhostWhite" />

                    </asp:GridView>
                </td>
            </tr>
            <tr class="card-header">
                <td colspan="4">TAX & PAN Card Details</td>
            </tr>
            <tr class="card-header">
                <td>PAN Type</td>
                <td>PAN</td>
                <td style="width: 25%">TAN</td>
                <td>Service Tax Reg. No.</td>

            </tr>
            <tr>
                <td>
                    <asp:Label ID="DdlPanType" runat="server" CssClass="content">
                    </asp:Label></td>
                <td>
                    <asp:Label ID="TxtPan" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="TxtTan" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="TxtServiceNo" runat="server"></asp:Label></td>
            </tr>

            <tr class="card-header">
                <td>Name on PAN Card</td>
                <td>Scanned PanCard (PDF/JPG/DOC)</td>
                <td><span style="display: none">Father/Promoter Name</span></td>
                <td><span style="display: none">Date of Incorporation/ Date of Birth</span></td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="TxtNamePAN" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:LinkButton ID="File1" runat="server" OnClick="LBPANDoc_Click"></asp:LinkButton>
                </td>
                <td>
                    <asp:Label ID="TxtFather" runat="server"></asp:Label></td>
                <td>
                    <asp:Label ID="TxtDob1" runat="server" />
                </td>
            </tr>
            <tr class="card-header" style="display: none">

                <td>Tax Exempt - TDS%</td>
                <td>Exempt : From Date - To Date [DD/MM/YYYY]</td>
                <td>Tax Exempt Reason</td>
                <td>Service Tax Reg. Validity From-To [DD/MM/YYYY]</td>
            </tr>

            <tr style="display: none">

                <td>
                    <asp:Label ID="RdTaxExempt" runat="server">
                    </asp:Label>
                    &nbsp; -&nbsp; 
                    <asp:Label ID="TxtTDS" runat="server"></asp:Label>

                </td>
                <td>
                    <asp:Label ID="txtFromDate" runat="server"></asp:Label>
                    - 
                    <asp:Label ID="txtToDate" runat="server"></asp:Label>

                </td>
                <td>
                    <asp:Label ID="TxtRemExempt" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtSTFrom" runat="server"></asp:Label>
                    - 
                    <asp:Label ID="TxtSTTo" runat="server"></asp:Label>

                </td>
            </tr>

            <tr class="card-header" style="display: none">
                <td>Tax Exempt Certificate (PDF/JPG/DOC)</td>
                <td>TAN Certificate (PDF/JPG/DOC) </td>
                <td>Service Tax Certificate (PDF/JPG/DOC) </td>
                <td></td>
            </tr>

            <tr style="display: none">
                <td>
                    <asp:LinkButton ID="FileTaxExempt" runat="server" OnClick="LbTaxExempt_Click" />
                </td>
                <td>
                    <asp:LinkButton ID="FileTAN" runat="server" OnClick="LbTANDoc_Click" />
                </td>
                <td>
                    <asp:LinkButton ID="FileServiceTax" runat="server" OnClick="LbServiceTaxDoc_Click" />
                </td>
                <td></td>
            </tr>
            <tr class="card-header">
                <td colspan="4" >Provider Bank A/C Details
                </td>
            </tr>
            <tr class="card-header">
                <td>Bank
                </td>
                <td>Bank Branch
                </td>
                <td>IFSC Code
                </td>
                <td></td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="DdlBank1" runat="server" CssClass="content">
                    </asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtBankBranch" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtIFSC1" runat="server"></asp:Label>
                </td>
                <td></td>
            </tr>
            <tr class="card-header">
                <td>Account Type
                </td>
                <td>Account No.
                </td>
                <td>Beneficiary Name of the Account 
                </td>
                <td></td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="DdlAccType1" runat="server" CssClass="content">
                    </asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtAccNo" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtBeneHospital" runat="server"></asp:Label>
                </td>
                <td></td>
            </tr>
            <tr style="display: none">
                <td colspan="4" class="card-header">Provider Functionaries/Users Details
                </td>
            </tr>
            <tr style="display: none">
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_Functionary" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                        CaptionAlign="Left" AllowPaging="false">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Functionary Type" />
                            <asp:BoundField DataField="FUNCTIONARY" HeaderText="Functionary" />
                            <asp:BoundField DataField="MOBILE" HeaderText="Mobile" />
                            <asp:BoundField DataField="FAX" HeaderText="Fax" />
                            <asp:BoundField DataField="EMAIL" HeaderText="Email" />
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>

            </tr>
            <tr id="tr_SpecialityDetails" runat="server" class="card-header" visible="false">
                <td colspan="4" >Speciality Details 
                </td>
            </tr>

            <tr>
                <td colspan="4">

                    <asp:Panel ID="panelSpeciality" runat="server" >
                    </asp:Panel>

                    <%-- <asp:GridView CssClass="content" ID="GV_Speciality" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" 
 CaptionAlign="Left" DataKeyNames="REFNO,HID" OnRowDataBound="GV_Speciality_RowDataBound" PersistedSelection="true"  >
 <Columns>
 <asp:BoundField DataField="SPECIALITYNAME" HeaderText="Speciality"></asp:BoundField>
 <asp:BoundField DataField="SPECIALIST_NAME" HeaderText="HOD Name"></asp:BoundField>
 <asp:BoundField DataField="QUALIFICATION" HeaderText="Qualification"></asp:BoundField>
 <asp:BoundField DataField="REGISTRATION_NO" HeaderText="Registration Number"></asp:BoundField>
 <asp:BoundField DataField="EXPERIENCE" HeaderText="Experience Years"></asp:BoundField>
 <asp:BoundField DataField="CONTRACT_TYPE" HeaderText="Contract Type"></asp:BoundField>
 <asp:BoundField DataField="NO_CASES_HANDLED" HeaderText="#Cases Handled"></asp:BoundField>
  <asp:BoundField DataField="MOBILE_NO" HeaderText="Mobile"></asp:BoundField>
 <asp:BoundField DataField="SPECIALIST_OTHER_PRACTICING_HOSPITALS" HeaderText="Other practicing hospitals"></asp:BoundField>
 <asp:BoundField DataField="SPECIALIST_CERTIFICATE" HeaderText="Registration/Speciality Certificate"></asp:BoundField>
 <asp:BoundField DataField="SPECIALIST_REMARKS" HeaderText="Remarks"></asp:BoundField>

 <asp:BoundField DataField="ICU" HeaderText="ICU"></asp:BoundField>

 </Columns>
 <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView>    --%>
                </td>
            </tr>

            <tr style="display: none">
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GridAff" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True"
                        HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" OnRowDataBound="GridAff_RowDataBound">
                        <Columns>

                            <asp:BoundField DataField="SPECIALITYNAME" HeaderText="Speciality" />
                            <asp:BoundField DataField="SPECIALITYID" HeaderText="Speciality Code" Visible="false" />
                            <asp:BoundField DataField="AVAILABLE" HeaderText="Available" />
                            <asp:BoundField DataField="AVAILABE_CAMP" HeaderText="Available CAMP" Visible="false" />
                            <asp:BoundField DataField="ANESTHETIST_24BY7" HeaderText="Anesthetist 24x7" Visible="false" />
                            <asp:BoundField DataField="OT" HeaderText="OT" Visible="false" />
                            <asp:BoundField DataField="STERILLITY" HeaderText="Sterillity" Visible="false" />
                            <asp:BoundField DataField="TOTAL_BEDS" HeaderText="Total Beds" Visible="false" />
                            <asp:BoundField DataField="ICU_BEDS" HeaderText="ICU Beds" Visible="false" />
                            <asp:BoundField DataField="NO_BEDS_POST_OP_FACILITY" HeaderText="#Beds for Post-op facility" Visible="false" />
                            <asp:BoundField DataField="NO_BEDS_STEP_DOWN_FACILITY" HeaderText="#Beds for Step-down facility" Visible="false" />
                            <asp:BoundField DataField="EQUIPMENT_IN_THEATRES" HeaderText="Equipment in theatres" Visible="false" />
                            <asp:TemplateField HeaderText="Validator/ISA Approved" Visible="false">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelect1" runat="server" EnableViewState="true" />
                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Payer Approved" Visible="false">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelect" runat="server" EnableViewState="true" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>
            <tr class="card-header">
                <td colspan="4" style="display: none">General Infrastructure
                </td>
            </tr>
            <tr class="card-header" style="display: none">
                <td class="contentbold">Provider/Hospital Bed Strength
                </td>
                <td>General Ward Beds (Total)</td>
                <td>No. of Beds (Male)</td>
                <td>No. of Beds (Female)</td>
            </tr>
            <tr style="display: none">
                <td>
                    <asp:Label ID="TxtTotalBedNo" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="txtGenbedstotal" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="txtbedsmale" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="txtbedsfemale" runat="server"></asp:Label>
                </td>

            </tr>
            <tr style="display: none">
                <td colspan="4" class="card-header">THEATRES  Infrastructure
                </td>
            </tr>
            <tr class="card-header" style="display: none">
                <td>General Ward Theatres No.</td>
                <td>ICU facility (No. of beds)</td>
                <td>Post-op facility(No. of beds)</td>
                <td>Step-down facility(No. of beds)</td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="TxtGenOTNo" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtICUbeds" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtPostOpBeds" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtStepDownBeds" runat="server"></asp:Label></td>
            </tr>
            <tr class="card-header">
                <td colspan="4">General Infrastructure
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GVcategoryDetails" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True"
                        HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" OnRowCommand="GVcategoryDetails_RowCommand" OnRowDataBound="GVcategoryDetails_RowDataBound">
                        <Columns>

                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Category" />
                            <asp:BoundField DataField="AVAILABLE" HeaderText="Available" Visible="false" />
                            <asp:BoundField DataField="TOTAL_BEDS" HeaderText="Total Beds" />
                            <asp:BoundField DataField="NO_BEDS_FEMALE" HeaderText="#Beds for Female" Visible="false" />
                            <asp:BoundField DataField="NO_BEDS_MALE" HeaderText="#Beds for Male" Visible="false" />
                            <asp:BoundField DataField="EQUIPMENTS" HeaderText="Equipments" Visible="false" />

                            <asp:TemplateField HeaderText="Equipment Photo File" Visible="false">
                                <ItemTemplate>
                                    <asp:LinkButton ID="LBApprovalLetter" runat="server" CommandName="Download" CommandArgument='<%# Eval("EQUPMENT_PHOTO_FILE")%>' Text='<%# Eval("EQUPMENT_PHOTO_FILE")%>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Validator/ISA Approved" Visible="false">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkValidator" runat="server" EnableViewState="true" ToolTip='<%# Eval("VALIDATER_APPROVE")%>' Enabled="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Payer Approved" Visible="false">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkApprover" runat="server" EnableViewState="true" ToolTip='<%# Eval("APPROVER_APPROVE")%>' Enabled="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr id="tr_HospInfraDesignation" runat="server" visible="false">
                <td colspan="4">
                    <table width="100%">

                        <tr class="card-header">
                            <td colspan="4">Radiologist</td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%" class="content">
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GV_Radiologist" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>

                            </td>
                        </tr>

                        <tr class="card-header">
                            <td colspan="4">Pathologist</td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%" class="content">
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GV_Pathologist" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>

                            </td>
                        </tr>

                        <tr class="card-header">
                            <td colspan="4">Sonologist</td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%" class="content">
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GV_Sonologist" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>

                            </td>
                        </tr>

                        <tr class="card-header">
                            <td colspan="4">Duty Medical Officier</td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%" class="content">
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GV_DMO" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>

                            </td>
                        </tr>

                        <tr class="card-header">
                            <td colspan="4">Nursing Staff</td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%" class="content">
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GV_NursingStaff_Infra" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>

                            </td>
                        </tr>


                        <tr class="card-header">
                            <td colspan="4">Other Technicians (ECHO, USG, X-ray etc,.)</td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%" class="content">
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GV_OtherTech" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>

                            </td>
                        </tr>

                        <tr class="card-header">
                            <td colspan="4">Ambulance Paramedics</td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%" class="content">
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GV_Ambulance" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>

                            </td>
                        </tr>


                    </table>
                </td>
            </tr>

            <tr id="tr_AutismInfraDesignation" runat="server" visible="false">
                <td colspan="4">
                    <table width="100%">
                        <tr class="card-header">
                            <td colspan="4">Occupational Therapy</td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%" class="content">
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GVA_OccupationalTherapy" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                        <tr class="card-header">
                            <td colspan="4">Speech & Language Therapy</td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%" class="content">
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GVA_SpeechLanguageTherapy" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                        <tr class="card-header">
                            <td colspan="4">Developmental Therapy</td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%" class="content">
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GVA_DevelopmentalTherapy" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                        <tr class="card-header">
                            <td colspan="4">Psychological Services</td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%" class="content">
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GVA_PsychologicalServices" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                        <tr class="card-header">
                            <td colspan="4">Physiotherapy</td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%" class="content">
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GVA_Physiotherapy" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                        <tr class="card-header">
                            <td colspan="4">Other Therapies</td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%" class="content">
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GVA_OtherTherapies" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                        <tr class="card-header">
                            <td colspan="4">Other Specialists</td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%" class="content">
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GVA_OtherSpecialists" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                        <tr class="card-header">
                            <td colspan="4">Additional Facilities</td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%" class="content">
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GVA_AdditionalFacilities" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                    </table>
                </td>
            </tr>

            <tr class="card-header" style="display: none">
                <td colspan="4">Diagnostic facilities available: (in house)
                </td>
            </tr>
            <tr style="display: none">
                <td class="contentbold">Basic Diagnostic Details
                </td>
                <td colspan="3">
                    <asp:Label ID="TxtBasicDiag" runat="server"></asp:Label>
                </td>
            </tr>
            <tr class="card-header" style="display: none">
                <td>Pathology and Biochemistry (PDF/JPG/DOC)</td>
                <td>ECG</td>
                <td>X-Ray/Radiology</td>
                <td></td>
            </tr>
            <tr style="display: none">
                <td>
                    <asp:LinkButton ID="FilePathology" runat="server" OnClick="LbPathologyDoc_Click"></asp:LinkButton>
                </td>
                <td>
                    <asp:LinkButton ID="FileECG" runat="server" OnClick="LbECGDoc_Click"></asp:LinkButton>
                </td>
                <td>
                    <asp:LinkButton ID="FileXRay" runat="server" OnClick="LbXRayDoc_Click"></asp:LinkButton>
                </td>
                <td></td>
            </tr>
            <tr class="card-header" style="display: none">
                <td>Advanced Diagnostic Facilities Available</td>
                <td colspan="2">Details</td>
                <td>Document (PDF/JPG/DOC)</td>
            </tr>
            <tr style="display: none">
                <td>
                    <asp:Label ID="rbadvdiag" runat="server">
                    </asp:Label>
                </td>
                <td colspan="2">
                    <asp:Label ID="TxtAdvancedDiagnosticDetails" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:LinkButton ID="FileAdvanceDiagDoc" runat="server" OnClick="LbAdvanceDiagnosticDoc_Click"></asp:LinkButton>
                </td>
            </tr>
            <tr class="card-header" style="display: none">
                <td>If No Advanced Diagnostic, Then TieUp Facility </td>
                <td>Distance of TieUp Facility (KM)</td>
                <td colspan="2">MoU Document (PDF/JPG/DOC)</td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="TxtTieUpFacilityName" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtTieUpFacilityDistance" runat="server"></asp:Label>
                </td>
                <td colspan="2">
                    <asp:LinkButton ID="FileTieUpMoU" runat="server" OnClick="LbTieUpMoU_Click"></asp:LinkButton>
                </td>
            </tr>
            <tr class="card-header" style="display: none">
                <td colspan="4">Critical Facilities Details
                </td>
            </tr>
            <tr style="display: none">
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GridView2" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                        CaptionAlign="Left" DataKeyNames="" OnRowCommand="GridView2_RowCommand">
                        <Columns>

                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Critical facilities" />
                            <asp:BoundField DataField="AVAILABLE" HeaderText="Available" />
                            <asp:BoundField DataField="TWENTY4BY7" HeaderText="24x7" />
                            <asp:BoundField DataField="WORKING_TIME" HeaderText="If No, Working Hours" />
                            <asp:BoundField DataField="IS_INHOUSE" HeaderText="InHouse or OutSourced" />

                            <asp:TemplateField HeaderText="Affidavit File">
                                <ItemTemplate>
                                    <asp:LinkButton ID="LBApprovalLetter" runat="server" CommandName="Download" CommandArgument='<%# Eval("UPLOAD_AFFIDAVIT_FILE")%>' Text='<%# Eval("UPLOAD_AFFIDAVIT_FILE")%>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="GhostWhite" />

                    </asp:GridView>
                </td>
            </tr>
            <tr class="card-header" style="display: none">
                <td colspan="4">Equipment Details
                </td>
            </tr>
            <tr style="display: none">
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GVEquipment" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                        CaptionAlign="Left" DataKeyNames="" OnRowCommand="GVEquipment_RowCommand">
                        <Columns>

                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Equipment Type" />
                            <asp:BoundField DataField="NO_EQUIPMENTS" HeaderText="#Equipments" />
                            <asp:BoundField DataField="EQUIPMENT_MODELS" HeaderText="Equipment Models" />

                            <asp:TemplateField HeaderText="Uploaded File">
                                <ItemTemplate>
                                    <asp:LinkButton ID="LBApprovalLetter" runat="server" CommandName="Download" CommandArgument='<%# Eval("UPLOAD_FILE")%>' Text='<%# Eval("UPLOAD_FILE")%>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="GhostWhite" />

                    </asp:GridView>
                </td>
            </tr>
            <tr class="card-header" style="display: none">
                <td colspan="4">Anesthetist Details 
                </td>
            </tr>
            <tr class="card-header" style="display: none">
                <td>Round the clock anesthetist facility </td>
                <td>Anesthetist</td>
                <td>Mobile</td>
                <td>Email</td>

            </tr>
            <tr style="display: none">
                <td>
                    <asp:Label ID="rbanesthetist" runat="server">
                    </asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtAnesthetists" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtAnesthMobile" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtAnesthEmail" runat="server"></asp:Label>
                </td>

            </tr>
            <tr class="card-header" style="display: none">
                <td>Registration Number</td>
                <td>Qualification</td>
                <td>College/University</td>
                <td>Years of Experience</td>

            </tr>
            <tr style="display: none">
                <td>
                    <asp:Label ID="TxtAnesthRegNo" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtAnesthEdu" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtAnesthUniv" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtAnesthExperience" runat="server"></asp:Label>
                </td>
            </tr>
            <tr style="display: none">
                <td colspan="4">
                    <div class="card-header">
                        Provider Past Performance
                    </div>
                    <div class="card-header">
                        OP and IP Patient Cases Volume
                    </div>
                </td>
            </tr>
            <tr class="card-header" style="display: none">
                <td>Department</td>
                <td>#Cases Current Year</td>
                <td>#Cases Previous Year</td>
                <td>#Cases Two Years in Past</td>
            </tr>
            <tr style="display: none">
                <td class="card-header">Out-Patients </td>
                <td>
                    <asp:Label ID="TxtCasesOP1" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtCasesOP2" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtCasesOP3" runat="server"></asp:Label>
                </td>
            </tr>
            <tr style="display: none">
                <td class="card-header">In-Patients </td>
                <td>
                    <asp:Label ID="TxtCasesIP1" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtCasesIP2" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtCasesIP3" runat="server"></asp:Label>
                </td>

            </tr>
            <tr style="display: none">
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GVSpecialityPerformance" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                        CaptionAlign="Left" DataKeyNames="DCTESTID">
                        <Columns>
                            <asp:BoundField DataField="DCTESTNAME" HeaderText="Speciality Code" />

                            <asp:BoundField DataField="DESCRIPTION" HeaderText="Speciality" />
                            <asp:BoundField DataField="DCTESTNAME" HeaderText="No. Of Cases Current Year" />

                            <asp:BoundField DataField="DESCRIPTION" HeaderText="No. Of Cases Previous Year" />
                            <asp:BoundField DataField="DCTESTNAME" HeaderText="No. Of Cases 2 Years In Past" />

                            <asp:BoundField DataField="DESCRIPTION" HeaderText="Overall % of Bed occupancy Specialty wise" />
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="GhostWhite" />

                    </asp:GridView>
                </td>
            </tr>
            <tr class="card-header" style="display: none">
                <td colspan="4">Specialists Details</td>
            </tr>
            <tr style="display: none">
                <td colspan="4">

                    <asp:GridView CssClass="content" ID="GridView3" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                        CaptionAlign="Left" DataKeyNames="REFNO,HID">
                        <Columns>
                            <asp:BoundField DataField="SPECIALITYNAME" HeaderText="Speciality"></asp:BoundField>
                            <asp:BoundField DataField="SPECIALIST_NAME" HeaderText="HOD Name"></asp:BoundField>
                            <asp:BoundField DataField="QUALIFICATION" HeaderText="Qualification"></asp:BoundField>
                            <asp:BoundField DataField="REGISTRATION_NO" HeaderText="Registration Number"></asp:BoundField>
                            <asp:BoundField DataField="EXPERIENCE" HeaderText="Experience Years"></asp:BoundField>
                            <asp:BoundField DataField="CONTRACT_TYPE" HeaderText="Contract Type"></asp:BoundField>
                            <asp:BoundField DataField="NO_CASES_HANDLED" HeaderText="#Cases Handled"></asp:BoundField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="GhostWhite" />
                    </asp:GridView>


                </td>
            </tr>
            <tr class="card-header" style="display: none">
                <td colspan="4">Other Staff Details</td>
            </tr>
            <tr style="display: none">
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GridView4" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                        CaptionAlign="Left" DataKeyNames="REFNO,HID">
                        <Columns>
                            <asp:BoundField DataField="STAFF_NAME" HeaderText="Staff Name"></asp:BoundField>
                            <asp:BoundField DataField="DEPARTMENTID" HeaderText="Department"></asp:BoundField>
                            <asp:BoundField DataField="JOB_ROLE" HeaderText="Job Role"></asp:BoundField>
                            <asp:BoundField DataField="QUALIFICATION" HeaderText="Qualification"></asp:BoundField>
                            <asp:BoundField DataField="EXPERIENCE" HeaderText="Experience Years"></asp:BoundField>
                            <asp:BoundField DataField="CONTRACT_TYPE" HeaderText="Contract Type"></asp:BoundField>
                            <asp:BoundField DataField="MOBILE_NO" HeaderText="Mobile"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks"></asp:BoundField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="GhostWhite" />
                    </asp:GridView>

                </td>
            </tr>

            <tr class="card-header" style="display: none">
                <td colspan="2">Details of Faculty-Full time,Consultants, Duty Doctors and Para Medical Staff (DOC/PDF)</td>
                <td colspan="2">
                    <asp:LinkButton ID="FileFacultyStaffDoc" runat="server" />
                </td>
            </tr>
            <tr class="card-header" style="display: none">
                <td colspan="4">Future Expansion Plans
                    <asp:Label ID="TxtFutureExpansionPlan" runat="server"></asp:Label>
                </td>
            </tr>


            <tr class="card-header">
                <td colspan="4">Criterion for Empanelment</td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_Certificates" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCommand="Link_RowCommand"
                        AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Certificates" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>

                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_Toilet" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCommand="Link_RowCommand"
                        AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Barrier free access toilet" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>

                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_Water" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCommand="Link_RowCommand"
                        AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Drinking Water" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>

                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>


            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GVAccess" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCommand="Link_RowCommand"
                        AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Access" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>

                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GVRamp" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Ramp" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GVLift" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Lift" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_Maintanance" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Maintanance" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_FireSafety" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Fire Safety" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_IMS" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="IMS" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_BMW" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="BMW" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_Laboratory" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Laboratory" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_Imaging" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Imaging" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_Pharmacy" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Pharmacy" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_Ambulance_Criteria" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Ambulance" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_MRD" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="MRD" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>


            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_HIC" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="HIC" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_Operating_Theatre" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Operating Theatre" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_ICU" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="ICU" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_Ward" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Ward" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_BloodBank" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Blood Bank" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr class="card-header" id="tr_CommonSpecialities" runat="server" visible="false">
                <td colspan="4">Common for all Specialities</td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_HR" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="HR" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_NursingStaff" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Nursing Staff" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_LaboratoryC" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Laboratory" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_MaintananceC" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Maintanance" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_Radiology" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Radiology" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_ICUC" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="ICU" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:GridView CssClass="content" ID="GV_Accident" runat="server" Width="100%"
                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Accident and Emergency care" ItemStyle-Width="40%"></asp:BoundField>
                            <asp:BoundField DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                <ItemTemplate>
                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>


            <tr class="card-header">
                <td colspan="4">Authorized Applicant Information</td>
            </tr>
            <tr class="card-header">
                <td>Department </td>
                <td>Applicant Name</td>
                <td>Job Role</td>
                <td>Email ID</td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="DdlApplicantDepartment" runat="server">
                    </asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtApplicantName" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtApplicantJobRole" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtApplicantEmail" runat="server"></asp:Label>
                </td>
            </tr>
            <tr class="card-header">
                <td>Telephone Number </td>
                <td>Fax Number</td>
                <td>Mobile Number</td>
                <td></td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="TxtApplicantTelephone" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtApplicantFax" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="TxtApplicantMobile" runat="server"></asp:Label>
                </td>
                <td></td>
            </tr>
        </table>


    </form>
</body>
</html>
