<%@ OutputCache  VaryByParam="*" Duration="105"  %>
<%@Page Language="C#" MasterPageFile="~/PPN/MasterPages/Hospital/HS_H_Manager.master" AutoEventWireup="true" CodeFile="HS_H_ManagerInbox.aspx.cs" Inherits="PPN_MasterPages_Hospital_Default" Title="" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<table  width="800" cellpadding="5" cellspacing="5" id="Table2" >
  
        <tr >
            <td  valign="bottom">
                <table cellpadding="0" cellspacing="0" id="Table3"  border="0">
                    <tr>
                        <td align="right" >
                            <img alt="" src="../../../images/ltarc.gif" style="border: 0" /></td>
                        <td align="center" style="background-color: #6586b5; width: 300px ">
                            <a href="javascript:popup_window=window.open('../../Hospital/UI/HospitalPreauthInbox.aspx','popup_window','width=1100,height=700,scrollbars=yes,resizable=yes,toolbar=yes,menubar=yes,location=yes');popup_window.focus()" class="bold" title="Click For More Information" onmouseover="this.className='tabactive';"
                                onmouseout="this.className='bold';">Health Insurance Claims WorkFlow</a></td>
                        <td align="left"  >
                            <img alt="" src="../../../images/rtarc.gif" /></td>
                    </tr>
                </table>
            </td>
          
            <td  valign="bottom">
                <table cellpadding="0" cellspacing="0" id="Table4" >
                    <tr>
                        <td align="right"  >
                            <img alt="" src="../../../images/ltarc.gif"  /></td>
                        <td align="center" style="background-color: #6586b5; width: 300px ">
                            <a href="javascript:popup_window1=window.open('../../Hospital/UI/DCInbox.aspx','popup_window1','width=1100,height=700,scrollbars=yes,resizable=yes,toolbar=yes,menubar=yes,location=yes');popup_window1.focus()" class="bold" title="Click For More Information" onmouseover="this.className='tabactive';"
                                onmouseout="this.className='bold';">Pre-Policy Medical Data Exchange</a></td>
                        <td align="left"  >
                            <img alt="" src="../../../images/rtarc.gif" /></td>
                    </tr>
                </table>
            </td>
            </tr>
            <tr>
            <td  valign="bottom">
                <table cellpadding="0" cellspacing="0" id="Table5" >
                    <tr>
                        <td align="right">
                            <img alt="" src="../../../images/ltarc.gif" /></td>
                        <td align="center" style="background-color: #6586b5; width: 300px  ">
                            <a href="javascript:popup_window2=window.open('../../Hospital/UI/DCInbox.aspx','popup_window2','width=1100,height=700,scrollbars=yes,resizable=yes,toolbar=yes,menubar=yes,location=yes');popup_window2.focus()" class="bold" title="Click For More Information" onmouseover="this.className='tabactive';"
                                onmouseout="this.className='bold';">Pre-Employment Health CheckUp WorkFlow</a></td>
                        <td align="left">
                            <img alt="" src="../../../images/rtarc.gif" /></td>
                    </tr>
                </table>
            </td>
          
            <td  valign="bottom">
                <table cellpadding="0" cellspacing="0" id="Table1" >
                    <tr>
                        <td align="right">
                            <img alt="" src="../../../images/ltarc.gif" /></td>
                        <td align="center" style="background-color: #6586b5; width: 300px ">
                            <a href="javascript:popup_window3=window.open('../../../hComm/HISInbox.aspx','popup_window3','width=1100,height=700,scrollbars=yes,resizable=yes,toolbar=yes,menubar=yes,location=yes');popup_window3.focus()" class="bold" title="Click For More Information" onmouseover="this.className='tabactive';"
                                onmouseout="this.className='bold';">hComm: Healthcare Communication Platform</a></td>
                        <td align="left">
                            <img alt="" src="../../../images/rtarc.gif" /></td>
                    </tr>
                </table>
            </td>                                                  
        </tr>
     
   
</table>
</asp:Content>
