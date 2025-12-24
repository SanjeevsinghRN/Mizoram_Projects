<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TaxationMaster.aspx.cs" Inherits="LabSync_TaxationMaster" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server"><title> Applicant Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" /> 
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>
<script type="text/javascript" language="javascript" id="jscal1x">
    var cal1x = new CalendarPopup("testdiv1");
    var cal2x = new CalendarPopup("testdiv2");
    cal2x.showNavigationDropdowns();
 </script>
  <script language="javascript" type="text/javascript">
      function ValidateFields() {
          if (document.getElementById('<%=DdlCountry.ClientID %>').value == "Select") {
              alert("Please Select Country");
              document.getElementById('<%=DdlCountry.ClientID %>').focus();
              return false;
          }
          var dt = document.getElementById('<%=txtFromDate.ClientID %>');
          var dt1 = document.getElementById('<%=txtToDate.ClientID %>');
          if (dt.value.length < 10 || dt1.value.length < 10) {
              alert("Please Enter Financial Year");
              dt.focus();
              dt.value = "";
              dt1.value = "";
              return false;
          }

          if (document.getElementById('<%=Txt4.ClientID %>').value.length < 1) {
              alert("Please Enter Income Slab for Taxation: Male");
              document.getElementById('<%=Txt4.ClientID %>').focus();
              return false;
          }
          else if (document.getElementById('<%=Txt5.ClientID %>').value.length < 1) {
              alert("Please Enter Income Slab for Taxation: Male");
              document.getElementById('<%=Txt5.ClientID %>').focus();
              return false;
          }

          if (document.getElementById('<%=Txt22.ClientID %>').value.length < 1) {
              alert("Please Enter Income Slab for Taxation: Female");
              document.getElementById('<%=Txt22.ClientID %>').focus();
              return false;
          }
          else if (document.getElementById('<%=Txt23.ClientID %>').value.length < 1) {
              alert("Please Enter Income Slab for Taxation: Female");
              document.getElementById('<%=Txt23.ClientID %>').focus();
              return false;
          }
          if (document.getElementById('<%=TxtAge.ClientID %>').value.length < 1) {
              alert("Please Enter Age");
              document.getElementById('<%=TxtAge.ClientID %>').focus();
              return false;
          }

          if (document.getElementById('<%=Txt40.ClientID %>').value.length < 1) {
              alert("Please Enter Income Slab for Taxation: Senior Citizen");
              document.getElementById('<%=Txt40.ClientID %>').focus();
              return false;
          }
          else if (document.getElementById('<%=Txt41.ClientID %>').value.length < 1) {
              alert("Please Enter Income Slab for Taxation: Senior Citizen");
              document.getElementById('<%=Txt41.ClientID %>').focus();
              return false;
          }

          if (document.getElementById('<%=GVTaxation.ClientID %>')) {
              var gridViewCtl = document.getElementById('<%=GVTaxation.ClientID %>');
              var rowcnt = gridViewCtl.rows.length;
              var country = document.getElementById('<%=DdlCountry.ClientID %>').value;
              var gvcountry;
              var rowindex = document.getElementById('<%=HidRowindex.ClientID %>').value;


              var finyaer1 = dt.value;
              var finyaer2 = dt1.value;
              var gvfinyear;

              for (var i = 1; i < rowcnt; i++) {
                  if (i != rowindex) {
                      gvcountry = gridViewCtl.rows[i].cells[0].innerHTML;
                      if (country == gvcountry) {
                          gvfinyear = gridViewCtl.rows[i].cells[1].innerHTML;
                          if (gvfinyear.substring(6, 10) == finyaer1.substring(6, 10)) {
                              alert("Tax Information is already Created for " + country + " for the Financial Year  " + gvfinyear.substring(6, 10) + " - " + gvfinyear.substring(17, 21));
                              return false;
                          }
                      }
                  }
              }
          }

          if (document.getElementById('<%=Txt3.ClientID %>').value.length > 0) {
              if (parseInt(document.getElementById('<%=Txt3.ClientID %>').value, 10) < parseInt(document.getElementById('<%=Txt5.ClientID %>').value, 10)) {
                  alert("Higher Income Slab should be greater than Income Slab");
                  document.getElementById('<%=Txt3.ClientID %>').focus();
                  return false;

              }
          }

          var control = new Array("<%=Txt4.ClientID %>", "<%=Txt5.ClientID %>", "<%=Txt7.ClientID %>", "<%=Txt8.ClientID %>", "<%=Txt10.ClientID %>", "<%=Txt11.ClientID %>", "<%=Txt13.ClientID %>", "<%=Txt14.ClientID %>", "<%=Txt16.ClientID %>", "<%=Txt17.ClientID %>", "<%=Txt19.ClientID %>", "<%=Txt20.ClientID %>", "<%=Txt22.ClientID %>", "<%=Txt23.ClientID %>", "<%=Txt25.ClientID %>", "<%=Txt26.ClientID %>", "<%=Txt28.ClientID %>", "<%=Txt29.ClientID %>", "<%=Txt31.ClientID %>", "<%=Txt32.ClientID %>", "<%=Txt34.ClientID %>", "<%=Txt35.ClientID %>", "<%=Txt37.ClientID %>", "<%=Txt38.ClientID %>", "<%=Txt40.ClientID %>", "<%=Txt41.ClientID %>", "<%=Txt43.ClientID %>", "<%=Txt44.ClientID %>", "<%=Txt46.ClientID %>", "<%=Txt47.ClientID %>", "<%=Txt49.ClientID %>", "<%=Txt50.ClientID %>", "<%=Txt52.ClientID %>", "<%=Txt53.ClientID %>", "<%=Txt55.ClientID %>", "<%=Txt56.ClientID %>");
          for (var i = 0; i < control.length; i = i + 2) {
              if ((document.getElementById(control[i]).value.length > 0) && (document.getElementById(control[i + 1]).value.length > 0)) {
                  if (parseInt(document.getElementById(control[i]).value, 10) > parseInt(document.getElementById(control[i + 1]).value, 10)) {
                      alert("Income slab Upper Bound value should be greater than Lower bound");
                      document.getElementById(control[i + 1]).focus();
                      return false;
                  }
              }

              if (i >= 0 && i < 10) {
                  if (document.getElementById(control[i + 1]).value.length > 0 && document.getElementById(control[i + 2]).value.length > 0) {
                      if ((parseInt(document.getElementById(control[i + 1]).value, 10) + 1) != parseInt(document.getElementById(control[i + 2]).value, 10)) {
                          alert("Income slab Value should be upper Neighbourhood of Prevoius slab");
                          document.getElementById(control[i + 2]).focus();
                          return false;
                      }
                  }
              }
              else if (i >= 12 && i < 22) {
                  if (document.getElementById(control[i + 1]).value.length > 0 && document.getElementById(control[i + 2]).value.length > 0) {
                      if ((parseInt(document.getElementById(control[i + 1]).value, 10) + 1) != parseInt(document.getElementById(control[i + 2]).value, 10)) {
                          alert("Income slab Value should be upper Neighbourhood of Prevoius slab");
                          document.getElementById(control[i + 2]).focus();
                          return false;
                      }
                  }

              }
              else if (i >= 24 && i < 34) {
                  if (document.getElementById(control[i + 1]).value.length > 0 && document.getElementById(control[i + 2]).value.length > 0) {
                      if ((parseInt(document.getElementById(control[i + 1]).value, 10) + 1) != parseInt(document.getElementById(control[i + 2]).value, 10)) {
                          alert("Income slab Value should be upper Neighbourhood of Prevoius slab");
                          document.getElementById(control[i + 2]).focus();
                          return false;
                      }
                  }

              }
          }
          var IsValid = true;
          if (IsValid && document.getElementById('<%=Txt58.ClientID%>').value.length > 0) {
              IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txt58.ClientID%>").value, "Tax Section 1");
          }
          if (IsValid && document.getElementById('<%=Txt61.ClientID%>').value.length > 0) {
              IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txt61.ClientID%>").value, "Tax Section 2");
          }
          if (IsValid && document.getElementById('<%=Txt64.ClientID%>').value.length > 0) {
              IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txt64.ClientID%>").value, "Tax Section 3");
          }
          if (IsValid && document.getElementById('<%=Txt67.ClientID%>').value.length > 0) {
              IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txt67.ClientID%>").value, "Tax Section 4");
          }
          if (IsValid && document.getElementById('<%=Txt70.ClientID%>').value.length > 0) {
              IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txt70.ClientID%>").value, "Tax Section 5");
          }
          if (IsValid && document.getElementById('<%=Txt60.ClientID%>').value.length > 0) {
              IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txt60.ClientID%>").value, "Description 1");
          }
          if (IsValid && document.getElementById('<%=Txt63.ClientID%>').value.length > 0) {
              IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txt63.ClientID%>").value, "Description 2");
          }
          if (IsValid && document.getElementById('<%=Txt66.ClientID%>').value.length > 0) {
              IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txt66.ClientID%>").value, "Description 3");
          }
          if (IsValid && document.getElementById('<%=Txt69.ClientID%>').value.length > 0) {
              IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txt69.ClientID%>").value, "Description 4");
          }
          if (IsValid && document.getElementById('<%=Txt72.ClientID%>').value.length > 0) {
              IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txt72.ClientID%>").value, "Description 5");
          }
          if (!IsValid) {
              return false;
          } 
          if (!validateInput('BtnSave', 'OnClick')) {
              return false;
          }


          if (dt.value.length > 0) {
              if (isDate1(dt.value) == false) {
                  dt.focus();
                  return false;
              }
              if (isDate1(dt1.value) == false) {
                  dt1.focus();
                  return false;
              }
              if (!date1()) {
                  return false;
              }
              else {
                  return true;
              }
          }
          else {
              return true;
          }
      }
  
  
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
            if(!maxdate())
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
function maxdate()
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

     if(daysDifference < parseInt(365,10) ||daysDifference > parseInt(366,10))
     {
     alert("Difference between From Date and To Date should be 1 Year ");
     document.getElementById('<%=txtToDate.ClientID%>').value="";
     return false;
     }
     else
     {
     return true;
     }
}
}

function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=100; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
 
 function FloatValidate(eventRef)
{
if(DigitValidate(eventRef)==false)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
if(keyCode == 46)
{ return true; }
else
{ return false; }
}
else
{ return true; }
}
</script>

<script language="javascript" type="text/javascript">
function validateInput(txtbx,eventname)
{
    var Tx58=document.getElementById('<%=Txt58.ClientID %>').value;
    var Tx59=document.getElementById('<%=Txt59.ClientID %>').value;
    var Tx60=document.getElementById('<%=Txt60.ClientID %>').value;
    var Tx61=document.getElementById('<%=Txt61.ClientID %>').value;
    var Tx62=document.getElementById('<%=Txt62.ClientID %>').value;
    var Tx63=document.getElementById('<%=Txt63.ClientID %>').value;
    var Tx64=document.getElementById('<%=Txt64.ClientID %>').value;
    var Tx65=document.getElementById('<%=Txt65.ClientID %>').value;
    var Tx66=document.getElementById('<%=Txt66.ClientID %>').value;
    var Tx67=document.getElementById('<%=Txt67.ClientID %>').value;
    var Tx68=document.getElementById('<%=Txt68.ClientID %>').value;
    var Tx69=document.getElementById('<%=Txt69.ClientID %>').value;
    var Tx70=document.getElementById('<%=Txt70.ClientID %>').value;
    var Tx71=document.getElementById('<%=Txt71.ClientID %>').value;
    var Tx72=document.getElementById('<%=Txt72.ClientID %>').value;
    var str="<";
    var str1="/>";
    var str2="--";
    var str3=";";
    if((Tx58.indexOf(str)>=0)||(Tx58.indexOf(str1)>=0)||(Tx58.indexOf(str2)>=0)||(Tx58.indexOf(str3)>=0))
   {
        alert("Please Enter valid Tax Input");
        document.getElementById('<%=Txt58.ClientID %>').value="";
         document.getElementById('<%=Txt58.ClientID %>').focus();
        return false;
   }
     if((Tx59.indexOf(str)>=0)||(Tx59.indexOf(str1)>=0)||(Tx59.indexOf(str2)>=0)||(Tx59.indexOf(str3)>=0))
   {
        alert("Please Enter valid Deduction Limit Input");
        document.getElementById('<%=Txt59.ClientID %>').value="";
         document.getElementById('<%=Txt59.ClientID %>').focus();
        return false;
   }
   
     if((Tx60.indexOf(str)>=0)||(Tx60.indexOf(str1)>=0)||(Tx60.indexOf(str2)>=0)||(Tx60.indexOf(str3)>=0))
   {
        alert("Please Enter valid Description Input");
        document.getElementById('<%=Txt60.ClientID %>').value="";
         document.getElementById('<%=Txt60.ClientID %>').focus();
        return false;
   }
      
     if((Tx61.indexOf(str)>=0)||(Tx61.indexOf(str1)>=0)||(Tx61.indexOf(str2)>=0)||(Tx61.indexOf(str3)>=0))
   {
        alert("Please Enter valid Tax Input");
        document.getElementById('<%=Txt61.ClientID %>').value="";
         document.getElementById('<%=Txt61.ClientID %>').focus();
        return false;
   }    
       if((Tx62.indexOf(str)>=0)||(Tx62.indexOf(str1)>=0)||(Tx62.indexOf(str2)>=0)||(Tx62.indexOf(str3)>=0))
   {
        alert("Please Enter valid Deduction Limit Input");
        document.getElementById('<%=Txt62.ClientID %>').value="";
         document.getElementById('<%=Txt62.ClientID %>').focus();
        return false;
   }
   
       if((Tx63.indexOf(str)>=0)||(Tx63.indexOf(str1)>=0)||(Tx63.indexOf(str2)>=0)||(Tx63.indexOf(str3)>=0))
   {
        alert("Please Enter valid Description Input");
        document.getElementById('<%=Txt63.ClientID %>').value="";
         document.getElementById('<%=Txt63.ClientID %>').focus();
        return false;
   }
   
       if((Tx64.indexOf(str)>=0)||(Tx64.indexOf(str1)>=0)||(Tx64.indexOf(str2)>=0)||(Tx64.indexOf(str3)>=0))
   {
        alert("Please Enter valid Tax Input");
        document.getElementById('<%=Txt64.ClientID %>').value="";
         document.getElementById('<%=Txt64.ClientID %>').focus();
        return false;
   }
   
       if((Tx65.indexOf(str)>=0)||(Tx65.indexOf(str1)>=0)||(Tx65.indexOf(str2)>=0)||(Tx65.indexOf(str3)>=0))
   {
        alert("Please Enter valid Deduction Limit Input");
        document.getElementById('<%=Txt65.ClientID %>').value="";
         document.getElementById('<%=Txt65.ClientID %>').focus();
        return false;
   }
         if((Tx66.indexOf(str)>=0)||(Tx66.indexOf(str1)>=0)||(Tx66.indexOf(str2)>=0)||(Tx66.indexOf(str3)>=0))
   {
        alert("Please Enter valid Description Input");
        document.getElementById('<%=Txt66.ClientID %>').value="";
         document.getElementById('<%=Txt66.ClientID %>').focus();
        return false;
   }
   
         if((Tx67.indexOf(str)>=0)||(Tx67.indexOf(str1)>=0)||(Tx67.indexOf(str2)>=0)||(Tx67.indexOf(str3)>=0))
   {
        alert("Please Enter valid Tax Input");
        document.getElementById('<%=Txt67.ClientID %>').value="";
         document.getElementById('<%=Txt67.ClientID %>').focus();
        return false;
   }
   
         if((Tx68.indexOf(str)>=0)||(Tx68.indexOf(str1)>=0)||(Tx68.indexOf(str2)>=0)||(Tx68.indexOf(str3)>=0))
   {
        alert("Please Enter valid Deduction Limit Input");
        document.getElementById('<%=Txt68.ClientID %>').value="";
         document.getElementById('<%=Txt68.ClientID %>').focus();
        return false;
   }
   
         if((Tx69.indexOf(str)>=0)||(Tx69.indexOf(str1)>=0)||(Tx69.indexOf(str2)>=0)||(Tx69.indexOf(str3)>=0))
   {
        alert("Please Enter valid Description Input");
        document.getElementById('<%=Txt69.ClientID %>').value="";
         document.getElementById('<%=Txt69.ClientID %>').focus();
        return false;
   }
   
         if((Tx70.indexOf(str)>=0)||(Tx70.indexOf(str1)>=0)||(Tx70.indexOf(str2)>=0)||(Tx70.indexOf(str3)>=0))
   {
        alert("Please Enter valid Tax Input");
        document.getElementById('<%=Txt70.ClientID %>').value="";
         document.getElementById('<%=Txt70.ClientID %>').focus();
        return false;
   }
   
         if((Tx71.indexOf(str)>=0)||(Tx71.indexOf(str1)>=0)||(Tx71.indexOf(str2)>=0)||(Tx71.indexOf(str3)>=0))
   {
        alert("Please Enter valid Deduction Limit Input");
        document.getElementById('<%=Txt71.ClientID %>').value="";
         document.getElementById('<%=Txt71.ClientID %>').focus();
        return false;
   }
   
         if((Tx72.indexOf(str)>=0)||(Tx72.indexOf(str1)>=0)||(Tx72.indexOf(str2)>=0)||(Tx72.indexOf(str3)>=0))
   {
        alert("Please Enter valid Description Input");
        document.getElementById('<%=Txt72.ClientID %>').value="";
         document.getElementById('<%=Txt72.ClientID %>').focus();
        return false;
   }
    return true;
 }

 </script>



</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%; text-align:center" class="headerContent">
  Taxation Master Information</div>
<asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<table class="content" style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr >
 <td class="contentField" style="width:25%">Country<sup>*</sup></td>
 <td style="width:25%"> <asp:DropDownList ID="DdlCountry" runat="server" CssClass="content" >
 </asp:DropDownList>
 </td>
 <td class="contentField" style="width:24%"> Financial Year <sup>*</sup></td>
 <td style="width:26%">  
  <input id="txtFromDate" runat="server" style="width:90px" type="text" readonly="readonly" enableviewstate="true" maxlength="10" /><a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv2" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div>  &nbsp;- &nbsp; 
 <input id="txtToDate" runat="server" style="width:90px" type="text" readonly="readonly" enableviewstate="true" maxlength="10"/><a id="anchor2x" onclick="cal2x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>  
 </td>
 </tr>
 <tr>
 <td class="contentField"> Education Cess
 </td>
 <td><asp:TextBox ID="Txt1" runat="server" MaxLength="4"></asp:TextBox>%</td>
 <td class="contentField">Other Common Cess
 </td>
 <td > <asp:TextBox ID="TxtOthercess" runat="server" MaxLength="4" ></asp:TextBox>%
 </td>
 </tr>
 <tr>
 <td class="contentField"> Higher Income Surcharge
 </td>
 <td><asp:TextBox ID="Txt2" runat="server" MaxLength="4" ></asp:TextBox>%</td>
 <td class="contentField">Higher Income Slab </td>
 <td > <asp:TextBox ID="Txt3" runat="server" MaxLength="12" ></asp:TextBox>
 </td>
 </tr>
 <tr class="headerContent2"><td colspan="4">Taxation: Male<sup>*</sup></td></tr>
 <tr class="headerContent2">
 <td colspan="2"> Income Slab 
 </td><td colspan="2"> Tax Rate (%)
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt4" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt5" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt6" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt7" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt8" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt9" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt10" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt11" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt12" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt13" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt14" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt15" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt16" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt17" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt18" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt19" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt20" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt21" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr class="headerContent2"><td colspan="4">Taxation: Female<sup>*</sup></td></tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt22" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt23" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt24" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt25" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt26" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt27" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt28" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt29" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt30" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt31" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt32" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt33" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt34" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt35" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt36" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt37" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt38" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt39" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr class="headerContent2"><td colspan="4">Taxation: Senior Citizen: Age &gt; <asp:TextBox ID="TxtAge" runat="server" MaxLength="3" Width="30px"></asp:TextBox> Years<sup>*</sup>
 </td></tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt40" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt41" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt42" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt43" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt44" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt45" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt46" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt47" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt48" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt49" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt50" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt51" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt52" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt53" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt54" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> <asp:TextBox ID="Txt55" runat="server" MaxLength="12" ></asp:TextBox> - 
 <asp:TextBox ID="Txt56" runat="server" MaxLength="12" ></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt57" runat="server" MaxLength="4" ></asp:TextBox>
 </td>
 </tr>
<tr class="headerContent2"><td colspan="4">Taxation: Deduction</td></tr>
<tr class="headerContent2">
 <td> Tax Section
 </td>
 <td > Deduction Limit
 </td>
 <td colspan="2"> Description
 </td>
 </tr>

<tr>
 <td > <asp:TextBox ID="Txt58" runat="server" MaxLength="100" Width="98%" onblur="return chkSpecialChars('Txt58');"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="Txt59" runat="server" MaxLength="12" onblur="return chkSpecialChars('Txt59');"></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt60" runat="server" MaxLength="500"  TextMode="MultiLine" Width="98%" ></asp:TextBox>
 </td>
 </tr>
<tr>
 <td > <asp:TextBox ID="Txt61" runat="server" MaxLength="100" Width="98%" onblur="return chkSpecialChars('Txt61');"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="Txt62" runat="server" MaxLength="12" onblur="return chkSpecialChars('Txt62');"></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt63" runat="server" MaxLength="500"  TextMode="MultiLine" Width="98%" ></asp:TextBox>
 </td>
 </tr>
<tr>
 <td > <asp:TextBox ID="Txt64" runat="server" MaxLength="100" Width="98%" onblur="return chkSpecialChars('Txt64');"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="Txt65" runat="server" MaxLength="12" onblur="return chkSpecialChars('Txt65');"></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt66" runat="server" MaxLength="500"  TextMode="MultiLine" Width="98%" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td> <asp:TextBox ID="Txt67" runat="server" MaxLength="100" Width="98%" onblur="return chkSpecialChars('Txt67');"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="Txt68" runat="server" MaxLength="12" onblur="return chkSpecialChars('Txt68');"></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt69" runat="server" MaxLength="500"  TextMode="MultiLine" Width="98%" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td> <asp:TextBox ID="Txt70" runat="server" MaxLength="100" Width="98%" onblur="return chkSpecialChars('Txt70');"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="Txt71" runat="server" MaxLength="12" onblur="return chkSpecialChars('Txt71');"></asp:TextBox>
 </td><td colspan="2"> 
 <asp:TextBox ID="Txt72" runat="server" MaxLength="500"  TextMode="MultiLine" Width="98%" ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="4"> 
 <asp:Button ID="BtnSave" runat="server" Text="Save" CssClass="formbutton"  Width="110px" OnClientClick="return ValidateFields();" OnClick="BtnSave_Click" /> 
  <input type="hidden" id="HidRowindex" runat="server" value="0" />
 <br /> 
 <asp:Label ID="Lblmsg" CssClass="bluecontentbold" runat="server"></asp:Label>
 <asp:GridView CssClass="content" ID="GVTaxation" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left"
 AllowPaging="false" OnSelectedIndexChanged="GVTaxation_SelectedIndexChanged" >
 <Columns>
 <asp:BoundField DataField="Country" HeaderText="Country" />
 <asp:BoundField DataField="FIN_YEAR" HeaderText="Financial Year" />
 <asp:TemplateField >
 <HeaderTemplate >Taxation:Male</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("TAXMALE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
   <asp:TemplateField >
 <HeaderTemplate >Female</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab2" Text='<%# Eval("TAXFEMALE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField> 
  <asp:TemplateField >
 <HeaderTemplate >Senior Citizen</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab3" Text='<%# Eval("TAXSENIOR") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 
 <asp:BoundField DataField="EDU_CESS"  HeaderText="Education Cess" />
 <asp:BoundField DataField="SURCHARGE"  HeaderText="Surcharge" />
  <asp:BoundField DataField="DEDLIMIT1"  HeaderText="Taxation:Deduction" />
 <asp:CommandField ShowSelectButton="True"  SelectText="Update" />
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 
 </td>
 </tr>
 </table>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnSave" /> 
  <asp:asyncPostBackTrigger ControlID="GVTaxation" />
 </Triggers>
 </asp:UpdatePanel> 
 
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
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
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 
 <br />
 <br />
 
  </form>
</body>
</html>
