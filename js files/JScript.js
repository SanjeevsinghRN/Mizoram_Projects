// JScript File
<script type="text/javascript">

        
		
		function UserNameNullVaidator()
		{
		 var username=document.getElementById('<%=TextUserName.ClientID%>').value;
		     if(username.length<1)
		     {
		     alert("Enter Desired Login Name ");
		     return false;
		     }
		}
		
		
		function CharacterValidate()
		{
			var keyCode = window.event.keyCode;
			if(keyCode >= 97 && keyCode <= 122)
			{
			return true;
			}
			else if(keyCode == 32)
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
			else if(keyCode == 43 || keyCode == 45)
			{
			    return true;
			}
			else
			{
				return false;
			}
		}
		function CharacterDigitValidate()
		{
		    var keyCode = window.event.keyCode;
			if(keyCode >= 97 && keyCode <= 122)
			{
			return true;
			}else if(keyCode == 32)
			{
			return true;
			}
			else if(keyCode >= 65 && keyCode <= 90)
			{
			return true;
			}
		    else if(keyCode >= 48 && keyCode <= 57 )
		    {
		    return true;
		    }
		    else
		    {
		    return false;
		    }
	    }	
	    function LoginIDValidate()
		{			
			var keyCode = window.event.keyCode;
			if(keyCode >= 97 && keyCode <= 122)
			{
			return true;
			}else if(keyCode >= 48 && keyCode <= 57)
			{
			return true;
			}
			else if(keyCode >= 65 && keyCode <= 90)
			{
			return true;
			} 
			else if(keyCode ==46)
			{
			return true;
			} 
			else if(keyCode ==095)
			{
			return true;
			} 
			else
			{
				return false;
			}		
		}
		
		function UserIDLengthValidate()
		{
		    
		    var userid = document.getElementById("<%=TextUserName.ClientID%>").value;   
		    
		    if(userid.length < 5)
		    {
		        alert("UserID should contain more than 5 characters");
		        return false;
		    }
		    else if(userid.length >=30)
		    {
		        alert("UserID should contain maximum 30 characters");
		        return false;
		    }
		    else
		    {
		        PasswordLengthValidate();
		        return true;
		    }
		    
	    }
	    function PasswordLengthValidate()
		{
		    
		    var password = document.getElementById("<%=TextPassword.ClientID%>").value;   
		    
		    if(password.length < 5)
		    {
		        alert("Password should contain minimum 5 characters");
		        return false;
		    }
		    else if(password.length >=20)
		    {
		        alert("Password should contain maximum 20 characters");
		        return false;
		    }
		    else
		    {
		        PasswordMismatch();
		        return true;
		    }
	    }
	    function PasswordMismatch()
	    {
	        var password = document.getElementById("<%=TextPassword.ClientID%>").value;
	        var repassword = document.getElementById("<%=TextRePassword.ClientID%>").value;
	        
	        if(password == repassword)
	        {
	            return true;
	        }
	        else
	        {
	            alert("Password doesn't match");
	            return false;
	        }
	    }
	    
	    function validate()
{
      if (document.getElementById("<%=TextFirstName.ClientID%>").value=="")
      {
                 alert("Enter Your First Name ");
                 document.getElementById("<%=TextFirstName.ClientID%>").focus();
                 return false;
      }
     if (document.getElementById("<%=TextLastName.ClientID%>").value=="")
      {
                 alert("Enter Last Name ");
                 document.getElementById("<%=TextLastName.ClientID%>").focus();
                 return false;
      }
      if (document.getElementById("<%=TextUserName.ClientID%>").value=="")
      {
                 alert("Enter Login Name ");
                 document.getElementById("<%=TextUserName.ClientID%>").focus();
                 return false;
      }
      if (document.getElementById("<%=TextPassword.ClientID%>").value=="")
      {
                 alert("Choose a Password ");
                 document.getElementById("<%=TextPassword.ClientID%>").focus();
                 return false;
      }
      if (document.getElementById("<%=TextRePassword.ClientID%>").value=="")
      {
                 alert("Re-Enter the password ");
                 document.getElementById("<%=TextRePassword.ClientID%>").focus();
                 return false;
      }
      if (document.getElementById("<%=DdlSecQ.ClientID%>").value=="Select One")
           {
                 alert("Select a Security Question ");
                 document.getElementById("<%=DdlSecQ.ClientID%>").focus();
                 return false;
      }
      if (document.getElementById("<%=TextAns.ClientID%>").value=="")
      {
                 alert("Enter the Security Answer ");
                 document.getElementById("<%=TextAns.ClientID%>").focus();
                 return false;
      }
      if (document.getElementById("<%=txtFromDate.ClientID%>").value=="")
      {
                 alert("Enter the Date of Birth ");
                 document.getElementById("<%=txtFromDate.ClientID%>").focus();
                 return false;
      }
      if (document.getElementById("<%=TextCity.ClientID%>").value=="")
      {
                 alert("Select Your City ");
                 document.getElementById("<%=TextCity.ClientID%>").focus();
                 return false;
      }
      if (document.getElementById("<%=DdlCountry.ClientID%>").value=="Select Country")
      {
                 alert("Select Your Country ");
                 document.getElementById("<%=DdlCountry.ClientID%>").focus();
                 return false;
      }
      
      if (document.getElementById("<%=TextMobile.ClientID%>").value=="")
      {
                 alert("Enter Mobile Number");
                 document.getElementById("<%=TextMobile.ClientID%>").focus();
                 return false;
      }
      
      
      UserIDLengthValidate();
       
}
			</script>				
		
