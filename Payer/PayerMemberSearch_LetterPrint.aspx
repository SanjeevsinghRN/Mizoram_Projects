<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerMemberSearch_LetterPrint.aspx.cs" Inherits="Payer_PayerMemberSearch_LetterPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Beneficiary Letter</title>
    <link rel="stylesheet" href="../stylesync.css" type="text/css" id="hConStyle" />
    <style type="text/css">
        .OuterBorderCSS {
            border-color: black;
            background: #D76243;
            border-style: solid;
            -webkit-print-color-adjust: exact;
        }

        .LogoCSS {
            height: 55px;
            /*position: fixed;
            bottom: 258px;
            right: 1150px;
            left: 145px;
            top: 13px;*/
        }

        .PhotoCSS {
            height: 62px;
            width: 70px;
            bottom: 172px;
            right: 1060px;
            left: 250px;
            top: 150px;
        }

        .TrCSS {
            border-top: thin solid;
            border-top-color: white;
            border-top-width: 2px;
            border-bottom: thin solid;
            border-top-color: white;
            border-bottom-width: 2px;
        }

        table, th, td {
            border: 0px solid black;
            border-collapse: collapse;
            border-color: white;
        }

        .divCSS {
            border-style: solid;
            border-width: 1px 0px 1px 0px;
            border-collapse: collapse;
            border-color: white;
            width: 100%;
            height: 60px;
            font-weight: bold;
            font-size: 13px;
            text-align: right
        }

        .HeaderCSS {
            font-size: 15px;
            font-weight: bold;
            color: white;
        }

        .HeaderBackCSS {
            font-size: 15px;
            font-weight: bold;
            color: white;
            text-align: right
        }

        .BackHeaderCSS {
            font-size: 7px;
            color: white;
        }

        .ContentCSS {
            font-size: 12px;
            color: Black;
            font-weight: bold;
        }

        .divChip {
            height: 50px;
            width: 50px;
            background-color: powderblue;
        }

        #divChip1, #divChip2 {
            display: inline;
        }

        .tblcontent {
            font-family: tahoma;
            font-size: 11px;
        }
    </style>
</head>
<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server">
        <asp:Panel ID="Panel1" runat="server">
            <table class="tblcontent" width="795px">
                <tr>
                    <td>
                        <asp:Label ID="Lblmsg" runat="server"></asp:Label></td>
                </tr>

                <tr>
                    <td>
                        <asp:Repeater ID="Repeater1" runat="server" OnItemDataBound="Repeater1_ItemDataBound">
                            <ItemTemplate>

                                <table>
                                    <tr>
                                        <td style="width: 25%;"></td>
                                        <td style="width: 25%; font-family: VANAVIL-Avvaiyar; font-size: 15px; font-weight: bold;">vl¥gho. K..gHårhä<br />
                                            Kjyik¢r®</td>
                                        <td style="width: 25%; font-family: VANAVIL-Avvaiyar; font-size: 15px; font-weight: bold;">
                                            <img src="../images_hcon/TN Logo eCard.png" width="80px" /></td>
                                        <td style="width: 25%; font-family: VANAVIL-Avvaiyar; font-size: 15px; font-weight: bold;">jiyik¢  brayf«<br />
                                            òåj #h®{ nfh£il<br />
                                            br‹id – 600 009.</td>
                                    </tr>
                                    <tr>
                                        <td style="width: 15%; font-family: VANAVIL-Avvaiyar; font-size: 15px; font-weight: bold; line-height: 20px" align="center">
                                            <img src="../images/beneficary_letter_cm.jpg" width="130px" /><br />
                                            <br />
                                            <span style="padding: 30px">“ Ï¤Â£l¤Âš  1027 nehŒfS¡F Á»¢ir më¡f¥gL»wJ.   ÏÂš 154 Áw¥ò Á»¢ir KiwfS«  (2 Ïy£r« fh¥Õ£L bjhif) 8 Áw¥ò ca® Á»¢ir KiwfS«,  38 KGikahd gçnrhjid KiwfS«  154 bjhl® Á»¢ir KiwfS«  ml§F«.“
                                            </span>
                                        </td>
                                        <td colspan="3" style="font-family: VANAVIL-Avvaiyar; text-align: justify; line-height: 20px">
                                            <span style="font-weight: bold;">m‹gh®ªj</span><span style="font-family: LT-ET-Ramya;">&nbsp;<%#Eval("APPLICANTNAME_V")%></span> <span style="font-weight: bold;">mt®fS¡F,</span>
                                            <br />

                                            <span style="font-weight: bold;">kh©òäF  ÏjabjŒt« òu£Á¤jiyé m«kh mt®fshš</span> jäœeh£oš cŸs ViH vëa k¡fS¡F eÅd kU¤Jt trÂfis muR k‰W« jåah® ãWtd§fŸ _ykhf tH§f¥gl nt©L« v‹gj‰fhfÎ« midtU¡F« Rfhjhu trÂ »il¡f nt©L« v‹gj‰fhfÎ«  bjhl§f¥g£l K¡»akhd Â£l§fëš Kjyik¢rç‹ éçthd kU¤Jt¡ fh¥Õ£L Â£l« x‹whF«.  
                                                    Ï¤Â£l« kh©òäF jäHf Kjyik¢ruhš 11.01.2012 m‹W  Jt§f bg‰W jäHf muÁ‹  KG ãÂ  cjéÍl‹  jäœ ehL Rfhjhu¤ Â£l¤jhš brašgL¤j¥g£L tU»wJ. Ï¤Â£l¤Â‹ Ñœ milahs m£il bgw   FL«g m£il k‰W«   cça »uhk ã®thf mYtyçläUªJ  bgw¥g£l tUkhd rh‹¿jœ.  ( FL«g  M©L tUkhd«      %.72,000/-¡F   Fiwthf) nghJkhdJ.   nk‰F¿¥Ã£l Mtz§fSl‹  kht£l M£Áa® mYtyf¤Âš cŸs cW¥Ãd® nr®¡if ika¤Âš  <span style="font-family: arial">( District Kiosk )</span>  rk®¥Ã¤J bg‰W¡bfhŸsyh«. 
                                                    Ï¤Â£l¤Â‹ Ñœ    m§Ñfç¡f¥g£l 1027    nehŒfS¡fhd   Á»¢ir   bgw   m§Ñfç¡f¥g£l muR k‰W« jåah® kU¤Jtkidfëš  Ïj‰fhd milahs m£ilia ga‹gL¤Â f£lzä‹¿  Á»¢ir bg‰W¡bfhŸsyh«. 

                                                    Ï¤Â£l¤Âš ga‹bgw milahs m£ilÍl‹  kU¤JtiiæYŸs fh¥Õ£L ãWtd xU§»iz¥ghsiu mDf nt©L«. fh¥Õ£L ãWtd xU§»iz¥ghs®   gadhë ÏyFthf Á»¢ir bgWtj‰F njitahd têKiwfis nk‰bfhŸth®.

                                                    mtru fhy¤Âš gadhëæl«  Ï¤Â£l milahs m£il Ïšiy  v‹w nghJ«  ä‹dQ Kiwæš milahs m£ilæid Kjyik¢rç‹ éçthd kU¤Jt¡ fh¥Õ£L Â£l <span style="font-family: arial">www.cmchistn.com</span> v‹w  Ïizajs« _ykhf gÂéw¡f« brŒJ m¢ro¤J¡ bfhŸtj‰fhd têKiwfŸ brŒa¥g£LŸsd. 

                                                    m§Ñfç¡f¥g£l  Á»¢ir KiwfŸ k‰W«  m§Ñfç¡f¥g£l  kU¤Jtkidfë‹ étu§fis  <span style="font-family: arial">www.cmchistn.com</span> v‹w Ïiza js¤Âš  bjçªJ bfhŸsyh«.   nkY« étu§fŸ /   cjé / òfh® -¡F 24 kâ neuK« brašgL«  f£lzäšyh bjhiyngÁ v©.1800 425 3993 – I bjhl®ò bfhŸsÎ«.

                                                    Ïªj kf¤jhd Â£l¤Âš Ú§fŸ  k‰W« c§fŸ FL«g  cW¥Ãd®fŸ midtU« gadhëfshf cŸÇ®fŸ v‹gij  bgUk»œ¢ÁÍl‹ bjçé¤J¡ bfhŸ»nw‹. 
                                                    Ú§fS« k‰W« c§fŸ FL«g  cW¥Ãd®fŸ midtU«  Ï¤Â£l¤Â‹ _y« njit¥gL« nghJ ga‹bg‰W eyKl‹ thH thœ¤J»nw‹.
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4" align="right" style="font-family: VANAVIL-Avvaiyar; font-size: 15px; font-weight: bold;">c§fŸ m‹ò rnfhju‹<br />
                                            (vl¥gho. K.gHårhä)<br />
                                            jäœehL  Kjyik¢r®</td>
                                    </tr>
                                </table>

                                <table>
                                    <tr>
                                        <td>
                                            <%--print photo--%>
                                            <div id="printablediv" style="width: 100%; height: 200px">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <table class="OuterBorderCSS" style="width: 3.38583in; height: 2.12598in;">
                                                                <tr style="height: 35%;">

                                                                    <td style="width: 50%" valign="top" colspan="3" align="center">
                                                                        <img runat="server" class="LogoCSS" alt="" src="../images_hcon/TN Logo eCard.png" id="TN_Logo" />
                                                                        <br />
                                                                        <asp:Label ID="Label1" runat="server" CssClass="HeaderCSS">தமிழ்நாடு அரசு</asp:Label>
                                                                    </td>

                                                                </tr>
                                                                <tr>
                                                                    <td class="td" colspan="3">
                                                                        <div class="divCSS">
                                                                            <div id="divChip1"></div>
                                                                            <div id="divChip2">
                                                                                <div style="width: 62px; float: left; height: 62px;">
                                                                                    <img runat="server" src="" style="width: 65px; float: left; height: 60px;" alt="" id="Img_QrCode" />
                                                                                </div>
                                                                                <div style="width: 259px; float: left; height: 30px; text-align: left">&nbsp;&nbsp;முதலமைச்சரின் விரிவான</div>
                                                                                <br />
                                                                                <div style="width: 259px; float: left; height: 30px; text-align: left">&nbsp;&nbsp; மருத்துவ காப்பீட்டுத் திட்டம்</div>
                                                                            </div>
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                                <tr style="height: 35%">
                                                                    <td colspan="3" style="width: 70%" align="left" valign="top">
                                                                        <div style="width: 250px; float: left; height: 62px; text-align: left;">
                                                                            <%#Eval("policyno")%><br />
                                                                            <span style="font-family: LT-ET-Ramya"><%#Eval("APPLICANTNAME_V")%></span>
                                                                            <br />
                                                                            <span style="font-family: LT-ET-Ramya"><%#Eval("ADDRESS")%></span>,
                                                                    <span style="font-family: LT-ET-Ramya"><%#Eval("MEMB_DISTRICT")%></span><br />
                                                                        </div>
                                                                        <div style="width: 70px; float: right; height: 62px; text-align: left; top: 158px">
                                                                            <img runat="server" src="" class="PhotoCSS" alt="" id="ImgMember" style="border: 0px solid transparent;" />
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                        <td style="padding-left: 70px;">
                                                            <table class="OuterBorderCSS" style="width: 3.38583in; height: 2.12598in;">
                                                                <tr style="height: 30%;">

                                                                    <td style="width: 50%" valign="top" class="BackHeaderCSS">
                                                                        <asp:Label ID="Label2" runat="server" CssClass="HeaderBackCSS">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;உறுப்பினர் அடையாள அட்டை</asp:Label>
                                                                        <hr />
                                                                        <ul style="list-style-type: disc">
                                                                            <li style="color: white">இந்த அட்டையை மிகவும் பாதுகாப்பான வைக்கவும்.</li>
                                                                            <li style="color: white">இது ஒரு பணசார்பற்ற இலவச திட்டம், யாரேனும் இத்திட்டத்தில் பயன்பெற பணம் கேட்டால், புகார் மற்றும் விவரம் அறிய</li>
                                                                        </ul>
                                                                        <div style="text-align: center;">
                                                                            உதவி எண் / Help Line
                                                                        </div>

                                                                    </td>

                                                                </tr>
                                                                <tr>
                                                                    <td class="td" align="center" style="font-weight: bold; font-size: 12px; color: White">
                                                                        <hr />
                                                                        1800 425 3993
                                                                            <hr />
                                                                    </td>
                                                                </tr>
                                                                <tr style="height: 35%">
                                                                    <td class="BackHeaderCSS" valign="top">
                                                                        <div style="text-align: right">யை தொடர்பு கொள்ளவும்</div>
                                                                        <div style="text-align: center; font-size: 8px">
                                                                            தமிழ் நாடு சுகாதார திட்டம்<br />
                                                                            259, அண்ணாசாலை, தேனாம்பேட்டை, சென்னை – 600 006<br />
                                                                            Website: http://cmchistn.com<br />
                                                                            E-mail: tnhealthinsurance@gmail.com<br />
                                                                            cmchistn@yahoo.com
                                                                                <br />
                                                                            Phone No : 044-24348811, Fax : 044 - 24327722
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </td>
                                    </tr>
                                </table>

                                <p style='page-break-after: always'></p>

                                <table style="width: 100%;">
                                    <tr>
                                        <td colspan="2" align="center" style="width: 100%;">
                                            <img src="../images_hcon/TN Logo eCard.png" width="80px" /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="font-family: VANAVIL-Avvaiyar; font-size: 20px; font-weight: bold; text-align: center">Kjyik¢rç‹ éçthd kU¤Jt¡ fh¥Õ£L Â£l«<br />
                                            k¡fŸ ešthœÎ k‰W« FL«g ey¤Jiw.  jäœehL<br />
                                            fh¥Õ£L Â£l milahs m£il</td>
                                    </tr>
                                    <tr>
                                        <td style="width: 50%; font-family: VANAVIL-Avvaiyar; text-align: justify; line-height: 25px; font-size: 15px;">
                                            <span style="font-family: LT-ET-Ramya"><%#Eval("APPLICANTNAME_V")%></span>
                                            <br />
                                            <span style="font-family: LT-ET-Ramya"><%#Eval("ADDRESS")%></span>,
                                                <span style="font-family: LT-ET-Ramya"><%#Eval("MEMB_DISTRICT")%></span><br />

                                            ---------------------------------<br />
                                            c§fŸ Kjyik¢rç‹ éçthd kU¤Jt¡ fh¥Õ£L Â£l milahs m£il v©.<br />
                                            <span>&nbsp;&nbsp;&nbsp;<%#Eval("policyno")%></span><br />
                                            <div style="height: 62px; text-align: center;">
                                                <img runat="server" src="" class="PhotoCSS" alt="" id="Img1" style="border: 0px solid transparent;" />
                                            </div>
                                            <br />
                                            kU¤Jt   Á»¢ir¡F ga‹gL¤j¥gL« fh¥Õ£L milahs m£il
                                                 Kjyik¢rç‹ éçthd kU¤Jt¡ fh¥Õ£L Â£l« Ñœ milahs m£il bgw   FL«g m£il k‰W«   cça »uhk ã®thf mYtyçläUªJ  bgw¥g£l tUkhd rh‹¿jœ.  ( FL«g  M©L tUkhd«      %.72,000/- ¡F   Fiwthf) nghJkhdJ.  nk‰F¿¥Ã£l Mtz§fis  kht£l M£Áa® mYtyf¤Âš cŸs cW¥Ãd® nr®¡if ika¤Âš   <span style="font-family: Arial">(District Kiosk)</span> rk®¥Ã¤J bg‰W¡bfhŸsyh«. 
                                        </td>
                                        <td style="width: 50%; font-family: VANAVIL-Avvaiyar; line-height: 32px; font-size: 15px;">jftš<br />
                                            <ul>
                                                <li>1027 m§Ñfç¡f¥g£l Á»¢ir KiwfŸ</li>
                                                <li>241  m§Ñfç¡f¥g£l muR kU¤Jtkid</li>
                                                <li>715 m§Ñfç¡f¥g£l jåah® kU¤Jtkid</li>
                                                <li>8 ca® Áw¥ò Á»¢ir KiwfŸ.</li>
                                                <li>ä‹dQ Kiwæš milahs m£ilæid <span style="font-family: Arial">www.cmchistn.com </span>v‹w  Ïizajs« _ykhf gÂéw¡f« brŒJ bfhŸS« trÂ.</li>
                                                <li>K¡»a Fiwthd kU¤Jt jftš Mtz§fis <span style="font-family: Arial">(Minimal Electrocnic  Health   Record)</span> tiyjs¤Âš gadhëfŸ gh®itæl têtiffŸ brŒa¥g£LŸsJ.</li>
                                                <li>24 kâ neuK« brašgL«  f£lzäšyh bjhiyngÁ v©.1800 425 3993.</li>
                                                <li>Ïizajs«  Kftç    :   <span style="font-family: Arial">www.cmchistn.com </span></li>
                                            </ul>

                                        </td>
                                    </tr>
                                </table>

                                <table>
                                    <tr>
                                        <td align="center">
                                            <%--print photo--%>
                                            <div id="printablediv" style="width: 100%; height: 200px">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <table class="OuterBorderCSS" style="width: 3.38583in; height: 2.12598in;">
                                                                <tr style="height: 35%;">

                                                                    <td style="width: 50%" valign="top" colspan="3" align="center">
                                                                        <img runat="server" class="LogoCSS" alt="" src="../images_hcon/TN Logo eCard.png" id="Img2" />
                                                                        <br />
                                                                        <asp:Label ID="Label3" runat="server" CssClass="HeaderCSS">தமிழ்நாடு அரசு</asp:Label>
                                                                    </td>

                                                                </tr>
                                                                <tr>
                                                                    <td class="td" colspan="3">
                                                                        <div class="divCSS">
                                                                            <div id="divChip1"></div>
                                                                            <div id="divChip2">
                                                                                <div style="width: 62px; float: left; height: 62px;">
                                                                                    <img runat="server" src="" style="width: 65px; float: left; height: 60px;" alt="" id="Img3" />
                                                                                </div>
                                                                                <div style="width: 259px; float: left; height: 30px; text-align: left">&nbsp;&nbsp;முதலமைச்சரின் விரிவான</div>
                                                                                <br />
                                                                                <div style="width: 259px; float: left; height: 30px; text-align: left">&nbsp;&nbsp; மருத்துவ காப்பீட்டுத் திட்டம்</div>
                                                                            </div>
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                                <tr style="height: 35%">
                                                                    <td colspan="3" style="width: 70%" align="left" valign="top">
                                                                        <div style="width: 250px; float: left; height: 62px; text-align: left;">
                                                                            <%#Eval("policyno")%><br />
                                                                            <span style="font-family: LT-ET-Ramya"><%#Eval("APPLICANTNAME_V")%></span>
                                                                            <br />
                                                                            <span style="font-family: LT-ET-Ramya"><%#Eval("ADDRESS")%></span>,
                                                                    <span style="font-family: LT-ET-Ramya"><%#Eval("MEMB_DISTRICT")%></span><br />
                                                                        </div>
                                                                        <div style="width: 70px; float: right; height: 62px; text-align: left; top: 158px">
                                                                            <img runat="server" src="" class="PhotoCSS" alt="" id="Img4" style="border: 0px solid transparent;" />
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                        <td style="padding-left: 70px;">
                                                            <table class="OuterBorderCSS" style="width: 3.38583in; height: 2.12598in;">
                                                                <tr style="height: 30%;">

                                                                    <td style="width: 50%" valign="top" class="BackHeaderCSS">
                                                                        <asp:Label ID="Label4" runat="server" CssClass="HeaderBackCSS">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;உறுப்பினர் அடையாள அட்டை</asp:Label>
                                                                        <hr />
                                                                        <ul style="list-style-type: disc">
                                                                            <li style="color: white">இந்த அட்டையை மிகவும் பாதுகாப்பான வைக்கவும்.</li>
                                                                            <li style="color: white">இது ஒரு பணசார்பற்ற இலவச திட்டம், யாரேனும் இத்திட்டத்தில் பயன்பெற பணம் கேட்டால், புகார் மற்றும் விவரம் அறிய</li>
                                                                        </ul>
                                                                        <div style="text-align: center;">
                                                                            உதவி எண் / Help Line
                                                                        </div>

                                                                    </td>

                                                                </tr>
                                                                <tr>
                                                                    <td class="td" align="center" style="font-weight: bold; font-size: 12px; color: White">
                                                                        <hr />
                                                                        1800 425 3993
                                                                            <hr />
                                                                    </td>
                                                                </tr>
                                                                <tr style="height: 35%">
                                                                    <td class="BackHeaderCSS" valign="top">
                                                                        <div style="text-align: right">யை தொடர்பு கொள்ளவும்</div>
                                                                        <div style="text-align: center; font-size: 8px">
                                                                            தமிழ் நாடு சுகாதார திட்டம்<br />
                                                                            259, அண்ணாசாலை, தேனாம்பேட்டை, சென்னை – 600 006<br />
                                                                            Website: http://cmchistn.com<br />
                                                                            E-mail: tnhealthinsurance@gmail.com<br />
                                                                            cmchistn@yahoo.com
                                                                                <br />
                                                                            Phone No : 044-24348811, Fax : 044 - 24327722
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </td>
                                    </tr>
                                </table>

                                <p style='page-break-after: always'></p>

                                <table>
                                    <tr>
                                        <td style="width: 50%; font-family: VANAVIL-Avvaiyar; font-size: 15px;">FL«g¤ jiyt®<br />
                                            <span style="font-family: LT-ET-Ramya"><%#Eval("APPLICANTNAME_V")%></span>
                                            <br />
                                            <span style="font-family: LT-ET-Ramya"><%#Eval("ADDRESS")%></span>,
                                                <span style="font-family: LT-ET-Ramya"><%#Eval("MEMB_DISTRICT")%></span><br />
                                        </td>
                                        <td style="width: 50%; font-family: VANAVIL-Avvaiyar; font-size: 15px; font-weight: bold;">Kjyik¢rç‹ éçthd kU¤Jt¡ fh¥Õ£L Â£l¤Â‹ Ñœ  gÂÎ brŒa¥g£l FL«g¤Â‹ étu§fŸ.
                                                <ul>
                                                    <li>1. ÂU. kâf©l‹       50  M©</li>
                                                    <li>2.ÂUkÂ. gh®tÂ       42  bg©</li>
                                                    <li>3. éndh¤            25  M©</li>
                                                </ul>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <img src="../images/beneficary_letter_JJ.jpg" width="130px" /></td>
                                                    <td style="width: 75%; font-family: VANAVIL-Avvaiyar; font-size: 20px; font-weight: bold; text-align: center;">Kjyik¢rç‹ éçthd kU¤Jt¡<br />
                                                        fh¥Õ£L Â£l«
                                                            <br />
                                                        <br />
                                                        k¡fŸ ešthœÎ k‰W« FL«g
                                                                <br />
                                                        ey¤Jiw.  jäœehL  
                                                    </td>
                                                    <td>
                                                        <img src="../images/beneficary_letter_cm.jpg" width="130px" /></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td>
                                            <img src="../images/beneficary_letter_img1.jpg" width="390px" height="200px" /></td>
                                        <td style="padding-left: 10px">
                                            <img src="../images/beneficary_letter_img2.jpg" width="390px" height="200px" /></td>
                                    </tr>

                                    <tr>
                                        <td colspan="2" style="font-family: VANAVIL-Avvaiyar; font-size: 20px; font-weight: bold; text-align: center;">Ï¤Â£l« g‰¿a étu§fis  <span style="font-family: Arial">www.cmchistn.com</span>
                                            <br />
                                            v‹w Ïiza js¤Âš  bjçªJ bfhŸsyh«.<br />
                                            nkY« étu§fŸ /   cjé / òfh® -¡F f£lzäšyh bjhiyngÁ
                                                    <br />
                                            v©.1800 425 3993 – I bjhl®ò bfhŸsÎ«.<br />
                                        </td>
                                    </tr>
                                </table>

                                <p style='page-break-after: always'></p>

                            </ItemTemplate>
                        </asp:Repeater>
                    </td>
                </tr>

            </table>
        </asp:Panel>
    </form>
</body>
</html>
