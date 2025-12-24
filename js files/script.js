<script type="text/javascript">

var rootPath = "/";
var localPath = "/General/";

//Contents for menu 1
var menu1=new Array()
menu1[0]='<a href="UserManagement/HShospitallogincontent.aspx" >Hospital</a>'
menu1[1]='<a href="UserManagement/HSTPAlogincontent.aspx"  >TPA</a>'
menu1[2]='<a href="UserManagement/HS_Insurance_Login.aspx">Insurance</a>'
menu1[3]='<a href="UserManagement/HS_Gen_Login.aspx">Corporate</a>'
menu1[4]='<a href="UserManagement/HS_Gen_Login.aspx">Diagnostic Center</a>'
menu1[5]='<a href="hConnect/hConnectLogin.aspx">People: hConnect</a>'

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
menu3[4]='<a href="' + localPath + 'SolutioniLIS.aspx" >iLIS: Internet Based Lab Info System</a>'
menu3[5]='<a href="' + localPath + 'SolutionWebEMR.aspx" >Web EMR</a>'
menu3[6]='<a href="' + localPath + 'SolutionOutPatient.aspx" >Out-Patient Claims Information Management</a>'
menu3[7]='<a href="' + localPath + 'SolutionPrePolicy.aspx" >Pre-Policy Medical Data Exchange Platform</a>'

//contents for menu4
var menu4=new Array()
menu4[0]='<a href="' + localPath + 'CustomerHospital.aspx" >Hospital</a>'
menu4[1]='<a href="' + localPath + 'CustomerTPA.aspx" >TPA</a>'
menu4[2]='<a href="' + localPath + 'CustomerInsurance.aspx" >Insurance Company</a>'
menu4[3]='<a href="' + localPath + 'CustomerCorporate.aspx" >Corporate</a>'
menu4[4]='<a href="' + localPath + 'CustomerDiagnosticCentre.aspx" >Diagnostic Centre</a>'
menu4[5]='<a href="' + localPath + 'CustomerClinic.aspx" >Clinic</a>'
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
menu6[0]='<a href="' + localPath + 'contactus.aspx">Contact Us</a>'

//contents for menu7
var menu7=new Array()
menu7[0]='<a href="' + localPath + 'BusinessPartner.aspx" >Business Development Partner</a>'
menu7[1]='<a href="' + localPath + 'OperationsPartner.aspx" >Operations Partner</a>'
menu7[2]='<a href="' + localPath + 'HealthCarePartner.aspx" >Healthcare Admin</a>'
menu7[3]='<a href="' + localPath + 'RecruitmentPartners.aspx" >Recruitment Partners</a>'
menu7[4]='<a href="' + localPath + 'PaymentBanksPartner.aspx" >Payment Gateway Banks</a>'



var menuwidth='1px' //default menu width
var menubgcolor='rgb(231,220,237)'  //menu bgcolor
var disappeardelay=150  //menu disappear speed onMouseout (in miliseconds)
var hidemenu_onclick="yes" //hide menu when user clicks within menu?

//No further editting needed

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

function ReDirectToHome()
{
    var path = rootPath;
    window.location=path;   
}

function ReDirectToSearch()
{
    var path = localPath + 'Search_HS.aspx';
    window.location=path;   
}

function RedirectInPatient()
{
  
    var path = localPath + 'InPatientClaimsExchangeNetwork.aspx';
    window.location=path;
    
    }

function RedirectPrePolicy()
{
    var path = localPath + 'SolutionPrePolicy.aspx';
    window.location=path;
   }

function RedirectOutPatient()
{
    var path = localPath + 'SolutionOutPatient.aspx';
    window.location=path;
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
		</script>