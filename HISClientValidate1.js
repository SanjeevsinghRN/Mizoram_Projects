// JScript File - For hComm   

function CharacterValidate(eventRef)
{
	var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
	if(keyCode >= 97 && keyCode <= 122)
	{
	return true;
	}else if(keyCode == 32||keyCode == 8 || keyCode == -1 )
	{
	return true;
	}
	else if(keyCode >= 65 && keyCode <= 90)
	{
	return true;
	} 
	else
	{
	return false;
	}
}
			
function DigitValidate(eventRef)
{	
	var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
	if(keyCode >= 48 && keyCode <= 57 )
	{
	return true;
	}
	if(keyCode == 8 || keyCode == -1 )
	{
	return true;
	}
	else
	{
	return false;
	}
}
	
function MobileNoValidate(eventRef)
{	
	var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
	if(keyCode >= 48 && keyCode <= 57 )
	{
	 return true;
	}
	else if(keyCode == 43 || keyCode == 45||keyCode == 8 || keyCode == -1)
	{
	 return true;
	}
	else
	{
	return false;
	}
}
	
function FloatNoValidate(eventRef)
{	
	var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
	if(keyCode >= 48 && keyCode <= 57 )
	{
	return true;
	}
	if(keyCode == 8 || keyCode == 46 || keyCode == -1 )
	{
	return true;
	}
	else
	{
	return false;
	}
}

function validateSearchInput(input)
{
var str="<";
var str1="/>";
var str2="--";
var str3=";";
var str4="%";
var str5="*";
var str6="[";
     
if((input.indexOf(str)>=0)||(input.indexOf(str1)>=0)||(input.indexOf(str2)>=0)||(input.indexOf(str3)>=0)||(input.indexOf(str4)>=0)||(input.indexOf(str5)>=0)||(input.indexOf(str6)>=0))
{
alert("Invalid Search Input !!");
return false;
}
return true;
}