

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

function echeck(str) 
{
	var at="@"
	var dot="."
	var lat=str.indexOf(at)
	var lstr=str.length
	var ldot=str.indexOf(dot)
	if (str.indexOf(at)==-1){
	 alert("Invalid E-mail ID")
	 return false
	}
	if (str.indexOf(at)==-1 || str.indexOf(at)==0 || str.indexOf(at)==lstr){
	 alert("Invalid E-mail ID")
	 return false
	}
	if (str.indexOf(dot)==-1 || str.indexOf(dot)==0 || str.indexOf(dot)==lstr){
	 alert("Invalid E-mail ID")
	 return false
	}
	 if (str.indexOf(at,(lat+1))!=-1){
	 alert("Invalid E-mail ID")
	 return false
	 }
	 if (str.substring(lat-1,lat)==dot || str.substring(lat+1,lat+2)==dot){
	 alert("Invalid E-mail ID")
	 return false
	 }
	 if (str.indexOf(dot,(lat+2))==-1){
	 alert("Invalid E-mail ID")
	 return false
	 }		
	 if (str.indexOf(" ")!=-1){
	 alert("Invalid E-mail ID")
	 return false
	 }
	 return true					
}
	
function ValidateFromToDate(date1,date2)
{ 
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
 return false;
 }
 else
 {
 return true;
 } 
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
 	
	 store = new Array(9); 
 	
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
     return numName + " Only";
 }
 
 function FileExtVal(control)
 {
 var regexpr=/(.JPG|.JPEG|.GIF|.PDF|.jpeg|.jpg|.gif|.pdf)$/;
 var flag=true;
 for(i=0;i<control.length;i++)
 { 
 if(document.getElementById(control[i]))
 {
 if(document.getElementById(control[i]).value.length>3)
 {
 if (document.getElementById(control[i]).value.search(regexpr)==-1) 
 {
 flag=false;
 break;
 }
 } 
 }
 } 
 if(!flag)
 {
 alert("Only pdf, jpg and gif File Format is Allowed !!");
 return false;
 }
 else
 {
 return true;
 }
 }