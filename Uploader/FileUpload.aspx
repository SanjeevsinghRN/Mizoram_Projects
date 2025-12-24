<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FileUpload.aspx.cs" Inherits="hComm_FileUpload" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head>

<title>File File Upload Example</title>

<link rel="stylesheet" type="text/css" href="build/datatable/assets/skins/sam/datatable.css" />
<script type="text/javascript" src="build/yahoo-dom-event/yahoo-dom-event.js"></script>
<script type="text/javascript" src="build/element/element-beta-min.js"></script>

<script type="text/javascript" src="build/uploader/uploader-experimental.js"></script>
<script type="text/javascript" src="build/datasource/datasource-min.js"></script>
<script type="text/javascript" src="build/datatable/datatable-min.js"></script>
<script type="text/javascript" src="flashdetect.js"></script>


</head>

<body ondragstart="return false" draggable="false" class="yui-skin-sam" >
<form id="form1" runat="server">

<h3>Multiple File Upload : Using YUI</h3>

  <div id="uploaderContainer"> 	
   <div id="uploaderOverlay" style="position:absolute; width:80px;height:20px"></div>	
	<input id="BtnBrowse" type="button" value="Browse" style="width:80px" class="formbutton" runat="server" /> &nbsp;&nbsp;
    <input id="BtnUpload" type="button" value="Upload" style="width:80px" class="formbutton" onclick="upload()" runat="server" />&nbsp;&nbsp;
 <input id="btnclear" value="Clear" onclick="handleClearFiles()" type="button" runat="server" />

 </div>

<input type="hidden" id="files" value="" runat="server" />
<div id="single" style="margin-top:2em;"></div>



<script type="text/javascript" language="javascript">

//this.myLogReader = new YAHOO.widget.LogReader();

YAHOO.util.Event.onDOMReady(function () 
{ 
var uiLayer = YAHOO.util.Dom.getRegion('BtnBrowse');
var overlay = YAHOO.util.Dom.get('uploaderOverlay');
YAHOO.util.Dom.setStyle(overlay, 'width', uiLayer.right-uiLayer.left + "px");
YAHOO.util.Dom.setStyle(overlay, 'height', uiLayer.bottom-uiLayer.top + "px");
});

YAHOO.widget.Uploader.SWFURL = "build/uploader/assets/uploader.swf"; 

var uploader = new YAHOO.widget.Uploader("uploaderOverlay");

uploader.addListener('contentReady', handleContentReady);
uploader.addListener('fileSelect',onFileSelect);
uploader.addListener('uploadComplete',onUploadComplete);
uploader.addListener('uploadProgress',onUploadProgress);
uploader.addListener('uploadStart',onUploadStart);
uploader.addListener('uploadStart',onUploadStart);

var uploadCounter = 0;
var fileIdHash = [];
var dataArr = [];

function handleContentReady () 
{
		// Allows multiple file selection in "Browse" dialog.
		uploader.setAllowMultipleFiles(true);
		
		// New set of file filters.
		var ff = new Array({description:"Images,PDF", extensions:"*.jpg;*.jpeg;*.gif;*.pdf"},
		                   {description:"Images", extensions:"*.jpg;*.jpeg;*.gif"},
		                   {description:"PDF", extensions:"*.pdf"});
		                   
		// Apply new set of file filters to the uploader.
		uploader.setFileFilters(ff);
		
}

function handleClearFiles() 
{
  fileIdHash = [];
  dataArr = [];
  rowCounter=0;
  uploadCounter = 0;
  uploader.clearFileList();
  createDataTable(null);  
}

function onFileSelect(event) 
{ 	         
  fileList = event.fileList;
  createDataTable(fileList);

}

function createDataTable(entries) 
{
  var fileIDArray=[];
  rowCounter = 0;
  fileIdHash = [];
  dataArr = [];
  
  for(var i in entries) 
  {        
     var entry = entries[i];
     dataObj = {};

     var cnt=0;
     for (var j in entry) 
     {       
        if(cnt==0)
        {
            fileIDArray[rowCounter]=entry[j];
        }

        dataObj[j] = entry[j];
        cnt++;
     }

        dataArr.push(dataObj);
        fileIdHash[dataObj["id"]] = rowCounter;
        rowCounter++;
  }
  
  if(rowCounter>5)
  {
  
        alert('Maximum 5 Files Allowed !!');

        for(var k=0;k<rowCounter;k++)
        {
            uploader.removeFile(fileIDArray[k]);
        }
        
        dataArr=[];
        fileIdHash=[];
        rowCounter=0;
  }
  
    
  this.allData = {data: dataArr};
		 		
    var myColumnDefs = [{key:"name", label: "File Name", sortable:true},
     {key:"size", label: "Size", sortable:true},
     {key:"progress", label: "Upload progress", sortable:false},
     {key:'delete',label:' ',formatter:function(elCell) {
        elCell.innerHTML = '<font color="blue">delete</font>';
        elCell.style.cursor = 'pointer'; }}];
                		 	  		  
  this.myDataSource = new YAHOO.util.DataSource(this.allData);
  this.myDataSource.dataType = YAHOO.util.DataSource.TYPE_JSARRAY;
  this.myDataSource.responseType = YAHOO.util.DataSource.TYPE_JSON;
  this.myDataSource.responseSchema = {resultsList: "data", fields: ["id","name","created","modified","type", "size", "progress"] };
    
  this.singleSelectDataTable = new YAHOO.widget.DataTable("single",
           myColumnDefs, this.myDataSource, {
               caption:"",
               selectionMode:"single" });
                    
                singleSelectDataTable.subscribe('cellClickEvent',function(ev) {
    var target = YAHOO.util.Event.getTarget(ev);
    var column = this.getColumn(target);
    if (column.key == 'delete') {
        if (confirm('Are you sure?')) {       
            var record = this.getRecord(target);
            this.deleteRow(target);
          
var fileid = record.getData('id'); 
   
for(x=0;x<dataArr.length;x++)
{

if(dataArr[x]["id"] == fileid)
{
dataArr.splice(x,1); 
fileIdHash.splice(x,1);
rowCounter = rowCounter -1;
uploader.removeFile(fileid);

for(y=x;y<dataArr.length+1;y++)
{
fileIdHash[dataArr[y]["id"]] = fileIdHash[dataArr[y]["id"]]-1;
}
break;
}
}
} } } );    
          
}

function upload() 
{
 if(dataArr.length == 0)
 {
	 alert('Please Select File(s) !!');
	 return;
 }

if(dataArr.length>5)
{
    alert('Maximum 5 Files Allowded... Delete File(s) !!');
}
else
{
  var idToUpload = dataArr[uploadCounter]["id"];
  var nameToUpload = dataArr[uploadCounter]["name"];
  
  document.getElementById('files').value = document.getElementById('files').value + " | " + nameToUpload;

  //uploader.setSimUploadLimit(5);
  uploader.upload(idToUpload, 'http://192.168.1.13/hsppn/Uploader/Upload.ashx?refno=4444');
 
  uploadCounter++;
  //uploader.uploadAll('http://192.168.1.15/hsppn/Uploader/Upload.ashx?refno=4444');
}
 
}

function onUploadProgress(event) 
{
  rowNum = fileIdHash[event["id"]];
  prog = Math.round(100*(event["bytesLoaded"]/event["bytesTotal"]));
  progbar = "<hr style=\"color: #00f; background-color: #00f; text-align:left; margin: 0 auto 0 0; height: 5px; width: " + prog + "px\"/>";
  singleSelectDataTable.updateRow(rowNum, {name: dataArr[rowNum]["name"], size: dataArr[rowNum]["size"], progress: progbar});
}

function onUploadStart(event) 
{
  rowNum = fileIdHash[event["id"]];
  singleSelectDataTable.updateRow(rowNum, {name: dataArr[rowNum]["name"], size: dataArr[rowNum]["size"], progress: "Starting..."});      
}

function onUploadComplete(event) 
{
  rowNum = fileIdHash[event["id"]];
  progbar = "<hr style=\"color: #00f; background-color: #00f; text-align:left; margin: 0 auto 0 0; height: 5px; width: 100px\"/>";
  singleSelectDataTable.updateRow(rowNum, {name: dataArr[rowNum]["name"], size: dataArr[rowNum]["size"], progress: progbar});
  
  if (uploadCounter <= dataArr.length - 1) 
  {
    upload();   
  }
  else
  {
    alert('completed');
  }
}

</script>

</form>
</body>
</html>