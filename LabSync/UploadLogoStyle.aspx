<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UploadLogoStyle.aspx.cs" Inherits="LabSync_webfolder" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>hConnect: Manage Provider Logos </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <script language="javascript" type="text/javascript">
     function ValidateFiles() {
          
         if (document.getElementById("<%=LblEntityname.ClientID%>").innerHTML.length < 3) {
             alert("Please Select One Entity");
             return false;
         }

         var isselect = false;
         var control = new Array("<%=File1.ClientID%>", "<%=File2.ClientID%>", "<%=File3.ClientID%>");
         for (i = 0; i < 3; i++) {
             if (document.getElementById(control[i]).value.length > 3) {
                 isselect = true;
                 break;
             }
         }
         if (!isselect) {
             alert("Please Select atleast one File");
             return false;
         }

         
         
         var regexpr = /(.JPG|.JPEG|.PDF|.GIF|.jpeg|.jpg|.pdf|.gif)$/;

         var flag = true;
         // added by karthi 28/04/2014
         var upload_size = '<%=ViewState["upload_size"]%>';
         var upload_size_mb = Math.floor(upload_size / 1024);
         upload_size_mb = Math.floor(upload_size_mb / 1024);
         for (i = 0; i < 2; i++) {
             if ( document.getElementById(control[i])) {
                 if (  document.getElementById(control[i]).value.length > 3) {
                     if  ( document.getElementById(control[i]).value.search(regexpr) == -1) {
                         flag = false;
                         break;
                     }
                     // added by karthi 28/04/2014 
                     if (parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                         alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                         return false;
                         break;
                     }

                     var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                     if (parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
                         alert('The fileName ' + document.getElementById(control[i]).files[0].name + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload...');
                         return false;
                     }
                 }
                 
             }
         } 
         if (!flag) {
             alert("Only PDF,GIF,JPEG and JPG File Format is Allowed");
             return false;
         } 
         var regexpr1 = /(.css)$/;
         if (document.getElementById(control[2]).value.length > 3) {
             if (document.getElementById(control[2]).value.search(regexpr1) == -1) {
                 alert("Only css stylesheet File Format is Allowed");
                 return false;
             }
             if (parseInt(document.getElementById(control[2]).files[0].size) > upload_size) {
                 alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[2]).value + ' ');
                 return false;

             }
             var upload_filelength = '<%=ViewState["upload_filelength"]%>';
             if (parseInt(document.getElementById(control[2]).files[0].name.length) > upload_filelength) {
                 alert('The fileName ' + document.getElementById(control[2]).files[0].name + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload...');
                 return false; false;
             }
         }
         document.getElementById('<%=BTNUpdate.ClientID%>').style.display = 'none';
         setTimeout('ShowButton()', 10000);
     }
 
 function ShowButton() 
 {
 document.getElementById('<%=BTNUpdate.ClientID%>').style.display='';
 }
 </script>
 <script type="text/javascript">
    if (document.layers) {
        //Capture the MouseDown event.
        document.captureEvents(Event.MOUSEDOWN);

        //Disable the OnMouseDown event handler.
        document.onmousedown = function () {
            return false;
        };
    }
    else {
        //Disable the OnMouseUp event handler.
        document.onmouseup = function (e) {
            if (e != null && e.type == "mouseup") {
                //Check the Mouse Button which is clicked.
                if (e.which == 2 || e.which == 3) {
                    //If the Button is middle or right then disable.
                    return false;
                }
            }
        };
    }

    //Disable the Context Menu event.
    document.oncontextmenu = function () {
        return false;
    };
</script>	
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td  class="headerContent">
 Update/Upload Image Logos and Style of Entities
 </td>
 </tr>
 <tr>
 <td > 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <table style="width:100%;" id="TB_Logo" runat="server"> 
 <tr>
 <td style="width:25%" class="contentbold">
 Entity Name</td>
 <td style="width:75%" >
 <asp:Label ID="LblEntityname" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Entity Image Logo (jpg, png, gif)</td>
 <td >
 <asp:Label ID="TxtLogoLoc" runat="server" Width="250px"  ></asp:Label>
 <asp:FileUpload ID="File1" runat="server" />
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Entity Style Sheet (.CSS)</td>
 <td >
 <asp:Label ID="TxtStyleSheet" runat="server" Width="250px"  ></asp:Label>
 <asp:FileUpload ID="File3" runat="server" />
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Entity InnerBan Image </td>
 <td >
 <asp:Label ID="TxtInnerBan" runat="server" Width="250px"  ></asp:Label>
 <asp:FileUpload ID="File2" runat="server" />
 </td>
 </tr>
 <tr>
 <td colspan="2"> 
 <asp:Button ID="BTNUpdate" runat="server" Text="Upload" CssClass="formbutton" OnClientClick="return ValidateFiles();" OnClick="BTNUpdate_Click"/>
 </td>
 </tr>
 </table> 
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GridAdWords" /> 
 <asp:PostBackTrigger ControlID="BTNUpdate" />
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 
 </tr>
 
 
 <tr>
 <td > 
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridAdWords" runat="server" Width="100%" AllowPaging="true" PageSize="10" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" 
 CaptionAlign="Left" DataKeyNames="entitycode,entitytype" OnSelectedIndexChanged="GridAdWords_SelectedIndexChanged">
 <Columns>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name" SortExpression="ENTITYNAME" />
 <asp:BoundField DataField="LOGO" HeaderText="Entity Image Logo" SortExpression="LOGO" />
 <asp:BoundField DataField="STYLESHEET" HeaderText="Entity Style Sheet" SortExpression="STYLESHEET" />
 <asp:BoundField DataField="INNERBAN" HeaderText="Entity InnerBan Image" SortExpression="INNERBAN" />
 <asp:CommandField ShowSelectButton="True" SelectText="Update"  />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:PostBackTrigger ControlID="BTNUpdate" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 </table>
 
 </form>
</body>
</html>
