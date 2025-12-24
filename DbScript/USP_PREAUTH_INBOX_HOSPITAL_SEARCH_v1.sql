

CREATE Proc [dbo].[USP_PREAUTH_INBOX_HOSPITAL_SEARCH_v1]
(
	@HospCode varchar(50),
	@RefNo varchar(30),
	@Name varchar(100),
	@UrnNo varchar(100),
	@CardNo varchar(100),
	@EntityCode varchar(50) = null
)
AS
BEGIN
DECLARE @SQL Varchar(Max) 
DECLARE @condition Varchar(Max) 
set @condition=' '
	--IF OBJECT_ID('tempdb..#temp_search') IS NOT NULL  
	--DROP TABLE #temp_search  
	
    --IF OBJECT_ID('tempdb..#temp_hosp') IS NOT NULL  
	--DROP TABLE #temp_hospif @HospCode is not  null 
if @HospCode is not  null 
begin
set @condition =@condition + ' and  c.HOSPCODE = '''+@HospCode+''''
end 
if @RefNo is not  null 
begin
set @condition =@condition + ' and  c.RefNo = '''+@RefNo+''''
end 
if @Name is not  null 
begin
set @condition =@condition + ' and  a.pr_name like ''%'+@Name+'%'''
end
if @UrnNo is not  null 
begin
set @condition =@condition + ' and  a.pr_tpaid = '''+@UrnNo+''''
end  
if @CardNo is not  null 
begin
set @condition =@condition + ' and  a.pr_polno = '''+@CardNo+''''
end 
if @EntityCode is not  null 
begin
set @condition =@condition + ' and  a.TPACODE = '''+@EntityCode+''''
end  

set @SQL=
'select  a.TPACODE,c.REFNO,pr_name,a.pr_tpa tpaname ,c.preauthstatus status, c.AUTHORIZEDTIME_NEW,
FLOOR(c.TOTALAPPAMOUNT) appamount ,a.lastpostedby,a.mailstatus, 
c.PREAUTHSTATUS,c.CLAIMSTATUS,d.EXPECTED_DATE_SURGERY,PM.TREATMENT_TYPE,

CASE when CLAIMSTATUS=''UNSUBMITTED'' then isnull(convert(Varchar(10),dd.DISCHARGE_DATE,103),''Update'') else ''Claim Submitted'' end DDATE,

AA.FILE_NAME FILENAMES,BB.DISCHARG_SUMMARY_FILE, c.TPARESPONSE,a.DATETIME_NEW,
convert(varchar(10),AUTHORIZEDTIME_NEW,103)+'' ''+RIGHT(convert(varchar,AUTHORIZEDTIME_NEW,100),7) authorizedtime,
convert(varchar(10), AUTHORIZEDTIME_NEW,103) +'' ''+RIGHT(convert(varchar, AUTHORIZEDTIME_NEW,100),7) dateorder,
(case  when TPARESPONSE  IS  null then 
		CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + '' '' 
		+ RIGHT(''0'' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) 
		+ '':'' + RIGHT(''0'' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) 
		+ '':'' + RIGHT(''0'' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) 
	else (CONVERT(varchar(6),DATEDIFF(second,datetime_new,AUTHORIZEDTIME_NEW)/86400) 
	+ '' '' + RIGHT(''0'' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,AUTHORIZEDTIME_NEW) % 86400)/3600),2) 
	+ '':'' + RIGHT(''0'' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,AUTHORIZEDTIME_NEW) % 86400)%3600) / 60), 2) 	
	+ '':'' + RIGHT(''0'' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,AUTHORIZEDTIME_NEW) % 60), 2) ) end) PROTIME_AGING
from  TPADETAILS c WITH (NOLOCK)
inner join PATIENTINFODETAILS a with (nolock) on a.REFNO=c.REFNO
inner join HOSPDETAILS d  WITH (NOLOCK) on d.REFNO = c.REFNO   
inner join PATIENTMEDIDETAIL PM  WITH (NOLOCK) on Pm.REFNO= c.REFNO 
left outer join PREAUTH_OT_FILES_DETAIL AA  WITH (NOLOCK) on AA.REFNO=C.REFNO and AA.HID = (select MAX(x.hid) from PREAUTH_OT_FILES_DETAIL x where x.REFNO=aa.REFNO)
left outer join DISCHARGE_SUMMARY BB  WITH (NOLOCK) on BB.REFNO=C.REFNO and BB.HID = (select MAX(x.hid) from DISCHARGE_SUMMARY x where x.REFNO=bb.REFNO)
left outer join PREAUTH_FINAL_DISCHARGE_DATE dd WITH (NOLOCK) on dd.REFNO=C.REFNO and dd.HID = (select MAX(x.hid) from PREAUTH_FINAL_DISCHARGE_DATE x where x.REFNO=dd.REFNO)

where c.refno is not null ' +@condition

EXEC (@SQL)	

END
GO


