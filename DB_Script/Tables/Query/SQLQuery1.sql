select * from LOGIN_OTP_BIS where mobile='8919977778'; ----MEDCO --- MUHCS06161

select * from LOGIN_OTP_BIS where mobile='8919972743'; --- PPD

select * from LOGIN_OTP_BIS where mobile='8919977779';   ---private   

SELECT * FROM FileUploads WHERE REFNO='13H_553441397';

select HOSPREQUEST, TPARESPONSE from HISTORYTABLE where refno='13H_553441338';

select FD.proc_code,FD.documentlabel  as DocumentType,FD.filepath,FD.remarks,PD.PROCEDURE_DESCRIPTION from FileUploads fd left outer JOIN PACKAGEDESCRIPTION PD
                 ON PD.PROCEDURECODE = FD.Proc_Code WHERE fd.refno= '13H_553441320';


 SELECT     RefNo,    HID,    ProC_Code,    DocumentLabel,    FilePath,    Remarks FROM FileUploads WHERE RefNo = '13H_553441376' and hid=1;

 update FileUploads set hid =1  WHERE RefNo = '13H_553441320' 
update DoctorsDetails set IsDeletable=0 where refno='13H_553441129';

select * from ProcedureDetails where refno like '13H_553441397%';
--mobile='8602357454';  13H_553441011
select treatmentcost,* from HOSPDETAILS where refno='13H_553441011';
select * from PackageDescription where GOVTPROC='Y'  and PROCEDURECODE='SC002B';  --SG035A System.Web.UI.WebControls.DataControlFieldCell

select PR_TPAID
 from PREAUTH_DRAFT

select PRESENTILLNESSDUETO,TYPEOFANESTHESIA from PPN_PATADDINFO where refno='13H_55344900';

select * from TBL_StratificationMaster where stcode='STRAT001';

select distinct(TPARESPONSE) from TPADETAILS;
EXEC sp_help 'HOSPDETAILS';

select EXPECTED_DATE_SURGERY,ddate_lo,ddate from HOSPDETAILS where refno='13H_553441010';

select * from ErrorLog order by logdate desc;

select PRESENTILLNESSDUETO from PPN_PATADDINFO where refno='13H_553441130';

select * from StCodeAffiliation where proc_code='SB006A';

SELECT * FROM BROWSER WHERE REFNO='13H_553441056';

select FD.proc_code,FD.documentlabel  as DocumentType,FD.filepath,FD.remarks,PD.PROCEDURE_DESCRIPTION from FileUploads fd 
left outer JOIN PACKAGEDESCRIPTION PD ON PD.PROCEDURECODE = FD.Proc_Code WHERE fd.refno= '13H_553441056';

 SELECT sm.*,sm.StOption2  +' ('+ sm.Price +') ' as stratification
        FROM TBL_StratificationMaster sm WITH (NOLOCK)
        JOIN StCodeAffiliation phs WITH (NOLOCK)
            ON sm.StCode = phs.StCode
        JOIN PackageDescription pd WITH (NOLOCK)
            ON phs.Proc_Code = pd.ProcedureCode
        WHERE ( pd.ProcedureCode = @procedure_code)
         -- AND (@package_code IS NULL OR pd.PkgCode = @package_code)
        --  AND (@specialityId IS NULL OR pd.Speciality_id = @specialityId)
          AND (
                @isGovProc IS NULL
                OR (
                     sm.isgov = @isGovProc
                 AND phs.ISGOV = @isGovProc
                 AND pd.govtproc = @isGovProc
                )
              );


SELECT TOP 1 
    pdesc.ProcedureLabel AS Type,
    pd.Speciality,
    pd.SpecialityID,
    pd.Package AS PackageName,
    pd.ProcedureName AS ProcedureName,
    pd.PackageCost,
    pd.NoOfDays,
    pd.PackageSubTotal AS SubTotal,
    pd.SpecialityID,
    pd.PackageCode AS PackageID,
    pd.ProcedureCode,
    pd.StratificationCode,
    pd.StratificationName AS StratificationDesc,
    pd.SubStratificationName AS SubStratificationDesc,
    pd.StratificationAmt,
    pd.SubStratificationAmt,
    pd.PackageCode
FROM 
    ProcedureDetails pd
INNER JOIN 
   PackageDescription pdesc ON pd.ProcedureCode = pdesc.PROCEDURECODE
WHERE 
    pd.RefNo = '13H_55344789'
    AND pd.Hid = '1';




SELECT *
FROM TBL_InvestigationMaster IM where InvCode in (select invcode from TBL_InvestigationVsProcedureMap 
where Proc_Code='PM024A' and Investigarion_lavel='Pre');

SELECT distinct(IM.Name) AS DocumentType,IVPM.Proc_Code--,PD.PROCEDURE_DESCRIPTION
FROM TBL_InvestigationMaster IM
INNER JOIN TBL_InvestigationVsProcedureMap IVPM
    ON IM.InvCode = IVPM.InvCode
INNER JOIN PACKAGEDESCRIPTION PD
   ON PD.PROCEDURECODE = IVPM.Proc_Code and GOVTPROC='Y' --and Speciality_id=98
WHERE IVPM.Proc_Code IN ('PM024A')
AND IVPM.Investigarion_lavel = 'Pre' order by IVPM.Proc_Code

select * from PACKAGEDESCRIPTION where-- MultipleProcedures = 'Yes'  and  MedicalOrSurgical='Medical';
 PROCEDURECODE='PM024A' and GOVTPROC='Y' and MedicalOrSurgical='Medical'

select * from TBL_Addon_To_Primary_Aff where AddonCode='ID001A';


Select * from downloadPath order by 2, 1;




SELECT a.*,b.*,(CONVERT(VARCHAR,cast(a.authorizedtime as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast( a.authorizedtime as DATETIME),100),7))authorizedtime1
                               , (CONVERT(VARCHAR,cast(a.datetime1 as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast(a.datetime1 as DATETIME),100),7))datetime2 
                               ,PD.REFERAL_ID,PD.REFERAL_TYPE,PD.REFERRER_REMARKS
                                ,CONVERT(varchar(10),PD.DATE_OF_REFERAL,103) DATE_OF_REFERAL
                              ,CONVERT(VARCHAR(10),a.EXPECTED_DATE_SURGERY ,103)EXPECTED_DATE_SURGERY1 
                              , CONVERT(VARCHAR(10), PD.DATE_REPORTING_NWH,103)DATE_REPORTING_NWH, PD.MARITAL_STATUS,PD.IS_CHILD
                               ,CONVERT(VARCHAR(10),PD.DATE_OF_BIRTH,103)DATE_OF_BIRTH 
                               ,pd.EnrolmentType,pd.AADHAR_CARD_NO,pd.AadhaarSeeding, t.*  
                                 FROM  HISTORYTABLE a LEFT OUTER JOIN PPN_PATADDINFO_HIST b ON(a.refno=b.refno and a.HISTORYID=b.HID) LEFT OUTER JOIN 
                                PREAUTH_DRAFT PD ON a.REFNO=PD.REFNO left outer join Tbl_EnrolmentType t on t.EnrolmentTypeID=pd.EnrolmentType 
                                WHERE a.refno='13H_553441003' AND a.historyid='1'; 

                select * from HISTORYTABLE where refno='13H_553441003';

                select DATETIME1, CONVERT(VARCHAR(10), A.DATETIME1, 101) + ' ' + CONVERT(VARCHAR(10), A.DATETIME1, 108)
                from PATIENTINFODETAILS a where refno='13H_553441003';


select IncentiveApplicable from Private_ProcedureDetails where ProcedurecodeHBP2022='ID003A';

select * from PACKAGEDESCRIPTION where PROCEDURECODE='PM023A' and GOVTPROC='N';


UPDATE PD
SET PD.IsIncentive = PPD.IncentiveApplicable
FROM PACKAGEDESCRIPTION PD
INNER JOIN Private_ProcedureDetails PPD
    ON PD.PROCEDURECODE = PPD.ProcedurecodeHBP2022
WHERE --PD.PROCEDURECODE = 'ID003A'
   PD.GOVTPROC = 'N';

