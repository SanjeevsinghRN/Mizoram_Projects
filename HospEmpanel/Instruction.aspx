<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Instruction.aspx.cs"
 Inherits="HospEmpanel_Instruction" MaintainScrollPositionOnPostback="true" EnableEventValidation="false" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
 <title>Entity Empanellment Management </title>
 <link rel="stylesheet" href="../stylesync.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />
<script type="text/javascript" src="../hConnect/ajaxtabs/tabcontent.js"></script>

 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
 <script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
 <link type="text/css" href="../jquery-ui-1.8.16.custom.css" rel="stylesheet" />
 <script src="../jquery-1.6.2.min.js" type="text/javascript"></script>
 <script src="../jquery-ui-1.8.16.custom.min.js" type="text/javascript"></script>

    
 <script type="text/javascript" language="javascript">
 $(document).ready(function () { 
 Sys.WebForms.PageRequestManager.getInstance().add_endRequest(datepicker); 
 datepicker(); 
 }); 
 function datepicker() { 
 $("input[type=text][id*=TxtEffectiveDate]").datepicker({ dateFormat: 'dd/mm/yy' }); 
 } 
 </script>

 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>

 <script type="text/javascript" language="javascript" id="Script1">
 var cal1x = new CalendarPopup("testdiv1");
 </script>

 <script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=450;
 var y=500; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
 </script>

</head>
 
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" onunload="window.history.forward(1);">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
 </ajaxToolkit:ToolkitScriptManager>
 <div  style="width: 100%;text-align:center;" >
  <img alt="" src="http://cmchistn.com/img/logo.jpg" id="hconlogo1" />
 </div>
 <div class="bluecontent" style=" width:100%; background-image:url('../hConnect/ajaxtabs/shade.gif'); text-align:right">
 
 Powered By <a href="http://www.remedinet.com" target="remedinet"> Remedinet <img alt="Remedinet" src="../images/logo.png" style="border:0;" /></a>
 </div>
 <div style="width: 100%" class="gridheader">Hospital/Provider Empanelment Request</div>
 <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()'></div>
 <table style="width: 100%">
 <tr>
 <td class="contentbold">
    Kindly fill all the mandatory columns.

    <ul>
 <li>Kindly fill Hospital management structure in the columns provided. The options for MD / CEO/ GM / DGM / Manager / Insurance coordinator / Insurance provider all these details should be submitted.</li>
<li>Bank details including PAN, IFSC code is mandatory. PAN card should upload in JPEG / PDF format.</li>
<li>Kindly provide details of specialities available at your hospital by choosing “ADD / SAVE SPECIALITY INFO”.</li>
<li>For each speciality please provide the details of all available specialist concerned.</li>
<li>It is mandatory to criteria.</li>
<li>ICU details for each speciality to be filled only if speciality ICU is available.</li>
<li>The details of intensivist and ICU personnel are mandatory.</li>
<li>The details of DMO (Duty Medical Officer) who are incharge in ward causality, ICU’s etc.. must be provided.</li>
<li>The details of Technicians, Ambulance paramedics, staff nurses and other medical personnel.</li>
<li>The registration numbers, other practicing hospital details must be mandatorily provided.</li>
<li>The registration and speciality certificate along with a undertaking form the doctor mentioning the hospitals or clinics (Hospital district must be mentioned) he / she tied up must be uploaded in single PDF.</li>
<li>The RC book copy and Chaise number of the Ambulance must be uploaded.</li>
<li>The empanelment criteria must be filled.</li>
<li>Please take screenshots of the application form while entering your Hospital / Diagnostic details in each stage and finally upload in PDF format with authorised sign and seal.</li>
     </ul>
 </td>
 </tr>

     <tr>
         <td><asp:Button ID="btnNext" runat="server" Text="Next Step" CssClass="formbutton" OnClick="btnNext_Click" />
         </td>
     </tr>
</table>

 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
 <div class="container">
 <div class="header">
 Checking...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>

 </form>
</body>
</html>
