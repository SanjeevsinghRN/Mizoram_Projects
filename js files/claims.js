
        function TriggerFileUploadClick(id)
        {
            $.clientID(id).click();
        }
        function TriggerGridFileUploadClick(id)
        {
            $("#"+id).click();
        }   
        function SingleRadiobtnSelect(ControlId,rdbtn)
        {    
            $("#"+$.clientID(ControlId)[0].id+' input[type="radio"]').removeAttr('checked');
            $('#'+rdbtn.id).attr('checked','checked');
        }
       
         function ToFixedDecimal(obj,size)
        {
            if(obj.value!="")
                obj.value= Number(obj.value).toFixed(size);
        }
         function DisableTotalAmount()
        {
    
            if($.clientID("Txt_BillRate").val()!="")
            {
                $.clientID("txt_BillAmount").attr("disabled", "disabled");
            }
            else
            {
                $.clientID("txt_BillAmount").removeAttr("disabled");
            }
        }   
 ForceDecimalNumericRules = function(obj,evt) {
            //alert($(obj).attr('MaxLength'));
            var keyCode = (evt.which) ? evt.which : (window.event) ? window.event.keyCode : -1;            
            var returnValue = false;
            if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8) || (keyCode == 46) || (keyCode == -1) ) {
                returnValue = true;
                var str = obj.value;
                if(!(/(\.)\1/.test(str)))
                {                    
                    var str1 = ".";                
                    if (str.indexOf(str1) > -1) {
                        if (obj.value.substring(str.indexOf(str1), obj.value.length - 1).length > 1) {
                            //obj.value = Number(obj.value).toFixed(2);
                            if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 110) || (keyCode == 46)) {
                                evt.preventDefault();
                                returnValue = false;
                            }
                        }
                    } else {
                        if (str.length > 5) {
                            //obj.value = obj.value.substring(0, obj.value.length - 1);
                            if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 110)) {
                                evt.preventDefault();
                                returnValue = false;
                            }
                        }
                    }
                }
                else        
                {
                     evt.preventDefault();
                     returnValue = false;
                }
            }
            return returnValue;
        }
        
        chekcRepeat = function (str) {
                        var repeats = /(\.)\1/;
                        return repeats.test(str)
                    }

        function AllowOnlyNumber(obj)
        {
            obj.value = obj.value.replace(/[^0-9\.]/g,'');       
        }

function SetReCalculate()
{
    $.clientID("hdn_reCalculate").val("1");
}

 // datepart: 'y', 'm', 'w', 'd', 'h', 'n', 's'
Date.dateDiff = function(datepart, fromdate, todate) {	
  datepart = datepart.toLowerCase();	
  var diff = todate - fromdate;	
  var divideBy = { w:604800000, 
                   d:86400000, 
                   h:3600000, 
                   n:60000, 
                   s:1000 };	
  
  return Math.floor( diff/divideBy[datepart]);
}

function ApplyDisablecss()
{
    $(function() {
    //Apply css class for all input control where attribute is disabled.
    $('input[disabled="disabled"]').each(function() {
        $(this).addClass("disablecss");
        $(this).css("cursor","text");
        $(this).css("border","1px solid #D2CAA6");
        if($(this).hasClass("watermarked"))
        {
            $(this).val("");
        }
    });
    
    //Apply css class for all anchor control where attribute is disabled.
    $('a[disabled="disabled"]').each(function() {
        $(this).addClass("disablecss");
        $(this).css("cursor","text");   
        $(this).css("text-decoration","none");
        $(this).css("color","gray");   
    });
    
    
    //Apply css class for all select control where attribute is disabled.
    $('select[disabled="disabled"]').each(function() 
    {
        $(this).addClass("disablecss");
        $(this).css("border","1px solid #D2CAA6");
    });
    
     //Apply css class for all textarea control where attribute is disabled.
    $('textarea[disabled="disabled"]').each(function() 
    {
        $(this).addClass("disablecss");
    });    
   

    });
    
    
}