SELECT 
    pd.SPECIALITY_ID AS SPECIALITYID,
    ms.SPECIALITYNAME,
    ms.SPECIALITYID AS SUBCATEGORYID,
    pd.pkgcode,
    pd.pkgcode + ' ' + pd.PackageName AS PackageName,
    pd.PROCEDURECODE AS ProcedureCode,
    pd.PROCEDURECODE + ' ' + pd.PROCEDURE_DESCRIPTION AS PROCEDURE_DESCRIPTION,
    pd.GOVTPROC,
    pd.MAPPING,
    pd.PublicHospitalRates,
    pd.PrivateHospitalRates,
    CASE WHEN LTRIM(RTRIM(pd.StratificationCriteria)) = 'Y' THEN 'Yes' ELSE 'No' END AS StratificationCriteria,
    CASE WHEN LTRIM(RTRIM(pd.ImplantCriteria)) = 'Y' THEN 'Yes' ELSE 'No' END AS ImplantCriteria,
    CASE WHEN LTRIM(RTRIM(pd.MultipleProcedures)) = 'YES' THEN 'Yes' ELSE 'No' END AS MultipleProcedures,
    pd.SpecialConditions,
    pd.ReservationPublicHospitals,
    pd.ReservationTertiaryHospitals,
    pd.LevelofCare,
    pd.Los,
    pd.AutoApproved,
    pd.ProcedureLabel,
    pd.MedicalOrSurgical,
    pd.DayCareProcedure,
    pd.ReservedProcedure,
    pd.IsIncentive,
    -- Concatenate all Add-On codes for this procedure
    STUFF((
        SELECT ',' + ad2.addoncode
        FROM TBL_Addon_To_Primary_Aff ad2
        WHERE ad2.Proc_Code = pd.PROCEDURECODE
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS AddOnCodes
FROM PACKAGEDESCRIPTION pd
INNER JOIN PAYER_PROVIDER_PROCEDURE_AFFILIATION prp 
    ON pd.PROCEDURECODE = prp.PROCEDURECODE
INNER JOIN MEDICALSPECIALITY ms
    ON ms.SPECIALITYID = pd.SPECIALITY_ID
LEFT JOIN HOSP_EMPANEL_SPECIALISTS_DETAIL h 
    ON h.SPECIALITY_ID = ms.SPECIALITYID
INNER JOIN HOSP_EMPANEL_MASTER_DATA_REF HE 
    ON h.REFNO = HE.REFNO
    AND HE.PROVIDER_CODE = 'H_55344'
    AND HE.PAYER_CODE = 'DEMOTPA'
    AND h.HID = (
        SELECT MAX(CAST(hid AS INT)) 
        FROM HOSPITAL_EMPANELMENT_DATA c WITH (NOLOCK) 
        WHERE c.refno = h.REFNO  
          AND APPROVE_STATUS = 'APPROVED'
    )
WHERE pd.MedicalOrSurgical = 'Surgical'
  AND prp.PAYERCODE = 'DEMOTPA'
  AND prp.providercode = 'H_55344'
  AND pd.GOVTPROC = 'Y'
  --and pd.PROCEDURECODE='SE033A'
GROUP BY 
    pd.SPECIALITY_ID,
    ms.SPECIALITYNAME,
    ms.SPECIALITYID,
    pd.pkgcode,
    pd.PackageName,
    pd.PROCEDURECODE,
    pd.PROCEDURE_DESCRIPTION,
    pd.GOVTPROC,
    pd.MAPPING,
    pd.PublicHospitalRates,
    pd.PrivateHospitalRates,
    pd.StratificationCriteria,
    pd.ImplantCriteria,
    pd.MultipleProcedures,
    pd.SpecialConditions,
    pd.ReservationPublicHospitals,
    pd.ReservationTertiaryHospitals,
    pd.LevelofCare,
    pd.Los,
    pd.AutoApproved,
    pd.ProcedureLabel,
    pd.MedicalOrSurgical,
    pd.DayCareProcedure,
    pd.ReservedProcedure,
    pd.IsIncentive;
