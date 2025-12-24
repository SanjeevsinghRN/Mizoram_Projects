<%@ Page Language="C#" 
 EnableEventValidation="false" AutoEventWireup="true" CodeFile="MultiViewCheckFrame.aspx.cs"
 Inherits="PPN_Hospital_MultiViewCheck" %> 
<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>MSHCS : Payer Provider Healthcare Data Exchange Platform </title>
 <link rel="stylesheet" href="../../../StyleHiway.css" type="text/css" />
 <link href="/aspnet_client/System_Web/2_0_50727/CrystalReportWebFormViewer3/css/default.css"
 rel="stylesheet" type="text/css" />
 <link rel="StyleSheet" href="../../../calendar.css" type="text/css" />
 <script language="javascript" type="text/javascript">
function ValidateAllFields()
{
 if(document.getElementById('<%=txtpname.ClientID %>'))
  {
  if(document.getElementById('<%=txtpname.ClientID %>').value.length<1)
  {
   alert("Please Enter Patient Name !!");
   document.getElementById('<%=txtpname.ClientID %>').focus();
   return false;
  }
  }
  if(document.getElementById('<%=txtage.ClientID %>'))
  {
  if(document.getElementById('<%=txtage.ClientID %>').value.length<1)
  {
   alert("Please Enter Age !!");
   document.getElementById('<%=txtage.ClientID %>').focus();
   return false;
  }
  }  
  if(document.getElementById('<%=ddltpa.ClientID %>'))
  {  
  if(document.getElementById('<%=ddltpa.ClientID %>').value=="Select TPA")
  {
   alert("Please Select TPA !!");
   document.getElementById('<%=ddltpa.ClientID %>').focus();
   return false;
  }
  }
  if(document.getElementById('<%=DDLtpaZone.ClientID %>'))
  {  
  if(document.getElementById('<%=DDLtpaZone.ClientID %>').value=="Select TPA Zone")
  {
   alert("Please Select TPA Zone !!");
   document.getElementById('<%=DDLtpaZone.ClientID %>').focus();
   return false;
  }
  }
  
  if(document.getElementById('<%=txtailment.ClientID %>'))
  {  
  if(document.getElementById('<%=txtailment.ClientID %>').value.length<1)
  {
   alert("Please Enter Admission Ailment !!");
   document.getElementById('<%=txtailment.ClientID %>').focus();
   return false;
  }
  }
  
  if(document.getElementById('<%=txtpdiagnosis1.ClientID %>'))
  {  
  if(document.getElementById('<%=txtpdiagnosis1.ClientID %>').value.length<1)
  {
   alert("Please Enter Provisional/Differential Diagnosis !!");
   document.getElementById('<%=txtpdiagnosis1.ClientID %>').focus();
   return false;
  }
  }
  
  if(document.getElementById('<%=txtinvest.ClientID %>'))
  {
  if(document.getElementById('<%=txtinvest.ClientID %>').value.length<3)
  {
   if(document.getElementById('<%=txtintensive.ClientID %>').value.length<3)
   {
    if(document.getElementById('<%=txtmedical.ClientID %>').value.length<3)
    {
     if(document.getElementById('<%=txtsmanage.ClientID %>').value.length<3)
     {
      if(document.getElementById('<%=txtprothers.ClientID %>').value.length<3)
      {
       alert("Please Enter Atleast One Proposed Line of Treatment !!");
       
       return false;
      }
     }
    } 
   }
  }
  }

if(document.getElementById('<%=txtFromDate.ClientID %>'))
 {
  if(document.getElementById('<%=txtFromDate.ClientID %>').value.length<3)
  {
   alert("Please Enter Admission Date !!");
   document.getElementById('<%=txtFromDate.ClientID %>').focus();
   return false;
  }
 }
 if(document.getElementById('<%=txtToDate.ClientID %>'))
 {
  if(document.getElementById('<%=txtToDate.ClientID %>').value.length<3)
  {
    alert("Please Enter Discharge Date !!");
    document.getElementById('<%=txtToDate.ClientID %>').focus();
   return false;
  }
 }
 if(document.getElementById('<%=TxtRoomType.ClientID %>'))
 {
  if(document.getElementById('<%=TxtRoomType.ClientID %>').value.length<1)
  {
   alert("Please Enter Room Type !!");
   document.getElementById('<%=TxtRoomType.ClientID %>').focus();
   return false;
  }
 }
 if(document.getElementById('<%=txtrent.ClientID %>'))
 {
  if(document.getElementById('<%=txtrent.ClientID %>').value.length<1)
  {
   alert("Please Enter Room Rent !!");
   document.getElementById('<%=txtrent.ClientID %>').focus();
   return false;
  }
 }
if(document.getElementById('<%=txtdoctor.ClientID %>'))
 {
  if(document.getElementById('<%=txtdoctor.ClientID %>').value.length<1)
  {
   alert("Please Enter Treating Doctor !!");
   document.getElementById('<%=txtdoctor.ClientID %>').focus();
   return false;
  }
 }

if(document.getElementById('<%=numver.ClientID %>'))
 {
  if(document.getElementById('<%=numver.ClientID %>').value.length<1)
  {
   alert("Please Enter Treatment Cost !!");
   document.getElementById('<%=numver.ClientID %>').focus();
   return false;
  }
 }
}
 </script>
 <script language="javascript" type="text/javascript">
 function hidecell()
 { 
 document.getElementById('div8').style.display = 'none';
 document.getElementById('div9').style.display = 'none';
 document.getElementById('div10').style.display = 'none';
 document.getElementById('div11').style.display = 'none'; 
 }		

function enableField(thisObject)
 {
 Form1.texthyper.disabled = false;
 document.getElementById('<%=texthyper.ClientID%>').disabled=true;
 }

function hidepre(eId, thisImg, state)
 {
  if (e = document.getElementById(eId)) 
  {
   if (state == null)
   {
   //state = e.style.display == 'none';
   e.style.display = (state ? '' : 'none');
   }
  }
 }
 
 function showpre(eId, thisImg, state)
 {
 if (e = document.getElementById(eId)) {
 if (state == null) {

 e.style.display = (state ? 'none' : '');
 state = e.style.display == 'none';
 }

 }
 } 
 function showOrHide(eId, thisImg, state)
 {
 if (e = document.getElementById(eId)) {
 if (state == null) {
 state = e.style.display == 'none';
 e.style.display = (state ? '' : 'none');
 }
 if (state == true){ 
 document.getElementById(thisImg).src="media/minus.gif";
 }
 if (state == false){
 document.getElementById(thisImg).src="media/plus.gif";
 }
 }
 } 
 function hideAll()
 { 
 document.getElementById('ClinicalFindingDiv').style.display = 'none';
 document.getElementById('PreExistingAilmentDiv').style.display = 'none';
 document.getElementById('InCaseOfRTADiv').style.display = 'none'; 
 document.getElementById('MaternityDetailsDiv').style.display = 'none'; 
 
 //document.getElementById('HideDiv').style.display = 'none'; 
 } 
 function hideAllFinal()
 { 
 document.getElementById('ConfirmInCaseOfRTADiv').style.display = 'none';
 document.getElementById('ConfirmMaternityDiv').style.display = 'none';
 }
 
 </script>

 <script language="javascript" type="text/javascript"> 
 var n = "";
 var numName = ""; 
 function validate(thisObject) 
 {
	 var input = thisObject.value;	 
	 if (input.length == 0) 
	 {
		 alert ('Please Enter Treatment Cost.');
		 document.myform.textver.value = "";
		 return true;
	 }
	 else
	 {	 
	 convert(input);	 
	 }
 }

 function d1(x) 
 { 
 switch(x) 
 {
	 case '0': n= ""; break;
	 case '1': n= " One "; break;
	 case '2': n= " Two "; break;
	 case '3': n= " Three "; break;
	 case '4': n= " Four "; break;
	 case '5': n= " Five "; break;
	 case '6': n= " Six "; break;
	 case '7': n= " Seven "; break;
	 case '8': n= " Eight "; break;
	 case '9': n= " Nine "; break;
	 default: n = "Not a Number";
 }
	 return n;
 }

 function d2(x) 
 { 
	 switch(x) 
	 {
		 case '0': n= ""; break;
		 case '1': n= ""; break;
		 case '2': n= " Twenty "; break;
		 case '3': n= " Thirty "; break;
		 case '4': n= " Forty "; break;
		 case '5': n= " Fifty "; break;
		 case '6': n= " Sixty "; break;
		 case '7': n= " Seventy "; break;
		 case '8': n= " Eighty "; break;
		 case '9': n= " Ninety "; break;
		 default: n = "Not a Number";
	 }
	 return n;
 }

 function d3(x) 
 { 
	 switch(x) 
	 {
		 case '0': n= " Ten "; break;
		 case '1': n= " Eleven "; break;
		 case '2': n= " Twelve "; break;
		 case '3': n= " Thirteen "; break;
		 case '4': n= " Fourteen "; break;
		 case '5': n= " Fifteen "; break;
		 case '6': n= " Sixteen "; break;
		 case '7': n= " Seventeen "; break;
		 case '8': n= " Eighteen "; break;
		 case '9': n= " Nineteen "; break;
		 default: n= "Not a Number";
	 }
	 return n;
 }

 function convert(input) 
 {
	 var inputlength = input.length;
	 
	 //alert(inputlength + ',' + input);
	 var x = 0;
	 var teen1 = "";
	 var teen2 = "";
	 var teen3 = "";
 	
	 var invalidNum = "";
	 var a1 = ""; 
	 var a2 = "";
	 var a3 = "";
	 var a4 = "";
	 var a5 = "";
	 digit = new Array(inputlength);
 	
	 for (i = 0; i < inputlength; i++) 
	 {
 		
		 digit[inputlength - i] = input.charAt(i)
	 };
 	
	 store = new Array(9); // store output
 	
	 for (i = 0; i < inputlength; i++) 
	 {
		 x= inputlength - i;
		 switch (x) 
		 { 
			 case x=9: d1(digit[x]); store[x] = n; break;
			 case x=8: if (digit[x] == "1") {teen3 = "yes"}
					 else {teen3 = ""}; d2(digit[x]); store[x] = n; break;
			 case x=7: if (teen3 == "yes") {teen3 = ""; d3(digit[x])}
					 else {d1(digit[x])}; store[x] = n; break;
			 case x=6: d1(digit[x]); store[x] = n; break;
			 case x=5: if (digit[x] == "1") {teen2 = "yes"}
					 else {teen2 = ""}; d2(digit[x]); store[x] = n; break;
			 case x=4: if (teen2 == "yes") {teen2 = ""; d3(digit[x])} 
					 else {d1(digit[x])}; store[x] = n; break;
			 case x=3: d1(digit[x]); store[x] = n; break;
			 case x=2: if (digit[x] == "1") {teen1 = "yes"}
					 else {teen1 = ""}; d2(digit[x]); store[x] = n; break;
			 case x=1: if (teen1 == "yes") {teen1 = "";d3(digit[x])} 
					 else {d1(digit[x])}; store[x] = n; break;
		 }
 		
		 if (store[x] == "Not a Number"){invalidNum = "yes"};
 		
		 switch (inputlength)
		 {
			 case 1: store[2] = "";
			 case 2: store[3] = "";
			 case 3: store[4] = "";
			 case 4: store[5] = "";
			 case 5: store[6] = "";
			 case 6: store[7] = "";
			 case 7: store[8] = "";
			 case 8: store[9] = "";
		 }
 		
		 if (store[9] != "") { a1 =" Hundred, "} else {a1 = ""};
		 if ((store[9] != "")||(store[8] != "")||(store[7] != ""))
		 { a2 =" Million, "} else {a2 = ""};
		 if (store[6] != "") { a3 =" Hundred "} else {a3 = ""};
		 if ((store[6] != "")||(store[5] != "")||(store[4] != ""))
		 { a4 =" Thousand, "} else {a4 = ""};
		 if (store[3] != "") { a5 =" Hundred "} else {a5 = ""};
	 }

	 if (invalidNum == "yes"){numName = "Invalid Input"}
	 else 
	 {
		 numName = store[9] + a1 + store[8] + store[7] 
		 + a2 + store[6] + a3 + store[5] + store[4] 
		 + a4 + store[3] + a5 + store[2] + store[1];
	 }
 	
	 store[1] = ""; store[2] = ""; store[3] = ""; 
	 store[4] = ""; store[5] = ""; store[6] = "";
	 store[7] = ""; store[8] = ""; store[9] = "";
	 if (numName == ""){numName = "Zero"};
 //document.myform.textver.value = numName+" Only";
 document.getElementById('<%=rupeesinwordsTB.ClientID%>').value = numName + " Only";
 //document.getElementById('textver').value = numName + " Only";
 //alert(numName);
	 return true;
 }
 
function ValidateFileExt()
{

var regexpr=/^(([a-zA-Z]:)|(\\{2}\w+)\$?)(\\(\w[\w].*))+(.exe|.bat|.dll|.mpeg|.mov|.dat|.mp3|.avi|.js|.wmv)$/
var flag=true;
var control=new Array("<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>","<%=File4.ClientID%>","<%=File5.ClientID%>","<%=File6.ClientID%>","<%=File7.ClientID%>","<%=File8.ClientID%>","<%=File9.ClientID%>","<%=File10.ClientID%>","<%=File11.ClientID%>","<%=File12.ClientID%>","<%=File13.ClientID%>","<%=File14.ClientID%>","<%=File15.ClientID%>","<%=File16.ClientID%>","<%=File17.ClientID%>","<%=File18.ClientID%>","<%=File19.ClientID%>","<%=File20.ClientID%>");

 for(i=0;i<20;i++)
 { 

 if (document.getElementById(control[i]).value.search(regexpr)!=-1) 
 {
 flag=false;
 break;
 }
 } 
 if(!flag)
 {
 var filename = document.getElementById(control[i]).value; 
 var dot = filename.lastIndexOf("."); 
 var extension = filename.substr(dot,filename.length); 
 alert(extension+" File Not Allowed!");
 
 return false;
 } 

}


 </script> 
 
 <script language="javascript" type="text/javascript"> 
 function FinalValidation()
 {
 var age=document.getElementById('lblConfirmAge').innerHTML;
 
 if(document.getElementById('lblConfirmPName').innerHTML.length<1)
 {
  alert("Please Enter Patient Name !!");
  return false;
 } 
 else if(age=="Years"||age=="Months"||age=="Days")
 {
  alert("Please Enter Age !!");
  return false;
 }  
 else if(document.getElementById('lblConfirmTPA').innerHTML=="Select TPA")
 {
  alert("Please Select TPA !!");
  return false;
 }
 else if(document.getElementById('LBLconfirmTPAZone').innerHTML=="Select TPA Zone")
 {
  alert("Please Select Tpa Zone !!");
  return false;
 }
 else if(document.getElementById('lblConfirmAail').innerHTML.length<1)
 {
  alert("Please Enter Admission Ailment !!");
  return false;
 }
  else if(document.getElementById('lblConfirmProDiag1').innerHTML.length<1)
 {
  alert("Please Enter Provisional/Differential Diagnosis !!");
  return false;
 }
 else if(document.getElementById('lblConfirmInvestigation').innerHTML.length<1)
 {
  if(document.getElementById('lblConfirmIntensive').innerHTML.length<1)
  {
   if(document.getElementById('lblConfirmMedical').innerHTML.length<1)
   {
    if(document.getElementById('lblConfirmSurgical').innerHTML.length<1)
    {
     if(document.getElementById('lblConfirmOthers1').innerHTML.length<1)
     {
      alert("Please Enter Atleast One Proposed Line of Treatment !!");
      
      return false;
     }
    }
   } 
  }
 } 
 else if(document.getElementById('lblConfirmADate').innerHTML.length<3)
 {
  alert("Please Enter Admission Date !!");
  return false;
 }
  else if(document.getElementById('lblConfirmDDate').innerHTML.length<3)
 {
  alert("Please Enter Discharge Date !!");
  return false;
 }
  else if(document.getElementById('lblConfirmRType').innerHTML.length<1)
 {
  alert("Please Enter Room Type !!");
  return false;
 }
 else if(document.getElementById('lblConfirmRRent').innerHTML.length<1)
 {
  alert("Please Enter Room Rent !!");
  return false;
 } 
  else if(document.getElementById('lblConfirmDoctor').innerHTML.length<1)
 {
  alert("Please Enter Treating Doctor !!");
  return false;
 }
  else if(document.getElementById('lblConfirmDFee').innerHTML.length<1)
 {
  alert("Please Enter Doctor/Surgeon fees !!");
  return false;
 }
 else if(document.getElementById('lblConfirmTCost').innerHTML.length<1)
 {
  alert("Please Enter Treatment Cost !!");
  return false;
 }
 
 }
 </script>
</head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();hidecell();hidepre();hideAll();"> 

 <form id="form2" runat="server">
 
 <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
 </ajaxToolkit:ToolkitScriptManager> 
 
 <div style="width:800px">
 <asp:Menu
 id="menuTabs1" 
 cssClass ="PrettyMenu"
 StaticMenuItemStyle-CssClass="navigation"
 StaticHoverStyle-CssClass="navigation1"
 StaticSelectedStyle-CssClass="navigation1" 
 Orientation="Horizontal"
 OnMenuItemClick="menuTabs_MenuItemClick"
 Runat="server" Visible="true">
 <Items>
 <asp:MenuItem
 Text="Patient Information"
 Value="0" 
 Selected="true" >
 </asp:MenuItem>
 <asp:MenuItem
 Text="Patient Medical Information" 
 Value="1"/>
 <asp:MenuItem
 Text="Hospital Information"
 Value="2" />
 <asp:MenuItem
 Text="Reports/Files Upload"
 Value="3" />
 <asp:MenuItem
 Text="Summary"
 Value="4" />
 
 </Items>
 </asp:Menu> 
 
 
 </div>
 
<table width="800px" onmouseover="parent.resizeCaller();" >
<tr>
<td >
 <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0" >
 <asp:View ID="View1" runat="server">
 <asp:ValidationSummary ID="vs" Style="z-index: 100; left: 498px; position: absolute;
 top: 333px" runat="server" ShowMessageBox="True" ShowSummary="False" HeaderText="Please Enter Mandatory Fields"
 Height="1px" Width="162px"></asp:ValidationSummary>
 <table style="text-align:left" class="content">
 <tr>
 <td colspan="4" class="gridheader" >
 Patient Information Details
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" width="151">
 Patient Name<sup>*</sup></td>
 <td width="251">
 <input id="txtpname" style="width: 216px;" type="text" name="Text1"
 runat="server" maxlength="30" /></td>
 <td class="contentField" width="151">
 Corporate
 </td>
 <td width="251">
 <input id="txtcorporate" type="text" runat="server" maxlength="50" style="width: 216px;" /></td>
 </tr>
 <tr>
 <td class="contentField" >
 Age<sup>*</sup></td>
 <td >
 <input id="txtage" type="text" name="Text2" runat="server" maxlength="3" style="width: 31px" />
 &nbsp;&nbsp;&nbsp; 
 <asp:DropDownList ID="DDlage" runat="server" Width="59px">
 <asp:ListItem Value="01">Years</asp:ListItem>
 <asp:ListItem Value="02">Months</asp:ListItem>
 <asp:ListItem Value="03">Days</asp:ListItem>
 </asp:DropDownList>&nbsp; &nbsp;<span class="contentField">Sex</span><sup>*</sup> 
 <asp:DropDownList ID="ddlsex" runat="server" Width="69px">
 <asp:ListItem Value="Male">Male</asp:ListItem>
 <asp:ListItem Value="Female">Female</asp:ListItem>
 </asp:DropDownList></td>
 <td class="contentField" >
 Employee/Policy Holder Name
 </td>
 <td >
 <input id="txtEmpName" style="width: 216px;" type="text" name="Text5"
 runat="server" maxlength="30" /></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Select TPA<sup>*</sup></td>
 <td >
 <asp:DropDownList ID="ddltpa" runat="server" Width="216px" CssClass="content">
 </asp:DropDownList></td>
 <td class="contentField" >
 TPA Zone<sup>*</sup></td>
 <td >
 <asp:DropDownList ID="DDLtpaZone" runat="server" Width="216px" CssClass="content">
 </asp:DropDownList></td>
 </tr>
 <tr>
 <td class="contentField" >
 Patient TPA ID</td>
 <td >
 <input id="txttpaid" style="width: 216px;" type="text" name="Text6"
 runat="server" maxlength="30" /></td>
 <td class="contentField" >
 Relation
 </td>
 <td >
 <input id="txtrelation" runat="server" type="text" style="width: 216px; " maxlength="20" /></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Patient IP No.</td>
 <td >
 <input id="TXTIPNum" style="width: 216px; " type="text" name="Patient IP No"
 runat="server" maxlength="25" /></td>
 <td class="contentField" >
 Employee ID
 </td>
 <td >
 <input id="txtEmpID" runat="server" type="text" style="width: 216px; " maxlength="20" /></td>
 </tr>
 <tr>
 <td class="contentField" >
 Mobile No.</td>
 <td >
 <input id="txtmobile" type="text" name="Text7" runat="server" style="width: 216px;
 " maxlength="15" /></td>
 <td class="contentField" >
 Insurance Company </td>
 <td >
 <asp:DropDownList ID="DdlInsComp" runat="server" CssClass="content" Width="216px">
 </asp:DropDownList>
 </td> 
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Phone No.</td>
 <td >
 <asp:TextBox ID="TextBox2" runat="server" Width="216px" MaxLength="15"></asp:TextBox></td>
 <td class="contentField" >
 Policy No. 
 </td>
 <td >
 <input id="txtpolno" runat="server" type="text" style="width: 216px; " maxlength="30" /></td>
 </tr>
 <tr>
 <td class="contentField" >
 Address</td>
 <td >
 <textarea id="txtaddr" runat="server" rows="2" style="width: 216px; "></textarea></td>
 <td class="contentField" >
 E-Mail</td>
 <td >
 <input id="txtmail" runat="server" type="text" style="width: 216px; " maxlength="40" /></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 City</td>
 <td >
 <asp:TextBox ID="CityTB" runat="server" Width="216px" MaxLength="20"></asp:TextBox></td>
 <td class="contentField" >
 Postal Code</td>
 <td >
 <asp:TextBox ID="PostalCodeTB" runat="server" Width="216px" MaxLength="10"></asp:TextBox></td>
 </tr>
 <tr>
 <td class="contentField" >
 Country</td>
 <td >
 <asp:TextBox ID="CountryTB" runat="server" Width="216px" MaxLength="20"></asp:TextBox></td>
 <td class="contentField" >
 Policy Type 
 </td>
 <td >
 <asp:DropDownList ID="ddlpoltype" runat="server" Width="216px" EnableViewState="true" CssClass="content">
 <asp:ListItem Value=" Select policy "> Select policy </asp:ListItem>
 <asp:ListItem Value="City Bank">City Bank</asp:ListItem>
 <asp:ListItem Value="Gold">Gold</asp:ListItem>
 <asp:ListItem Value="Silver">Silver</asp:ListItem>
 </asp:DropDownList></td>
 
 </tr>
 <tr>
 <td >
 <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtpname"
 ErrorMessage="Please Enter Name" Width="138px">Enter Patient Name</asp:RequiredFieldValidator></td>
 <td >
 <asp:RegularExpressionValidator ID="revmailtor1" runat="server" ControlToValidate="txtmail"
 ErrorMessage="Please Enter Correct Mail Format" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
 Width="117px">Enter Correct Mail Format</asp:RegularExpressionValidator>
 <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="DDLtpaZone"
 ErrorMessage="Please select a TPA zone" ></asp:RequiredFieldValidator>
 
 </td>
 <td >
 <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtage"
 ErrorMessage="Please Enter Age" >Enter Age</asp:RequiredFieldValidator>
 <br />
 <asp:RegularExpressionValidator ID="revage" runat="server" ControlToValidate="txtage"
 ErrorMessage="Enter Age In Numbers" ValidationExpression="^[0-9]*$"
 >Enter Age in Numbers</asp:RegularExpressionValidator><br />
 </td>
 <td >
 <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddltpa"
 ErrorMessage="Please Enter TPA Name" ></asp:RequiredFieldValidator><br />
 <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtmobile"
 ErrorMessage="Enter Mobile No in Numers" ValidationExpression="^[0-9]*$">Enter Mobile No in Numers</asp:RegularExpressionValidator>
 </td>
 </tr>
 
 </table>
 </asp:View>
 
 <asp:View ID="View2" runat="server" >
 
 <table style="text-align:left" class="content">
 <tr>
 <td class="gridheader" colspan="2" >
 Patient Medical Details</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" style="width: 301px;">
 Admission Ailment<sup>*</sup>
 <span style="color: red"><asp:RequiredFieldValidator ID="RequiredFieldValidator3"
 runat="server" ControlToValidate="txtailment" ErrorMessage="Enter Admission Ailement"></asp:RequiredFieldValidator></span> 
 
 </td>
 <td style="width: 501px;" >
 <input id="txtailment" runat="server" style="width: 400px;" type="text" maxlength="200" /></td>
 </tr>
 <tr>
 <td class="gridheader" colspan="2">
 History of Patient</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 A. Duration of Present Ailment</td>
 <td >
 <input id="txtdofpail" runat="server" type="text" style="width: 400px" maxlength="200" /></td>
 </tr>
 <tr>
 <td class="contentField" >
 B. Earlier History of Present Ailment
 </td>
 <td >
 <input id="txtehistory" runat="server" type="text" style="width: 400px" maxlength="200" />
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 C. Relevant Clinical Findings
 </td>
 <td >
 <input id="txtcfinding" runat="server" style="width: 400px" type="text" maxlength="200" /></td>
 </tr>
 <tr>
 <td class="contentField">
 D. Whether Present Ailments is a Complication of any Chronic / Pre-Existing Disease/Operation
 </td>
 <td >
 <asp:RadioButtonList ID="rdoComplication" runat="server" RepeatDirection="Horizontal" CssClass="content" >
 <asp:ListItem Value="Yes">Yes</asp:ListItem>
 <asp:ListItem Value="No">No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList> 
 
 <asp:TextBox ID="TxtComplication" runat="server" MaxLength="300" Width="400px"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server"
 TargetControlID="TxtComplication"
 WatermarkText="If Yes, Since When & Remarks"
 WatermarkCssClass="watermarked" />
 </td>
 </tr>
 
 <tr>
 <td colspan="2">
 <table class="content">
 <tr>
 <td>
 <div id="Div1" style="width: 800px">
 <table >
 <tr class="gridheader" >
 <td width="581px">
 Provisional/Differential&nbsp;Diagnosis<sup>*</sup></td>
 <td width="221px">
 I.C.D Code
 </td>
 </tr>
 
 <tr class="contentBack">
 <td width="581px" >
 <input id="txtpdiagnosis1" runat="server" style="width: 580px;" type="text" maxlength="200" />
 </td>
 <td width="221px">
 <asp:UpdatePanel ID="UpdatePanelICD1" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
 <asp:TextBox ID="TxtICD1" runat="server" Width="140px"></asp:TextBox> 
 <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="false" ImageUrl="~/images/clicky-hover.gif" OnClick="btnsearch_ServerClick"/>&nbsp;<input onclick="showpre('div8', 'img2')" type="button" value="+" />
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="TxtICD1" WatermarkText="Enter ICD code & Click" WatermarkCssClass="watermarked" /> 

 </ContentTemplate>
 </asp:UpdatePanel>
 
 </td>
 </tr>
 </table> 
 <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtpdiagnosis1" ErrorMessage="Enter Provisional Diagnosis" Style="left: 577px;"></asp:RequiredFieldValidator>
 </div>
 
 </td>
 </tr>
<tr>
<td>
 <div id="div8" style="width: 800px">
 <table style="width: 100%">
 <tr>
 <td width="581px">
 <input id="txtpdiagnosis2" runat="server" style="width: 580px;" type="text" maxlength="200" /></td>
 <td width="221px">
 <asp:UpdatePanel ID="UpdatePanelICD2" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
 <asp:TextBox ID="TxtICD2" runat="server" Width="140px"></asp:TextBox> 
 <asp:ImageButton ID="ImageButton2" runat="server" CausesValidation="false" ImageUrl="~/images/clicky-hover.gif" OnClick="btnsearch_ServerClick"/>&nbsp;<input onclick="showpre('div9', 'img2')" type="button" value="+" /><input onclick="hidepre('div8', 'img2')" style="width: 16px;" type="button" value="-" />
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="TxtICD2" WatermarkText="Enter ICD code & Click " WatermarkCssClass="watermarked" /> 

 </ContentTemplate>
 </asp:UpdatePanel>
 
 </td>
 </tr>
 </table>
</div>
 <div id="div9" style="width: 800px">
 <table style="width: 100%">
 <tr class="contentBack">
 <td width="581px">
 <input id="txtpdiagnosis3" runat="server" style="width: 580px; " type="text" maxlength="200" /></td>
 <td width="221px">
<asp:UpdatePanel ID="UpdatePanelICD3" UpdateMode="Conditional" runat="server">
<ContentTemplate>
 <asp:TextBox ID="TxtICD3" runat="server" Width="140px"></asp:TextBox> 
 <asp:ImageButton ID="ImageButton3" CausesValidation="false" runat="server" ImageUrl="~/images/clicky-hover.gif"
OnClick="btnsearch_ServerClick"/>&nbsp;<input onclick="showpre('div10', 'img2')" style="width: 16px" type="button" value="+" /><input onclick="hidepre('div9', 'img2')" style="width: 16px" type="button" value="-" />
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server" TargetControlID="TxtICD3" WatermarkText="Enter ICD code & Click " WatermarkCssClass="watermarked" /> 
 </ContentTemplate>
 </asp:UpdatePanel> 
 </td>
 </tr>
 </table>
 </div>
 <div id="div10" style="width: 800px">
 <table style="width: 100%">
 <tr>
 <td width="581px">
 <input id="txtpdiagnosis4" runat="server" style="width: 580px; " type="text" maxlength="200" />
 </td>
 <td width="221px">
<asp:UpdatePanel ID="UpdatePaneICD4" UpdateMode="Conditional" runat="server">
<ContentTemplate> 
 <asp:TextBox ID="TxtICD4" runat="server" Width="140px"></asp:TextBox> 
 <asp:ImageButton ID="ImageButton4" CausesValidation="false" runat="server" ImageUrl="~/images/clicky-hover.gif"
OnClick="btnsearch_ServerClick"/>&nbsp;<input onclick="showpre('div11', 'img2')" style="width: 16px" type="button" value="+" /><input onclick="hidepre('div10', 'img2')" style="width: 16px" type="button" value="-" />
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server"
 TargetControlID="TxtICD4"
 WatermarkText="Enter ICD code & Click "
 WatermarkCssClass="watermarked" />
 </ContentTemplate>
 </asp:UpdatePanel> 
 </td>
 </tr>
 </table>
 </div>
 <div id="div11" style="width: 800px">
 <table style="width: 100%">
 <tr class="contentBack">
 <td width="581px">
 <input id="txtpdiagnosis5" runat="server" style="width: 580px; " type="text" maxlength="200" /></td>
 <td width="221px">
<asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
<ContentTemplate> 
 <asp:TextBox ID="TxtICD5" runat="server" Width="140px"></asp:TextBox> 
 <asp:ImageButton ID="ImageButton5" CausesValidation="false" runat="server" ImageUrl="~/images/clicky-hover.gif"
OnClick="btnsearch_ServerClick"/>&nbsp;<input onclick="hidepre('div11', 'img2')" style="width: 16px" type="button" value="-" />
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
 TargetControlID="TxtICD5"
 WatermarkText="Enter ICD code & Click "
 WatermarkCssClass="watermarked" />
 </ContentTemplate>
 </asp:UpdatePanel> 
 </td>
 </tr>
 </table>
 </div>
 </td>
 </tr>
 
 </table>
 </td>
 </tr>
 <tr>
 <td colspan="2" >
 <table class="content">
 <tr class="gridheader">
 <td width="581px">
 Proposed Line of Treatment<sup>*</sup></td>
 <td width="221px">
 C.P.T.Code</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Investigations 
 <br />
 <input id="txtinvest" runat="server" type="text" style="width:580px" maxlength="200" />
 </td>
 <td valign="bottom" >
 <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
 <asp:TextBox ID="TxtCPT1" runat="server"></asp:TextBox> 
 <asp:ImageButton ID="ImageButton6" CausesValidation="false" runat="server" ImageUrl="~/images/clicky-hover.gif"
 OnClick="btnsearch_ServerClick1"/>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server"
 TargetControlID="TxtCPT1"
 WatermarkText="Enter CPT Description "
 WatermarkCssClass="watermarked" /> 
 </ContentTemplate>
 </asp:UpdatePanel>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Intensive Care <br />
 <input id="txtintensive" runat="server" type="text" style="width:580px" maxlength="200" /></td>
 <td valign="bottom">
 <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
 <asp:TextBox ID="TxtCPT2" runat="server"></asp:TextBox> 
 <asp:ImageButton ID="ImageButton7" CausesValidation="false" runat="server" ImageUrl="~/images/clicky-hover.gif"
 OnClick="btnsearch_ServerClick1"/>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server"
 TargetControlID="TxtCPT2"
 WatermarkText="Enter CPT Description "
 WatermarkCssClass="watermarked" />
 </ContentTemplate>
 </asp:UpdatePanel>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" valign="bottom">
 Medical Management 
 <br />
 <input id="txtmedical" runat="server" style="width:580px" type="text" maxlength="200" /></td>
 <td valign="bottom">
 <asp:UpdatePanel ID="UpdatePanel4" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
 <asp:TextBox ID="TxtCPT3" runat="server"></asp:TextBox> 
 <asp:ImageButton ID="ImageButton8" CausesValidation="false" runat="server" ImageUrl="~/images/clicky-hover.gif"
 OnClick="btnsearch_ServerClick1"/>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" 
 TargetControlID="TxtCPT3"
 WatermarkText="Enter CPT Description "
 WatermarkCssClass="watermarked" />
 </ContentTemplate>
 </asp:UpdatePanel> 
 </tr>
 <tr>
 <td class="contentField" valign="bottom">
 Surgical Management 
 <br />
 <input id="txtsmanage" runat="server" style="width:580px" type="text" maxlength="200" /></td>
 <td valign="bottom">
 <asp:UpdatePanel ID="UpdatePanel5" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
 <asp:TextBox ID="TxtCPT4" runat="server"></asp:TextBox> 
 <asp:ImageButton ID="ImageButton9" runat="server" CausesValidation="false" ImageUrl="~/images/clicky-hover.gif"
 OnClick="btnsearch_ServerClick1"/>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server"
 TargetControlID="TxtCPT4"
 WatermarkText="Enter CPT Description "
 WatermarkCssClass="watermarked" />
 </ContentTemplate>
 </asp:UpdatePanel>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" valign="bottom">
 Other Treatment/Procedure<br />
 <input id="txtprothers" runat="server" style="width:580px" type="text" maxlength="200" /></td>
 <td valign="bottom">
 <asp:UpdatePanel ID="UpdatePanel6" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
 <asp:TextBox ID="TxtCPT5" runat="server"></asp:TextBox> 
 <asp:ImageButton ID="ImageButton10" CausesValidation="false" runat="server" ImageUrl="~/images/clicky-hover.gif"
 OnClick="btnsearch_ServerClick1"/>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server"
 TargetControlID="TxtCPT5"
 WatermarkText="Enter CPT Description "
 WatermarkCssClass="watermarked" />
 </ContentTemplate>
 </asp:UpdatePanel>
 </td>
 </tr>
 </table>
 </td>
 </tr>
 
 <tr class="gridheader">
 <td colspan="2">
 <a href="javascript:;" onclick="showOrHide('ClinicalFindingDiv', 'img4')">
 <font color="black">Clinical Findings</font></a></td>
 </tr>
 <tr>
 <td colspan="2" >
 <div id="ClinicalFindingDiv" >
 <table class="content">
 <tr>
 <td colspan="2" >
 <table style="width: 100%">
 <tr class="contentBack">
 <td class="contentField" style="width:200px" >
 B.P.&nbsp; &nbsp; &nbsp;<input id="txtbp" runat="server" maxlength="10" style="width: 69px"
 type="text" /></td>
 <td class="contentField" style="width:200px" >
 C.V.S.&nbsp; &nbsp; &nbsp;<input style="width: 69px" id="txtcvs" type="text"
 maxlength="15" runat="server" /></td>
 <td class="contentField" style="width:200px" >
 P.A.&nbsp; &nbsp; &nbsp;<input style="width: 69px" id="txtpa" type="text"
 maxlength="15" runat="server" /></td>
 <td class="contentField" style="width:200px" >
 R.S.&nbsp; &nbsp; &nbsp;<input style="width: 69px" id="txtrs" type="text"
 maxlength="15" runat="server" /></td>
 </tr>
 </table>
 </td>
 </tr>
 </table>
 </div>
 </td>
 </tr>
 <tr class="gridheader" >
 <td colspan="2" >
 <a href="javascript:;" onclick="showOrHide('PreExistingAilmentDiv', 'img3')"><font color="black">Pre Existing Ailments</font> </a>
 </td>
 
 </tr>
 <tr>
 <td colspan="2" >
 <div id="PreExistingAilmentDiv">
 <table class="content">
 <tr class="contentBack">
 <td class="contentField" colspan="1" width="201px">
 Hypertension</td>
 <td width="201px">
 <asp:RadioButtonList ID="rbHT" runat="server" CssClass="content" RepeatDirection="Horizontal">
 <asp:ListItem Value="Yes">Yes</asp:ListItem>
 <asp:ListItem Value="No">No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td width="401px">
 <asp:TextBox ID="texthyper" runat="server" Width="300px" MaxLength="200" ToolTip="If Yes, Since When and Remarks" />
 </td>
 </tr>
 <tr>
 <td colspan="1" class="contentField" >
 Diabetic</td>
 <td >
 <asp:RadioButtonList ID="rbDiabetic" runat="server" CssClass="content" RepeatDirection="Horizontal">
 <asp:ListItem Value="Yes">Yes</asp:ListItem>
 <asp:ListItem Value="No">No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td>
 <input style="width: 300px; " id="txtdiabet" type="text" runat="server" maxlength="200" title="If Yes, Since When and Remarks"/>
 </td>
 </tr>
 <tr class="contentBack">
 <td colspan="1" class="contentField" >
 Heart</td>
 <td >
 <asp:RadioButtonList ID="rbHeart" runat="server" CssClass="content" RepeatDirection="Horizontal">
 <asp:ListItem Value="Yes">Yes</asp:ListItem>
 <asp:ListItem Value="No">No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td>
 <input style="width: 300px; " id="txtheart" type="text" runat="server" title="If Yes, Since When and Remarks"
 maxlength="200" />
 </td>
 </tr>
 <tr>
 <td colspan="1" class="contentField" >
 COPD</td>
 <td >
 <asp:RadioButtonList ID="rbCOPD" runat="server" CssClass="content" RepeatDirection="Horizontal">
 <asp:ListItem Value="Yes">Yes</asp:ListItem>
 <asp:ListItem Value="No">No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td> 
 <input style="width: 300px; " id="txtcopd" type="text" runat="server" title="If Yes, Since When and Remarks"
 maxlength="200" />
 </td>
 </tr>
 <tr class="contentBack">
 <td colspan="1" class="contentField" >
 Bronchail Asthma</td>
 <td >
 <asp:RadioButtonList ID="rbAsthama" runat="server" CssClass="content" RepeatDirection="Horizontal">
 <asp:ListItem Value="Yes">Yes</asp:ListItem>
 <asp:ListItem Value="No">No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td>
 <input style="width: 300px; " id="txtasthma" type="text" runat="server" title="If Yes, Since When and Remarks"
 maxlength="200" />
 </td>
 </tr>
 <tr>
 <td colspan="1" class="contentField" >
 S.T.D.</td>
 <td >
 <asp:RadioButtonList ID="rbSTD" runat="server" CssClass="content" RepeatDirection="Horizontal">
 <asp:ListItem Value="Yes">Yes</asp:ListItem>
 <asp:ListItem Value="No">No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td>
 <input style="width: 300px; " id="txtstd" type="text" runat="server"
 maxlength="200" />
 </td>
 </tr>
 <tr class="contentBack">
 <td colspan="1" class="contentField" >
 Other Diseases</td>
 <td >
 <asp:RadioButtonList ID="rbDiseases" runat="server" CssClass="content" RepeatDirection="Horizontal">
 <asp:ListItem Value="Yes">Yes</asp:ListItem>
 <asp:ListItem Value="No">No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td>
 <input style="width: 300px; " id="txtothers" type="text" runat="server" maxlength="100" />
 </td>
 </tr>
 <tr>
 <td colspan="3" class="gridheader">
 &nbsp;
 </td>
 </tr>
 <tr>
 <td class="contentField" colspan="1" >
 Alcohol/Drugs Intoxication
 </td>
 <td >
 
 <asp:RadioButtonList ID="RbDrug" runat="server" CssClass="content" RepeatDirection="Horizontal">
 <asp:ListItem Value="YES">Yes</asp:ListItem>
 <asp:ListItem Value="NO" Selected="true" >No</asp:ListItem> 
 </asp:RadioButtonList>
 </td>
 <td>
 <asp:TextBox ID="txtAlcoholDrug" runat="server" MaxLength="300" Width="300px"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server"
 TargetControlID="txtAlcoholDrug"
 WatermarkText="If Yes, Since When & Remarks"
 WatermarkCssClass="watermarked" />
 </td>
 
 </tr>
 </table>
 </div>
 </td>
 </tr>
 
 
 
<tr>
<td colspan="2">
<table width="800" runat="server" id="MaternityDetailsTable" visible="false"> 
 <tr class="gridheader">
 <td colspan="2" >
 <a href="javascript:;" onclick="showOrHide('MaternityDetailsDiv', 'img5')">&nbsp;<font color="black">Maternity Details </font></a>
 </td>
 </tr>
 <tr>
 <td colspan="2" >
 <table class="content">
 <tr>
 <td >
 <div id="MaternityDetailsDiv" runat="server">
 <table class="content">
 <tr class="contentBack">
 <td class="contentField" width="201" >
 G 
 </td>
 <td class="contentField" width="201" >
 P</td>
 <td class="contentField" width="201">
 L</td>
 <td class="contentField" width="201" >
 A</td>
 </tr>
 <tr>
 <td >
 <input id="txtg" type="text" style="width: 69px" runat="server" maxlength="10" tabindex="30" /></td>
 <td >
 <input id="txtp" type="text" style="width: 69px" runat="server" maxlength="10" tabindex="31" /></td>
 <td >
 <input id="txtl" type="text" style="width: 69px" runat="server" maxlength="10" tabindex="32" /></td>
 <td >
 <input id="txta" type="text" style="width: 69px" runat="server" maxlength="10" tabindex="33" /></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 LMP</td>
 <td >
 <input id="txtlmp" type="text" style="width: 140px" runat="server" tabindex="34" maxlength="50" /></td>
 <td class="contentField" >
 EDD</td>
 <td >
 <input id="txtedd" type="text" style="width: 132px" runat="server" tabindex="35" maxlength="50" /></td>
 </tr>
 <tr>
 <td class="contentField" >
 Expected</td>
 <td >
 <asp:DropDownList ID="ddlexpected" runat="server" Width="137px" EnableViewState="true" TabIndex="36">
 <asp:ListItem></asp:ListItem>
 <asp:ListItem Value="02">Normal</asp:ListItem>
 <asp:ListItem Value="01">LCS</asp:ListItem>
 </asp:DropDownList></td>
 <td >
 </td>
 <td >
 </td>
 </tr>
 </table>
 </div>
 </td>
 </tr>
 </table>
 </td>
 </tr>
</table> 
</td>
</tr>
 
 <tr>
 <td colspan="2" >
 <a href="javascript:;" class="gridheader" onclick="showOrHide('InCaseOfRTADiv', 'img6')"
 style="width: 100%;"><span style="color: Black">In case of RTA </span></a>
 </td>
 </tr>
 <tr>
 <td colspan="2">
 <div id="InCaseOfRTADiv">
 <table class="content">
 <tr class="contentBack">
 <td class="contentField" width="201">
 Cause of Injury</td>
 <td width="201">
 <textarea id="txtinjuri" rows="4" style="width: 220px" runat="server" ></textarea></td>
 <td class="contentField" width="201">
 Date of Accident (dd/mm/yyyy)</td>
 <td width="201" >
 <input id="txtinjurydate" type="text" style="width: 133px" runat="server" maxlength="30" /></td>
 </tr>
 <tr class="contentField">
 <td >
 F.I.R/M.L.C/ Doc Certificate</td>
 <td >
 <asp:RadioButton ID="radfiry" runat="server" GroupName="DocCertificateYN" Text="Yes"
 ValidationGroup="fir" />
 <asp:RadioButton ID="radfirn" runat="server" GroupName="DocCertificateYN" Text="No"
 ValidationGroup="fir" 
 Checked="True" /></td>
 <td >
 
 </td>
 <td >
 </td>
 </tr>
 </table>
 </div>
 </td>
 </tr>
 </table>
 </asp:View>
 <asp:View ID="View3" runat="server">
 
<script language="javascript" type="text/javascript">

function date1()
{

//if(document.getElementById('txtToDate').Text)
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

var from =new Date(year1, month1, day1);
var to =new Date(year2, month2, day2);

var one_day=1000*60*60*24;

var datediff=Math.ceil((to.getTime()-from.getTime())/one_day);
datediff=datediff+1;
if(datediff<=0)
{
alert("To Date should be greater than or equal to From Date");

document.getElementById('<%=txtToDate.ClientID%>').value="";
}
else
{


}

}



}


</script>

<script language="javascript" type="text/javascript" src="../../../CalendarPopup.js"> 
</script>

<script language="javascript" type="text/javascript">
document.write(getCalendarStyles());
</script>

<script language="javascript" type="text/javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1"); 
</script> 

 <table style="text-align:left" class="content">
 <tr>
 <td colspan="4" class="gridheader" >
 Hospital Details</td>
 </tr>
 <tr class="contentBack" width="201">
 <td style="width: 159px;" class="contentField" >
 Admission Date<sup>*</sup></td>
 <td width="201" >
 <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="200"/>
 <a name=anchor1x onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img src="../../../images/calendar.jpg"/></a>
 <DIV id=testdiv1 style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></DIV> 
 
 
 <asp:RequiredFieldValidator ID="RFVFromDate" runat="server" ErrorMessage="Enter From Date"
 ControlToValidate="txtFromDate"></asp:RequiredFieldValidator>
 
 </td>
 <td class="contentField" width="201">
 Treating Doctor (Dr.)<sup>*</sup>
 </td>
 <td width="201">
 <asp:TextBox ID="txtdoctor" runat="server" Wrap="False" Width="190px" MaxLength="30"></asp:TextBox>
 <asp:RequiredFieldValidator ID="rfvdoctor" runat="server" ControlToValidate="txtdoctor"
 ErrorMessage="Please Enter Doctor Name" >Enter Doctor Name</asp:RequiredFieldValidator>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Discharge Date<sup>*</sup></td>
 <td >
 
 <input id="txtToDate" runat="server" style="width: 121px" type="text" onchange='date1()' enableviewstate="true" maxlength="200" />
 <a name=anchor2x onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img src="../../../images/calendar.jpg"/></a>
 
 <asp:RequiredFieldValidator ID="RFVToDate" runat="server" ErrorMessage="Enter To Date"
 ControlToValidate="txtToDate"></asp:RequiredFieldValidator>&nbsp;
 </td>
 <td class="contentField" >
 Doctor Registration No.</td>
 <td width="190">
 <asp:TextBox ID="Reg_No" runat="server" Wrap="False" Width="190px" MaxLength="20"></asp:TextBox></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Duration of Stay</td>
 <td >
 <input id="txtdurstay" runat="server" style="width: 190px" type="text" maxlength="50" /> 
 </td>
 <td class="contentField" >
 Doctor &nbsp;Phone No.
 </td>
 <td width="190">
 <asp:TextBox ID="txtdphone" runat="server" Width="190px" TabIndex="16" MaxLength="15"></asp:TextBox>
 </td>
 </tr>
 <tr><td class="contentField" >
 Room Type<sup>*</sup>
 </td>
 <td >
 
 <input id="TxtRoomType" runat="server" style="width: 190px" type="text" maxlength="20" />
 <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="TxtRoomType"
 CssClass="content" ErrorMessage="Enter Room Type" 
 >Enter Room Type</asp:RequiredFieldValidator></td>
 <td class="contentField" >
 Request Type<sup>*</sup></td>
 <td width="190">
 <asp:DropDownList CssClass="content" ID="ddlreqtype" runat="server" Width="190px"
 >
 <asp:ListItem Value="Submitted">Submitted</asp:ListItem>
 <asp:ListItem Value="Emergency">Emergency</asp:ListItem>
 </asp:DropDownList></td>
 </tr>
 <tr class="contentBack"><td style="width: 159px;" class="contentField" >
 Room Rent <sup>*</sup>
 </td>
 <td style="width: 210px;" >
 <input id="txtrent" runat="server" style="width: 190px" type="text" maxlength="20" size="20" />
 
 </td>
 <td class="contentField" >
 Doctor/Surgeon fees <sup>*</sup>
 </td>
 <td width="190">
 <asp:TextBox ID="txtdfee" runat="server" Wrap="False" Width="190px" MaxLength="50"></asp:TextBox>
 
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Package Rate</td>
 <td> <asp:UpdatePanel ID="UpdatePanel7" UpdateMode="Conditional" runat="server">
 <ContentTemplate> 
 <asp:DropDownList ID="DDLProcedure" runat="server" Width="160px" AutoPostBack="True" OnSelectedIndexChanged="DDLProcedure_SelectedIndexChanged">
 </asp:DropDownList><asp:DropDownList ID="DDLPackageRate" runat="server" Width="50px" ></asp:DropDownList>
 
 </ContentTemplate> 
 <Triggers> 
 </Triggers> 
 </asp:UpdatePanel>
 
 </td>

 
 <td class="contentField" >
 Implant Name</td>
 <td >
 <asp:TextBox ID="TxtImplant" runat="server" MaxLength="50" Width="190px" Wrap="False"></asp:TextBox></td>
 </tr>
 <tr class="contentBack">
 <td style="width: 159px;" class="contentField" >
 Medicine &amp; Consumables</td>
 <td style="width: 210px;" >
 <asp:TextBox ID="txtmedicine" runat="server" Width="190px" Wrap="False" MaxLength="50"></asp:TextBox></td>
 <td class="contentField" >
 Investigation Charges</td>
 <td width="190">
 <asp:TextBox ID="txticharge" runat="server" Width="190px" Wrap="False" MaxLength="50"></asp:TextBox>
 
 </td>
 </tr>
 <tr>
 <td style="width: 159px;" class="contentField" >
 Surgical Expenses</td>
 <td style="width: 210px;" >
 <asp:TextBox ID="txtexpen" runat="server" Width="190px" Wrap="False" MaxLength="50"></asp:TextBox>
 
 </td>
 <td class="contentField" >
 Other Charges</td>
 <td width="190">
 <asp:TextBox ID="OthersExpenseTB" runat="server" TabIndex="20" Width="190px" Wrap="False" MaxLength="50"></asp:TextBox></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Treatment Cost<sup>* </sup>
 </td>
 <td >
 <input id="numver" onkeyup="return validate(this)" runat="server" name="numver" maxlength="20"
 style="width: 190px;" enableviewstate="true" />
 <asp:RequiredFieldValidator ID="treatmentcostvalid" runat="server" ControlToValidate="numver"
 ErrorMessage="Please Enter Treatment Cost" ></asp:RequiredFieldValidator>&nbsp;
 <br />
 <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="numver"
 ErrorMessage="Enter Cost In Number" ValidationExpression="^((\d+(\.\d*)?)|((\d*\.)?\d+))$"
 Width="128px" >Enter Cost In Numbers</asp:RegularExpressionValidator>
 </td>
 <td class="contentField" >
 In Words (INR)</td>
 <td width="190">
 <asp:TextBox ID="rupeesinwordsTB" runat="server" Width="190px" MaxLength="100"></asp:TextBox></td>
 </tr>
 <tr>
 <td class="contentField" style=" width: 200px;">
 Case Sheet</td>
 <td colspan="3" style="width: 600px; ">
 <textarea id="txtcasesheet" style="width: 100%; " runat="server" rows="5"></textarea>
 </td>
 
 </tr>
 
 </table>
 <asp:ValidationSummary ID="vs1" runat="server" HeaderText="Please Enter Mandatory Fields"
 ShowMessageBox="True" ShowSummary="False" />
 </asp:View>
 <asp:View ID="View4" runat="server">
 <table style="text-align:left" width="800" >
 <tr>
 <td class="gridheader" >
 File Upload</td>
 </tr>
 <tr>
 <td>
 <table width="800" class="content" >
 <tr class="gridheader">
 <td width="24">
 S.No</td>
 <td align="center" width="505">
 Policy Information</td>
 <td width="275">
 Remarks</td>
 </tr>
 <tr>
 <td >
 1.</td>
 <td >
 <input id="File1" runat="server" enableviewstate="true" type="file" />
 
 <asp:Label ID="LBLFile1" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark1" runat="server" style=" width: 250px;" type="text" maxlength="150" /></td>
 </tr>
 <tr>
 <td >
 2.</td>
 <td >
 <input id="File2" runat="server" 
 type="file" />
 <asp:Label ID="LBLFile2" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark2" runat="server" style=" width: 250px;" type="text" maxlength="150" /></td>
 </tr>
 <tr>
 <td >
 3.</td>
 <td >
 <input id="File3" runat="server" 
 type="file" />
 <asp:Label ID="LBLFile3" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark3" runat="server" style=" width: 250px;" type="text" maxlength="150" /></td>
 </tr>
 <tr>
 <td >
 4.</td>
 <td >
 <input id="File4" runat="server" 
 type="file" />
 <asp:Label ID="LBLFile4" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark4" runat="server" style=" width: 250px;" type="text" maxlength="150" /></td>
 </tr>
 <tr>
 <td >
 5.</td>
 <td >
 <input id="File5" runat="server" 
 type="file" />
 <asp:Label ID="LBLFile5" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark5" runat="server" style=" width: 250px;" type="text" maxlength="150" /></td>
 </tr>
 
 <tr class="gridheader">
 <td >
 S.No</td>
 <td align="center" >
 Medical Information</td>
 <td >
 Remarks</td>
 </tr>
 <tr>
 <td >
 6.</td>
 <td >
 <input id="File6" runat="server" 
 type="file" />
 <asp:Label ID="LBLFile6" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark6" runat="server" style=" width: 250px;" type="text" maxlength="150" /></td>
 </tr>
 <tr>
 <td >
 7.</td>
 <td >
 <input id="File7" runat="server" 
 type="file" />
 <asp:Label ID="LBLFile7" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark7" runat="server" style=" width: 250px;" type="text" maxlength="150" /></td>
 </tr>
 <tr>
 <td >
 8.</td>
 <td >
 <input id="File8" runat="server" 
 type="file" />
 <asp:Label ID="LBLFile8" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark8" runat="server" style=" width: 250px;" type="text" maxlength="150" /></td>
 </tr>
 <tr>
 <td >
 9.</td>
 <td >
 <input id="File9" runat="server" 
 type="file" />
 <asp:Label ID="LBLFile9" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark9" runat="server" style=" width: 250px;" type="text" maxlength="150" /></td>
 </tr>
 <tr>
 <td >
 10.</td>
 <td >
 <input id="File10" runat="server" 
 type="file" />
 <asp:Label ID="LBLFile10" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark10" runat="server" style=" width: 250px;" type="text" maxlength="150" /></td>
 </tr>
 
 <tr class="gridheader" >
 <td >
 S.No</td>
 <td align="center" >
 Bill Information
 </td>
 <td >
 Remarks</td>
 </tr>
 <tr>
 <td >
 11.</td>
 <td >
 <input id="File11" runat="server" 
 type="file" />
 <asp:Label ID="LBLFile11" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark11" runat="server" style=" width: 250px;" type="text" maxlength="150" /></td>
 </tr>
 <tr>
 <td >
 12.</td>
 <td >
 <input id="File12" runat="server" 
 type="file" />
 <asp:Label ID="LBLFile12" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark12" runat="server" style=" width: 250px;" type="text" maxlength="150" /></td>
 </tr>
 <tr>
 <td >
 13.</td>
 <td >
 <input id="File13" runat="server" 
 type="file" />
 <asp:Label ID="LBLFile13" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark13" runat="server" style=" width: 250px;" type="text" maxlength="150" /></td>
 </tr>
 <tr>
 <td >
 14.</td>
 <td >
 <input id="File14" runat="server" 
 type="file" />
 <asp:Label ID="LBLFile14" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark14" runat="server" style=" width: 250px;" type="text" maxlength="150" /></td>
 </tr>
 <tr>
 <td >
 15.</td>
 <td >
 <input id="File15" runat="server" 
 type="file" />
 <asp:Label ID="LBLFile15" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark15" runat="server" style=" width: 250px;" type="text" maxlength="150" /></td>
 </tr>
 
 <tr class="gridheader" >
 <td >
 S.No</td>
 <td align="center" >
 Other Information</td>
 <td >
 Remarks</td>
 </tr>
 <tr>
 <td >
 16.</td>
 <td >
 <input id="File16" runat="server" type="file" />
 <asp:Label ID="LBLFile16" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark16" runat="server" type="text" maxlength="150" style="width: 250px" /></td>
 </tr>
 <tr>
 <td >
 17.</td>
 <td >
 <input id="File17" runat="server" type="file" />
 <asp:Label ID="LBLFile17" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark17" runat="server" type="text" maxlength="150" style="width: 250px" /></td>
 </tr>
 <tr>
 <td >
 18.</td>
 <td >
 <input id="File18" runat="server" type="file" />
 <asp:Label ID="LBLFile18" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark18" runat="server" type="text" maxlength="150" style="width: 250px" /></td>
 </tr>
 <tr>
 <td >
 19.</td>
 <td >
 <input id="File19" runat="server" type="file" />
 <asp:Label ID="LBLFile19" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark19" runat="server" type="text" maxlength="150" style="width: 250px" /></td>
 </tr>
 <tr>
 <td >
 20.</td>
 <td >
 <input id="File20" runat="server" type="file" />
 <asp:Label ID="LBLFile20" runat="server" CssClass="content" ></asp:Label></td>
 <td >
 <input id="txtremark20" runat="server" type="text" maxlength="150" style="width: 250px" /></td>
 </tr>
 </table>
 </td>
 </tr>
 <tr>
 <td>
 <asp:Button ID="BTNFileUpload" runat="server" OnClick="BTNFileUpload_Click" Text="Upload" />
 </td>
 </tr>
 <tr>
 <td class="contentbold" align="center">
 <asp:Label ID="LBLFileUPErr" runat="server" ForeColor="Red"></asp:Label><asp:Label ID="LblFileUpMsg" runat="server" CssClass="bluecontentBold"></asp:Label>
 </td>
 </tr>
 </table>
 </asp:View>
 <asp:View ID="View5" runat="server">
 <table style="text-align:left" class="content">
 <tr>
 <td>
 <table class="content">
 <tr>
 <td class="gridheader" colspan="4" >
 Patient Information
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" width="201">
 Patient Name</td>
 <td width="201" >
 <asp:Label ID="lblConfirmPName" runat="server" ></asp:Label></td>
 <td class="contentField" width="201">
 Age
 </td>
 <td style="width: 201px" >
 <asp:Label ID="lblConfirmAge" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Corporate</td>
 <td >
 <asp:Label ID="lblConfirmCorporate" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Sex</td>
 <td >
 <asp:Label ID="lblConfirmSex" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Employee Id</td>
 <td >
 <asp:Label ID="lblConfirmCID" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Employee Name</td>
 <td >
 <asp:Label ID="lblConfirmEmpName" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 TPA</td>
 <td >
 <asp:Label ID="lblConfirmTPA" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Relation</td>
 <td >
 <asp:Label ID="lblConfirmRelation" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Policy No</td>
 <td >
 <asp:Label ID="lblConfirmPolNo" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Patient TPA ID</td>
 <td >
 <asp:Label ID="lblConfirmTPAID" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Address</td>
 <td >
 <asp:Label ID="lblConfirmAddr" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Policy Type</td>
 <td >
 <asp:Label ID="lblConfirmPolType" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 E-Mail Id</td>
 <td >
 <asp:Label ID="lblConfirmMail" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Mobile No.</td>
 <td >
 <asp:Label ID="lblConfirmMobile" runat="server"></asp:Label></td>
 </tr>
 <tr><td class="contentField" >
 Patient IP No. </td>
 <td >
 <asp:Label ID="lblconfIpopno" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Ref No.</td>
 <td class="bluecontent">
 <asp:Label ID="lblConfirmPReqNo" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td 
 >
 TPA Zone</td>
 <td >
 <asp:Label ID="LBLconfirmTPAZone" runat="server" ></asp:Label>
 </td>
 <td class="contentField">Insurance Company 
 </td>
 <td ><asp:Label ID="LblInscompname" runat="server" ></asp:Label>
 </td>
 </tr>
 </table>
 </td>
 </tr>
 <tr>
 <td>
 <table style="text-align:left" class="content">
 <tr>
 <td class="gridheader" colspan="4" >
 Medical Information
 </td>
 </tr>
 <tr class="contentBack">
 <td style="width: 201px;" class="contentField" >
 Admission Ailment</td>
 <td width="601" colspan="3" >
 <asp:Label ID="lblConfirmAail" runat="server" ></asp:Label></td>
 
 </tr>
 <tr>
 <td class="contentField" >
 Duration Of Present Ailment</td>
 <td colspan="3" >
 <asp:Label ID="lblConfirmDurPAil" runat="server"></asp:Label></td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Earlier History Of Present Ailment</td>
 <td colspan="3" >
 <asp:Label ID="lblConfirmEHPail" runat="server"></asp:Label></td>
 
 </tr>
 <tr>
 <td class="contentField" >
 Relevent Clinical Findings</td>
 <td colspan="3" >
 <asp:Label ID="lblConfirmRCF" runat="server"></asp:Label></td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Whether present ailment is a 
 complication of any Chronic /
 
 Pre-Existing disease / Operation</td>
 <td colspan="3" >
 <asp:Label ID="lblConfirmCompPreDisease" runat="server"></asp:Label></td>
 
 </tr>
 <tr>
 <td style="width: 201px;" class="contentField" >
 B.P.</td>
 <td width="201">
 <asp:Label ID="lblConfirmBP" runat="server" ></asp:Label></td>
 <td class="contentField" style="width: 201px;" >
 P. A.</td>
 <td width="201">
 <asp:Label ID="lblConfirmPA" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 C.S.V.</td>
 <td >
 <asp:Label ID="lblConfirmCSV" runat="server"></asp:Label></td><td class="contentField" >
 R.S.</td>
 <td >
 <asp:Label ID="lblConfirmRS" runat="server" ></asp:Label></td>
 </tr>
 </table>
 </td>
 </tr>
 <tr>
 <td>
 <table class="content">
 <tr>
 <td class="gridheader" width="601">
 Provisional/ Diagnosis
 </td>
 <td class="gridheader" width="201" >
 ICD Code
 </td>
 </tr>
 <tr class="contentBack">
 <td >
 <asp:Label ID="lblConfirmProDiag1" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="lblConfirmICD1" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td >
 <asp:Label ID="lblConfirmProDiag2" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="lblConfirmICD2" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td >
 <asp:Label ID="lblConfirmProDiag3" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="lblConfirmICD3" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td >
 <asp:Label ID="lblConfirmProDiag4" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="lblConfirmICD4" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td >
 <asp:Label ID="lblConfirmProDiag5" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="lblConfirmICD5" runat="server" ></asp:Label></td>
 </tr>
 </table>
 </td>
 </tr>
 <tr>
 <td>
 <table class="content">
 <tr>
 <td class="gridheader" colspan="2" width="601">
 Proposed Line of Treatment
 </td>
 <td class="gridheader" width="201">
 CPT Code
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" width="201">
 Investigations</td>
 <td width="401" >
 <asp:Label ID="lblConfirmInvestigation" runat="server" 
 ></asp:Label></td>
 <td >
 <asp:Label ID="lblConfirmCPT1" runat="server" 
 ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Intensive Care</td>
 <td >
 <asp:Label ID="lblConfirmIntensive" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="lblConfirmCPT2" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Medical Management</td>
 <td >
 <asp:Label ID="lblConfirmMedical" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="lblConfirmCPT3" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Surgical Management</td>
 <td >
 <asp:Label ID="lblConfirmSurgical" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="lblConfirmCPT4" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Others</td>
 <td >
 <asp:Label ID="lblConfirmOthers1" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="lblConfirmCPT5" runat="server" ></asp:Label></td>
 </tr>
 </table>
 </td>
 </tr>
 <tr>
 <td>
 <br />
 <table class="content">
 <tr>
 <td class="gridheader" colspan="2" >
 Pre Existing Ailments
 </td>
 </tr>
 <tr class="contentBack">
 <td style="width: 201px;" class="contentField">
 Hypertension
 </td>
 <td style="width: 601px;" >
 <asp:Label ID="lblConfirmHyper" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Diabetes</td>
 <td >
 <asp:Label ID="lblConfirmDiabetes" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Heart Disease</td>
 <td >
 <asp:Label ID="lblConfirmHeartDisease" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField">
 COPD</td>
 <td >
 <asp:Label ID="lblConfirmCOPD" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Bronchatis Asthma
 </td>
 <td >
 <asp:Label ID="lblConfirmAsthma" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField">
 S.T.D</td>
 <td >
 <asp:Label ID="lblConfirmSTD" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Others</td>
 <td >
 <asp:Label ID="lblConfirmOthers" runat="server" ></asp:Label></td>
 </tr>
 </table>
 </td>
 </tr> 
 
 <tr class="gridheader">
 <td colspan="2" style="width: 100%;">
 <a href="javascript:;" onclick="showOrHide('ConfirmInCaseOfRTADiv', 'img8')">&nbsp;<font color="black">In Case of RTA</font></a>
 </td>
 </tr>
 
 <tr>
 <td colspan="2" >
 <div id="ConfirmInCaseOfRTADiv">
 <table style="width: 100%;" class="content">
 <tr class="contentBack">
 <td class="contentField" style=" width: 201px;">
 Cause Of Injury</td>
 <td width="201" >
 <asp:Label ID="LBLConfirmCauseOfInjury" runat="server"></asp:Label></td>
 <td class="contentField" width="201">
 Date Of Accident</td>
 <td width="201" >
 <asp:Label ID="LBLConfirmDateOfAccident" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td >
 <span class="contentField">F.I.R/M.L.C/ Doc Certificate</span></td>
 <td >
 <asp:Label ID="LBLConfirmFIR" runat="server"></asp:Label>
 </td>
 <td class="contentField" >
 Alcohol/Drugs Intoxication
 </td>
 <td >
 <asp:Label ID="LBLConfirmAlcoholDrug" runat="server"></asp:Label></td>
 </tr>
 </table>
 </div>
 </td>
 </tr>
 
 <tr>
 <td> 
 <table width="800" id="ConfirmMaternityTable" runat="server"> 
 <tr class="gridheader">
 <td style="width: 100%;">
 <a href="javascript:;" onclick="showOrHide('ConfirmMaternityDiv', 'img7')">&nbsp;<font color="black">Maternity Details </font></a>
 </td>
 </tr>
 <tr>
 <td>
 <div id="ConfirmMaternityDiv">
 <table class="content">
 <tr class="contentBack">
 <td class="contentField" width="201">
 G 
 </td>
 <td class="contentField" width="201" >
 P</td>
 <td class="contentField" width="201">
 L</td>
 <td class="contentField" width="201" >
 A</td>
 </tr>
 <tr>
 <td >
 <asp:Label ID="LBLMaternityG" runat="server"></asp:Label></td>
 <td >
 <asp:Label ID="LBLMaternityP" runat="server"></asp:Label></td>
 <td >
 <asp:Label ID="LBLMaternityL" runat="server"></asp:Label></td>
 <td >
 <asp:Label ID="LBLMaternityA" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 LMP</td>
 <td >
 <asp:Label ID="LBLMaternityLMP" runat="server"></asp:Label></td>
 <td class="contentField" >
 EDD</td>
 <td >
 <asp:Label ID="LBLMaternityEDD" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Expected</td>
 <td >
 <asp:Label ID="LBLMaternityExpected" runat="server"></asp:Label></td>
 <td >
 </td>
 <td >
 </td>
 </tr>
 </table>
 </div>
 </td>
 </tr> 
 
 </table> 
 </td>
 </tr> 
 
 <tr>
 <td>
 <table class="content">
 <tr>
 <td class="gridheader" colspan="4" >
 Hospital Information
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" width="201">
 Admission Date</td>
 <td width="201">
 <asp:Label ID="lblConfirmADate" runat="server" ></asp:Label></td>
 <td class="contentField" width="201">
 Treating Doctor</td>
 <td width="201">
 <asp:Label ID="lblConfirmDoctor" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Discharge Date</td>
 <td >
 <asp:Label ID="lblConfirmDDate" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Doctor Registration No.</td>
 <td >
 <asp:Label ID="lblConfirmRegistrationNo" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Duration of Stay</td>
 <td >
 <asp:Label ID="lblConfirmDurStay" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Doctor's Phone No</td>
 <td >
 <asp:Label ID="lblConfirmDPhone" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Room Type</td>
 <td >
 <asp:Label ID="lblConfirmRType" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Request Type</td>
 <td >
 <asp:Label CssClass="blueContentBold" ID="lblConfirmRequestType" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Room Rent</td>
 <td >
 <asp:Label ID="lblConfirmRRent" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Doctor/Surgeon fees</td>
 <td >
 <asp:Label ID="lblConfirmDFee" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Package Rate</td>
 <td class="bluecontentbold" >
 <asp:Label ID="lblPackageRate" runat="server" ></asp:Label>
 </td>
 <td class="contentField" >
 Implant Name</td>
 <td class="bluecontentbold" >
 <asp:Label ID="lblImplantName" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Medicine Consumables</td>
 <td >
 <asp:Label ID="lblConfirmMedicine" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Investigation Charges</td>
 <td >
 <asp:Label ID="lblConfirmICharge" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Surgical Expenses</td>
 <td >
 <asp:Label ID="lblConfirmSurgicalExpen" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Other Charges</td>
 <td >
 <asp:Label ID="lblConfirmOthersExpense" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Treatment Cost</td>
 <td >
 <asp:Label CssClass="blueContentBold" ID="lblConfirmTCost" runat="server" ></asp:Label></td><td class="contentField" >
 In Words</td>
 <td >
 <asp:Label CssClass="blueContentBold" ID="lblConfirmCInWords" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Case Sheet</td>
 <td colspan="3" >
 <asp:Label ID="lblConfirmCaseSheet" runat="server" BackColor="GhostWhite"></asp:Label></td>
 </tr>
 </table>
 
 </td>
 </tr>
 <tr>
 <td>
 
 <asp:GridView ID="GridViewShowUploadedFiles" runat="server" AutoGenerateColumns="False" Width="795px" HorizontalAlign="Left">
 <AlternatingRowStyle CssClass="oddrow" BorderStyle="None" HorizontalAlign="Left" BackColor="GhostWhite" />
 <RowStyle CssClass="oddrow" HorizontalAlign="Left" />
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="Uploaded Reports/Files" />
 <asp:BoundField DataField="remarks" HeaderText="Remarks" >
 <HeaderStyle Width="300px" />
 </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 
 
 </td>
 </tr>
 </table>
 </asp:View>
 </asp:MultiView>
</td>
</tr>
<tr>
<td>
 <asp:Button ID="btnBack" runat="server" Text="< Back " OnClick="btnBack_Click" CausesValidation="false" />
 <asp:Button ID="btnNext" runat="server" Text="Next >" OnClick="btnNext_Click" />
 <asp:Button ID="btnSend" runat="server" Text="Submit" OnClick="btnSend_Click" />
</td>
</tr>
</table>
 </form>
 
</body>
</html>
