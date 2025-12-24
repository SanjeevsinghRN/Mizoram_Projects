<SCRIPT language=JavaScript>

<!--
var data = "Remedinet Technologies:Inspiring Innovations"// Message to be display
var limit="                                  ";// define bounce limit
var message1="";
var direction = "left";
var speed = 95;

function bounce()
{
if (direction == "left")
  {
    message2=message1.substring(2,message1.length)+"  ";
    window.status=message2;
    setTimeout("bounce();",speed);
    message1=message2;
    if (message1.substring(0,1) == "*")
     direction="right";
  }
else
  {
    message2="  "+message1.substring(0,message1.length-2);
    window.status=message2;
    setTimeout("bounce();",speed);
    message1=message2;
    if (message1.substring(message1.length-1,message1.length) == "*")
     direction="left";
  }
}
bounce()
// -->
</SCRIPT>
