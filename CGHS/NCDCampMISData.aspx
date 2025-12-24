<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NCDCampMISData.aspx.cs" Inherits="CGHS_NCDCampMISData" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>hComm: Hospital Management Platform MIS Reports </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
<script language="javascript" type="text/javascript">
function ValidateDate()
 {
  var dt=document.getElementById('<%=txtFromDate.ClientID %>');
  var dt1=document.getElementById('<%=txtToDate.ClientID %>');
  if(dt.value.length>0 || dt1.value.length>0)
  {
      if (isDate1(dt.value)==false)
      {
         dt.focus();
         return false;
      }
      if (isDate1(dt1.value)==false)  
      {
          dt1.focus();
          return false;
      }  
      if(!date1())
      {
        return false;
      }
      else
      {
        return true;
      }
  }
else
{
    return true;
}
}
</script>
 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>
<script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1");
  </script>
 <script language="javascript" type="text/javascript">
 function GetHCCampID1( source, eventArgs ) 
 { debugger;
 document.getElementById('<%=hidHCCamp.ClientID%>').value=eventArgs.get_value();
 }
</script>
 
 <script language="javascript" type="text/javascript">
 function onUpdating()
{
     var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
     pnlPopup.style.display = '';	 
     var x=400;
     var y=140; 
     Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() 
 {
     var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
     pnlPopup.style.display = 'none';
 } 
</script>
 
<script language="javascript" type="text/javascript">
function SetContextKey()
 { 
 var a=document.getElementById('<%=hidHCCamp.ClientID %>').value; 
 if($find('HCCampIDBehavior1'))
 {
 $find('HCCampIDBehavior1').set_contextKey(a); 
 }
 }
</script>
<script language="javascript" type="text/javascript">
function date1()
{
    if(document.getElementById('<%=txtToDate.ClientID%>').value)
    { 
     var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
     var date2=document.getElementById('<%=txtToDate.ClientID%>').value;
            if(compareDate(date1,date2)==false)
            {
              document.getElementById('<%=txtToDate.ClientID%>').value="";
              return false;
            }
            else
            {
                if(!maxdate(181))
                {
                return false;
                }
                else
                {
                return true;
                }
            }
       }
}


function maxdate(maxval)
{
if(document.getElementById('<%=txtToDate.ClientID%>').value)
 { 
 var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
 var date2=document.getElementById('<%=txtToDate.ClientID%>').value;
 var array1=date1.split("/");
 var array2=date2.split("/");
 var month1=array1[1];
 var day1=array1[0];
 var year1=array1[2];
 var month2=array2[1];
 var day2=array2[0];
 var year2=array2[2];
 var from =new Date(parseInt(year1,10),parseInt(month1,10),parseInt(day1,10));
 var to =new Date(parseInt(year2,10),parseInt(month2,10),parseInt(day2,10));
 var difference = to.getTime() - from.getTime();
 var daysDifference = Math.floor(difference/1000/60/60/24);
 difference -= daysDifference*1000*60*60*24;
     if(daysDifference >= parseInt(maxval,10))
     {
     alert("Difference between From Date and To Date should be less than "+maxval+" Days ");
     document.getElementById('<%=txtToDate.ClientID%>').value="";
     return false;
     }
     else
     {
     return true;
     }
  }

}
 function expmisValidate()
 { 
     if(!ValidateDate())
     {
     return false;
     }
     HIDEBTN('btnexp');
 }
 
 function excelValidate()
 { 
     if(!ValidateDate())
     {
     return false;
     }
     HIDEBTN('btnexcel');
 } 

function HIDEBTN(btntype)
{ 
var timeout=10000;
    if(btntype=='btnexcel')
    {
     document.getElementById("<%=ExcelImageBtn.ClientID%>").style.visibility='hidden'; 
     setTimeout("document.getElementById('<%=ExcelImageBtn.ClientID%>').style.visibility='visible'",10000) 
    } 

}
</script>
 </head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();" id="yahoo-com" class=" yui-skin-sam">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <table class="content" width="100%" onmouseover="parent.resizeCaller();">
 <tr class="contentBack" visible="false">
 <td class="contentField" style="width:24%" visible="false">
 </td>
 <td style="width:26%" visible="false">
 <asp:DropDownList ID="SchemeDDL" runat="server" Visible="false" AutoPostBack="true" CssClass="content" Width="50%" OnSelectedIndexChanged="SchemeDDL_SelectedIndexChanged"> 
 </asp:DropDownList>
 </td >
 <td class="contentField" style="width:24%">
 </td>
 <td style="width:26%">
  <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
 <asp:TextBox ID="TxtHealthCampId" runat="server" Width="98%" AutoPostBack="true" Visible="false"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
 TargetControlID="TxtHealthCampId" WatermarkText="Enter Health Camp ID" WatermarkCssClass="watermarked">
 </ajaxToolkit:TextBoxWatermarkExtender>
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" MinimumPrefixLength="3"
 ServiceMethod="GetRefNo" ServicePath="GetHealthCampIdAuto.asmx" OnClientItemSelected="GetHCCampID1"
 TargetControlID="TxtHealthCampId" BehaviorID="HCCampIDBehavior1" EnableCaching="false">
 </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="hidHCCamp" />
 </contenttemplate>
 </asp:UpdatePanel>
 </td >
 </tr>
 <tr><td>&nbsp;</td><td></td>
 </tr>
 <tr style="display:none">
 <td class="contentField" style="width:23%">
 Camp Type</td>
 <td style="width:27%">
 <asp:DropDownList ID="ddlHealthCampType" runat="server" CssClass="content" Width="80%" Enabled="false">
 </asp:DropDownList>
 </td>
 <td class="contentField" style="width:23%">
 Status</td>
 <td style="width:27%">
 <asp:DropDownList ID="statusDDL" runat="server" CssClass="content" Width="80%">
 <asp:ListItem Text="Select Status" VALUE="0"/>
 <asp:ListItem Text="APPROVED" VALUE="1"/>
 </asp:DropDownList>
 </td>
 </tr>
 <tr class="contentBack"  >
 <td class="contentField">
 <asp:Label ID="LblH" runat="server">Hospital</asp:Label>
 </td>
 <td >
 <asp:DropDownList ID="HospitalDDL" runat="server" CssClass="content" Width="100%"></asp:DropDownList>
 </td>
 <td class="contentField">
 <%--<asp:Label ID="LblPayer" runat="server"> </asp:Label>--%>
  <asp:Label ID="lblSpeciality" runat="server">Zone</asp:Label>
 </td>
 <td>
 <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="content" Width="60%"></asp:DropDownList>
<%-- <asp:DropDownList ID="ddlTPA" runat="server" CssClass="content" Width="100%" Visible="false"></asp:DropDownList>--%>
<%-- <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
<contenttemplate>--%>
 <asp:DropDownList ID="ddlspeciality" runat="server" CssClass="content" Width="60%" Visible="false"></asp:DropDownList>
<%-- </contenttemplate>
<Triggers>--%>
<%--<asp:asyncPostBackTrigger ControlID="SchemeDDL" /> --%>
<%--</Triggers>
</asp:UpdatePanel>--%>
 </td>
 </tr>
 <tr class="contentBack" style="display:none">
 <td class="contentField">
 <asp:Label ID="lblZone" runat="server">Taluk</asp:Label>
 </td>
 <td >
  <asp:DropDownList id="ddlHCTaluk" runat="server" CssClass="content" Width="60%" >
 </asp:DropDownList>
 </td>
 <td class="contentField">
 <asp:Label runat="server" ID="LblDistrict" Visible="false">Village</asp:Label>
 </td>
 <td>

 <asp:DropDownList id="DdlVillage" runat="server" CssClass="content" Width="60%" Visible="false">
 </asp:DropDownList>
 </td>
 </tr>
 <tr runat="server" id="TR_DistVillage" visible="false"  style="display:none">
 <td class="contentField">
 <asp:Label runat="server" ID="lblVillage" Visible="false"></asp:Label>
 </td>
 <td>
 <asp:DropDownList id="DdlDistrict" runat="server" CssClass="content" Width="60%" Visible="false">
 </asp:DropDownList>
 </td>
 <td class="contentField">

 </td>
 <td>
 </td>
 </tr>
 <tr runat="server" class="contentBack" id="TR_FamilyCardType" visible="false">
 <td class="contentField">
 <asp:Label runat="server" ID="lblFamilyType" Visible="false"> </asp:Label>
 </td>
 <td><asp:DropDownList ID="DdlFamilyType" runat="server" CssClass="content" Visible="false" Width="60%"></asp:DropDownList></td>
 <td class="contentField">
 <asp:Label runat="server" ID="lblcardType" Visible="false">  </asp:Label>
 </td>
 <td><asp:DropDownList ID="DdlCardType" runat="server" CssClass="content" Visible="false" Width="60%"></asp:DropDownList></td>
 </tr>
 <tr >
 <td class="contentField" style="width:24%">
 </td>
 <td style="width:26%">
 <asp:DropDownList ID="DDLGender" runat="server" CssClass="content" Width="60%" Visible="false" > 
 <asp:ListItem Value="0">Select Gender</asp:ListItem>
 <asp:ListItem Value="1">Male</asp:ListItem>
 <asp:ListItem Value="2">Female</asp:ListItem>
 </asp:DropDownList>
 </td >
 <td class="contentField" style="width:23%">
</td>
 <td style="width:27%">
 <asp:DropDownList ID="DDLAgeGroup" runat="server" CssClass="content" Width="60%" Visible="false">
 </asp:DropDownList>
 </td>
 </tr>
 <tr runat="server" id="TR_Agent" >
 <td class="contentbold" style="width:25%" > 
 </td>
 <td style="width:25%" >
 <asp:DropDownList ID="DdlPatientType" runat="server" CssClass="content" Width="60%" Visible="false">
  <asp:ListItem Value="0" Selected="true">Both</asp:ListItem>
 <asp:ListItem Value="1">IP</asp:ListItem>
 <asp:ListItem Value="2">OP</asp:ListItem>
 </asp:DropDownList>
 </td>
 <td class="contentField">
 <asp:Label runat="server" ID="Label1" ></asp:Label>
 </td>
 <td style="width:25%" >
 <asp:DropDownList ID="DDLFinalDiagnosis" Visible="false" runat="server" CssClass="content" Width="60%">
 </asp:DropDownList>
 </td>
 </tr>
 <tr >
 <td class="contentbold" > Duration: From
 </td>
 <td>
 <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" /><a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div> 
 </td>
 <td class="contentbold" >To
 </td>
 <td >
 <input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/><a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> 
 </td>
 </tr>
 <tr><td colspan="4" style="width:100%; height:200px; vertical-align:top;">
 <asp:Button ID="BTNGenerateMIS" runat="server" Text="Generate MIS" CssClass="formbutton" Width="125px"  OnClick="BTNGenerateMIS_Click" OnClientClick="return ValidateDate();" />    
 <asp:Button ID="ExcelImageBtn" runat="server" Text="Download EXCEL" CssClass="formbutton" Width="130px" OnClientClick="return excelValidate();" OnClick="ExcelImageBtn_Click" />  
 <asp:Button id="BtnAttendeeMIS" runat="server" CssClass="formbutton" Visible="false" Width="152px" Text="Attendee MIS"  OnClick="BtnAttendeeMIS_Click" ></asp:Button> 
 <br />
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
<asp:ObjectDataSource id="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
 <asp:GridView id="GridView1" runat="server" CssClass="content" Width="100%" RowHeaderColumn="HOSPITAL" AllowSorting="True" PageSize="20" OnPageIndexChanging="GridView1_PageIndexChanging1" AllowPaging="True" AutoGenerateColumns="False" >
 <Columns>
 <asp:BoundField DataField="refno" HeaderText="Camp Ref No." SortExpression="refno" /> 
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Payer" SortExpression="ENTITYNAME" />
 <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" SortExpression="HOSPNAME" />
 <asp:BoundField DataField="HEALTH_CAMP_TYPE" HeaderText="HealthCamp Type" SortExpression="HEALTH_CAMP_TYPE" />
 <asp:BoundField DataField="HOSPITAL_ZONE" HeaderText="Zone" SortExpression="HOSPITAL_ZONE" > </asp:BoundField>
 <asp:BoundField DataField="HC_TALUK" HeaderText="Taluk" SortExpression="HC_TALUK" /> 
 <asp:BoundField DataField="HC_VILLAGE" HeaderText="Village" SortExpression="HC_VILLAGE" />
 <asp:BoundField DataField="HC_FROM_DATE" HeaderText="Camp From Date" SortExpression="HC_FROM_DATE" />
 <asp:BoundField DataField="HC_TO_DATE" HeaderText="Camp ToDate" SortExpression="HC_TO_DATE" />
 <asp:BoundField DataField="SUBMIT_TIME" HeaderText="Submit Time" SortExpression="SUBMIT_TIME" />
 <asp:BoundField DataField="SUBMIT_BY" HeaderText="Submit By" SortExpression="SUBMIT_BY" /> 
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView> 
  </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="TxtHealthCampId" /> 
 <asp:asyncPostBackTrigger ControlID="SchemeDDL" /> 
 <asp:AsyncPostBackTrigger ControlID="BTNGenerateMIS" />  
 <asp:AsyncPostBackTrigger ControlID="SchemeDDL"></asp:AsyncPostBackTrigger>
 </Triggers>
 </asp:UpdatePanel>
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
 <Animations>
 <OnUpdating>
 <Parallel duration="0">
 <ScriptAction Script="onUpdating();" /> 
 </Parallel>
 </OnUpdating>
 <OnUpdated>
 <Parallel duration="0">
 <ScriptAction Script="onUpdated();" /> 
 </Parallel> 
 </OnUpdated>
 </Animations>
 </ajaxToolkit:UpdatePanelAnimationExtender> 
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Loading...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 </td></tr>
 </table>
 </form>
</body>
</html>
