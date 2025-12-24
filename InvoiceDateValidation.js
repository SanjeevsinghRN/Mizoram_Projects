
var dtCh= "/";
var minYear=1900;
var maxYear=9999;
function isInteger(s)
{
	var i;
    for (i = 0; i < s.length; i++)
    {        
        var c = s.charAt(i);
        if (((c < "0") || (c > "9"))) return false;
    }   
    return true;
}
function stripCharsInBag(s, bag)
{
	var i;
    var returnString = "";   
    for (i = 0; i < s.length; i++)
    {   
        var c = s.charAt(i);
        if (bag.indexOf(c) == -1) returnString += c;
    }
    return returnString;
}
function daysInFebruary (year)
{
    return (((year % 4 == 0) && ( (!(year % 100 == 0)) || (year % 400 == 0))) ? 29 : 28 );
}
function DaysArray(n) 
{
	for (var i = 1; i <= n; i++) 
	{
		this[i] = 31
		if (i==4 || i==6 || i==9 || i==11) {this[i] = 30}
		if (i==2) {this[i] = 29}
    } 
    return this
}
function isDate1(dtStr)
{
	var daysInMonth = DaysArray(12)
	var pos1=dtStr.indexOf(dtCh)
	var pos2=dtStr.indexOf(dtCh,pos1+1)
	var strDay=dtStr.substring(0,pos1)
	var strMonth=dtStr.substring(pos1+1,pos2)
	var strYear=dtStr.substring(pos2+1)
	strYr=strYear
	if (strDay.charAt(0)=="0" && strDay.length>1) strDay=strDay.substring(1)
	if (strMonth.charAt(0)=="0" && strMonth.length>1) strMonth=strMonth.substring(1)
	for (var i = 1; i <= 3; i++) 
	{
		if (strYr.charAt(0)=="0" && strYr.length>1) strYr=strYr.substring(1)
	}
	month=parseInt(strMonth)
	day=parseInt(strDay)
	year=parseInt(strYr)
	if (pos1==-1 || pos2==-1)
	{
		alert("The date format should be : dd/mm/yyyy")
		return false
	}
	if (strMonth.length<1 || month<1 || month>12 || strMonth.length>2)
	{
		alert("Please enter a valid month")
		return false
	}
	if (strDay.length<1 || day<1 || day>31 || (month==2 && day>daysInFebruary(year)) || day > daysInMonth[month] || strDay.length>2)
	{
		alert("Please enter a valid day")
		return false
	}
	if (strYear.length != 4 || year==0 || year<minYear || year>maxYear)
	{
		alert("Please enter a valid 4 digit year between "+minYear+" and "+maxYear)
		return false
	}
	if (dtStr.indexOf(dtCh,pos2+1)!=-1 || isInteger(stripCharsInBag(dtStr, dtCh))==false)
	{
		alert("Please enter a valid date")
		return false
	}
    return true;
}

function numcharvalidate(eventRef)
{
 var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
 var returnValue = false;
 if ( ((keyCode >= 65) && (keyCode <= 90)) ||
      ((keyCode >= 97) && (keyCode <= 122))||(keyCode ==8)||((keyCode >= 48 && keyCode <= 57 ))
      
       )
         returnValue = true;

 if ( navigator.appName.indexOf('Microsoft') != -1 )
  window.event.returnValue = returnValue;

 return returnValue;
}
	
	
function charactervalidate(eventRef)
{
 var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
 var returnValue = false;
 if ( ((keyCode >= 65) && (keyCode <= 90)) ||
      ((keyCode >= 97) && (keyCode <= 122))||(keyCode ==8)||((keyCode == 32 || keyCode == 46))
      
       )
         returnValue = true;

 if ( navigator.appName.indexOf('Microsoft') != -1 )
  window.event.returnValue = returnValue;

 return returnValue;
}

function AmountValidate(eventRef)
{ 
    var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
	if(keyCode >= 48 && keyCode <= 57 )
	{
	return true;
	}
	if(keyCode == 8 || keyCode == -1 ||keyCode == 46)
	{
	return true;
	}
	else
	{
		return false;
	} 
}

function compareDate(fromDate,toDate)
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
 alert("Invoice Start Date should be greater than Service Start Date"); 
 return false;
}

}






function maxdatecalc(maxval,date1,date2)
{
if(date1)
 {  
 if(date1.value.length>3&&date2.value.length>3)
 {
 var array1=date1.value.split("/");
 var array2=date2.value.split("/");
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
 
 if(daysDifference < parseInt(maxval,10))
 {
 alert("Difference between Service Start Date and End Date should be atleast 1 Month !! ");
 date2.value="";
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
}
