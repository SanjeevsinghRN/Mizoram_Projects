select * from StCodeAffiliation
select * from TBL_StratificationMaster
select * from TBL_MedRadOncology
select * from TBL_InvestigationVsProcedureMap
select * from TBL_InvestigationMaster
select * from TBL_ImplantVsProcedure_Aff;

select * from TBL_FollowUptoProcedure where Proc_Code='MC002C' and isgov='Y';

select * from TBL_Addon_To_Primary_Aff where Proc_Code ='SG035A' AND ISGOV='y';
(select ProcedureCode from PackageDescription where ProcedureLabel = 'Follow-up Procedure' and GOVTPROC='Y') AND ISGOV='y';
select * from TBL_ADDON_Specialty_Aff
select * from TBL_ADDON_PROC_NON_REL_Aff where Proc_Code='ID003A';
select * from PAYER_PROVIDER_PROCEDURE_AFFILIATION;

select * from PACKAGEDESCRIPTION where  GOVTPROC='Y' and MedicalOrSurgical ='Medical' 
and AutoApproved='Yes' and ProcedureLabel='Regular Procedure' and procedurecode='MG002A' and DayCareProcedure='Yes';

select * from Public_ProcedureVsSPPOPupMapping

select * from ProcedureDetails where refno='13H_55344841';
update PACKAGEDESCRIPTION set MedicalOrSurgical='Medical' where PROCEDURECODE like 'HD005A%';
select procedurelabel,* from PACKAGEDESCRIPTION where PROCEDURECODE like 'HD005A%';     --PackageName

select procedurelabel,* from PACKAGEDESCRIPTION where PROCEDURECODE in (
select AddonCode from TBL_Addon_To_Primary_Aff where Proc_Code ='SG035A' AND ISGOV='y') and GOVTPROC='Y' and MedicalOrSurgical='Surgical';

select distinct(procedurelabel) from PACKAGEDESCRIPTION;-- where PROCEDURECODE='MC001A';
select * from PACKAGEDESCRIPTION where PROCEDURECODE in (select Proc_Code from TBL_FollowUptoProcedure where  isgov='Y') 
and medicalorsurgical='Medical';

select * from PAYER_PROVIDER_PROCEDURE_AFFILIATION where PROCEDURECODE='SE021B';

select * from TPADETAILS WHERE  refno='13H_55344803';

select * from DoctorsDetails where refno='13H_55344801';

select top 10* from ErrorLog order by logdate desc;
13H_55344801  8152 line: 91 String or binary data would be truncated. > RESPONSE_AT_TPA_NEW

select * from PACKAGEDESCRIPTION where PROCEDURECODE in ('MC022B');
SELECT f.FollowUp_Code
FROM TBL_FollowUptoProcedure f WITH (NOLOCK)
INNER JOIN ProcedureDetails p WITH (NOLOCK) 
    ON f.Proc_Code = p.ProcedureCode
INNER JOIN HISTORYTABLE h WITH (NOLOCK) 
    ON p.refno = h.refno
WHERE h.PR_TPAID = 'MUHCS08318'
  AND f.isgov = 'Y';



update ProcedureDetails set Package = '' ,PackageCode='',ProcedureName='',ProcedureCode='',SpecialityID='',Speciality=''
where refno='13H_55344778';

INSERT INTO PAYER_PROVIDER_PROCEDURE_AFFILIATION 
(
    PAYERCODE,
    PROVIDERCODE,
    PROCEDURECODE,
    PROVIDER_GRADE,
    GRADE_RATES,
    GRADE_RATES_CREATEDON
)
VALUES
(
    'DEMOTPA',          -- PAYERCODE
    'H_55344',          -- PROVIDERCODE
    'HD005A',           -- PROCEDURECODE
    'A1',               -- PROVIDER_GRADE
    1,                  -- GRADE_RATES
    '2025-08-21 16:32:19.210'  -- GRADE_RATES_CREATEDON
);


HD005A
HD006A
HD007A
HD008A
HD009A
HD010A


select * from PACKAGEDESCRIPTION where PROCEDURECODE in ('MC022C')
select addoncode from TBL_Addon_To_Primary_Aff where Proc_Code='MR004D' AND ISGOV='y') and govtproc='Y';   --HD005A

select * from MASTERHOSPITAL where hospname like 'Deva Hos%'

select * from LOGINDETAILS where mobile='8919977778'

select * from ProcedureDetails

select * from TBL_ProcedureVsSPrulemapping where ProcedureCode='MC001A' and isgov='Y';




select * from Public_ProcedureVsSPrulemapping;


INSERT INTO TBL_ProcedureVsSPrulemapping (ProcedureCode, RuleDescription, IsGov)
SELECT ProcedureCode, RuleDescription, 'Y'
FROM Public_ProcedureVsSPrulemapping;


SELECT distinct(IM.Name) AS DocumentType,IVPM.Proc_Code,PD.PROCEDURE_DESCRIPTION
FROM TBL_InvestigationMaster IM
INNER JOIN TBL_InvestigationVsProcedureMap IVPM
    ON IM.InvCode = IVPM.InvCode
INNER JOIN PACKAGEDESCRIPTION PD
    ON PD.PROCEDURECODE = IVPM.Proc_Code and GOVTPROC= 'Y'
WHERE IVPM.Proc_Code IN ('SG035A')
AND IVPM.Investigarion_lavel = 'Pre' order by IVPM.Proc_Code

select * from DoctorsDetails where refno='13H_55344789';

ALTER TABLE ProcedureDetails
ADD ProcedureType VARCHAR(50); 

ALTER TABLE DoctorsDetails
ADD SpecialityId VARCHAR(10); 

ALTER TABLE DoctorsDetails
ADD SPECIALITYNAME VARCHAR(80); 


