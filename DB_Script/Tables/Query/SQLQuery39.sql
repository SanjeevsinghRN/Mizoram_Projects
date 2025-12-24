   SELECT 
            pd.SPECIALITY_ID AS SPECIALITYID,
            ms.SPECIALITYNAME,
            ms.SPECIALITYID AS SUBCATEGORYID,
            pkgcode,pd.pkgcode +' '+ pd.packageName as PackageName ,
            pd.PROCEDURECODE AS ProcedureCode,
            pd.PROCEDURECODE + ' ' + PROCEDURE_DESCRIPTION AS PROCEDURE_DESCRIPTION,
            GOVTPROC,
            MAPPING,
            PublicHospitalRates,
            PrivateHospitalRates,

           CASE 
    WHEN LTRIM(RTRIM(StratificationCriteria)) = 'Y' THEN 'Yes' 
    ELSE 'No' 
END AS StratificationCriteria,

CASE 
    WHEN LTRIM(RTRIM(ImplantCriteria)) = 'Y' THEN 'Yes' 
    ELSE 'No' 
END AS ImplantCriteria,

CASE 
    WHEN LTRIM(RTRIM(MultipleProcedures)) = 'YES' THEN 'Yes' 
    ELSE 'No' 
END AS MultipleProcedures,
            SpecialConditions,
            ReservationPublicHospitals,
            ReservationTertiaryHospitals,
            LevelofCare,
            Los,
            AutoApproved,
            ProcedureLabel,
            SpecialConditionPopUp,
            SpecialConditionsRule,
            EnhancementApplicable,
            MedicalOrSurgical,
            DayCareProcedure,
            ReservedProcedure,IsIncentive
        FROM PACKAGEDESCRIPTION pd
        INNER JOIN PAYER_PROVIDER_PROCEDURE_AFFILIATION prp 
            ON pd.PROCEDURECODE = prp.PROCEDURECODE

        INNER JOIN MEDICALSPECIALITY ms
            ON ms.SPECIALITYID = pd.SPECIALITY_ID

        LEFT JOIN HOSP_EMPANEL_SPECIALISTS_DETAIL h 
            ON h.SPECIALITY_ID = ms.SPECIALITYID

        INNER JOIN HOSP_EMPANEL_MASTER_DATA_REF HE 
            ON h.REFNO = HE.REFNO
            AND ( HE.PROVIDER_CODE = 'H_55344')
            AND ( HE.PAYER_CODE = 'DEMOTPA')
            AND h.HID = (
                SELECT MAX(CAST(hid AS INT)) 
                FROM HOSPITAL_EMPANELMENT_DATA c WITH (NOLOCK) 
                WHERE c.refno = h.REFNO  
                  AND APPROVE_STATUS = 'APPROVED'
            )
        WHERE 
             
              ( pd.MedicalOrSurgical = 'Surgical')
            
             AND ( prp.PAYERCODE = 'DEMOTPA')
             AND ( prp.providercode = 'H_55344')
            AND GOVTPROC = 'Y'
            and pd.PROCEDURECODE='SG035A'
             --AND (ProcedureLabel = 'Regular Procedure' or ProcedureLabel = 'Stand Alone Procedure')SG035A
        GROUP BY 
            pd.SPECIALITY_ID,
            ms.SPECIALITYNAME,
            ms.SPECIALITYID,
            pkgcode,
            pd.PROCEDURECODE,
            PROCEDURE_DESCRIPTION,
            GOVTPROC,
            MAPPING,
            PublicHospitalRates,
            PrivateHospitalRates,
            StratificationCriteria,
            ImplantCriteria,
            MultipleProcedures,
            SpecialConditions,
            ReservationPublicHospitals,
            ReservationTertiaryHospitals,
            LevelofCare,
            Los,
            AutoApproved,
            ProcedureLabel,
            SpecialConditionPopUp,
            SpecialConditionsRule,
            EnhancementApplicable,
            MedicalOrSurgical,
            DayCareProcedure,
            ReservedProcedure,packageName,IsIncentive;