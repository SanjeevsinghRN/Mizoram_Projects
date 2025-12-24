<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WellnessCheckup.aspx.cs" Inherits="AAT_WellnessCheckup" EnableSessionState="ReadOnly" %>
<%--<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1"  %>--%>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Online Insurance Claims Submission </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" /> 
<link rel="stylesheet" href="../dhtmlwindow/dhtmlwindow.css" type="text/css" />


    
<script type="text/javascript" src="../jquery-1.2.6.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 
     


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

	    function allownumbers(e) {
	        var a = e.charCode;
	        if (a == 0) { return; }
	        return ((a >= 48 && a <= 57));
	    }

	    function GetAge() {
	        document.getElementById('<%=txtDateOfBirth.ClientID%>').value = "";
	        document.getElementById('<%=DDlage.ClientID%>').value= "00";
	    }

	    function Getdateofbirth() {
	        
	        var age = "";
	        var ageIn = "";
	        var dt = document.getElementById('<%=txtDateOfBirth.ClientID %>');

	        if (dt.value.length > 9 && isDate1(dt.value) == true) {

            var now = new Date();
            now.setDate(now.getDate() + 1);
            var date2 = now.format("dd/MM/yyyy");
            var date1 = document.getElementById('<%=txtDateOfBirth.ClientID%>').value;
	            if (compareDate(date1, date2)) {

                var array1 = date1.split("/");
                var array2 = date2.split("/");
                var month1 = array1[1];
                var day1 = array1[0];
                var year1 = array1[2];
                var month2 = array2[1];
                var day2 = array2[0];
                var year2 = array2[2];
                
                var from = new Date(parseInt(year1, 10), parseInt(month1, 10), parseInt(day1, 10));
                var to = new Date(parseInt(year2, 10), parseInt(month2, 10), parseInt(day2, 10));
                var difference = to.getTime() - from.getTime();
                var daysDifference = Math.floor(difference / 1000 / 60 / 60 / 24);
                var days = Math.floor(daysDifference / 365.25);
                if (daysDifference >= 365) {
                    if (daysDifference == 365) {
                        age = 1;
                    }
                    else {
                        age = Math.floor(daysDifference / 365.25);
                    }
                    ageIn = "01";
                }
                if (daysDifference < 365 && daysDifference > 90) {
                    age = Math.floor(daysDifference / 30);
                    if (age > 11) {
                        age = 11;
                    }
                    ageIn = "02";
                }
                if (daysDifference <= 90) {
                    age = daysDifference;
                    ageIn = "03";
                }
                
                document.getElementById('<%=txtAge.ClientID%>').value = age;
                document.getElementById('<%=DDlage.ClientID %>').value = ageIn;
            }
            else {
                alert("DoB Should Be Less than or equal to To day Date !!");
                document.getElementById("<%=txtDateOfBirth.ClientID%>").focus();
                return false;
            }
        }
        else {
            dt.focus();
            return false;
        }
    }

	</script> 
    <%--Date end--%>
  
 
</head>
<body ondragstart="return false" draggable="false" >
 <form id="form1" runat="server">
     <br />
<%--<a id="a_ppnhome" href="WellnessClinicalInbox.aspx" runat="server" class="formbutton" > &nbsp; Home &nbsp; </a> --%>
     <a href="WellnessCheckup.aspx" id="a_expense_inbox" runat="server"  class="formbutton"><span>New Wellness Checkup</span></a>
<a href="WellnessClinicalInbox.aspx" id="a1" runat="server"  class="formbutton"><span>Wellness Clinical Report Inbox</span></a>
<a href="ClinicalMIS.aspx" id="a3" runat="server"  class="formbutton"><span>Clinical MIS</span></a>

<a href="../hConnect/ProfilehCon.aspx"  class="formbutton" target="_blank" ><span>Profile</span></a>
<a href="../UserManagement/Logout.aspx" id="a2" style="float:right;" runat="server" class="formbutton"><span>Logout</span></a>
    &nbsp;<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
 </ajaxToolkit:ToolkitScriptManager>
     <br />
     <div style="width:100%;" class="headerContent">
         Wellness Checkup</div>
 
 <div style="width:100%;" class="gridheader">Existing Patient</div>
 <table style="width:100%;" class="contents">
 

 <tr>
 <td class="contentField" colspan="4">
     <table cellpadding="0" cellspacing="0"  style="width:100%;" >
         <tr   class="contentBack">
             <td class="contentField" style="width:16%;">PIN<asp:Label ID="lblPin" runat="server" Visible="false" ></asp:Label>
             </td>
             <td style="width:17%;"> 
                    <asp:TextBox ID="txtFetchPIN" runat="server"></asp:TextBox>
                    </td>
             <td class="contentField" style="width:16%;">Aadhaar No.</td>
             <td style="width:17%;">
                    <asp:TextBox ID="txtFetchAadhaarNo" runat="server" TextMode="Password" ReadOnly onfocus="this.removeAttribute('readonly');"></asp:TextBox>
             </td>
             <td class="contentField" style="width:16%;">Ration Card No.</td>
             <td style="width:18%;"> 
                    <asp:TextBox ID="txtFetchFamilyCardNo" MaxLength="50" runat="server"></asp:TextBox>
                </td>
         </tr>
         <tr   >
             <td class="contentField">Name</td>
             <td> 
                    <asp:TextBox ID="txtFetchPatientName" MaxLength="100" runat="server"  ></asp:TextBox>
                </td>
             <td class="contentField">Mobile No.</td>
             <td>
                    <asp:TextBox ID="txtFetchMobileNo" MaxLength="10" runat="server"></asp:TextBox>
             </td>
             <td class="contentField">URN No.</td>
             <td>
                    <asp:TextBox ID="txtFetchUrnNo" runat="server"   MaxLength="22"></asp:TextBox>
             </td>
         </tr>
         <tr  class="contentBack">
             <td class="contentField">District</td>
             <td>
                    <sup>
                    <asp:DropDownList ID="ddlFetchDistrict" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFetchDistrict_SelectedIndexChanged" >
                      
                    </asp:DropDownList>
                    </sup>
                </td>
             <td class="contentField">Locality Type</td>
             <td>
                    <asp:DropDownList ID="ddlFetchLocalityType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFetchLocalityType_SelectedIndexChanged">
                        <asp:ListItem>Select District</asp:ListItem>
                        <%--<asp:ListItem>Village</asp:ListItem>
                        <asp:ListItem>Town</asp:ListItem>
                        <asp:ListItem>City</asp:ListItem>--%>
                    </asp:DropDownList>
                </td>
             <td class="contentField">Village</td>
             <td>
                    <asp:DropDownList ID="ddlFetchVillageTownCity" runat="server">
                    <asp:ListItem>  Select Locality Type </asp:ListItem>
                    </asp:DropDownList>
                </td>
         </tr>
         <tr   >
             <td class="contentField">Taluk</td>
             <td>
                    <asp:TextBox ID="txtFetchTaluk" runat="server"   MaxLength="20"></asp:TextBox>
                    <%--<ajaxToolkit:AutoCompleteExtender ID="txtTaluk0_AutoCompleteExtender" BehaviorID="ACBTaluk" UseContextKey="true" runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx" TargetControlID="txtTaluk0" OnClientItemSelected ="TalukAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="txtTaluk0_TextBoxWatermarkExtender" runat="server" TargetControlID="txtTaluk0" WatermarkText="Enter Taluk Name" WatermarkCssClass="watermarked" />--%>
                </td>
             <td class="contentField">Pincode</td>
             <td>
                    <asp:TextBox ID="txtFetchPincode" MaxLength="6"  runat="server"></asp:TextBox>
                </td>
             <td class="contentField">
                 Gender</td>
             <td>
                    <asp:DropDownList ID="ddlFetchGender" runat="server" Width="69px">
                        <asp:ListItem Value="0">Select</asp:ListItem>
                        <asp:ListItem Value="M">Male</asp:ListItem>
                        <asp:ListItem Value="F">Female</asp:ListItem>
                        <asp:ListItem Value="T">Transgender</asp:ListItem>
                        </asp:DropDownList>
             </td>
         </tr>
         <tr  class="contentBack" >
             <td class="contentField">HMIS PIN No.</td>
             <td>
                    <asp:TextBox ID="txtFetchHmisNo" MaxLength="20" runat="server"></asp:TextBox>
                </td>
             <td class="contentField">

                
<asp:Button id="btnFetch" runat="server" CssClass="formbutton" Text="Fetch"    Width="120px" OnClick="btnFetch_Click"   ></asp:Button>
                </td>
             <td class="contentField" colspan="3"> <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="lblFetchMsg" runat="server" ForeColor="Red"  ></asp:Label>
 </contenttemplate>
 <Triggers>
  <asp:AsyncPostBackTrigger ControlID="btnFetch" /> 
 </Triggers>
 </asp:UpdatePanel> 
     
              </td>
         </tr>
         </table>
     </td>
 </tr>


 <tr class="gridheader">
 <td class="contentField" colspan="2">
     New Patient</td>
 <td class="contentField" style="width:24%;">
     &nbsp;</td>
 <td style="width:24%;">
                    &nbsp;</td>
 </tr>
 <tr>
 <td class="contentField" style="width:25%;">Name<sup>*</sup></td>
 <td style="width:27%;"> 
                    <asp:TextBox ID="txtPatientName" MaxLength="100" runat="server"></asp:TextBox>
                </td>
 <td class="contentField" style="width:24%;">
     TPA/Payer<sup>*</sup></td>
 <td style="width:24%;">
<asp:DropDownList ID="DdlProvider" runat="server" Width="98%"   >
</asp:DropDownList>
     </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
     Date of Birth<sup>*</sup> or</td>
 <td><asp:TextBox ID="txtDateOfBirth" MaxLength="10"  CssClass="datepicker" ReadOnly="true" runat="server"></asp:TextBox>
                </td>
 <td class="contentField">
     Age</td>
 <td>
                    <asp:TextBox ID="txtAge" runat="server" MaxLength="2" Width="32px"></asp:TextBox>
<asp:DropDownList ID="DDlage" runat="server" Width="65px">
    <asp:ListItem Value="00">Select</asp:ListItem>
<asp:ListItem Value="01">Years</asp:ListItem>
<asp:ListItem Value="02">Months</asp:ListItem>
<asp:ListItem Value="03">Days</asp:ListItem>
</asp:DropDownList>
 </td>
 </tr>
 
<tr>
<td class="contentField">Mobile No<sup>*</sup></td>
<td class="content" >
                    <asp:TextBox ID="txtMobileNo" MaxLength="10" runat="server"></asp:TextBox>
    </td>
<td class="contentField">Gender<sup>*</sup></td>
<td class="content">
                    <asp:DropDownList ID="ddlGender" runat="server" Width="69px">
                        <asp:ListItem Value="0">Select</asp:ListItem>
                        <asp:ListItem Value="M">Male</asp:ListItem>
                        <asp:ListItem Value="F">Female</asp:ListItem>
                        <asp:ListItem Value="T">Transgender</asp:ListItem>
                        </asp:DropDownList>
    </td>
</tr>
 
<tr class="contentBack">
<td class="contentField">Country</td>
<td class="content" >
                    <asp:TextBox ID="txtCountry" MaxLength="50" runat="server"></asp:TextBox>
</td>
<td class="contentField">State</td>
<td class="content">
                    <asp:TextBox ID="txtState" MaxLength="50"  runat="server"></asp:TextBox>
    </td>
</tr>
 
<tr >
<td class="contentField">District<sup>*</sup></td>
<td class="content" >
                    <sup>
                    <asp:DropDownList ID="ddlDistrict" runat="server" AutoPostBack="true"  OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged" >
                      
                    </asp:DropDownList>
                    </sup>
</td>
<td class="contentField">Locality Type<sup>*</sup></td>
<td class="content">
                    <asp:DropDownList ID="ddlLocalityType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlLocalityType_SelectedIndexChanged">
                        <asp:ListItem>Select District</asp:ListItem>
                      <%--  <asp:ListItem>Village</asp:ListItem>
                        <asp:ListItem>Town</asp:ListItem>
                        <asp:ListItem>City</asp:ListItem>--%>
                    </asp:DropDownList>
    </td>
</tr>
 
<tr class="contentBack">
<td class="contentField">Address <sup>*</sup></td>
<td class="content" >
                    <asp:TextBox ID="txtAddress" runat="server" MaxLength="100" TextMode="MultiLine"></asp:TextBox>
</td>
    <%--Karthick Aadhar Card No on 19/01/2015--%>
<td class="contentField">Village / Town / City<sup>*</sup></td>
<td class="content">
                    <asp:DropDownList ID="ddlVillageTownCity" runat="server">
                     <asp:ListItem>Select Locality Type</asp:ListItem> 
                    </asp:DropDownList>
    </td>
</tr>
 
 <tr >
 <td class="contentField">Taluk</td>
 <td>
                    <asp:TextBox ID="txtTaluk" runat="server"   MaxLength="20"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACBTaluk" BehaviorID="ACBTaluk" UseContextKey="true" runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx" TargetControlID="txtTaluk" OnClientItemSelected ="TalukAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk" runat="server" TargetControlID="txtTaluk" WatermarkText="Enter Taluk Name" WatermarkCssClass="watermarked" />
                </td>
 <td class="contentField">
     Pincode</td>
 <td>
                    <asp:TextBox ID="txtPincode" MaxLength="6"  runat="server"></asp:TextBox>
                </td>
 </tr>
 <tr   class="contentBack">
 <td class="contentField">
     Aadhaar No.</td>
 <td>
                    <asp:TextBox ID="txtAadhaarNo" MaxLength="12" runat="server" TextMode="Password"  ReadOnly onfocus="this.removeAttribute('readonly');"></asp:TextBox>
                </td>
 <td class="contentField">
     HMIS PIN No.</td>
 <td>
                    <asp:TextBox ID="txtHmisNo" MaxLength="20" runat="server"></asp:TextBox>
                </td>
 </tr>
 <tr   >
  <td class="contentField">
     Ration Card No.</td>
 <td>
                    <asp:TextBox ID="txtFamilyCardNo" MaxLength="50" runat="server"></asp:TextBox>
                </td>
 
 <td class="contentField">
     URN No.</td>
 <td>
                    <asp:TextBox ID="txtUrnNo" maxlength="22" runat="server"></asp:TextBox>
                </td>

 </tr>
 <tr id="DMS1" runat="server" visible="false" class="contentBack" >
 <td class="contentField">
     <asp:Label ID="lblBlock" Text="Name of Block" runat="server"></asp:Label>
     <sup>*</sup></td>
 <td>
                    <asp:DropDownList ID="ddlBlock" runat="server"   OnSelectedIndexChanged="ddlBlock_SelectedIndexChanged" AutoPostBack="true">
                      
                    </asp:DropDownList>
                </td>
 <td class="contentField">
     <asp:Label ID="lblPhc" Text="Name of Additional PHC" runat="server"></asp:Label>
     <sup>*</sup></td>
 <td>
                    <asp:DropDownList ID="ddlPHC" runat="server">
                        <%--<asp:ListItem>--Select--</asp:ListItem>--%>
                    </asp:DropDownList>
                </td>
 </tr>
 <tr id="DMS2" runat="server" visible="false" >
 <td class="contentField">
     <asp:Label ID="lblHsc" Text="Name of HSC" runat="server"></asp:Label>
     <sup>*</sup></td>
 <td>
                    <asp:DropDownList ID="ddlHSC" runat="server">
                        <%--<asp:ListItem>--Select--</asp:ListItem>--%>
                    </asp:DropDownList>
                </td>
 <td class="contentField">
     <asp:Label ID="lblVhn" Text="Name of VHN" runat="server"></asp:Label>
     <sup>*</sup></td>
 <td> 
                    <asp:TextBox ID="txtVHN" MaxLength="50" runat="server"></asp:TextBox>
                </td>
 </tr>
  
 
  
  
 <tr class="contentBack" style="height:20px;" >
 <td class="contentField"  colspan="4">
     <asp:Label ID="lblMsg" runat="server" ForeColor="Red"  ></asp:Label>
     </td>
 </tr>
   
 <tr  >
 <td class="contentField">
                 <asp:Label ID="lblUserGroup" runat="server" Visible="false" ></asp:Label>
                    <sup>
                    <asp:DropDownList ID="ddlEntityDistrict" runat="server"  Visible="false" >
                      
                    </asp:DropDownList>
                    </sup>
             </td>
 <td>
<asp:Button id="btnSave" runat="server" CssClass="formbutton" Text="Submit"    Width="120px" OnClick="btnSave_Click"   ></asp:Button>
     </td>
 <td class="contentField">
     &nbsp;</td>
 <td> 
                    &nbsp;</td>
 </tr>
 </table>
 
  
 <%--  
<asp:Panel ID="Panel1" runat="server" visible="false">
<table style="position: fixed; z-index: 1; left: 0px; top: 0px"   border="0"  width="100%" height="100%">
<tr>
<td valign="top"  align="center"  >
<div  style=" width: 950px;   margin-top:80px;  background-color:#E2E2C7" id="layer2">  
<br>
<asp:Button ID="Button1" runat="server" OnClick="btn_click1" Text="Click to close this popup" />
<br>
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:GridView CssClass="content" ID="dgrdsearch" runat="server" Width="100%" 
AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"    
CaptionAlign="Left" AllowPaging="True"  DataSourceID="ObjectDataSource1" PageSize="10" DataKeyNames="REFNO">
<Columns>
<asp:TemplateField>
<HeaderTemplate>
Sr No.
</HeaderTemplate>
<ItemTemplate>
<%# Container.DataItemIndex + 1 %>
</ItemTemplate>
</asp:TemplateField>
<asp:HyperLinkField DataTextField="REFNO" HeaderText="IP No" DataNavigateUrlFields="REFNO"
DataNavigateUrlFormatString="WellnessCheckup.aspx?REFNO={0}" SortExpression="REFNO" />
<asp:BoundField HeaderText="PATIENT_NAME" DataField="PATIENT_NAME" SortExpression="PATIENT_NAME" />
<asp:BoundField HeaderText="MOBILE" DataField="MOBILE" SortExpression="MOBILE" />
<asp:BoundField HeaderText="PATIENT_DISTRICT" DataField="PATIENT_DISTRICT" Visible="false" SortExpression="PATIENT_DISTRICT" />
<asp:BoundField HeaderText="SUBMIT_BY" DataField="SUBMIT_BY" SortExpression="SUBMIT_BY" ></asp:BoundField>
<asp:BoundField HeaderText="SUBMIT_DATE" DataField="SUBMIT_DATE" SortExpression="SUBMIT_DATE" />
</Columns>
<HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</div>
</td>
</tr>
</table>
</asp:Panel>--%>
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="always">
     <contenttemplate>
          <%-- Added by karthi On 21/05/2014 --%>
 <asp:Panel ID="PanelHCReferral" runat="server" Style="display:none;" CssClass="modalPopup" Width="850px" Height="450px"> 
   <table cellpadding="0" cellspacing="0" style="width:100%; ">
         <tr  class="headerContent">
             <td> Existing Patient Details</td>
         </tr>
         <tr>
             <td> <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:GridView CssClass="content" ID="dgrdsearch" runat="server" Width="100%" 
AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"    
CaptionAlign="Left" AllowPaging="True"  DataSourceID="ObjectDataSource1" PageSize="10" DataKeyNames="REFNO">
<Columns>
<asp:TemplateField>
<HeaderTemplate>
Sr No.
</HeaderTemplate>
<ItemTemplate>
<%# Container.DataItemIndex + 1 %>
</ItemTemplate>
</asp:TemplateField>
<asp:HyperLinkField DataTextField="REFNO" HeaderText="IP No" DataNavigateUrlFields="REFNO"
DataNavigateUrlFormatString="WellnessCheckup.aspx?REFNO={0}" SortExpression="REFNO" />
<asp:BoundField HeaderText="PATIENT_NAME" DataField="PATIENT_NAME" SortExpression="PATIENT_NAME" />
<asp:BoundField HeaderText="MOBILE" DataField="MOBILE" SortExpression="MOBILE" />
<asp:BoundField HeaderText="PATIENT_DISTRICT" DataField="PATIENT_DISTRICT" Visible="false" SortExpression="PATIENT_DISTRICT" />
<asp:BoundField HeaderText="SUBMIT_BY" DataField="SUBMIT_BY" SortExpression="SUBMIT_BY" ></asp:BoundField>
<asp:BoundField HeaderText="SUBMIT_DATE" DataField="SUBMIT_DATE" SortExpression="SUBMIT_DATE" />
</Columns>
<HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView></td>
         </tr>
         <tr>
             <td>&nbsp;  </td>  
         </tr>
       <tr>
             <td>&nbsp;  </td> 
         </tr>
       <tr> 
              <td><center>        <asp:Button ID="Button3" runat="server" CssClass="formbuttonb"   Text="Close" Width="15%" />  </center></td>
         </tr>
     </table>
 
    
 
        
          
     <input type="hidden" id="Hidden2" runat="server" />
  
 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="modalBackground" 
 BehaviorID="MPE3"  RepositionMode="None" TargetControlID="Hidden2" 
 PopupControlID="PanelHCReferral" PopupDragHandleControlID="PanelHCReferral" DropShadow="true" /> 
     </ContentTemplate>
     
 </asp:UpdatePanel>


 </form>
</body>
</html>
