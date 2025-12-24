// JScript File - For HCOMM   
  
function CharacterValidate()
{
	var keyCode = window.event.keyCode;
	if(keyCode >= 97 && keyCode <= 122)
	{
	    return true;
	}
	else if(keyCode == 32 || keyCode == 46)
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
	
function DigitValidate()
{
	
	var keyCode = window.event.keyCode;
	if(keyCode >= 48 && keyCode <= 57 )
	{
	    return true;
	}
	else
	{
		return false;
	}
}

function MobileNoValidate()
{
	var keyCode = window.event.keyCode;
	if(keyCode >= 48 && keyCode <= 57 )
	{
	    return true;
	}
	else if(keyCode == 43 || keyCode == 44 || keyCode == 45 || keyCode == 47 || keyCode == 32)
	{
	    return true;
	}
	else
	{
		return false;
	}
}

function FloatingPointNoValidate()
{
	var keyCode = window.event.keyCode;
	if(keyCode >= 48 && keyCode <= 57 )
	{
	    return true;
	}
	else if(keyCode == 46)
	{
	    return true;
	}
	else
	{
		return false;
	}
}
						
