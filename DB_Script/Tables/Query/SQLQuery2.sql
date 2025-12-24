select * from LOGIN_OTP_BIS where mobile='8919977778'; --- MUHCS06161

select * from LOGIN_OTP_BIS where mobile='8602357454';
select * from Member_Details

select * from PackageDescription where ProcedureLabel = 'Stand Alone Procedure' and GOVTPROC='Y';SG035A

select * from ProcedureDetails where refno='13H_55344869';

ALTER TABLE ProcedureDetails
ADD 
    ImplantCode     VARCHAR(50),
    ImplantName   VARCHAR(200),
    ImplantPrice    VARCHAR(50);



SELECT
    CASE 
       WHEN MIN(CASE WHEN AutoApproved = 'Yes' THEN 1 ELSE 0 END) = 1 THEN 'AllYes'
       ELSE 'HasNo'
    END AS ApprovalStatus
FROM PackageDescription
WHERE PROCEDURECODE IN ('BM001D','SL024A')
  AND GOVTPROC = 'Y';


select * from PackageDescription where PROCEDURECODE in ('SL011A') and GOVTPROC='Y';

select * from PackageDescription where DayCareProcedure='Yes' and GOVTPROC='Y'; ---HD007A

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


Select * from downloadPath order by 2, 1