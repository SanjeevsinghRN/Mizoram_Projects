<script type="text/javascript">
// Corporate  USER START
var menuC11=new Array()
menuC11[0]='<a href="C_Inbox.aspx" >Mail Box</a>'

//INS User
var menuC13=new Array()
menuC13[0]='<a href="C_LoginTrail.aspx" >Login Trail</a>'
menuC13[1]='<a href="C_TransactionTrail.aspx" >Transaction Trail</a>'

var menuC16=new Array()
menuC16[0]='<a href="C_AlertsWorkload.aspx" >Work Load Alerts</a>'
menuC16[1]='<a href="C_AlertsNonActivity.aspx" >Non Activity Login Alert</a>'
var menuC17=new Array()
menuC17[0]='<a href="C_SettingPersonal.aspx" >Personal</a>'
menuC17[1]='<a href="C_SettingPassword.aspx" >Password</a>'
var menuC20=new Array()
menuC20[0]='<a href="C_AdvancedSearch.aspx" >Advanced Search</a>'

// Corporate USER END

// INS  USER START
//INS User
var menuINS11=new Array()
menuINS11[0]='<a href="INSInbox.aspx" >Mail Box</a>'
//INS User
var menuINS13=new Array()
menuINS13[0]='<a href="INSLoginTrail.aspx" >Login Trail</a>'
menuINS13[1]='<a href="INSTransactionTrail.aspx" >Transaction Trail</a>'

var menuINS16=new Array()
menuINS16[0]='<a href="INSAlertsWorkload.aspx" >Work Load Alerts</a>'
menuINS16[1]='<a href="INSAlertsNonActivity.aspx" >Non Activity Login Alert</a>'
var menuINS17=new Array()
menuINS17[0]='<a href="INSSettingPersonal.aspx" >Personal</a>'
menuINS17[1]='<a href="INSSettingPassword.aspx" >Password</a>'
var menuINS20=new Array()
menuINS20[0]='<a href="INSAdvancedSearch.aspx" >Advanced Search</a>'

// INS ADMIN USER END

// DC  USER START
//DC User
var menuDC11=new Array()
menuDC11[0]='<a href="DCInbox.aspx" >Mail Box</a>'
//DC User
var menuDC13=new Array()
menuDC13[0]='<a href="DCLoginTrail.aspx" >Login Trail</a>'
menuDC13[1]='<a href="DCTransactionTrail.aspx" >Transaction Trail</a>'

var menuDC16=new Array()
menuDC16[0]='<a href="DCAlertsWorkload.aspx" >Work Load Alerts</a>'
menuDC16[1]='<a href="DCAlertsNonActivity.aspx" >Non Activity Login Alert</a>'
var menuDC17=new Array()
menuDC17[0]='<a href="DCSettingPersonal.aspx" >Personal</a>'
menuDC17[1]='<a href="DCSettingPassword.aspx" >Password</a>'
var menuDC20=new Array()
menuDC20[0]='<a href="DCAdvancedSearch.aspx" >Advanced Search</a>'
// DC  USER END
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