// JScript File


function openModal(url,width,height)
{
    var args;
    if (width == '' || width == null) {width = 450;}
    if (height == '' || height == null) {height = 350;}
    var winSettings = "center:yes;resizable:no;dialogHeight:"+height+"px;dialogWidth:"+width+"px;scroll:no;status:no"
    var args = window.showModalDialog(url, args, winSettings);    
    return args;
}

function openValidationModal()
{
    var args;
    var url = '../Common/ValidationMessages.aspx';
    var width = 550;
    var height = 300;
    if (width == '' || width == null) {width = 450;}
    if (height == '' || height == null) {height = 350;}
    var winSettings = "center:yes;resizable:no;dialogHeight:"+height+"px;dialogWidth:"+width+"px;scroll:no;status:no;left:150px;top:200px;"
    var args = window.showModalDialog(url, args, winSettings);    
    return args;
}

function trapReturnKey(e)
{
    var iKeyCode = 0;
    if (window.event) iKeyCode = window.event.keyCode
    else if (e) iKeyCode = e.which;
    if (iKeyCode == 13)
    {
        e.returnValue = false; 
        e.cancel = true;
    }
}

function trapNonNumericKeys(e,x)
{
    var iKeyCode = 0;
    if (window.event) iKeyCode = window.event.keyCode
    else if (e) iKeyCode = e.which;
    if (iKeyCode < 48 || iKeyCode > 57)
    {
        e.returnValue = false; 
        e.cancel = true;
    }
}

function IsNumeric(sText)
{
    var ValidChars = "-0123456789.";
    var MinusSign = "-";
    var DecimalSign = ".";
    var IsNumber = true;
    var Char;
    var signCount = 0;
    var decimalCount = 0;

    sText = Trim(sText);
    for (i = 0; i < sText.length && IsNumber == true; i++)
    { 
        Char = sText.charAt(i); 
        if (ValidChars.indexOf(Char) == -1) 
        {
            IsNumber = false;
        }
        if (MinusSign.indexOf(Char) != -1)
        {
            signCount = signCount + 1;
            
            //If the minus sign is not the first character or the last character
            if (i > 0 && i != sText.length-1)
            {
                IsNumber = false;
            }
        }
        if (DecimalSign.indexOf(Char) != -1)
        {
            decimalCount = decimalCount + 1;
        }
    }
    if (signCount > 1 || decimalCount > 1)
    {
        IsNumber = false;
    }
    return IsNumber;
}

function Trim(stringToTrim)
{
    return stringToTrim.replace(/\s+$/, "");
}

 function limitText(limitField, limitNum) {
   
                if (limitField.value.length > limitNum) {
                    limitField.value = limitField.value.substring(0, limitNum);
                }
            }

function DecimalField(field, noOfChars)
    {
        if (((field.value.indexOf(".")) != -1) && (window.event.keyCode == 46)) 
        {
            window.event.keyCode = null;

        }
        if ((event.keyCode >= 48 && event.keyCode <= 57)  || event.keyCode == 46 )
            var index = field.value.indexOf("."); 
            if (index == -1)
            {
                return true;
            }
            else if (index > 0)
            {
                var sub = field.value.substring(index+1);
                if (sub.length <= noOfChars-1)
                {
                     return true;
                }
                else
                {
                    window.event.keyCode = null;
                    return false;
                }
            }
        else
        {
                    event.keyCode = 0;
                    return false;
        }
    }
        
     
      function OnlyNumbers()
        {
        if (!((event.keyCode >= 48 && event.keyCode <= 57)))
	        {
	         return false;
	        }
	         else
	        {
	         return true;	 
	        }	
        }
     
    function PageOpen(url)
    {
     
        var winleft = 0 //parseInt(screenwidth/2) - (winwidth/2) - adjustedleft//optional
        var wintop = 0 //parseInt(screenheight/2) - (winheight/2) - adjustedheight
        parentwin = window.self;
        winwidth = screen.availWidth - 360;
        winheight = screen.availHeight - 260;
        var leftMargin=200;
        var topMargin=150;
        parentwin.opener = window.self;
        var win = window.open(url,'_dialog','width=' + winwidth + ',height=' +winheight+',left='+ leftMargin+',top='+ topMargin+',status=false'+',scrollbars=true',false)
        return false;
        
    }
    
    function IsDecimalNumber()
     {     
        if (!((event.keyCode >= 48 && event.keyCode <= 57) || (event.keyCode==46) || (event.keyCode==45)))
		{
		    return false;
		}
		else
		{
		    return true;	 
		}	
     }
    
    
    function DecimalField(field, noOfChars)
    {
        if (((field.value.indexOf(".")) != -1) && (window.event.keyCode == 46)) 
        {
            window.event.keyCode = null;

        }
        if ((event.keyCode >= 48 && event.keyCode <= 57)  || event.keyCode == 46 )
            var index = field.value.indexOf("."); 
            if (index == -1)
            {
                return true;
            }
            else if (index > 0)
            {
                var sub = field.value.substring(index+1);
                if (sub.length <= noOfChars-1)
                {
                     return true;
                }
                else
                {
                    window.event.keyCode = null;
                    return false;
                }
            }
        else
        {
                    event.keyCode = 0;
                    return false;
        }
    }

    function extractNumber(obj, decimalPlaces, allowNegative)
{
	var temp = obj.value;
	
	// avoid changing things if already formatted correctly
	var reg0Str = '[0-9]*';
	if (decimalPlaces > 0) {
		reg0Str += '\\.?[0-9]{0,' + decimalPlaces + '}';
	} else if (decimalPlaces < 0) {
		reg0Str += '\\.?[0-9]*';
	}
	reg0Str = allowNegative ? '^-?' + reg0Str : '^' + reg0Str;
	reg0Str = reg0Str + '$';
	var reg0 = new RegExp(reg0Str);
	if (reg0.test(temp)) return true;

	// first replace all non numbers
	var reg1Str = '[^0-9' + (decimalPlaces != 0 ? '.' : '') + (allowNegative ? '-' : '') + ']';
	var reg1 = new RegExp(reg1Str, 'g');
	temp = temp.replace(reg1, '');

	if (allowNegative) {
		// replace extra negative
		var hasNegative = temp.length > 0 && temp.charAt(0) == '-';
		var reg2 = /-/g;
		temp = temp.replace(reg2, '');
		if (hasNegative) temp = '-' + temp;
	}
	
	if (decimalPlaces != 0) {
		var reg3 = /\./g;
		var reg3Array = reg3.exec(temp);
		if (reg3Array != null) {
			// keep only first occurrence of .
			//  and the number of places specified by decimalPlaces or the entire string if decimalPlaces < 0
			var reg3Right = temp.substring(reg3Array.index + reg3Array[0].length);
			reg3Right = reg3Right.replace(reg3, '');
			reg3Right = decimalPlaces > 0 ? reg3Right.substring(0, decimalPlaces) : reg3Right;
			temp = temp.substring(0,reg3Array.index) + '.' + reg3Right;
		}
	}
	
	obj.value = temp;
}

function blockNonNumbers(obj, e, allowDecimal, allowNegative)
{
	var key;
	var isCtrl = false;
	var keychar;
	var reg;
		
	if(window.event) {
		key = e.keyCode;
		isCtrl = window.event.ctrlKey
	}
	else if(e.which) {
		key = e.which;
		isCtrl = e.ctrlKey;
	}
	
	if (isNaN(key)) return true;
	
	keychar = String.fromCharCode(key);
	
	// check for backspace or delete, or if Ctrl was pressed
	if (key == 8 || key == 13 || isCtrl)
	{
		return true;
	}

	reg = /\d/;
	var isFirstN = allowNegative ? keychar == '-' && obj.value.indexOf('-') == -1 : false;
	var isFirstD = allowDecimal ? keychar == '.' && obj.value.indexOf('.') == -1 : false;
	
	return isFirstN || isFirstD || reg.test(keychar);
}

function AllowNumericWithDefaultButton(obj, e, allowDecimal, allowNegative, buttonName)
{
	var key;
	var isCtrl = false;
	var keychar;
	var reg;
	var bt ;
	
		
	if(window.event) {
		key = e.keyCode;
		isCtrl = window.event.ctrlKey
	}
	else if(e.which) {
		key = e.which;
		isCtrl = e.ctrlKey;
	}
	
	if (isNaN(key)) return true;
	
	keychar = String.fromCharCode(key);
	
	// check for backspace or delete, or if Ctrl was pressed
	if (key == 8 || isCtrl)
	{
		return true;
	}
	if (key == 13)
	{
    	if ((buttonName != null) && (buttonName !=''))
    	{
    	    var btName = buttonName 
            bt =document.getElementById(btName); 

	        if (bt)
	        {
                bt.click(); 
                return false; 
            }
	   
	   }
	   else
	   {
            return true; 
	   }
	}

	reg = /\d/;
	var isFirstN = allowNegative ? keychar == '-' && obj.value.indexOf('-') == -1 : false;
	var isFirstD = allowDecimal ? keychar == '.' && obj.value.indexOf('.') == -1 : false;
	
	return isFirstN || isFirstD || reg.test(keychar);
}

function SetIconStyle(toolbarItem,width,visibility)
{        
    if (toolbarItem != null)
    {
        var element = toolbarItem.Element;
        
        if (element != null)
        {
            element.style.display = visibility;        
            element.style.cursor = 'hand';
            if (width != '')
            {            
                element.style.width = width;
            }
        }
    }
}

function clickButton(e, buttonid){ 
      var evt = e ? e : window.event;
      var bt = document.getElementById(buttonid);
      if (bt){ 
          if (evt.keyCode == 13){ 
                bt.click(); 
                return false; 
          } 
      } 
}

function WARP_InitializePanel(oPanel)
   {

    oPanel.getProgressIndicator().setImageUrl("../Images/loading.gif");

   }
  
  
function numericKeypress(e,obj,isDecimal,isNegative,precision,scale)
{
	// get decimal character and determine if negatives are allowed
	// set decimal point
	var decimal = (isDecimal === false) ? "" : ".";
	// allow negatives
	var negative = (isNegative === true) ? true : false;	
	// get the key that was pressed
	var key = e.charCode ? e.charCode : e.keyCode ? e.keyCode : 0;
	// allow enter/return key (only when in an input box)
	if(key == 13 && $(obj).nodeName.toLowerCase() == "input")
	{
		return true;
	}
	else if(key == 13)
	{
		return false;
	}
	var allow = false;
	// allow Ctrl+A
	if((e.ctrlKey && key == 97 /* firefox */) || (e.ctrlKey && key == 65) /* opera */) { return true; }
	// allow Ctrl+X (cut)
	if((e.ctrlKey && key == 120 /* firefox */) || (e.ctrlKey && key == 88) /* opera */) { return true; }
	// allow Ctrl+C (copy)
	if((e.ctrlKey && key == 99 /* firefox */) || (e.ctrlKey && key == 67) /* opera */) { return true; }
	// allow Ctrl+Z (undo)
	if((e.ctrlKey && key == 122 /* firefox */) || (e.ctrlKey && key == 90) /* opera */) { return true; }
	// allow or deny Ctrl+V (paste), Shift+Ins
	if((e.ctrlKey && key == 118 /* firefox */) || (e.ctrlKey && key == 86) /* opera */ ||
	  (e.shiftKey && key == 45)) { return true; }
	// if a number was not pressed
	if(key < 48 || key > 57)
	{
	  var value = $(obj).val();
		/* '-' only allowed at start and if negative numbers allowed */
		if(value.indexOf("-") !== 0 && negative && key == 45 && (value.length === 0 || parseInt(getSelectionStart($(obj)), 10) === 0)) { return true; }
		/* only one decimal separator allowed */
		if(decimal && key == decimal.charCodeAt(0) && value.indexOf(decimal) != -1)
		{
			allow = false;
		}
		// check for other keys that have special purposes
		if(
			key != 8 /* backspace */ &&
			key != 9 /* tab */ &&
			key != 13 /* enter */ &&
			key != 35 /* end */ &&
			key != 36 /* home */ &&
			key != 37 /* left */ &&
			key != 39 /* right */ &&
			key != 46 /* del */
		)
		{
			allow = false;
		}
		else
		{
			// for detecting special keys (listed above)
			// IE does not support 'charCode' and ignores them in keypress anyway
			if(typeof e.charCode != "undefined")
			{
				// special keys have 'keyCode' and 'which' the same (e.g. backspace)
				if(e.keyCode == e.which && e.which !== 0)
				{
					allow = true;
					// . and delete share the same code, don't allow . (will be set to true later if it is the decimal point)
					//if(e.which == 46) { allow = false; }
				}
				// or keyCode != 0 and 'charCode'/'which' = 0
				else if(e.keyCode !== 0 && e.charCode === 0 && e.which === 0)
				{
					allow = true;
				}
			}
		}
		// if key pressed is the decimal and it is not already in the field
		if(decimal && key == decimal.charCodeAt(0))
		{
			if(value.indexOf(decimal) == -1)
			{
				allow = true;
			}			
		}
	}
	//if a number key was pressed.
	else
	{
		// If scale >= 0, make sure there's only <scale> characters
		// after the decimal point.
		if(parseInt(scale) >= 0)
		{
			var decimalPosition = $(obj).val().indexOf(decimal);
			//If there is a decimal.
			if (decimalPosition >= 0)
			{
				decimalsQuantity = $(obj).val().length - decimalPosition - 1;
				//If the cursor is after the decimal.
				if (getSelectionStart(obj) > decimalPosition)
					allow = decimalsQuantity < parseInt(scale);
				else
				{
					integersQuantity = ($(obj).val().length - 1) - decimalsQuantity;
					//If precision > 0, integers and decimals quantity should not be greater than precision
					if (integersQuantity < (parseInt(precision) - parseInt(scale)))
						allow = true;
					else
						allow = false;
				}
			}
			//If there is no decimal
			else {
				if (parseInt(precision) > 0)
					allow = $(obj).val().replace(decimal, "").length < parseInt(precision) - parseInt(scale);
				else
					allow = true;
			}
		}
		else
			// If precision > 0, make sure there's not more digits than precision
			if (parseInt(precision) > 0)
				allow = $(obj).val().replace(decimal, "").length < parseInt(precision);
			else
				allow = true;
		}
	return allow;
}

function getSelectionStart(o)
{
	if (o.createTextRange)
	{
		var r = document.selection.createRange().duplicate();
		r.moveEnd('character', o.value.length);
		if (r.text === '') { return o.value.length; }
		return o.value.lastIndexOf(r.text);
	} else { return o.selectionStart; }
}

// set the selection, o is the object (input), p is the position ([start, end] or just start)
function setSelection(o, p)
{
	// if p is number, start and end are the same
	if(typeof p == "number") { p = [p, p]; }
	// only set if p is an array of length 2
	if(p && p.constructor == Array && p.length == 2)
	{
		if (o.createTextRange)
		{
			var r = o.createTextRange();
			r.collapse(true);
			r.moveStart('character', p[0]);
			r.moveEnd('character', p[1]);
			r.select();
		}
		else if(o.setSelectionRange)
		{
			o.focus();
			o.setSelectionRange(p[0], p[1]);
		}
	}
}

// Sanjeev Singh Changes 
function showCustomAlert(type, title, message, subtext, buttonText) {
	const container = document.getElementById("CustomAlert");
	const icon = document.getElementById("CustomAlertIcon");
	const titleEl = document.getElementById("CustomAlertTitle");
	const msgEl = document.querySelector(".custom-alert-message");
	const subtextEl = document.querySelector(".custom-alert-subtext");
	const btn = document.getElementById("CustomAlertBtn");

	// Reset previous styles
	icon.className = "custom-alert-icon";
	titleEl.className = "fw-bold";
	btn.className = "btn rounded-pill px-4";

	// Apply alert styles by type
	if (type === 'success') {
		icon.innerHTML = '<i class="fas fa-check-circle fa-beat" style="font-size: 50px !important; color: #28a745;"></i>';
		titleEl.classList.add("text-success");
		btn.classList.add("btn-success");
	} else if (type === 'danger' || type === 'error') {
		icon.innerHTML = '<i class="fas fa-times-circle fa-shake" style="font-size: 50px !important; color: #dc3545;"></i>';
		titleEl.classList.add("text-danger");
		btn.classList.add("btn-danger");
	} else if (type === 'warning') {
		icon.innerHTML = '<i class="fas fa-exclamation-triangle fa-bounce" style="font-size: 50px !important; color: #ffc107;"></i>';
		titleEl.classList.add("text-warning");
		btn.classList.add("btn-warning");
	} else if (type === 'info') {
		icon.innerHTML = '<i class="fas fa-info-circle gradient-icon" style="font-size: 50px !important; " ></i>';
		titleEl.classList.add("gradient-icon");
		btn.classList.add("btn-gradient-icon");
	}

	// Set dynamic content
	titleEl.innerText = title;
	msgEl.innerHTML = message;
	subtextEl.innerHTML = subtext;
	btn.innerText = buttonText;

	// Show alert
	container.classList.remove("d-none");

	// Close button action
	btn.onclick = function () {
		container.classList.add("d-none");
	};
}
function showCustomAlert_COM(type, title, message, subtext, buttonText, callback) {
	const container = document.getElementById("CustomAlert");
	const icon = document.getElementById("CustomAlertIcon");
	const titleEl = document.getElementById("CustomAlertTitle");
	const msgEl = document.querySelector(".custom-alert-message");
	const subtextEl = document.querySelector(".custom-alert-subtext");
	const btn = document.getElementById("CustomAlertBtn");
	container.classList.remove("d-none");
	// Reset previous styles
	icon.className = "custom-alert-icon";
	titleEl.className = "fw-bold";
	btn.className = "btn rounded-pill px-4";

	// Apply alert styles by type
	if (type === 'success') {
		icon.innerHTML = '<i class="fas fa-check-circle fa-beat" style="font-size: 50px !important; color: #28a745;"></i>';
		titleEl.classList.add("text-success");
		btn.classList.add("btn-success");
	} else if (type === 'danger' || type === 'error') {
		icon.innerHTML = '<i class="fas fa-times-circle fa-shake" style="font-size: 50px !important; color: #dc3545;"></i>';
		titleEl.classList.add("text-danger");
		btn.classList.add("btn-danger");
	} else if (type === 'warning') {
		icon.innerHTML = '<i class="fas fa-exclamation-triangle fa-bounce" style="font-size: 50px !important; color: #ffc107;"></i>';
		titleEl.classList.add("text-warning");
		btn.classList.add("btn-warning");
	} else if (type === 'info') {
		icon.innerHTML = '<i class="fas fa-info-circle gradient-icon" style="font-size: 50px !important;"></i>';
		titleEl.classList.add("gradient-icon");
		btn.classList.add("btn-gradient-icon");
	}

	// Set dynamic content
	titleEl.innerText = title;
	msgEl.innerHTML = formatMessage(message) ;
	subtextEl.innerHTML = subtext;
	btn.innerText = buttonText;

	// Show alert
	container.classList.remove("d-none");

	// Close button action
	btn.onclick = function () {
		container.classList.add("d-none");
		if (typeof callback === 'function') {
			callback(); // ✅ Execute the callback after closing
		}
	};
}
function formatMessage(input) {
	const items = input.split('~').filter(item => item.trim() !== '');
	let html = "Thank you for your request.<ul style='list-style-type:none;padding:0;'>";
	items.forEach(item => {
		html += `<li><span class='form-label small'>${item.trim()}</span></li>`;
	});
	html += "</ul>";
	return html;
}
function HandleNumberInput(e, input, maxLength) {
	e = e || window.event;
	let eventType = e.type;
	if (eventType === "keypress") {
		let charCode = e.which || e.keyCode;
		let isDigit = (charCode >= 48 && charCode <= 57);
		if (!isDigit) return false;
		if (input.value.length >= maxLength) return false;
		return true;
	}
	if (eventType === "keyup") {
		if (input.value.length >= maxLength) return false;
		return true;
	}
	if (eventType === "paste") {
		let clipboardData = (e.clipboardData || window.clipboardData);
		let pastedData = clipboardData.getData('Text');
		if (/^\d+$/.test(pastedData) && (input.value.length + pastedData.length) <= maxLength) {
			return true;
		} else {
			e.preventDefault();
			return false;
		}
	}
	if (eventType === "drop") {
		let droppedData = e.dataTransfer.getData('Text');
		if (/^\d+$/.test(droppedData) && (input.value.length + droppedData.length) <= maxLength) {
			return true;
		} else {
			e.preventDefault();
			return false;
		}
	}

	return true;
}