<script type="text/javascript">

/***********************************************
* AnyLink Drop Down Menu- © Dynamic Drive (www.dynamicdrive.com)
* This notice MUST stay intact for legal use
* Visit http://www.dynamicdrive.com/ for full source code
***********************************************/


var localPath = "http://220.228.209.58/hsppn/General"

//Contents for menu 1
var menu1=new Array()
menu1[0]='<a href="UserManagement/HShospitallogincontent.aspx" onclick="fnfullscreen(this)">Hospital</a>'
menu1[1]='<a href="UserManagement/HSTPAlogincontent.aspx" onclick="fnfullscreen(this)">TPA</a>'
menu1[2]='<a href="UserManagement/HSADMINlogincontent.aspx">Insurance</a>'

//contents for menu2


var menu2=new Array()
menu2[0]='<a href="' + localPath + 'CompanyBackground.aspx">Company Background</a>'
menu2[1]='<a href="' + localPath + 'Vision.aspx" >Vision And Mission</a>'
menu2[2]='<a href="' + localPath + 'Management.aspx" >Management Profile</a>'
menu2[4]='<a href="' + localPath + 'FinancialInformation.aspx" >Financial Information</a>'
menu2[5]='<a href="' + localPath + 'Investors.aspx" >Investors</a>'
menu2[6]='<a href="' + localPath + 'ValueProposition.aspx" >Value Proposition</a>'


//contents for menu3

var menu3=new Array()
menu3[0]='<a href="' + localPath + 'SolutionsPPNetwork.aspx">Health Care Payer Provider Network</a>'
menu3[1]='<a href="' + localPath + 'Collabration.aspx" >Collaboration Platform</a>'
menu3[2]='<a href="' + localPath + 'InPatientClaimsExchangeNetwork.aspx" >In-Patient Insurance Claims Information Exchange Network</a>'
menu3[3]='<a href="' + localPath + 'SolutioniHIS.aspx" >iHIS: Internet Based HIS</a>'
menu3[4]='<a href="' + localPath + 'SolutioniLIS.aspx" >iLIS: Internet Lab Info System</a>'
menu3[5]='<a href="' + localPath + 'SolutionWebEMR.aspx" >Web EMR</a>'
menu3[6]='<a href="' + localPath + 'SolutionOutPatient.aspx" >Out-Patient Claims Management</a>'
menu3[7]='<a href="' + localPath + 'SolutionPrePolicy.aspx" >Pre-Policy Insurance Information Exchange Platform</a>'



//contents for menu4

var menu4=new Array()
menu4[0]='<a href="' + localPath + 'CustomerHospital.aspx" >Hospital</a>'
menu4[1]='<a href="' + localPath + 'CustomerTPA.aspx" >TPA</a>'
menu4[2]='<a href="' + localPath + 'CustomerInsurance.aspx" >Insurance Companies</a>'
menu4[3]='<a href="' + localPath + 'CustomerCorporate.aspx" >Corporates</a>'
menu4[4]='<a href="' + localPath + 'CustomerDiagnosticCentre.aspx" >Diagnostic Centres</a>'
menu4[5]='<a href="' + localPath + 'CustomerClinic.aspx" >Clinics</a>'
menu4[6]='<a href="' + localPath + 'CustomerPharmacy.aspx" >Pharmacy</a>'
menu4[7]='<a href="' + localPath + 'CustomerPharmaCompany.aspx" >Pharma Company</a>'
menu4[8]='<a href="' + localPath + 'CustomerRadiologist.aspx">Radiologist</a>'
menu4[9]='<a href="' + localPath + 'CustomerPeople.aspx">People</a>'

//contents for menu5

var menu5=new Array()
menu5[0]='<a href="' + localPath + 'CareerTechnical.aspx" >Technical</a>'
menu5[1]='<a href="' + localPath + 'CareerHealthCare.aspx" >Healthcare</a>'
menu5[2]='<a href="' + localPath + 'CareerSalesAndBusiness.aspx" >Sales and Business</a>'
menu5[3]='<a href="' + localPath + 'CareerFinance.aspx" >Finance</a>'
menu5[4]='<a href="' + localPath + 'CareerAdministration.aspx" >Administration</a>'


//contents for menu6

var menu6=new Array()
menu6[0]='<a href="' + localPath + 'contactus.aspx">E-Mail</a>'
menu6[1]='<a href="' + localPath + 'contactus.aspx" >Voice-Mail</a>'
menu6[2]='<a href="' + localPath + 'contactus.aspx" >Snail-Mail</a>'

//contents for menu7

var menu7=new Array()
menu7[0]='<a href="' + localPath + 'BusinessPartner.aspx" >Business Development Partner</a>'
menu7[1]='<a href="' + localPath + 'OperationsPartner.aspx" >Operations Partner</a>'
menu7[2]='<a href="' + localPath + 'HealthCarePartner.aspx" >Healthcare Admin</a>'
menu7[3]='<a href="' + localPath + 'RecruitmentPartners.aspx" >Recruitment Partners</a>'
menu7[4]='<a href="' + localPath + 'PaymentBanksPartner.aspx" >Payment Gateway Banks</a>'

//Contents for THE HS_ADMIN AFTER LOGGING INSIDE
//User Management
var menu8=new Array()
menu8[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Add User</a>'
menu8[1]='<a href="../../isprintppn/commonfiles/html/OPerationsPartner.htm" >Delete User</a>'
menu8[2]='<a href="../../isprintppn/commonfiles/html/Healthcareadmin.htm" >Enable User</a>'
menu8[3]='<a href="../../isprintppn/commonfiles/html/recpartner.htm" >Disable User</a>'
menu8[4]='<a href="../../isprintppn/commonfiles/html/PGBanks.htm" >Add Role</a>'
menu8[5]='<a href="../../isprintppn/commonfiles/html/PGBanks.htm" >Delete Role</a>'

var menu9=new Array()
menu9[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Personal</a>'
menu9[1]='<a href="../../isprintppn/commonfiles/html/OPerationsPartner.htm" >Password(Self)</a>'
menu9[2]='<a href="../../isprintppn/commonfiles/html/Healthcareadmin.htm" >Password(Created User Id)</a>'


var menu10=new Array()
menu10[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >User Admin</a>'
menu10[1]='<a href="../../isprintppn/commonfiles/html/OPerationsPartner.htm" >User General/Finance</a>'
menu10[2]='<a href="../../isprintppn/commonfiles/html/Healthcareadmin.htm" >Non Activity Login Alert</a>'
menu10[3]='<a href="../../isprintppn/commonfiles/html/recpartner.htm" >TPA Alerts</a>'
menu10[4]='<a href="../../isprintppn/commonfiles/html/PGBanks.htm" >Hospital Alerts</a>'
menu10[5]='<a href="../../isprintppn/commonfiles/html/PGBanks.htm" >Unauthorized access alerts</a>'
menu10[6]='<a href="../../isprintppn/commonfiles/html/PGBanks.htm" >Load alerts</a>'
menu10[7]='<a href="../../isprintppn/commonfiles/html/PGBanks.htm" >Web Server System/Service alerts</a>'

var menu11=new Array()
menu11[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Email</a>'
menu11[1]='<a href="../../isprintppn/commonfiles/html/OPerationsPartner.htm" >Chat</a>'
menu11[2]='<a href="../../isprintppn/commonfiles/html/Healthcareadmin.htm" >Voice Chat</a>'
menu11[3]='<a href="../../isprintppn/commonfiles/html/recpartner.htm" >SMS</a>'


var menu12=new Array()
menu12[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >TPA</a>'
menu12[1]='<a href="../../isprintppn/commonfiles/html/OPerationsPartner.htm" >Hospital</a>'
menu12[2]='<a href="../../isprintppn/commonfiles/html/Healthcareadmin.htm" >Corporate</a>'
menu12[3]='<a href="../../isprintppn/commonfiles/html/recpartner.htm" >Diagnostic Centre</a>'
menu12[4]='<a href="../../isprintppn/commonfiles/html/PGBanks.htm" >Pharmacy</a>'
menu12[5]='<a href="../../isprintppn/commonfiles/html/PGBanks.htm" >Clinics</a>'
menu12[6]='<a href="../../isprintppn/commonfiles/html/PGBanks.htm" >Insurance Company</a>'

var menu13=new Array()
menu13[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Login Trail</a>'
menu13[1]='<a href="../../isprintppn/commonfiles/html/OPerationsPartner.htm" >Transaction Trail</a>'
menu13[2]='<a href="../../isprintppn/commonfiles/html/Healthcareadmin.htm" >Text Chat Trail</a>'
menu13[3]='<a href="../../isprintppn/commonfiles/html/recpartner.htm" >Email Trail</a>'



var menu14=new Array()
menu14[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Hospital</a>'
menu14[1]='<a href="../../isprintppn/commonfiles/html/OPerationsPartner.htm" >Corporate</a>'
menu14[2]='<a href="../../isprintppn/commonfiles/html/Healthcareadmin.htm" >TPA</a>'
menu14[3]='<a href="../../isprintppn/commonfiles/html/recpartner.htm" >Diagnostic Centre</a>'
menu14[4]='<a href="../../isprintppn/commonfiles/html/PGBanks.htm" >Pharmacy</a>'
menu14[5]='<a href="../../isprintppn/commonfiles/html/PGBanks.htm" >Clinics</a>'
menu14[6]='<a href="../../isprintppn/commonfiles/html/PGBanks.htm" >Insurance Company</a>'


var menu15=new Array()
menu15[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Add User</a>'
menu15[1]='<a href="../../isprintppn/commonfiles/html/OPerationsPartner.htm" >Delete User</a>'
menu15[2]='<a href="../../isprintppn/commonfiles/html/Healthcareadmin.htm" >Enable User</a>'
menu15[3]='<a href="../../isprintppn/commonfiles/html/recpartner.htm" >Disable User</a>'

// HS_Hosp_User Alert Menu
var menu16=new Array()
menu16[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Work Load Alerts</a>'
menu16[1]='<a href="../../isprintppn/commonfiles/html/OPerationsPartner.htm" >Non Activity Login Alert</a>'

//HS_Hosp_User Settings Menu
var menu17=new Array()
menu17[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Personal</a>'
menu17[1]='<a href="../../isprintppn/commonfiles/html/OPerationsPartner.htm" >Password</a>'

//HS_Hosp_User Billing/Invoice Cash Flow Information Menu
var menu18=new Array()
menu18[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >TPA</a>'
menu18[1]='<a href="../../isprintppn/commonfiles/html/OPerationsPartner.htm" >HealthSprint</a>'

// MENU FOR HS_TPA_ADMIN
// Alert Menu
var menu19=new Array()
menu19[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >User Sub-Admin</a>'
menu19[1]='<a href="../../isprintppn/commonfiles/html/OPerationsPartner.htm" >User General/Finance</a>'
menu19[2]='<a href="../../isprintppn/commonfiles/html/OPerationsPartner.htm" >Non Activity Login alert</a>'

//Menu for Users
var menu20=new Array()
menu20[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >TPA</a>'

//Menu for Billing Information
var menu21=new Array()
menu21[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Hospital</a>'
menu21[1]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >HealthSprint</a>'

// MEnu for HS_Hosp_Admin
// Alert Menu
var menu22=new Array()
menu22[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >User Sub-Admin</a>'
menu22[1]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >User General/Finance</a>'
menu22[2]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Non Activity Login alert</a>'
menu22[3]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Hospital Related News</a>'

//Users Menu
var menu23=new Array()
menu23[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Hospital</a>'

//Billing and Invoice Information
var menu24=new Array()
menu24[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >TPA</a>'
menu24[1]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Health Sprint</a>'

// Menu for HS_TPA_Login and HS_Hosp_Login
// Menu for mouse hoover on login button
var menu25=new Array()
menu25[0]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Hospital</a>'
menu25[1]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >TPA</a>'
menu25[2]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Insurance Company</a>'
menu25[3]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Corporate</a>'
menu25[4]='<a href="../../isprintppn/commonfiles/html/BDP.htm" >Diagnostic Centre</a>'

var menuwidth='1px' //default menu width
var menubgcolor='rgb(231,220,237)'  //menu bgcolor
var disappeardelay=150  //menu disappear speed onMouseout (in miliseconds)
var hidemenu_onclick="yes" //hide menu when user clicks within menu?

/////No further editting needed

var ie4=document.all
var ns6=document.getElementById&&!document.all

if (ie4||ns6)
document.write('<div id="dropmenudiv" style="visibility:hidden;width:'+menuwidth+';background-color:'+menubgcolor+'" onMouseover="clearhidemenu()" onMouseout="dynamichide(event)"></div>')

function getposOffset(what, offsettype){
var totaloffset=(offsettype=="left")? what.offsetLeft : what.offsetTop;
var parentEl=what.offsetParent;
while (parentEl!=null){
totaloffset=(offsettype=="left")? totaloffset+parentEl.offsetLeft : totaloffset+parentEl.offsetTop;
parentEl=parentEl.offsetParent;
}
return totaloffset;
}


function RedirectInPatient()
{
    //alert('Hi');
    window.location='http://220.226.209.58/hsppn/General/InPatientClaimsExchangeNetwork.aspx';
}

function RedirectPrePolicy()
{
    //alert('Hi');
    window.location='http://220.226.209.58/hsppn/General/SolutionPrePolicy.aspx';
}

function RedirectOutPatient()
{
    //alert('Hi');
    window.location='http://220.226.209.58/hsppn/General/SolutionOutPatient.aspx';
}


function showhide(obj, e, visible, hidden, menuwidth){
if (ie4||ns6)
dropmenuobj.style.left=dropmenuobj.style.top="-500px"
if (menuwidth!=""){
dropmenuobj.widthobj=dropmenuobj.style
dropmenuobj.widthobj.width=menuwidth
}
if (e.type=="click" && obj.visibility==hidden || e.type=="mouseover")
obj.visibility=visible


else if (e.type=="click")
obj.visibility=hidden
}

function iecompattest(){
return (document.compatMode && document.compatMode!="BackCompat")? document.documentElement : document.body
}

function clearbrowseredge(obj, whichedge){
var edgeoffset=0
if (whichedge=="rightedge"){
var windowedge=ie4 && !window.opera? iecompattest().scrollLeft+iecompattest().clientWidth-15 : window.pageXOffset+window.innerWidth-15
dropmenuobj.contentmeasure=dropmenuobj.offsetWidth
if (windowedge-dropmenuobj.x < dropmenuobj.contentmeasure)
edgeoffset=dropmenuobj.contentmeasure-obj.offsetWidth
}
else{
var topedge=ie4 && !window.opera? iecompattest().scrollTop : window.pageYOffset
var windowedge=ie4 && !window.opera? iecompattest().scrollTop+iecompattest().clientHeight-15 : window.pageYOffset+window.innerHeight-18
dropmenuobj.contentmeasure=dropmenuobj.offsetHeight
if (windowedge-dropmenuobj.y < dropmenuobj.contentmeasure){ //move up?
edgeoffset=dropmenuobj.contentmeasure+obj.offsetHeight
if ((dropmenuobj.y-topedge)<dropmenuobj.contentmeasure) //up no good either?
edgeoffset=dropmenuobj.y+obj.offsetHeight-topedge
}
}
return edgeoffset
}

function populatemenu(what){
if (ie4||ns6)
dropmenuobj.innerHTML=what.join("")
}


function dropdownmenu(obj, e, menucontents, menuwidth){
if (window.event) event.cancelBubble=true
else if (e.stopPropagation) e.stopPropagation()
clearhidemenu()
dropmenuobj=document.getElementById? document.getElementById("dropmenudiv") : dropmenudiv
populatemenu(menucontents)

if (ie4||ns6){
showhide(dropmenuobj.style, e, "visible", "hidden", menuwidth)
dropmenuobj.x=getposOffset(obj, "left")
dropmenuobj.y=getposOffset(obj, "top")
dropmenuobj.style.left=dropmenuobj.x-clearbrowseredge(obj, "rightedge")+"px"
dropmenuobj.style.top=dropmenuobj.y-clearbrowseredge(obj, "bottomedge")+obj.offsetHeight+"px"
}

return clickreturnvalue()
}

function clickreturnvalue(){
if (ie4||ns6) return false
else return true
}

function contains_ns6(a, b) {
while (b.parentNode)
if ((b = b.parentNode) == a)
return true;
return false;
}

function dynamichide(e){
if (ie4&&!dropmenuobj.contains(e.toElement))
delayhidemenu()
else if (ns6&&e.currentTarget!= e.relatedTarget&& !contains_ns6(e.currentTarget, e.relatedTarget))
delayhidemenu()
}

function hidemenu(e){
if (typeof dropmenuobj!="undefined"){
if (ie4||ns6)
dropmenuobj.style.visibility="hidden"
}
}

function delayhidemenu(){
if (ie4||ns6)
delayhide=setTimeout("hidemenu()",disappeardelay)
}

function clearhidemenu(){
if (typeof delayhide!="undefined")
clearTimeout(delayhide)
}

if (hidemenu_onclick=="yes")
document.onclick=hidemenu

<!--
 //history.forward(1);
//-->
		</script>


