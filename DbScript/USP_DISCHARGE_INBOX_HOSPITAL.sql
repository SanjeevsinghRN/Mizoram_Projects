

CREATE Proc [dbo].[USP_DISCHARGE_INBOX_HOSPITAL] 
(
	@HospCode varchar(50),
	@Mode varchar(20),
	@NoOfDays int=16,	
	@EntityCode varchar(50) = null
)
AS
BEGIN

IF OBJECT_ID('tempdb..#tempHospDetail') IS NOT NULL  
DROP TABLE #tempHospDetail   


IF OBJECT_ID('tempdb..#tempHospCases') IS NOT NULL  
DROP TABLE #tempHospCases

--set @NoOfDays=7
  
select  a.TPACODE,a.REFNO,a.pr_name,a.pr_tpa,c.preauthstatus status,c.TOTALAPPAMOUNT,a.lastpostedby,a.mailstatus, 
c.PREAUTHSTATUS,c.CLAIMSTATUS,c.authorizedtime ,c.AUTHORIZEDTIME_NEW,a.DATETIME_NEW,c.TPARESPONSE
into #tempHospCases
FROM PATIENTINFODETAILS a WITH (NOLOCK)
inner join TPADETAILS c  WITH (NOLOCK) on c.REFNO=a.REFNO
WHERE c.HOSPCODE = @HospCode and C.REFNO not like '%T%'
and (@EntityCode Is Null OR @EntityCode = TPACODE)
and a.DATETIME_NEW> GETDATE()-@NoOfDays 
AND C.TPARESPONSE IN ('ENHANCED','APPROVED')

select  c.TPACODE,c.REFNO,pr_name,c.pr_tpa tpaname ,c.preauthstatus status,
c.TOTALAPPAMOUNT,c.lastpostedby,c.mailstatus, 
c.PREAUTHSTATUS,c.CLAIMSTATUS,d.EXPECTED_DATE_SURGERY,PM.TREATMENT_TYPE,
dd.DISCHARGE_DATE DDATE1,
AA.FILE_NAME FILENAMES,BB.DISCHARG_SUMMARY_FILE,
c.authorizedtime authorizedtime1,c.AUTHORIZEDTIME_NEW,DATETIME_NEW,TPARESPONSE
into #tempHospDetail
FROM #tempHospCases c WITH (NOLOCK)
left join HOSPDETAILS d WITH (NOLOCK) on d.REFNO = c.REFNO   
left join PATIENTMEDIDETAIL PM WITH (NOLOCK) on Pm.REFNO= c.REFNO 
left outer join PREAUTH_OT_FILES_DETAIL AA WITH (NOLOCK) on AA.REFNO=C.REFNO and AA.HID = (select MAX(x.hid) from PREAUTH_OT_FILES_DETAIL x WITH (NOLOCK) where x.REFNO=AA.REFNO)
left outer join DISCHARGE_SUMMARY BB WITH (NOLOCK) on BB.REFNO=C.REFNO and BB.HID = (select MAX(x.hid) from DISCHARGE_SUMMARY x WITH (NOLOCK) where x.REFNO=BB.REFNO)
left outer join PREAUTH_FINAL_DISCHARGE_DATE dd WITH (NOLOCK) on dd.REFNO=C.REFNO and dd.HID = (select MAX(x.hid) from PREAUTH_FINAL_DISCHARGE_DATE x WITH (NOLOCK) where x.REFNO=dd.REFNO)

------
IF OBJECT_ID('tempdb..#tempHospInbox') IS NOT NULL  
DROP TABLE #tempHospInbox 

select * 
,FLOOR(TOTALAPPAMOUNT) appamount,
--CONVERT(VARCHAR(10),DDATE1,103)DDATE

CASE when CLAIMSTATUS='UNSUBMITTED' then isnull(convert(Varchar(10),DDATE1,103),'Update') else 'Claim Submitted' end  DDATE

,convert(varchar(10),cast( authorizedtime1 as datetime),103)+' '+RIGHT(convert(varchar, cast(authorizedtime1 as datetime),100),7) authorizedtime
,convert(varchar(10), cast(authorizedtime1 as datetime),103) +' '+RIGHT(convert(varchar, cast(authorizedtime1 as datetime),100),7) dateorder

--,CONVERT(varchar(6),DATEDIFF(second,AUTHORIZEDTIME_NEW,GETDATE())/86400) + ' ' 
--+ RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,AUTHORIZEDTIME_NEW,GETDATE()) % 86400)/3600),2) 
--+ ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,AUTHORIZEDTIME_NEW,GETDATE()) % 86400)%3600) / 60), 2) 
--+ ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,AUTHORIZEDTIME_NEW,GETDATE()) % 60), 2)  PROTIME_AGING 

,	(case  when TPARESPONSE  IS  null then 
		CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' 
		+ RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) 
		+ ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) 
		+ ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) 
	else (CONVERT(varchar(6),DATEDIFF(second,datetime_new,AUTHORIZEDTIME_NEW)/86400) 
	+ ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,AUTHORIZEDTIME_NEW) % 86400)/3600),2) 
	+ ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,AUTHORIZEDTIME_NEW) % 86400)%3600) / 60), 2) 	
	+ ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,AUTHORIZEDTIME_NEW) % 60), 2) ) end) PROTIME_AGING


into #tempHospInbox
from #tempHospDetail with(nolock)
--where (@EntityCode Is Null OR @EntityCode = TPACODE)


if @Mode='unprocessed'
	--select * from #tempHospInbox with(nolock) where DATETIME_NEW> GETDATE()-@NoOfDays and TPARESPONSE is Null
	select * from #tempHospInbox with(nolock) where DATETIME_NEW> GETDATE()-@NoOfDays and TPARESPONSE is not Null
else if @Mode='processed' 
	select * from #tempHospInbox with(nolock) where DATETIME_NEW> GETDATE()-@NoOfDays and TPARESPONSE is not Null and 1=2
else
	select * from #tempHospInbox with(nolock) where DATETIME_NEW> GETDATE()-@NoOfDays
	
END
GO


