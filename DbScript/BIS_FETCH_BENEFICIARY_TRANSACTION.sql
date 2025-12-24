Create Procedure [dbo].[BIS_FETCH_BENEFICIARY_TRANSACTION]( 
    @ENROLLMENTID VARCHAR(25) = NULL, 
	@MEMBERID VARCHAR(25) = NULL, 
    @RATIONCARDNO VARCHAR(25) = NULL, 
    @MEMBERNAME VARCHAR(25) = NULL, 
    @GENDER INT = NULL, 
    @MOBILE VARCHAR(10) = NULL, 
    @DISTRICT INT = NULL, 
    @BLOCK INT = NULL, 
    @VILLAGE INT = NULL, 
    @PINCODE CHAR(6) = NULL,
	@LEVEL INT = NULL,
	@FromDate DateTime=null,
	@ToDate DateTime=null,
	@STATUS CHAR(1)=NULL,
	@AllocatedUserID VARCHAR(30)=null,
	@SEARCHBY NVARCHAR(10)=NULL,
	@SEARCHVALUE NVARCHAR(20)=NULL
)
AS 
BEGIN
    SET NOCOUNT OFF;
	DECLARE @ERRORNUMBER int ,@ERRORMSG VARCHAR(1000)
    BEGIN TRY
		IF(@STATUS='L')
		BEGIN
			--PENDING DATA
			SELECT distinct
				A.Member_Seq_ID ,
				A.Enrollment_Id AS ENROLLMENT_ID,
				A.Offline_Enrollment_Id AS OFF_ENROLLMENT_ID,
				A.Member_Registration_no AS MEMBER_ID,
				A.Member_Name AS MEMBER_NAME,
				A.FatherSpouse_Name AS FATHER_NAME,
				A.Gender AS GENDER_CODE,
				E.VALUE_DESC AS GENDER,
				A.Relation AS RELATION_CODE,
				F.VALUE_DESC AS RELATION,
				A.Mother_Name AS MOTHER_NAME,
				Convert(varchar,A.DateOfBirth,103) AS DOB,
				A.Age,
				A.Mobile_no AS MOBILE_NO,
				A.Aadhar_no AS AADHAAR_NO,
				A.Family_ID AS FAMILY_ID,
				A.Ration_Card_Type,
				A.Beneficiary_Type,
				A.Source_Type AS SOURCE_TYPE,
				A.Source_ID AS SOURCE_ID,
				A.State_ID AS STATE_CODE,
				A.District_ID AS DISTRICT_CODE,
				A.SubDistrict_ID AS SUBDISTRICT_CODE,
				A.Block_ID AS BLOCK_CODE,
				A.Village_ID AS VILLAGE_CODE,
				A.Member_Address AS [ADDRESS],
				--A.Member_Address1,
				--A.Member_Address2,
				A.PinCode AS PINCODE,
				--A.Verification_Date,
				--A.Expiry_Dates,
				--A.Verification_Mode,
				A.Premium_Paid,
				--A.Designation,
				--A.Date_of_Appointment,
				--A.Pay_Level,
				A.Insurance_wallet,
				A.Approved_By_self,
				A.Approved_Date_Self,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=2 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_ISA,
				FORMAT(A.Approved_Date_ISA, 'dd/MM/yyyy HH:mm') CREATED_DATE_ISA,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=3 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_SHA,
				FORMAT(A.Approved_Date_SHA, 'dd/MM/yyyy HH:mm') CREATED_DATE_SHA,
				A.IP_Mac_No,
				A.Enrollment_Status AS ENROLLMENT_STATUS,
				A.Is_Blocklist AS ENROLLMENT_BLOCKED,
				A.Enrollment_From,
				A.Enrollment_To,
				A.Created_by,
				FORMAT(A.Created_Date, 'dd/MM/yyyy HH:mm') Created_Date,
				A.IsVerified,
				--A.Verified_by,
				--A.Verified_Date,
				C.WEIGHTAGE,
				'1' as SHOW_ACTION,
				A.Created_by SUBMITTED_BY,
				FORMAT(A.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS SUBMITTED_DATE,
				A.Beneficiary_Type as CATEGORY_CODE
				, FORMAT(B.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS MODIFIED_DATE
			FROM Member_Registration_Details A
			INNER JOIN BIS_MEMBER_AADHAAR_DETAILS B ON A.Member_Registration_no=B.MEMBER_REGISTRATION_NO
			INNER JOIN BIS_MEMBER_REGISTRATION_ALLOCATION C ON A.Member_Registration_no=C.MEMBER_REGISTRATION_NO 
			LEFT JOIN Member_Details D ON D.Member_Registration_no=A.MEMBER_REGISTRATION_NO
			LEFT JOIN LOOKUP_VALUE E ON E.VALUE_ID=A.Gender   AND E.[TYPE_ID]='11'
			LEFT JOIN LOOKUP_VALUE F ON F.VALUE_ID=A.Relation AND F.[TYPE_ID]='12'
			WHERE A.Enrollment_Status=(CASE WHEN @LEVEL='2' THEN '2' WHEN @LEVEL='3' THEN '3' ELSE '' END)
			AND C.CURRENT_LEVEL=@LEVEL 
			--AND ISNULL(C.ASSIGNED_TO,'')=(CASE WHEN @LEVEL='2' THEN @AllocatedUserID ELSE '' END) 
			AND ISNULL(C.ASSIGNED_TO,'')=LTRIM(RTRIM(@AllocatedUserID))
			AND C.IS_FINAL=''
			AND ((ISNULL(@SEARCHBY,'') = '' AND 1=1)			  OR
				 (@SEARCHBY = '1' AND D.MUHCS_ID  = @SEARCHVALUE) OR 
				 (@SEARCHBY = '2' AND A.Family_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '3' AND A.Aadhar_no = @SEARCHVALUE) OR 
				 (@SEARCHBY = '4' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '5' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '6' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '7' AND cast(A.Enrollment_Id as varchar) = @SEARCHVALUE))
			ORDER BY A.Enrollment_Id ASC,A.Relation ASC;			
			--REJECTED DATA
			SELECT distinct
				A.Member_Seq_ID ,
				A.Enrollment_Id AS ENROLLMENT_ID,
				A.Offline_Enrollment_Id AS OFF_ENROLLMENT_ID,
				A.Member_Registration_no AS MEMBER_ID,
				A.Member_Name AS MEMBER_NAME,
				A.FatherSpouse_Name AS FATHER_NAME,
				A.Gender AS GENDER_CODE,
				E.VALUE_DESC AS GENDER,
				A.Relation AS RELATION_CODE,
				F.VALUE_DESC AS RELATION,
				A.Mother_Name AS MOTHER_NAME,
				Convert(varchar,A.DateOfBirth,103) AS DOB,
				A.Age,
				A.Mobile_no AS MOBILE_NO,
				A.Aadhar_no AS AADHAAR_NO,
				A.Family_ID AS FAMILY_ID,
				A.Ration_Card_Type,
				A.Beneficiary_Type,
				A.Source_Type AS SOURCE_TYPE,
				A.Source_ID AS SOURCE_ID,
				A.State_ID AS STATE_CODE,
				A.District_ID AS DISTRICT_CODE,
				A.SubDistrict_ID AS SUBDISTRICT_CODE,
				A.Block_ID AS BLOCK_CODE,
				A.Village_ID AS VILLAGE_CODE,
				A.Member_Address AS [ADDRESS],
				--A.Member_Address1,
				--A.Member_Address2,
				A.PinCode AS PINCODE,
				--A.Verification_Date,
				--A.Expiry_Dates,
				--A.Verification_Mode,
				A.Premium_Paid,
				--A.Designation,
				--A.Date_of_Appointment,
				--A.Pay_Level,
				A.Insurance_wallet,
				A.Approved_By_self,
				A.Approved_Date_Self,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=2 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_ISA,
				FORMAT(A.Approved_Date_ISA, 'dd/MM/yyyy HH:mm') CREATED_DATE_ISA,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=3 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_SHA,
				FORMAT(A.Approved_Date_SHA, 'dd/MM/yyyy HH:mm') CREATED_DATE_SHA,
				A.IP_Mac_No,
				A.Enrollment_Status AS ENROLLMENT_STATUS,
				A.Is_Blocklist AS ENROLLMENT_BLOCKED,
				A.Enrollment_From,
				A.Enrollment_To,
				A.Created_by,
				FORMAT(A.Created_Date, 'dd/MM/yyyy HH:mm') Created_Date,
				A.IsVerified,
				--A.Verified_by,
				--A.Verified_Date,
				C.WEIGHTAGE,
				'1' as SHOW_ACTION,
				A.Created_by SUBMITTED_BY,
				FORMAT(A.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS SUBMITTED_DATE ,
				A.Beneficiary_Type as CATEGORY_CODE
				, FORMAT(B.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS MODIFIED_DATE
			FROM Member_Registration_Details A
			INNER JOIN BIS_MEMBER_AADHAAR_DETAILS B ON A.Member_Registration_no=B.MEMBER_REGISTRATION_NO
			INNER JOIN BIS_MEMBER_REGISTRATION_ALLOCATION C ON A.Member_Registration_no=C.MEMBER_REGISTRATION_NO
			LEFT JOIN Member_Details D ON D.Member_Registration_no=A.MEMBER_REGISTRATION_NO
			LEFT JOIN LOOKUP_VALUE E ON E.VALUE_ID=A.Gender   AND E.[TYPE_ID]='11'
			LEFT JOIN LOOKUP_VALUE F ON F.VALUE_ID=A.Relation AND F.[TYPE_ID]='12'
			WHERE A.Enrollment_Status= (CASE WHEN @LEVEL='2' THEN '3' ELSE '5' END)
			AND C.CURRENT_LEVEL=@LEVEL 
			AND ISNULL(C.ASSIGNED_TO,'')= @AllocatedUserID--(CASE WHEN @LEVEL='2' THEN @AllocatedUserID ELSE '' END) 
			AND C.IS_FINAL=(CASE WHEN @LEVEL='2' THEN 'N' ELSE 'Y' END) 
			AND ((ISNULL(@SEARCHBY,'') = '' AND 1=1)			  OR
				 (@SEARCHBY = '1' AND D.MUHCS_ID = @SEARCHVALUE)  OR 
				 (@SEARCHBY = '2' AND A.Family_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '3' AND A.Aadhar_no = @SEARCHVALUE) OR 
				 (@SEARCHBY = '4' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '5' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '6' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '7' AND cast(A.Enrollment_Id as varchar) = @SEARCHVALUE))
			ORDER BY A.Enrollment_Id ASC,A.Relation ASC;	
			--Approved data
			SELECT distinct
				A.Member_Seq_ID ,
				A.Enrollment_Id AS ENROLLMENT_ID,
				A.Offline_Enrollment_Id AS OFF_ENROLLMENT_ID,
				A.Member_Registration_no AS MEMBER_ID,
				A.Member_Name AS MEMBER_NAME,
				A.FatherSpouse_Name AS FATHER_NAME,
				A.Gender AS GENDER_CODE,
				E.VALUE_DESC AS GENDER,
				A.Relation AS RELATION_CODE,
				F.VALUE_DESC AS RELATION,
				A.Mother_Name AS MOTHER_NAME,
				Convert(varchar,A.DateOfBirth,103) AS DOB,
				A.Age,
				A.Mobile_no AS MOBILE_NO,
				A.Aadhar_no AS AADHAAR_NO,
				A.Family_ID AS FAMILY_ID,
				A.Ration_Card_Type,
				A.Beneficiary_Type,
				A.Source_Type AS SOURCE_TYPE,
				A.Source_ID AS SOURCE_ID,
				A.State_ID AS STATE_CODE,
				A.District_ID AS DISTRICT_CODE,
				A.SubDistrict_ID AS SUBDISTRICT_CODE,
				A.Block_ID AS BLOCK_CODE,
				A.Village_ID AS VILLAGE_CODE,
				A.Member_Address AS [ADDRESS],
				--A.Member_Address1,
				--A.Member_Address2,
				A.PinCode AS PINCODE,
				--A.Verification_Date,
				--A.Expiry_Dates,
				--A.Verification_Mode,
				A.Premium_Paid,
				--A.Designation,
				--A.Date_of_Appointment,
				--A.Pay_Level,
				A.Insurance_wallet,
				A.Approved_By_self,
				A.Approved_Date_Self,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=2 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_ISA,
				FORMAT(A.Approved_Date_ISA, 'dd/MM/yyyy HH:mm') CREATED_DATE_ISA,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=3 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_SHA,
				FORMAT(A.Approved_Date_SHA, 'dd/MM/yyyy HH:mm') CREATED_DATE_SHA,
				A.IP_Mac_No,
				A.Enrollment_Status AS ENROLLMENT_STATUS,
				A.Is_Blocklist AS ENROLLMENT_BLOCKED,
				A.Enrollment_From,
				A.Enrollment_To,
				A.Created_by,
				FORMAT(A.Created_Date, 'dd/MM/yyyy HH:mm') Created_Date,
				A.IsVerified,
				--A.Verified_by,
				--A.Verified_Date,
				C.WEIGHTAGE,
				'1' as SHOW_ACTION,
				A.Created_by SUBMITTED_BY,
				FORMAT(A.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS SUBMITTED_DATE,
				A.Beneficiary_Type as CATEGORY_CODE,
				FORMAT(B.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS MODIFIED_DATE
			FROM Member_Registration_Details A
			INNER JOIN BIS_MEMBER_AADHAAR_DETAILS B ON A.Member_Registration_no=B.MEMBER_REGISTRATION_NO
			INNER JOIN BIS_MEMBER_REGISTRATION_ALLOCATION C ON A.Member_Registration_no=C.MEMBER_REGISTRATION_NO 
			LEFT JOIN Member_Details D ON D.Member_Registration_no=A.MEMBER_REGISTRATION_NO
			LEFT JOIN LOOKUP_VALUE E ON E.VALUE_ID=A.Gender   AND E.[TYPE_ID]='11'
			LEFT JOIN LOOKUP_VALUE F ON F.VALUE_ID=A.Relation AND F.[TYPE_ID]='12'
			WHERE A.Enrollment_Status='4'
			AND C.CURRENT_LEVEL=@LEVEL 
			--AND C.CURRENT_LEVEL=@LEVEL 
			AND ISNULL(C.ASSIGNED_TO,'')=@AllocatedUserID--(CASE WHEN @LEVEL='2' THEN @AllocatedUserID ELSE '' END) 
			AND C.IS_FINAL='Y'
			AND ((ISNULL(@SEARCHBY,'') = '' AND 1=1)			  OR
				 (@SEARCHBY = '1' AND D.MUHCS_ID = @SEARCHVALUE)  OR 
				 (@SEARCHBY = '2' AND A.Family_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '3' AND A.Aadhar_no = @SEARCHVALUE) OR 
				 (@SEARCHBY = '4' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '5' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '6' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '7' AND cast(A.Enrollment_Id as varchar) = @SEARCHVALUE))
			ORDER BY A.Enrollment_Id ASC,A.Relation ASC;		
			-- ISA BIS PENDING FORM		
			SELECT distinct
				A.Member_Seq_ID ,
				A.Enrollment_Id AS ENROLLMENT_ID,
				A.Offline_Enrollment_Id AS OFF_ENROLLMENT_ID,
				A.Member_Registration_no AS MEMBER_ID,
				A.Member_Name AS MEMBER_NAME,
				A.FatherSpouse_Name AS FATHER_NAME,
				A.Gender AS GENDER_CODE,
				E.VALUE_DESC AS GENDER,
				A.Relation AS RELATION_CODE,
				F.VALUE_DESC AS RELATION,
				A.Mother_Name AS MOTHER_NAME,
				Convert(varchar,A.DateOfBirth,103) AS DOB,
				A.Age,
				A.Mobile_no AS MOBILE_NO,
				A.Aadhar_no AS AADHAAR_NO,
				A.Family_ID AS FAMILY_ID,
				A.Ration_Card_Type,
				A.Beneficiary_Type,
				A.Source_Type AS SOURCE_TYPE,
				A.Source_ID AS SOURCE_ID,
				A.State_ID AS STATE_CODE,
				A.District_ID AS DISTRICT_CODE,
				A.SubDistrict_ID AS SUBDISTRICT_CODE,
				A.Block_ID AS BLOCK_CODE,
				A.Village_ID AS VILLAGE_CODE,
				A.Member_Address AS [ADDRESS],
				--A.Member_Address1,
				--A.Member_Address2,
				A.PinCode AS PINCODE,
				--A.Verification_Date,
				--A.Expiry_Dates,
				--A.Verification_Mode,
				A.Premium_Paid,
				--A.Designation,
				--A.Date_of_Appointment,
				--A.Pay_Level,
				A.Insurance_wallet,
				A.Approved_By_self,
				A.Approved_Date_Self,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=2 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_ISA,
				FORMAT(A.Approved_Date_ISA, 'dd/MM/yyyy HH:mm') CREATED_DATE_ISA,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=3 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_SHA,
				FORMAT(A.Approved_Date_SHA, 'dd/MM/yyyy HH:mm') CREATED_DATE_SHA,
				A.IP_Mac_No,
				A.Enrollment_Status AS ENROLLMENT_STATUS,
				A.Is_Blocklist AS ENROLLMENT_BLOCKED,
				A.Enrollment_From,
				A.Enrollment_To,
				A.Created_by,
				FORMAT(A.Created_Date, 'dd/MM/yyyy HH:mm') Created_Date,
				A.IsVerified,
				--A.Verified_by,
				--A.Verified_Date,
				C.WEIGHTAGE,
				'1' as SHOW_ACTION,
				A.Created_by SUBMITTED_BY,
				FORMAT(A.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS SUBMITTED_DATE ,
				A.Beneficiary_Type as CATEGORY_CODE
				, FORMAT(B.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS MODIFIED_DATE
			FROM Member_Registration_Details A
			INNER JOIN BIS_MEMBER_AADHAAR_DETAILS B ON A.Member_Registration_no=B.MEMBER_REGISTRATION_NO
			INNER JOIN BIS_MEMBER_REGISTRATION_ALLOCATION C ON A.Member_Registration_no=C.MEMBER_REGISTRATION_NO 
			LEFT JOIN Member_Details D ON D.Member_Registration_no=A.MEMBER_REGISTRATION_NO
			LEFT JOIN LOOKUP_VALUE E ON E.VALUE_ID=A.Gender   AND E.[TYPE_ID]='11'
			LEFT JOIN LOOKUP_VALUE F ON F.VALUE_ID=A.Relation AND F.[TYPE_ID]='12'
			WHERE A.Enrollment_Status='2'		
			AND ((ISNULL(@SEARCHBY,'') = '' AND 1=1)			  OR
				 (@SEARCHBY = '1' AND D.MUHCS_ID = @SEARCHVALUE)  OR 
				 (@SEARCHBY = '2' AND A.Family_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '3' AND A.Aadhar_no = @SEARCHVALUE) OR 
				 (@SEARCHBY = '4' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '5' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '6' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '7' AND cast(A.Enrollment_Id as varchar) = @SEARCHVALUE))
			ORDER BY A.Enrollment_Id ASC,A.Relation ASC;
		END
		ELSE IF(@STATUS='S')
		BEGIN
			--PENDING DATA
			SELECT distinct
				A.Member_Seq_ID ,
				A.Enrollment_Id AS ENROLLMENT_ID,
				A.Offline_Enrollment_Id AS OFF_ENROLLMENT_ID,
				A.Member_Registration_no AS MEMBER_ID,
				A.Member_Name AS MEMBER_NAME,
				A.FatherSpouse_Name AS FATHER_NAME,
				A.Gender AS GENDER_CODE,
				E.VALUE_DESC AS GENDER,
				A.Relation AS RELATION_CODE,
				F.VALUE_DESC AS RELATION,
				A.Mother_Name AS MOTHER_NAME,
				Convert(varchar,A.DateOfBirth,103) AS DOB,
				A.Age,
				A.Mobile_no AS MOBILE_NO,
				A.Aadhar_no AS AADHAAR_NO,
				A.Family_ID AS FAMILY_ID,
				A.Ration_Card_Type,
				A.Beneficiary_Type,
				A.Source_Type AS SOURCE_TYPE,
				A.Source_ID AS SOURCE_ID,
				A.State_ID AS STATE_CODE,
				A.District_ID AS DISTRICT_CODE,
				A.SubDistrict_ID AS SUBDISTRICT_CODE,
				A.Block_ID AS BLOCK_CODE,
				A.Village_ID AS VILLAGE_CODE,
				A.Member_Address AS [ADDRESS],
				--A.Member_Address1,
				--A.Member_Address2,
				A.PinCode AS PINCODE,
				--A.Verification_Date,
				--A.Expiry_Dates,
				--A.Verification_Mode,
				A.Premium_Paid,
				--A.Designation,
				--A.Date_of_Appointment,
				--A.Pay_Level,
				A.Insurance_wallet,
				A.Approved_By_self,
				A.Approved_Date_Self,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=2 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_ISA,
				FORMAT(A.Approved_Date_ISA, 'dd/MM/yyyy HH:mm') CREATED_DATE_ISA,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=3 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_SHA,
				FORMAT(A.Approved_Date_SHA, 'dd/MM/yyyy HH:mm') CREATED_DATE_SHA,
				A.IP_Mac_No,
				A.Enrollment_Status AS ENROLLMENT_STATUS,
				A.Is_Blocklist AS ENROLLMENT_BLOCKED,
				A.Enrollment_From,
				A.Enrollment_To,
				A.Created_by,
				FORMAT(A.Created_Date, 'dd/MM/yyyy HH:mm') Created_Date,
				A.IsVerified,
				--A.Verified_by,
				--A.Verified_Date,
				C.WEIGHTAGE,
				'0' as SHOW_ACTION,
				A.Created_by SUBMITTED_BY,
				FORMAT(A.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS SUBMITTED_DATE,
				A.Beneficiary_Type as CATEGORY_CODE
				, FORMAT(B.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS MODIFIED_DATE
			FROM Member_Registration_Details A
			INNER JOIN BIS_MEMBER_AADHAAR_DETAILS B ON A.Member_Registration_no=B.MEMBER_REGISTRATION_NO
			INNER JOIN BIS_MEMBER_REGISTRATION_ALLOCATION C ON A.Member_Registration_no=C.MEMBER_REGISTRATION_NO 
			LEFT JOIN Member_Details D ON D.Member_Registration_no=A.MEMBER_REGISTRATION_NO
			LEFT JOIN LOOKUP_VALUE E ON E.VALUE_ID=A.Gender   AND E.[TYPE_ID]='11'
			LEFT JOIN LOOKUP_VALUE F ON F.VALUE_ID=A.Relation AND F.[TYPE_ID]='12'
			WHERE A.Enrollment_Status=(CASE WHEN @LEVEL='2' THEN '2' WHEN @LEVEL='3' THEN '3' ELSE '' END)
			AND C.CURRENT_LEVEL=@LEVEL 
			--AND ISNULL(C.ASSIGNED_TO,'')=(CASE WHEN @LEVEL='2' THEN @AllocatedUserID ELSE '' END) 
			AND C.IS_FINAL=''
			AND ((ISNULL(@SEARCHBY,'') = '' AND 1=1)			  OR
				 (@SEARCHBY = '1' AND D.MUHCS_ID  = @SEARCHVALUE) OR 
				 (@SEARCHBY = '2' AND A.Family_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '3' AND A.Aadhar_no = @SEARCHVALUE) OR 
				 (@SEARCHBY = '4' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '5' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '6' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '7' AND cast(A.Enrollment_Id as varchar) = @SEARCHVALUE))
			ORDER BY A.Enrollment_Id ASC,A.Relation ASC;			
			--REJECTED DATA
			SELECT distinct
				A.Member_Seq_ID ,
				A.Enrollment_Id AS ENROLLMENT_ID,
				A.Offline_Enrollment_Id AS OFF_ENROLLMENT_ID,
				A.Member_Registration_no AS MEMBER_ID,
				A.Member_Name AS MEMBER_NAME,
				A.FatherSpouse_Name AS FATHER_NAME,
				A.Gender AS GENDER_CODE,
				E.VALUE_DESC AS GENDER,
				A.Relation AS RELATION_CODE,
				F.VALUE_DESC AS RELATION,
				A.Mother_Name AS MOTHER_NAME,
				Convert(varchar,A.DateOfBirth,103) AS DOB,
				A.Age,
				A.Mobile_no AS MOBILE_NO,
				A.Aadhar_no AS AADHAAR_NO,
				A.Family_ID AS FAMILY_ID,
				A.Ration_Card_Type,
				A.Beneficiary_Type,
				A.Source_Type AS SOURCE_TYPE,
				A.Source_ID AS SOURCE_ID,
				A.State_ID AS STATE_CODE,
				A.District_ID AS DISTRICT_CODE,
				A.SubDistrict_ID AS SUBDISTRICT_CODE,
				A.Block_ID AS BLOCK_CODE,
				A.Village_ID AS VILLAGE_CODE,
				A.Member_Address AS [ADDRESS],
				--A.Member_Address1,
				--A.Member_Address2,
				A.PinCode AS PINCODE,
				--A.Verification_Date,
				--A.Expiry_Dates,
				--A.Verification_Mode,
				A.Premium_Paid,
				--A.Designation,
				--A.Date_of_Appointment,
				--A.Pay_Level,
				A.Insurance_wallet,
				A.Approved_By_self,
				A.Approved_Date_Self,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=2 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_ISA,
				FORMAT(A.Approved_Date_ISA, 'dd/MM/yyyy HH:mm') CREATED_DATE_ISA,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=3 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_SHA,
				FORMAT(A.Approved_Date_SHA, 'dd/MM/yyyy HH:mm') CREATED_DATE_SHA,
				A.IP_Mac_No,
				A.Enrollment_Status AS ENROLLMENT_STATUS,
				A.Is_Blocklist AS ENROLLMENT_BLOCKED,
				A.Enrollment_From,
				A.Enrollment_To,
				A.Created_by,
				FORMAT(A.Created_Date, 'dd/MM/yyyy HH:mm') Created_Date,
				A.IsVerified,
				--A.Verified_by,
				--A.Verified_Date,
				C.WEIGHTAGE,
				'0' as SHOW_ACTION,
				A.Created_by SUBMITTED_BY,
				FORMAT(A.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS SUBMITTED_DATE ,
				A.Beneficiary_Type as CATEGORY_CODE
				, FORMAT(B.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS MODIFIED_DATE
			FROM Member_Registration_Details A
			INNER JOIN BIS_MEMBER_AADHAAR_DETAILS B ON A.Member_Registration_no=B.MEMBER_REGISTRATION_NO
			INNER JOIN BIS_MEMBER_REGISTRATION_ALLOCATION C ON A.Member_Registration_no=C.MEMBER_REGISTRATION_NO
			LEFT JOIN Member_Details D ON D.Member_Registration_no=A.MEMBER_REGISTRATION_NO
			LEFT JOIN LOOKUP_VALUE E ON E.VALUE_ID=A.Gender   AND E.[TYPE_ID]='11'
			LEFT JOIN LOOKUP_VALUE F ON F.VALUE_ID=A.Relation AND F.[TYPE_ID]='12'
			WHERE A.Enrollment_Status= (CASE WHEN @LEVEL='2' THEN '3' ELSE '5' END)
			AND C.CURRENT_LEVEL=@LEVEL 
			--AND ISNULL(C.ASSIGNED_TO,'')= @AllocatedUserID--(CASE WHEN @LEVEL='2' THEN @AllocatedUserID ELSE '' END) 
			AND C.IS_FINAL=(CASE WHEN @LEVEL='2' THEN 'N' ELSE 'Y' END) 
			AND ((ISNULL(@SEARCHBY,'') = '' AND 1=1)			  OR
				 (@SEARCHBY = '1' AND D.MUHCS_ID = @SEARCHVALUE)  OR 
				 (@SEARCHBY = '2' AND A.Family_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '3' AND A.Aadhar_no = @SEARCHVALUE) OR 
				 (@SEARCHBY = '4' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '5' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '6' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '7' AND cast(A.Enrollment_Id as varchar) = @SEARCHVALUE))
			ORDER BY A.Enrollment_Id ASC,A.Relation ASC;	
			--Approved data
			SELECT distinct
				A.Member_Seq_ID ,
				A.Enrollment_Id AS ENROLLMENT_ID,
				A.Offline_Enrollment_Id AS OFF_ENROLLMENT_ID,
				A.Member_Registration_no AS MEMBER_ID,
				A.Member_Name AS MEMBER_NAME,
				A.FatherSpouse_Name AS FATHER_NAME,
				A.Gender AS GENDER_CODE,
				E.VALUE_DESC AS GENDER,
				A.Relation AS RELATION_CODE,
				F.VALUE_DESC AS RELATION,
				A.Mother_Name AS MOTHER_NAME,
				Convert(varchar,A.DateOfBirth,103) AS DOB,
				A.Age,
				A.Mobile_no AS MOBILE_NO,
				A.Aadhar_no AS AADHAAR_NO,
				A.Family_ID AS FAMILY_ID,
				A.Ration_Card_Type,
				A.Beneficiary_Type,
				A.Source_Type AS SOURCE_TYPE,
				A.Source_ID AS SOURCE_ID,
				A.State_ID AS STATE_CODE,
				A.District_ID AS DISTRICT_CODE,
				A.SubDistrict_ID AS SUBDISTRICT_CODE,
				A.Block_ID AS BLOCK_CODE,
				A.Village_ID AS VILLAGE_CODE,
				A.Member_Address AS [ADDRESS],
				--A.Member_Address1,
				--A.Member_Address2,
				A.PinCode AS PINCODE,
				--A.Verification_Date,
				--A.Expiry_Dates,
				--A.Verification_Mode,
				A.Premium_Paid,
				--A.Designation,
				--A.Date_of_Appointment,
				--A.Pay_Level,
				A.Insurance_wallet,
				A.Approved_By_self,
				A.Approved_Date_Self,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=2 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_ISA,
				FORMAT(A.Approved_Date_ISA, 'dd/MM/yyyy HH:mm') CREATED_DATE_ISA,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=3 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_SHA,
				FORMAT(A.Approved_Date_SHA, 'dd/MM/yyyy HH:mm') CREATED_DATE_SHA,
				A.IP_Mac_No,
				A.Enrollment_Status AS ENROLLMENT_STATUS,
				A.Is_Blocklist AS ENROLLMENT_BLOCKED,
				A.Enrollment_From,
				A.Enrollment_To,
				A.Created_by,
				FORMAT(A.Created_Date, 'dd/MM/yyyy HH:mm') Created_Date,
				A.IsVerified,
				--A.Verified_by,
				--A.Verified_Date,
				C.WEIGHTAGE,
				'0' as SHOW_ACTION,
				A.Created_by SUBMITTED_BY,
				FORMAT(A.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS SUBMITTED_DATE,
				A.Beneficiary_Type as CATEGORY_CODE,
				FORMAT(B.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS MODIFIED_DATE
			FROM Member_Registration_Details A
			INNER JOIN BIS_MEMBER_AADHAAR_DETAILS B ON A.Member_Registration_no=B.MEMBER_REGISTRATION_NO
			INNER JOIN BIS_MEMBER_REGISTRATION_ALLOCATION C ON A.Member_Registration_no=C.MEMBER_REGISTRATION_NO 
			LEFT JOIN Member_Details D ON D.Member_Registration_no=A.MEMBER_REGISTRATION_NO
			LEFT JOIN LOOKUP_VALUE E ON E.VALUE_ID=A.Gender   AND E.[TYPE_ID]='11'
			LEFT JOIN LOOKUP_VALUE F ON F.VALUE_ID=A.Relation AND F.[TYPE_ID]='12'
			WHERE A.Enrollment_Status='4'
			AND C.CURRENT_LEVEL=@LEVEL 
			--AND C.CURRENT_LEVEL=@LEVEL 
			--AND ISNULL(C.ASSIGNED_TO,'')=@AllocatedUserID--(CASE WHEN @LEVEL='2' THEN @AllocatedUserID ELSE '' END) 
			AND C.IS_FINAL='Y'
			AND ((ISNULL(@SEARCHBY,'') = '' AND 1=1)			  OR
				 (@SEARCHBY = '1' AND D.MUHCS_ID = @SEARCHVALUE)  OR 
				 (@SEARCHBY = '2' AND A.Family_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '3' AND A.Aadhar_no = @SEARCHVALUE) OR 
				 (@SEARCHBY = '4' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '5' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '6' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '7' AND cast(A.Enrollment_Id as varchar) = @SEARCHVALUE))
			ORDER BY A.Enrollment_Id ASC,A.Relation ASC;		
			-- ISA BIS PENDING FORM		
			SELECT distinct
				A.Member_Seq_ID ,
				A.Enrollment_Id AS ENROLLMENT_ID,
				A.Offline_Enrollment_Id AS OFF_ENROLLMENT_ID,
				A.Member_Registration_no AS MEMBER_ID,
				A.Member_Name AS MEMBER_NAME,
				A.FatherSpouse_Name AS FATHER_NAME,
				A.Gender AS GENDER_CODE,
				E.VALUE_DESC AS GENDER,
				A.Relation AS RELATION_CODE,
				F.VALUE_DESC AS RELATION,
				A.Mother_Name AS MOTHER_NAME,
				Convert(varchar,A.DateOfBirth,103) AS DOB,
				A.Age,
				A.Mobile_no AS MOBILE_NO,
				A.Aadhar_no AS AADHAAR_NO,
				A.Family_ID AS FAMILY_ID,
				A.Ration_Card_Type,
				A.Beneficiary_Type,
				A.Source_Type AS SOURCE_TYPE,
				A.Source_ID AS SOURCE_ID,
				A.State_ID AS STATE_CODE,
				A.District_ID AS DISTRICT_CODE,
				A.SubDistrict_ID AS SUBDISTRICT_CODE,
				A.Block_ID AS BLOCK_CODE,
				A.Village_ID AS VILLAGE_CODE,
				A.Member_Address AS [ADDRESS],
				--A.Member_Address1,
				--A.Member_Address2,
				A.PinCode AS PINCODE,
				--A.Verification_Date,
				--A.Expiry_Dates,
				--A.Verification_Mode,
				A.Premium_Paid,
				--A.Designation,
				--A.Date_of_Appointment,
				--A.Pay_Level,
				A.Insurance_wallet,
				A.Approved_By_self,
				A.Approved_Date_Self,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=2 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_ISA,
				FORMAT(A.Approved_Date_ISA, 'dd/MM/yyyy HH:mm') CREATED_DATE_ISA,
				(SELECT TOP 1 T.ASSIGNED_TO FROM BIS_MEMBER_REGISTRATION_ALLOCATION T WHERE T.MEMBER_REGISTRATION_NO=A.Member_Registration_no AND T.CURRENT_LEVEL=3 AND T.CURRENT_STATUS IN ('A','R')) CREATED_BY_SHA,
				FORMAT(A.Approved_Date_SHA, 'dd/MM/yyyy HH:mm') CREATED_DATE_SHA,
				A.IP_Mac_No,
				A.Enrollment_Status AS ENROLLMENT_STATUS,
				A.Is_Blocklist AS ENROLLMENT_BLOCKED,
				A.Enrollment_From,
				A.Enrollment_To,
				A.Created_by,
				FORMAT(A.Created_Date, 'dd/MM/yyyy HH:mm') Created_Date,
				A.IsVerified,
				--A.Verified_by,
				--A.Verified_Date,
				C.WEIGHTAGE,
				'0' as SHOW_ACTION,
				A.Created_by SUBMITTED_BY,
				FORMAT(A.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS SUBMITTED_DATE ,
				A.Beneficiary_Type as CATEGORY_CODE
				, FORMAT(B.CREATED_DATE, 'dd/MM/yyyy HH:mm') AS MODIFIED_DATE
			FROM Member_Registration_Details A
			INNER JOIN BIS_MEMBER_AADHAAR_DETAILS B ON A.Member_Registration_no=B.MEMBER_REGISTRATION_NO
			INNER JOIN BIS_MEMBER_REGISTRATION_ALLOCATION C ON A.Member_Registration_no=C.MEMBER_REGISTRATION_NO 
			LEFT JOIN Member_Details D ON D.Member_Registration_no=A.MEMBER_REGISTRATION_NO
			LEFT JOIN LOOKUP_VALUE E ON E.VALUE_ID=A.Gender   AND E.[TYPE_ID]='11'
			LEFT JOIN LOOKUP_VALUE F ON F.VALUE_ID=A.Relation AND F.[TYPE_ID]='12'
			WHERE A.Enrollment_Status='2'		
			AND ((ISNULL(@SEARCHBY,'') = '' AND 1=1)			  OR
				 (@SEARCHBY = '1' AND D.MUHCS_ID = @SEARCHVALUE)  OR 
				 (@SEARCHBY = '2' AND A.Family_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '3' AND A.Aadhar_no = @SEARCHVALUE) OR 
				 (@SEARCHBY = '4' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '5' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '6' AND A.Source_ID = @SEARCHVALUE) OR 
				 (@SEARCHBY = '7' AND cast(A.Enrollment_Id as varchar) = @SEARCHVALUE))
			ORDER BY A.Enrollment_Id ASC,A.Relation ASC;
		END
    END TRY
	BEGIN CATCH
	SET @ERRORNUMBER=ERROR_NUMBER();
	SET @ERRORMSG=ERROR_MESSAGE();
	INSERT INTO ErrorLog  VALUES(GETDATE(),'SP','BIS_FETCH_BENEFICIARY_TRANSACTION',@ERRORNUMBER,@ERRORMSG);
	END CATCH
END
GO


