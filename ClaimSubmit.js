
function ClaimBillCalculate(control)
{
var total=0;
for(var i=0;i<control.length;i++)
{ 
value1=control[i];
if(value1.length>0)
{
total=parseFloat(total)+parseFloat(value1);
}
}
return total;
}
function NumValidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
var returnValue = false;
if((keyCode >= 48 && keyCode <= 57)||(keyCode == 8))
returnValue = true;
if ( navigator.appName.indexOf('Microsoft') != -1 )
window.event.returnValue = returnValue;
return returnValue;
}

function validatedate1(fromDate,toDate)
{
 var array1=fromDate.split("/");
 var array2=toDate.split("/");
 
 var month1=array1[1];
 var day1=array1[0];
 var year1=array1[2];
 var month2=array2[1];
 var day2=array2[0];
 var year2=array2[2];
 var flag=false;

 if(parseInt(year1,10)<parseInt(year2,10))
 {
 return true;
 }
 else if(parseInt(year1,10)==parseInt(year2,10))
 {
 if(parseInt(month1,10)<parseInt(month2,10))
 {
 return true;
 }
 else if(parseInt(month1,10)==parseInt(month2,10))
 {
 if(parseInt(day1,10)<parseInt(day2,10))
 {
  return true;
 }
 else
 {
  flag=true;
 }
 }
 else
 {
  flag=true;
 }
}
else
{
 flag=true;
}
if(flag)
{ 
 return false;
}

}