<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WellnessIdCard.aspx.cs" Inherits="AAT_WellnessIdCard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
     
   
     
</head>
<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server">
    <div>
    
     <%--  <a id="a_ppnhome" href="WellnessClinicalInbox.aspx" runat="server" class="formbutton" > &nbsp; Home &nbsp; </a>--%>
    
        <table cellpadding="0" cellspacing="0" width="800px"  align="center"  cellspacing="0" >
            <tr  class="contentField">
                <td colspan="3" style="text-align:center; height:30px; " > Annual Wellness Check </td>
            </tr>
            <tr  class="contentField">
                <td style="width:33%; height:25px;">PIN :
                                <asp:Label ID="lblPin" runat="server"  ></asp:Label>
                            </td>
                <td style="width:33%; height:25px;">Report RefNo. :
                                <asp:Label ID="lblReportRefno" runat="server"></asp:Label>
                            </td>
                <td style="width:34%; height:25px;">Name : 
                                <asp:Label ID="lblPatientName" runat="server"   ></asp:Label>
                            </td>
            </tr>
            <tr class="contentField">
                <td style="height:25px;">Gender : 
                                <asp:Label ID="lblGender" runat="server"  ></asp:Label>
                            </td>
                <td style="height:25px;">Date of Birth / Age : 

                                <asp:Label ID="lblDateOfBirth" runat="server"   ></asp:Label>

                                <asp:Label ID="lblAge" runat="server"  ></asp:Label>
                            </td>
                <td style="height:25px;">Mobile No :
                                <asp:Label ID="lblMobileNo" runat="server"  ></asp:Label>
                            </td>
            </tr>
            <tr class="contentField">
                <td style="height:25px;">Country : 
                                <asp:Label ID="lblCountry" runat="server"  ></asp:Label>
                            </td>
                <td style="height:25px;">State : 
                                <asp:Label ID="lblState" runat="server"  ></asp:Label>
                            </td>
                <td style="height:25px;">District : 
                                <asp:Label ID="lblDistrict" runat="server" ></asp:Label>
                            </td>
            </tr>
            <tr class="contentField">
                <td style="height:25px;">Locality Type : 
                                <asp:Label ID="lblLocalityType" runat="server" ></asp:Label>
                            </td>
                <td style="height:25px;">Village / Town / City : 
                                <asp:Label ID="lblVillage" runat="server"  ></asp:Label>
                            </td>
                <td style="height:25px;">Address :
                                <asp:Label ID="lblAddress" runat="server"  ></asp:Label>
                            </td>
            </tr>
            <tr class="contentField">
                <td style="height:25px;">Taluk :
                                <asp:Label ID="lblTaluk" runat="server"  ></asp:Label>
                            </td>
                <td style="height:25px;">
                    Pincode : 
                                <asp:Label ID="lblPincode" runat="server"  ></asp:Label>
                            </td>
                <td style="height:25px;"><asp:Label ID="lblAAdhartext" Text="Aadhaar No. :" runat="server" Visible="false"  ></asp:Label> 
                                <asp:Label ID="lblAadhaarNo" runat="server" Visible="false"  ></asp:Label>
                            </td>
            </tr>
            <tr class="contentField">
                <td style="height:25px;">URN No. :
                                <asp:Label ID="lblUrnNo" runat="server"  ></asp:Label>
                            </td>
                <td style="height:25px;">Ration Card No. :
                                <asp:Label ID="lblFamilyCardNo" runat="server"  ></asp:Label>
                            </td>
                <td style="height:25px;">HMIS PIN No. : 
                                <asp:Label ID="lblHmisNo" runat="server"  ></asp:Label>
                            </td>
            </tr>
            <tr runat="server"  id="DMS1" visible="false" class="contentField">
                <td style="height:25px;"><asp:Label ID="lblBlocktext" runat="server" Visible="false" Text ="Name of Block " ></asp:Label>
                                <asp:Label ID="lblBlock"  Visible="false" runat="server" ></asp:Label>
                </td>
                <td style="height:25px;">Name of Additional PHC :  
                                <asp:Label ID="lblPHC" runat="server" ></asp:Label>
                </td>
                <td style="height:25px;">Name of HSC :
                                <asp:Label ID="lblHsc" runat="server" ></asp:Label>
                            </td>
            </tr>
            <tr runat="server"  id="DMS2" visible="false" class="contentField">
                <td style="height:25px;">Name of VHN :
                                <asp:Label ID="lblVHN" runat="server"  ></asp:Label>
                </td>
                <td style="height:25px;">&nbsp;</td>
                <td style="height:25px;">&nbsp;</td>
            </tr>
            <tr  >
                <td colspan="3">
                    <table cellpadding="0" cellspacing="0" border="1" style="height:30px; border-color:black;"  width="800px">
                        <tr>
                            <td class="contentField" style="text-align:center;" colspan="6">Screening Details</td>
                        </tr>
                        <tr class="contentField">
                            <td style="width:15%; height:25px;">Height(cms)</td>
                            <td style="width:18%; height:25px;">
                                <asp:Label ID="lblHeight" runat="server" ></asp:Label>
                            </td>
                            <td style="width:15%; height:25px;">Weight(kgs)</td>
                            <td style="width:18%; height:25px;">
                                <asp:Label ID="lblWeight" runat="server" ></asp:Label>
                            </td>
                            <td style="width:15%; height:25px;">BMI</td>
                            <td style="width:19%; height:25px;">
                                <asp:Label ID="lblBMI" runat="server" ></asp:Label>
                            </td>
                        </tr>
                        <tr class="contentField">
                            <td style="height:25px;">BP</td>
                            <td style="height:25px;">
                                <asp:Label ID="lblBP" runat="server" ></asp:Label>
                                <asp:Label ID="lblBP1" runat="server" ></asp:Label>
                            </td>
                            <td style="height:25px;">PR</td>
                            <td style="height:25px;">
                                <asp:Label ID="lblPR" runat="server" ></asp:Label>
                            </td>
                            <td style="height:25px;">RBS</td>
                            <td style="height:25px;">
                                <asp:Label ID="lblRBS" runat="server" ></asp:Label>
                            </td>
                        </tr>
                        <tr class="contentField">
                            <td style="height:25px;">Cancer Cervix</td>
                            <td style="height:25px;">
                                <asp:Label ID="lblCancerCervix" runat="server" ></asp:Label>
                    <asp:DropDownList ID="ddlCancerCervix" runat="server" Visible="False">
                       
                    </asp:DropDownList>
                            </td>
                            <td style="height:25px;">Cancer Breast</td>
                            <td style="height:25px;">
                                <asp:Label ID="lblCancerBreast" runat="server" ></asp:Label>
                    <asp:DropDownList ID="ddlCancerBreast" runat="server" Visible="False">
                         
                    </asp:DropDownList>
                            </td>
                            <td style="height:25px;">Cancer Oral</td>
                            <td style="height:25px;">
                                <asp:Label ID="lblCancerOral" runat="server" ></asp:Label>
                    <asp:DropDownList ID="ddlCancerOral" runat="server" Visible="False">
                       
                    </asp:DropDownList>
                            </td>
                        </tr>
                        <tr class="contentField">
                            <td style="height:25px;">Eye Screening for acuity of vision</td>
                            <td style="height:25px;">
                                <asp:Label ID="lblEyeAcuityVision" runat="server" ></asp:Label>
                            </td>
                            <td style="height:25px;">Eye Screening for Cataract</td>
                            <td style="height:25px;">
                                <asp:Label ID="lblEyeScreening" runat="server" ></asp:Label>
                    <asp:DropDownList ID="ddlEyeScreening" runat="server" Visible="False">
                       
                    </asp:DropDownList>
                            </td>
                            <td style="height:25px;">Skin Screening 
                                </td>
                            <td style="height:25px;">
                                <asp:Label ID="lblSkinScreening" runat="server" ></asp:Label>
                    <asp:DropDownList ID="ddlSkinScreening" runat="server" Visible="False">
                       
                    </asp:DropDownList>
                            </td>
                        </tr>
                        <tr class="contentField">
                            <td style="height:25px;">USG - Abdomen</td>
                            <td style="height:25px;">
                                <asp:Label ID="lblUSG" runat="server" ></asp:Label>
                    <asp:DropDownList ID="ddlUSG" runat="server" Visible="False">
                       
                    </asp:DropDownList>
                            </td>
                            <td style="height:25px;">ECG</td>
                            <td style="height:25px;">
                                <asp:Label ID="lblECG" runat="server" ></asp:Label>
                    <asp:DropDownList ID="ddlECG" runat="server" Visible="False">
                       
                    </asp:DropDownList>
                            </td>
                            <td style="height:25px;">X ray</td>
                            <td style="height:25px;">
                                <asp:Label ID="lblXray" runat="server" ></asp:Label>
                    <asp:DropDownList ID="ddlXRAY" runat="server" Visible="False">
                       
                    </asp:DropDownList>
                            </td>
                        </tr>
                        <tr class="contentField">
                            <td style="height:25px;">Others</td>
                            <td style="height:25px;">
                                <asp:Label ID="lblOthers" runat="server" ></asp:Label>
                            </td>
                            <td style="height:25px;">General Examination</td>
                            <td style="height:25px;">
                                <asp:Label ID="lblGeneralExamination" runat="server" ></asp:Label>
                            </td>
                            <td style="height:25px;">Date of Visit</td>
                            <td style="height:25px;">
                                <asp:Label ID="lblDateofVisit" runat="server" ></asp:Label>
                            </td>
                        </tr>
                        <tr class="contentField">
                            <td style="height:25px;">Review Date</td>
                            <td style="height:25px;">
                                <asp:Label ID="lblReviewDate" runat="server" ></asp:Label>
                            </td>
                            <td style="height:25px;">&nbsp;</td>
                            <td style="height:25px;">&nbsp;</td>
                            <td style="height:25px;">&nbsp;</td>
                            <td style="height:25px;">
                 <asp:Label ID="lblUserGroup" runat="server" Visible="false" ></asp:Label>
                            </td>
                        </tr>
                        </table>
                </td>
            </tr>
            <tr class="contentField">
                <td colspan="3">
                    <table border="1" cellpadding="0" cellspacing="0" style="height:30px; border-color:black;" width="800px">
                        <tr>
                            <td class="contentField" colspan="6" style="text-align:center;">LAB RESULTS</td>
                        </tr>
                        <tr>
                            <td  class="contentField">&nbsp;</td>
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
                        <tr >
                            <td class="contentField">&nbsp; Blood Total Count</td>
                            <td ></td>
                            <td class="contentField">7000</td>
                            <td class="contentField">4000</td>
                            <td class="contentField">cells/cu mm</td>
                            <td >
                                <asp:Label ID="lblBloodCount" runat="server" ></asp:Label>
                            </td>
                        </tr>
                       <tr>
                            <td class="contentField"rowspan="5">&nbsp;&nbsp;Differential Count</td>
                            <td class="contentField">DLC-N</td>
                            <td class="contentField" >75</td>
                            <td class="contentField">40</td>
                            <td class="contentField">%</td>
                            <td >
                                <asp:Label ID="lblCount_N" runat="server" ></asp:Label>
                            </td>
                        </tr>
                        <tr >
                            <td class="contentField">DLC-E</td>
                            <td class="contentField">6</td>
                            <td class="contentField">0</td>
                            <td class="contentField">%</td>
                            <td >
                                <asp:Label ID="lblCount_E" runat="server" ></asp:Label>
                            </td>
                        </tr>
                      <tr>
                            <td class="contentField">DLC-L</td>
                            <td class="contentField">45</td>
                            <td class="contentField">20</td>
                            <td class="contentField">%</td>
                            <td>
                                <asp:Label ID="lblCount_L" runat="server" ></asp:Label>
                            </td>
                        </tr>
                       <tr >
                            <td class="contentField">DLC-M</td>
                            <td class="contentField">10</td>
                            <td class="contentField">2</td>
                            <td class="contentField">%</td>
                            <td >
                                <asp:Label ID="lblCount_M" runat="server" ></asp:Label>
                            </td>
                        </tr>
                       <tr>
                            <td class="contentField">DLC-B</td>
                            <td class="contentField">1</td>
                            <td class="contentField">0</td>
                            <td class="contentField">%</td>
                            <td >
                                <asp:Label ID="lblCount_B" runat="server" ></asp:Label>
                            </td>
                        </tr>
                      <tr >
                            <td class="contentField">&nbsp; Hemoglobin</td>
                            <td ></td>
                            <td class="contentField">16</td>
                            <td class="contentField">12</td>
                            <td class="contentField">gms/dl</td>
                            <td >
                                <asp:Label ID="lblHemoglobin" runat="server" ></asp:Label>
                            </td>
                        </tr>
                       <tr>
                            <td class="contentField">&nbsp; Blood Cholesterol</td>
                            <td ></td>
                            <td class="contentField">11</td>
                            <td class="contentField">11</td>
                            <td class="contentField">mg/dl</td>
                            <td >
                                <asp:Label ID="lblBloodCholesterol" runat="server" ></asp:Label>
                            </td>
                        </tr>
                       <tr >
                            <td class="contentField">&nbsp; Blood Creatinine</td>
                            <td ></td>
                            <td class="contentField">11</td>
                            <td class="contentField">11</td>
                            <td class="contentField">mg/dl</td>
                            <td >
                                <asp:Label ID="lblBloodCreatinine" runat="server" ></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="contentField" >&nbsp; Blood Grouping and Typing</td>
                            <td ></td>
                            <td >&nbsp;</td>
                            <td >&nbsp;</td>
                            <td >&nbsp;</td>
                            <td >
                                <asp:Label ID="lblBloodGrouping" runat="server" ></asp:Label>
                    <asp:DropDownList ID="ddlBloodGrouping" runat="server" Visible="False">
                    </asp:DropDownList>
                            </td>
                        </tr>
                       <tr >
                            <td class="contentField" >&nbsp;&nbsp;Peripheral Smear</td>
                            <td ></td>
                            <td ></td>
                            <td ></td>
                            <td ></td>
                            <td >
                                <asp:Label ID="lblPeripheralSmear" runat="server" ></asp:Label>
                            </td>
                        </tr>
                       <tr>
                            <td class="contentField">&nbsp;&nbsp;Sputum Microscopy</td>
                            <td ></td>
                            <td></td>
                            <td ></td>
                            <td ></td>
                            <td >
                                <asp:Label ID="lblSputumMicroscopy" runat="server" ></asp:Label>
                            </td>
                        </tr>
                       <tr >
                            <td  class="contentField">&nbsp;&nbsp;Urine Albumin</td>
                            <td ></td>
                            <td ></td>
                            <td ></td>
                            <td ></td>
                            <td >
                                <asp:Label ID="lblUrineAlbumin" runat="server" ></asp:Label>
                    <asp:DropDownList ID="ddlUrineAlbumin" runat="server" Visible="False">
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
                                <asp:Label ID="lblUrineSugar" runat="server" ></asp:Label>
                    <asp:DropDownList ID="ddlUrineSugar" runat="server" Visible="False">
                    </asp:DropDownList>
                            </td>
                        </tr>
                        <tr >
                            <td class="contentField">&nbsp; Urine Deposits</td>
                            <td >&nbsp;</td>
                            <td >&nbsp;</td>
                            <td >&nbsp;</td>
                            <td >&nbsp;</td>
                            <td >
                                <asp:Label ID="lblUrineDeposits" runat="server" ></asp:Label>
                            </td>
                        </tr>
                         
                    </table>
                </td>
            </tr>
            <tr class="contentField">
                <td>&nbsp;</td>
                <td>&nbsp;</td>
                 <td>&nbsp;</td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
