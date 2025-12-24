<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WellnessClinical.aspx.cs" Inherits="AAT_WellnessClinical" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Online Insurance Claims Submission </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
 
<link rel="stylesheet" href="../dhtmlwindow/dhtmlwindow.css" type="text/css" />
 
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" id="Script1">

        document.write(getCalendarStyles());

        var cal1x = new CalendarPopup("testdiv1");


        function popupcal(i) {
            var ca = new CalendarPopup("testdiv1");
            ca.select(txt, a, 'dd/MM/yyyy');
        }
        function allownumbers(e) {
            var a = e.charCode;
            if (a == 0) { return; }
            return ((a >= 48 && a <= 57));
        }

        function isNumberKey(e) {
            var charCode = (e.which) ? e.which : e.keyCode;
            if (charCode == 46)
                return true;
            if (charCode == 9)
                return true;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            if (charCode == 17 || charCode == 2)
                return false;

            return true;
        }

       
</script>

    <%--Date start--%>
    <link rel="stylesheet" href="../Js/jquery-ui.css" />	 
	<script type="text/javascript" language="JavaScript" src="../Js/jquery-1.12.4.js"   ></script>
	<script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
	<script type="text/javascript" language="JavaScript">
	    $(function () {
	        $(".datepicker").datepicker({
	            changeMonth: true,
	            changeYear: true,
	            yearRange: "-100:+0",
	            dateFormat: 'dd/mm/yy'
	        });
	    });

	    function InIEvent() {
	        $(".datepicker").bind("keydown", function (e) {
	            //return true;
	            if (e.keyCode == 46) {
	                return true;
	            }
	            else {
	                return false;
	            }
	        });

	    }
	    $(document).ready(InIEvent);
	</script> 
    <%--Date end--%>
 
     
 
     
</head>
<body ondragstart="return false" draggable="false" oncontextmenu="return false">
 <form id="form1" runat="server">
     
<%--<a id="a_ppnhome" href="WellnessClinicalInbox.aspx" runat="server" class="formbutton" > &nbsp; Home &nbsp; </a> --%>


     
     <%--<div style="width:100%;" class="headerContent">
         Wellness Checkup:
 
 </div>--%>
 
 
    
        <table cellpadding="0" cellspacing="0"  >
            <tr>
                <td colspan="3"  > &nbsp; </td>
           
            </tr>
            <tr>
                <td colspan="3"     >
                    <a href="WellnessCheckup.aspx" id="a_expense_inbox" runat="server"  class="formbutton"><span>New Wellness Checkup</span></a>
<a href="WellnessClinicalInbox.aspx" id="a1" runat="server"  class="formbutton"><span>Wellness Clinical Report Inbox</span></a>
<a href="ClinicalMIS.aspx" id="a3" runat="server"  class="formbutton"><span>Clinical MIS</span></a>
<a href="../hConnect/ProfilehCon.aspx"  class="formbutton" target="_blank" ><span>Profile</span></a>
<a href="../UserManagement/Logout.aspx" id="a2" style="float:right;" runat="server" class="formbutton"><span>Logout</span></a>

                </td>
           
            </tr>
            <tr>
                <td colspan="3"  > &nbsp; </td>
           
            </tr>
            <tr>
                <td colspan="2" class="gridheader"   style="text-align: center">Wellness Checkup Clinical Record</td>
           <td  > &nbsp;</td>
            </tr>
            <tr class="gridheader" >
                <td  >
                    PATIENT INFO</td>
                <td  >LAB RESULTS</td>
            </tr>
            <tr>
                <td  >
                    <table cellpadding="0" cellspacing="0" >
                        <tr style="height:20px">
                            <td  class="contentField" >PIN</td>
                            <td  class="contentField" >
                                <asp:Label ID="lblPin" runat="server" ForeColor="Red"></asp:Label>
                            &nbsp;<asp:Label ID="lblHid" runat="server" Visible="False" ></asp:Label>
                            </td>
                            <td class="contentField"  >Name</td>
                            <td class="contentField"  > 
                                <asp:Label ID="lblPatientName" runat="server" ForeColor="#000099"  ></asp:Label>
                            </td>
                        </tr>
                        <tr  style="height:20px" class="contentBack">
                            <td class="contentField">Date of Birth<sup>*</sup> or</td>
                            <td class="contentField"> 

                                <asp:Label ID="lblDateOfBirth" runat="server"  ForeColor="#000099" ></asp:Label>

                            </td>
                            <td class="contentField">Age</td>
                            <td class="contentField">
                                <asp:Label ID="lblAge" runat="server" ForeColor="#000099" ></asp:Label>
                            </td>
                        </tr>
                        <tr  style="height:20px">
                            <td  class="contentField">Mobile No.</td>
                            <td class="contentField">
                                <asp:Label ID="lblMobileNo" runat="server" ForeColor="#000099" ></asp:Label>
                            </td>
                            <td class="contentField">Gender</td>
                            <td class="contentField"> 
                                <asp:Label ID="lblGender" runat="server" ForeColor="#000099" ></asp:Label>
                            </td>
                        </tr>
                        <tr  style="height:20px" class="contentBack">
                            <td class="contentField">Country</td>
                            <td class="contentField"> 
                                <asp:Label ID="lblCountry" runat="server" ForeColor="#000099" ></asp:Label>
                            </td>
                            <td class="contentField">State </td>
                            <td class="contentField"> 
                                <asp:Label ID="lblState" runat="server" ForeColor="#000099" ></asp:Label>
                            </td>
                        </tr>
                        <tr  style="height:20px" class="contentBack">
                            <td class="contentField">District</td>
                            <td class="contentField"> 
                                <asp:Label ID="lblDistrict" runat="server" ForeColor="#000099"></asp:Label>
                            </td>
                            <td class="contentField">Locality Type</td>
                            <td class="contentField"> 
                                <asp:Label ID="lblLocalityType" runat="server" ForeColor="#000099"></asp:Label>
                            </td>
                        </tr>
                        <tr  style="height:20px">
                            <td class="contentField">Address</td>
                            <td class="contentField">
                                <asp:Label ID="lblAddress" runat="server" ForeColor="#000099" ></asp:Label>
                            </td>
                            <td class="contentField">Village / Town / City</td>
                            <td class="contentField"> 
                                <asp:Label ID="lblVillage" runat="server"  ForeColor="#000099"></asp:Label>
                            </td>
                        </tr>
                        <tr  style="height:20px" class="contentBack">
                            <td class="contentField">Taluk</td>
                            <td class="contentField">
                                <asp:Label ID="lblTaluk" runat="server" ForeColor="#000099" ></asp:Label>
                            </td>
                            <td class="contentField">Pincode</td>
                            <td class="contentField"> 
                                <asp:Label ID="lblPincode" runat="server" ForeColor="#000099" ></asp:Label>
                            </td>
                        </tr>
                        <tr  style="height:20px">
                            <td class="contentField">
                                HMIS PIN No.</td>
                            <td class="contentField"> 
                                <asp:Label ID="lblHmisNo" runat="server" ForeColor="#000099" ></asp:Label>
                            </td>
                            <td class="contentField">Ration Card No.</td>
                            <td class="contentField"> 
                                <asp:Label ID="lblFamilyCardNo" runat="server" ForeColor="#000099" ></asp:Label>
                            </td>
                        </tr>
                        <tr  style="height:20px" class="contentBack">
                            <td class="contentField">URN No.</td>
                            <td class="contentField">
                                <asp:Label ID="lblUrnNo" runat="server" ForeColor="#000099" ></asp:Label>
                            </td>
                            <td class="contentField">
                                <asp:Label ID="lblAadhaarNoText"  runat="server" Text="Aadhaar No." Visible="False"></asp:Label>
                            </td>
                            <td class="contentField">
                                <asp:Label ID="lblAadhaarNo" runat="server" ForeColor="#000099" Visible="False" ></asp:Label>
                            </td>
                        </tr>
                        <tr runat="server"  id="DMS1" visible="false" style="height:20px">
                            <td class="contentField" >
     Name of Block
                            </td>
                            <td class="contentField"> 
                                <asp:Label ID="lblBlock" runat="server" ForeColor="#000099"></asp:Label>
                            </td>
                            <td class="contentField">Name of Additional PHC</td>
                            <td class="contentField">
                                <asp:Label ID="lblPHC" runat="server" ForeColor="#000099"></asp:Label>
                            </td>
                        </tr>
                        <tr  runat="server"  id="DMS2"  visible="false" style="height:20px" >
                            <td class="contentField">Name of HSC</td>
                            <td class="contentField"> 
                                <asp:Label ID="lblHsc" runat="server" ForeColor="#000099"></asp:Label>
                            </td>
                            <td class="contentField">Name of VHN</td>
                            <td class="contentField">
                                <asp:Label ID="lblVHN" runat="server" ForeColor="#000099" ></asp:Label>
                            </td>
                        </tr>
                        <tr  runat="server"  visible="false" style="height:20px" class="contentBack">
                            <td class="contentField">TPA/Payer<sup>*</sup></td>
                            <td class="contentField"> 
<asp:DropDownList ID="DdlProvider" runat="server" Width="98%"  >
</asp:DropDownList>
                            </td>
                            <td class="contentField">&nbsp;</td>
                            <td class="contentField">
                 <asp:Label ID="lblUserGroup" runat="server" Visible="false" ></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="gridheader"  colspan="4">SCREENING DETAILS</td>
                        </tr>
                        <tr>
                            <td  class="contentField">Height(cms)</td>
                            <td>
                    <asp:TextBox ID="txtHeights" MaxLength="3" runat="server" AutoPostBack="true" OnTextChanged="txtHeights_TextChanged"></asp:TextBox>
                            </td>
                            <td class="contentField">Weight(kgs)</td>
                            <td>
                    <asp:TextBox ID="txtWeights" MaxLength="3" AutoPostBack="true"  runat="server" OnTextChanged="txtWeights_TextChanged"></asp:TextBox>
                            </td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField">BMI</td>
                            <td>
                    <asp:TextBox ID="txtBMI" MaxLength="4"  runat="server" ReadOnly="True"></asp:TextBox>
                            </td>
                            <td class="contentField">BP</td>
                            <td>
                    <asp:TextBox ID="txtBP" MaxLength="3"  runat="server" Width="23px"></asp:TextBox>
                            &nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="txtBP1" MaxLength="3"  runat="server" Width="23px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td   class="contentField">PR</td>
                            <td>
                    <asp:TextBox ID="txtPR" MaxLength="10"  runat="server"></asp:TextBox>
                            </td>
                            <td class="contentField">RBS</td>
                            <td>
                    <asp:TextBox ID="txtRBS" MaxLength="10"  runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField" >Cancer Cervix(VIA/VILI)</td>
                            <td>
                    <asp:DropDownList ID="ddlCancerCervix" runat="server">
                       
                    </asp:DropDownList>
                            </td>
                            <td class="contentField">Cancer Breast(CBE)</td>
                            <td>
                    <asp:DropDownList ID="ddlCancerBreast" runat="server" OnSelectedIndexChanged="ddlCancerBreast_SelectedIndexChanged">
                         
                    </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td  class="contentField">Cancer Oral </td>
                            <td>
                    <asp:DropDownList ID="ddlCancerOral" runat="server" OnSelectedIndexChanged="ddlCancerOral_SelectedIndexChanged">
                       
                    </asp:DropDownList>
                            </td>
                            <td class="contentField">Eye Screening for acuity of vision</td>
                            <td>
                    <asp:TextBox ID="txtEyeAcuityVision" runat="server" MaxLength="50" TextMode="MultiLine"></asp:TextBox>
                            </td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField">Eye Screening for Cataract</td>
                            <td class="contentField">
                                <asp:CheckBox ID="chkEyeScreening"  AutoPostBack="true" runat="server" OnCheckedChanged="chkEyeScreening_CheckedChanged" />
                            </td>
                            <td class="contentField">
                    <asp:DropDownList ID="ddlEyeScreening" runat="server"  >
                       
                    </asp:DropDownList>
                                <br />
                            </td>
                            <td>
                    <asp:TextBox ID="txtEyeScreening" runat="server" MaxLength="50"  TextMode="MultiLine"></asp:TextBox>
                            </td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField">Skin Screening 
                                </td>
                            <td class="contentField">
                                <asp:CheckBox ID="chkSkinScreening"    AutoPostBack="true"  runat="server" OnCheckedChanged="chkSkinScreening_CheckedChanged" />
                            </td>
                            <td class="contentField">
                    <asp:DropDownList ID="ddlSkinScreening" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSkinScreening_SelectedIndexChanged">
                       
                    </asp:DropDownList>
                            </td>
                            <td>
                    <asp:TextBox ID="txtSkinScreening" runat="server" MaxLength="50"  TextMode="MultiLine"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="contentField" >USG - Abdomen</td>
                            <td class="contentField">
                                <asp:CheckBox ID="chkUSG"   runat="server"  AutoPostBack="true"  OnCheckedChanged="chkUSG_CheckedChanged" />
                            </td>
                            <td class="contentField">
                    <asp:DropDownList ID="ddlUSG" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlUSG_SelectedIndexChanged">
                       
                    </asp:DropDownList>
                            </td>
                            <td>
                    <asp:TextBox ID="txtUSGRemarks" runat="server" MaxLength="1000"  TextMode="MultiLine"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="contentField" >ECG</td>
                            <td class="contentField">
                                <asp:CheckBox ID="chkECG"   runat="server"  AutoPostBack="true"  OnCheckedChanged="chkECG_CheckedChanged" />
                            </td>
                            <td class="contentField">
                    <asp:DropDownList ID="ddlECG" runat="server"  AutoPostBack="true" OnSelectedIndexChanged="ddlECG_SelectedIndexChanged">
                       
                    </asp:DropDownList>
                            </td>
                            <td>
                    <asp:TextBox ID="txtECGRemarks" runat="server" MaxLength="1000"  TextMode="MultiLine"></asp:TextBox>
                            </td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField" >Others</td>
                            <td>
                    <asp:TextBox ID="txtOthers" runat="server" MaxLength="1000"  TextMode="MultiLine"></asp:TextBox>
                            </td>
                            <td class="contentField">Date of Visit</td>
                            <td>
                    <asp:TextBox ID="txtDateofVisit"  CssClass="datepicker" AutoPostBack="true" runat="server" OnTextChanged="txtDateofVisit_TextChanged"></asp:TextBox>
                            </td>
                        </tr>
                        <tr class="contentField">
                            <td    colspan="4" >
                                <asp:Label ID="lblStatus" runat="server" ForeColor="#000099"></asp:Label>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblSubmitby" runat="server" ForeColor="#000099"></asp:Label>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblSubmitDate" runat="server" ForeColor="#000099"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
                <td valign="top">
                    <table cellpadding="0" cellspacing="0" border="1"  >
                        <tr>
                            <td  class="contentField"><asp:Label ID="lblReportText" runat="server" ForeColor="Red"></asp:Label>
                                <asp:Label ID="lblReportRefno" runat="server" ForeColor="Red"></asp:Label>
                            </td>
                            <td class="contentField">&nbsp;Results Entry Formats</td>
                            <td class="contentField" colspan="2">
                                <table cellpadding="0" cellspacing="0"  style="width:100%" >
                                    <tr>
                                        <td style="width:100%" class="contentField" colspan="2">&nbsp;&nbsp;&nbsp;&nbsp; Range</td>
                                    </tr>
                                    <tr>
                                        <td style="width:50%" class="contentField">MAX</td>
                                        <td style="width:50%" class="contentField" >MIN</td>
                                    </tr>
                                </table>
                            </td>
                            <td class="contentField">&nbsp;Unit of Measurements</td>
                            <td class="contentField">Values</td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField">&nbsp; Blood Total Count</td>
                            <td ></td>
                            <td class="contentField">7000</td>
                            <td class="contentField">4000</td>
                            <td class="contentField">cells/cu mm</td>
                            <td >
                    <asp:TextBox ID="txtBloodCount" MaxLength="4"  runat="server"></asp:TextBox>
                            </td>
                        </tr>
                       <tr>
                            <td class="contentField"rowspan="5">&nbsp;&nbsp;Differential Count</td>
                            <td class="contentField">DLC-N</td>
                            <td class="contentField" >75</td>
                            <td class="contentField">40</td>
                            <td class="contentField">%</td>
                            <td >
                    <asp:TextBox ID="txtCount_N" MaxLength="4"  runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField">DLC-E</td>
                            <td class="contentField">6</td>
                            <td class="contentField">0</td>
                            <td class="contentField">%</td>
                            <td >
                    <asp:TextBox ID="txtCount_E" MaxLength="4"  runat="server"></asp:TextBox>
                            </td>
                        </tr>
                      <tr>
                            <td class="contentField">DLC-L</td>
                            <td class="contentField">45</td>
                            <td class="contentField">20</td>
                            <td class="contentField">%</td>
                            <td>
                    <asp:TextBox ID="txtCount_L" MaxLength="4"  runat="server"></asp:TextBox>
                            </td>
                        </tr>
                       <tr class="contentBack">
                            <td class="contentField">DLC-M</td>
                            <td class="contentField">10</td>
                            <td class="contentField">2</td>
                            <td class="contentField">%</td>
                            <td >
                    <asp:TextBox ID="txtCount_M" MaxLength="4" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                       <tr>
                            <td class="contentField">DLC-B</td>
                            <td class="contentField">1</td>
                            <td class="contentField">0</td>
                            <td class="contentField">%</td>
                            <td >
                    <asp:TextBox ID="txtCount_B" MaxLength="4"  runat="server"></asp:TextBox>
                            </td>
                        </tr>
                      <tr class="contentBack">
                            <td class="contentField">&nbsp; Hemoglobin</td>
                            <td ></td>
                            <td class="contentField">16</td>
                            <td class="contentField">12</td>
                            <td class="contentField">gms/dl</td>
                            <td >
                    <asp:TextBox ID="txtHemoglobin" MaxLength="4"  runat="server"></asp:TextBox>
                            </td>
                        </tr>
                       <tr>
                            <td class="contentField">&nbsp; Blood Cholesterol</td>
                            <td ></td>
                            <td class="contentField">11</td>
                            <td class="contentField">11</td>
                            <td class="contentField">mg/dl</td>
                            <td >
                    <asp:TextBox ID="txtBloodCholesterol" MaxLength="4"  runat="server"></asp:TextBox>
                            </td>
                        </tr>
                       <tr class="contentBack">
                            <td class="contentField">&nbsp; Blood Creatinine</td>
                            <td ></td>
                            <td class="contentField">11</td>
                            <td class="contentField">11</td>
                            <td class="contentField">mg/dl</td>
                            <td >
                    <asp:TextBox ID="txtBloodCreatinine" MaxLength="4" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="contentField" >&nbsp; Blood Grouping and Typing</td>
                            <td ></td>
                            <td >&nbsp;</td>
                            <td >&nbsp;</td>
                            <td >&nbsp;</td>
                            <td >
                    <asp:DropDownList ID="ddlBloodGrouping" runat="server">
                    </asp:DropDownList>
                            </td>
                        </tr>
                       <tr class="contentBack">
                            <td class="contentField" >&nbsp;&nbsp;Peripheral Smear</td>
                            <td ></td>
                            <td ></td>
                            <td ></td>
                            <td ></td>
                            <td >
                    <asp:TextBox ID="txtPeripheralSmear" runat="server" MaxLength="100"  TextMode="MultiLine"></asp:TextBox>
                            </td>
                        </tr>
                       <tr>
                            <td class="contentField">&nbsp;&nbsp;Sputum Microscopy</td>
                            <td ></td>
                            <td></td>
                            <td ></td>
                            <td ></td>
                            <td >
                    <asp:TextBox ID="txtSputumMicroscopy" runat="server" MaxLength="100"  TextMode="MultiLine"></asp:TextBox>
                            </td>
                        </tr>
                       <tr class="contentBack">
                            <td  class="contentField">&nbsp;&nbsp;Urine Albumin</td>
                            <td ></td>
                            <td ></td>
                            <td ></td>
                            <td ></td>
                            <td >
                    <asp:DropDownList ID="ddlUrineAlbumin" runat="server">
                    </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="contentField" >&nbsp; Urine Sugar</td>
                            <td ></td>
                            <td ></td>
                            <td ></td>
                            <td></td>
                            <td >
                    <asp:DropDownList ID="ddlUrineSugar" runat="server">
                    </asp:DropDownList>
                            </td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField">&nbsp; Urine Deposits</td>
                            <td >&nbsp;</td>
                            <td >&nbsp;</td>
                            <td >&nbsp;</td>
                            <td >&nbsp;</td>
                            <td >
                    <asp:TextBox ID="txtUrineDeposits" MaxLength="100"  runat="server" TextMode="MultiLine"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="6">
                    <table cellpadding="0" style="width:100%"  cellspacing="0" >
                        <tr>
                            <td style="width:25%" class="contentField">X ray</td>
                            <td class="contentField" style="width:25%" >
                                <asp:CheckBox  ID="chkXRAY"  AutoPostBack="true"  runat="server" OnCheckedChanged="chkXRAY_CheckedChanged" />
                            </td>
                            <td style="width:25%"  class="contentField">
                    <asp:DropDownList ID="ddlXRAY" runat="server"  AutoPostBack="true" OnSelectedIndexChanged="ddlXRAY_SelectedIndexChanged">
                       
                    </asp:DropDownList>
                            </td>
                            <td style="width:25%"  >
                                                    <asp:TextBox ID="txtXRAYRemarks" MaxLength="100"  runat="server" TextMode="MultiLine"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="contentField">General Examination</td>
                            <td >
                    <asp:TextBox ID="txtGeneralExamination" MaxLength="100"  runat="server" TextMode="MultiLine"></asp:TextBox>
                            </td>
                            <td class="contentField">&nbsp;</td>
                            <td >
                                &nbsp;</td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField">Review Date</td>
                            <td >
                    <asp:TextBox ID="txtReviewDate" CssClass="datepicker" ReadOnly="true" runat="server"></asp:TextBox>
                            </td>
                            <td >&nbsp;</td>
                            <td >
                                &nbsp;</td>
                        </tr>
                        </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr class="contentBack">
                <td colspan="2"  class="contentField">
                    <asp:Label ID="lblErrormsg" runat="server" ForeColor="Red"  ></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Button CssClass="formbutton"  ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
                &nbsp;&nbsp;
                    <asp:Button CssClass="formbutton"  ID="btnSaveSubmit" runat="server" Text="Save & Submit" OnClick="btnSaveSubmit_Click" />
                &nbsp;&nbsp;
                    <asp:Button CssClass="formbutton"  ID="btnPrint" runat="server" Text="Print"  OnClick="btnPrint_Click"   />
                &nbsp;&nbsp;
                    <asp:Button CssClass="formbutton"  ID="btnGenrateReport" runat="server" Text="Generate Report" />
                &nbsp;&nbsp;
                    <asp:Button CssClass="formbutton"  ID="btnSavePDF" runat="server" Text="Save as PDF" />
                    &nbsp;&nbsp;
                    <asp:Button CssClass="formbutton"  ID="btnBack" runat="server" Text="Back" />
                </td>
            </tr>
            <tr>
                <td >&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
        </table>
  </form>
</body>
</html>
