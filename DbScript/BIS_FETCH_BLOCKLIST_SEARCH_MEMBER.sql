USE [Mizoram_Test_12_07_2024]
GO
/****** Object:  StoredProcedure [dbo].[BIS_FETCH_BLOCKLIST_SEARCH_MEMBER]    Script Date: 06/13/2025 12:41:21 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


ALTER Procedure [dbo].[BIS_FETCH_BLOCKLIST_SEARCH_MEMBER](
    @ENTITYCODE VARCHAR(25) = NULL,    
    @SEARCHBY NVARCHAR(10)=NULL,
	@SEARCHVALUE NVARCHAR(50)=NULL,
	@DIST_VILAG INT = NULL
	)
	as
	begin
    SET NOCOUNT OFF;
	DECLARE @ERRORNUMBER int ,@ERRORMSG VARCHAR(1000)
    BEGIN TRY	
	 SELECT DISTINCT
				A.Member_Seq_ID,
				A.Enrollment_Id AS ENROLLMENT_ID,
				A.Offline_Enrollment_Id AS OFF_ENROLLMENT_ID,
				A.Member_Registration_no AS MEMBER_ID,
				A.Member_Name AS MEMBER_NAME,
				A.FatherSpouse_Name AS FATHER_NAME,
				A.Gender AS GENDER_CODE,
				I.VALUE_DESC AS GENDER,
				A.Relation AS RELATION_CODE,
				G.VALUE_DESC AS RELATION,
				B.Mother_Name AS MOTHER_NAME,
				CONVERT(VARCHAR, A.DateOfBirth, 103) AS DOB,
				B.Age,
				A.Mobile_no AS MOBILE_NO,
				A.Aadhar_no AS AADHAAR_NO,
				A.Family_ID AS FAMILY_ID,
				A.Ration_Card_Type,
				A.Beneficiary_Type,
				A.Source_Type AS SOURCE_TYPE,
				B.Source_ID AS SOURCE_ID,
				A.State_ID AS STATE_CODE,
				A.District_ID AS DISTRICT_CODE,
				A.SubDistrict_ID AS SUBDISTRICT_CODE,
				A.Block_ID AS BLOCK_CODE,
				A.Village_ID AS VILLAGE_CODE,
				A.Member_Address AS [ADDRESS],
				A.PinCode AS PINCODE,
				COALESCE(B.Approved_Date_Self, B.Approved_Date_ISA, B.Approved_Date_SHA)  AS Verified_Date,
				A.Premium_Paid,			
				B.Payment_Refid,
				A.Insurance_wallet,
				B.Approved_By_self,
				B.Approved_Date_Self,
				B.Approved_By_ISA,
				B.Approved_Date_ISA,
				B.Approved_By_SHA,
				B.Approved_Date_SHA,
				A.MUHCS_STATUS AS ENROLLMENT_STATUS,
				B.Is_Blocklist AS ENROLLMENT_BLOCKED,
				CONVERT(VARCHAR, A.MUHCS_Policy_From, 103) AS ENROLLMENT_STARTDATE,
				CONVERT(VARCHAR, A.MUHCS_Policy_To, 103) AS ENROLLMENT_ENDDATE,
				A.Created_by,
				A.Created_Date,
				A.IsVerified,
				B.Created_by,
				B.Created_Date,
				ISNULL(A.MUHCS_ID, '') AS MUCHS_ID,
				ISNULL(A.ABHA_ID, '') AS ABHA_ID,
				ISNULL(A.PMJAY_ID, '') AS PMJAY_ID,
				H.VALUE_DESC AS EKYC_STATUS,
				COALESCE(B.Approved_Date_Self, B.Approved_Date_ISA, B.Approved_Date_SHA) AS EKYCDATE,
				CASE 
				WHEN A.Renewal_Date BETWEEN A.MUHCS_Policy_From AND A.MUHCS_Policy_To THEN 'Renewed'
				ELSE 'Not Renewed'
				END AS RenewalStatus,
				A.Photo,
				E.VALUE_DESC as BeneficiaryTypeName,
				TFM.FIELD_TEXT As Catagory 
				,A.Photo_File
				FROM Member_Details A
				LEFT JOIN Member_Registration_Details B ON A.Member_Registration_no = B.Member_Registration_no
				LEFT JOIN BIS_MEMBER_PAYMENT_DETAILS BMPD ON BMPD.PAYMENT_REF_NUMBER = A.Payment_Refid				
				LEFT JOIN LOOKUP_VALUE G ON A.Relation = G.VALUE_ID AND G.TYPE_ID = '12'
				LEFT JOIN LOOKUP_VALUE H ON H.VALUE_ID = B.Enrollment_Status AND H.TYPE_ID = '18'
				LEFT JOIN LOOKUP_VALUE I ON I.VALUE_ID = A.GENDER AND I.TYPE_ID = '11'
				LEFT JOIN LOOKUP_VALUE E ON E.VALUE_ID=A.Source_Type AND E.TYPE_ID='17'
				LEFT JOIN TWO_FIELD_MASTER TFM ON BMPD.PLAN_TYPE=TFM.FIELD_CODE AND TFM.FIELD_TYPE='BIS_PLANTYPE'
				WHERE
				(@SEARCHBY IS NULL OR
				  (
					(@SEARCHBY = '1' AND A.MUHCS_ID = @SEARCHVALUE) OR
					(@SEARCHBY = '2' AND A.Family_ID = @SEARCHVALUE) OR				
					(@SEARCHBY = '3' AND A.District_ID = @DIST_VILAG)OR
					(@SEARCHBY = '4' AND A.Village_ID = @DIST_VILAG)
				  )
				) 
				ORDER BY A.Relation ASC;			
    END TRY
	BEGIN CATCH
	SET @ERRORNUMBER=ERROR_NUMBER();
	SET @ERRORMSG=ERROR_MESSAGE();
	INSERT INTO ErrorLog  VALUES(GETDATE(),'SP','BIS_FETCH_BLOCKLIST_SEARCH_MEMBER',@ERRORNUMBER,@ERRORMSG);

	END CATCH
	END
