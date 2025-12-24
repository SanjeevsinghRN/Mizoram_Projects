CREATE Procedure [dbo].[BIS_FETCHMEMBERS_VERIFICATION](
    @ENTITYCODE VARCHAR(25) = NULL, 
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
	@SEARCHALL CHAR(1)=NULL,
	@BENEFICIARY_TYPE CHAR(1)=NULL,
	@BENEFICIARY_MOBILE NVARCHAR(10)=NULL,	
	@SEARCHBY NVARCHAR(10)=NULL,
	@SEARCHVALUE NVARCHAR(20)=NULL
)
AS 
BEGIN
    SET NOCOUNT OFF;
	DECLARE @ERRORNUMBER int ,@ERRORMSG VARCHAR(1000)
    BEGIN TRY
		IF(@SEARCHALL='Y')
		BEGIN
			IF(@BENEFICIARY_TYPE='B')
			BEGIN
				SELECT DISTINCT
					A.Member_Seq_ID ,
					A.Enrollment_Id AS ENROLLMENT_ID,
					A.Offline_Enrollment_Id AS OFF_ENROLLMENT_ID,
					A.Member_Registration_no AS MEMBER_ID,
					A.Member_Name AS MEMBER_NAME,
					A.FatherSpouse_Name AS FATHER_NAME,
					A.Gender AS GENDER_CODE,
					C.VALUE_DESC AS GENDER,
					A.Relation AS RELATION_CODE,
					D.VALUE_DESC AS RELATION,
					A.Mother_Name AS MOTHER_NAME,
					CONVERT(VARCHAR, A.DateOfBirth, 103) AS DOB,
					A.Age,
					A.Photo,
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
					(CASE WHEN ISNULL(@ENROLLMENTID,'') !='' THEN A.Payment_Refid ELSE '' END) AS Payment_Refid,
					A.Insurance_wallet,
					A.Approved_By_self,
					A.Approved_Date_Self,
					A.Approved_By_ISA,
					A.Approved_Date_ISA,
					A.Approved_By_SHA,
					A.Approved_Date_SHA,
					A.IP_Mac_No,
					A.Enrollment_Status AS ENROLLMENT_STATUS,
					A.Is_Blocklist AS ENROLLMENT_BLOCKED,
					A.Enrollment_From,
					A.Enrollment_To,
					A.Created_by,
					A.Created_Date,
					A.IsVerified,
					--A.Verified_by,
					--A.Verified_Date,
					ISNULL(B.MUHCS_ID,'') AS MUCHS_ID,
					ISNULL(B.ABHA_ID,'') AS ABHA_ID,
					ISNULL(B.PMJAY_ID,'') AS PMJAY_ID,
					F.VALUE_DESC AS EKYC_STATUS
					,A.Photo_File
					--(CASE WHEN (ISNULL(B.MUHCS_ID,'')='' AND (ISNULL(E.MEMBER_REGISTRATION_NO,''))='') THEN 'Unverified'
					--	  WHEN (ISNULL(B.MUHCS_ID,'')!='' AND (ISNULL(A.IsVarifyied,0))=1) THEN 'Verified'
					--	  WHEN ((ISNULL(F.MEMBER_REGISTRATION_NO,'')) !='' AND ISNULL(F.CURRENT_LEVEL,0)=1 AND ISNULL(F.CURRENT_STATUS,'')='R') THEN 'Pending ISA' 
					--	  WHEN ((ISNULL(F.MEMBER_REGISTRATION_NO,'')) !='' AND ISNULL(F.CURRENT_LEVEL,0)=2 AND ISNULL(F.CURRENT_STATUS,'')='R') THEN 'Pending SHA' 
					--	  WHEN ((ISNULL(G.MEMBER_REGISTRATION_NO,'')) !='' AND ISNULL(G.CURRENT_LEVEL,0)=3 AND ISNULL(G.CURRENT_STATUS,'')='R') THEN 'Rejected' 
					--	  WHEN ((ISNULL(E.MEMBER_REGISTRATION_NO,'')) !='' AND ISNULL(B.MUHCS_ID,'')='') THEN 'Pending ISA'
					--	  ELSE '' END) AS EKYC_STATUS
				FROM Member_Registration_Details A
				LEFT JOIN Member_Details B ON A.Member_Registration_no=B.Member_Registration_no
				LEFT JOIN LOOKUP_VALUE C ON C.VALUE_ID=A.Gender AND C.[TYPE_ID]='11'
				LEFT JOIN LOOKUP_VALUE D ON D.VALUE_ID=A.Relation AND D.[TYPE_ID]='12'
				LEFT JOIN BIS_MEMBER_AADHAAR_DETAILS E ON A.Member_Registration_no=E.MEMBER_REGISTRATION_NO
				LEFT JOIN LOOKUP_VALUE F ON F.VALUE_ID=A.Enrollment_Status AND F.[TYPE_ID]='18'
				--LEFT JOIN BIS_MEMBER_REGISTRATION_FORMTRANS F ON A.Member_Registration_no=F.MEMBER_REGISTRATION_NO
				--LEFT JOIN BIS_MEMBER_REGISTRATION_FORMHISTORY G ON A.Member_Registration_no=G.MEMBER_REGISTRATION_NO AND G.CURRENT_LEVEL=(SELECT Max(FH.CURRENT_LEVEL) FROM BIS_MEMBER_REGISTRATION_FORMHISTORY FH WHERE FH.MEMBER_REGISTRATION_NO=A.Member_Registration_no)
				--a left join BIS_MEMBER_ATTACHMENT_DETAILS b on a.Member_Registration_no=b.MEMBER_REGISTRATION_No
				WHERE A.Created_by = LTRIM(RTRIM(@BENEFICIARY_MOBILE))
				ORDER BY A.Relation ASC;
			END
			ELSE IF(@BENEFICIARY_TYPE='O')
			BEGIN
				SELECT DISTINCT
					A.Member_Seq_ID ,
					A.Enrollment_Id AS ENROLLMENT_ID,
					A.Offline_Enrollment_Id AS OFF_ENROLLMENT_ID,
					A.Member_Registration_no AS MEMBER_ID,
					A.Member_Name AS MEMBER_NAME,
					A.FatherSpouse_Name AS FATHER_NAME,
					A.Gender AS GENDER_CODE,
					C.VALUE_DESC AS GENDER,
					A.Relation AS RELATION_CODE,
					D.VALUE_DESC AS RELATION,
					A.Mother_Name AS MOTHER_NAME,
					CONVERT(VARCHAR, A.DateOfBirth, 103) AS DOB,
					A.Age,
					A.Photo,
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
					(CASE WHEN ISNULL(@ENROLLMENTID,'') !='' THEN A.Payment_Refid ELSE '' END) AS Payment_Refid,
					A.Insurance_wallet,
					A.Approved_By_self,
					A.Approved_Date_Self,
					A.Approved_By_ISA,
					A.Approved_Date_ISA,
					A.Approved_By_SHA,
					A.Approved_Date_SHA,
					A.IP_Mac_No,
					A.Enrollment_Status AS ENROLLMENT_STATUS,
					A.Is_Blocklist AS ENROLLMENT_BLOCKED,
					A.Enrollment_From,
					A.Enrollment_To,
					A.Created_by,
					A.Created_Date,
					A.IsVerified,
					--A.Verified_by,
					--A.Verified_Date,
					ISNULL(B.MUHCS_ID,'') AS MUCHS_ID,
					ISNULL(B.ABHA_ID,'') AS ABHA_ID,
					ISNULL(B.PMJAY_ID,'') AS PMJAY_ID,
					F.VALUE_DESC AS EKYC_STATUS
					,A.Photo_File
					--(CASE WHEN (ISNULL(B.MUHCS_ID,'')='' AND (ISNULL(E.MEMBER_REGISTRATION_NO,''))='') THEN 'Unverified'
					--	  WHEN (ISNULL(B.MUHCS_ID,'')!='' AND (ISNULL(A.IsVarifyied,0))=1) THEN 'Verified'
					--	  WHEN ((ISNULL(F.MEMBER_REGISTRATION_NO,'')) !='' AND ISNULL(F.CURRENT_LEVEL,0)=1 AND ISNULL(F.CURRENT_STATUS,'')='R') THEN 'Pending ISA' 
					--	  WHEN ((ISNULL(F.MEMBER_REGISTRATION_NO,'')) !='' AND ISNULL(F.CURRENT_LEVEL,0)=2 AND ISNULL(F.CURRENT_STATUS,'')='R') THEN 'Pending SHA' 
					--	  WHEN ((ISNULL(G.MEMBER_REGISTRATION_NO,'')) !='' AND ISNULL(G.CURRENT_LEVEL,0)=3 AND ISNULL(G.CURRENT_STATUS,'')='R') THEN 'Rejected' 
					--	  WHEN ((ISNULL(E.MEMBER_REGISTRATION_NO,'')) !='' AND ISNULL(B.MUHCS_ID,'')='') THEN 'Pending ISA'
					--	  ELSE '' END) AS EKYC_STATUS
				FROM Member_Registration_Details A
				LEFT JOIN Member_Details B ON A.Member_Registration_no=B.Member_Registration_no
				LEFT JOIN LOOKUP_VALUE C ON C.VALUE_ID=A.Gender AND C.[TYPE_ID]='11'
				LEFT JOIN LOOKUP_VALUE D ON D.VALUE_ID=A.Relation AND D.[TYPE_ID]='12'
				LEFT JOIN BIS_MEMBER_AADHAAR_DETAILS E ON A.Member_Registration_no=E.MEMBER_REGISTRATION_NO
				LEFT JOIN LOOKUP_VALUE F ON F.VALUE_ID=A.Enrollment_Status AND F.[TYPE_ID]='18'
				--LEFT JOIN BIS_MEMBER_REGISTRATION_FORMTRANS F ON A.Member_Registration_no=F.MEMBER_REGISTRATION_NO
				--LEFT JOIN BIS_MEMBER_REGISTRATION_FORMHISTORY G ON A.Member_Registration_no=G.MEMBER_REGISTRATION_NO AND G.CURRENT_LEVEL=(SELECT Max(FH.CURRENT_LEVEL) FROM BIS_MEMBER_REGISTRATION_FORMHISTORY FH WHERE FH.MEMBER_REGISTRATION_NO=A.Member_Registration_no)
				--a left join BIS_MEMBER_ATTACHMENT_DETAILS b on a.Member_Registration_no=b.MEMBER_REGISTRATION_No
				WHERE A.Enrollment_Id = LTRIM(RTRIM(@ENROLLMENTID))
				ORDER BY A.Relation ASC;
			END
		END
		ELSE
		BEGIN
			IF(@BENEFICIARY_TYPE='B')
			BEGIN
				SELECT DISTINCT
					A.Member_Seq_ID ,
					A.Enrollment_Id AS ENROLLMENT_ID,
					A.Offline_Enrollment_Id AS OFF_ENROLLMENT_ID,
					A.Member_Registration_no AS MEMBER_ID,
					A.Member_Name AS MEMBER_NAME,
					A.FatherSpouse_Name AS FATHER_NAME,
					A.Gender AS GENDER_CODE,
					C.VALUE_DESC AS GENDER,
					A.Relation AS RELATION_CODE,
					D.VALUE_DESC AS RELATION,
					A.Mother_Name AS MOTHER_NAME,
					CONVERT(VARCHAR, A.DateOfBirth, 103) AS DOB,
					A.Age,
					A.Photo,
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
					(CASE WHEN ISNULL(@ENROLLMENTID,'') !='' THEN A.Payment_Refid ELSE '' END) AS Payment_Refid,
					A.Insurance_wallet,
					A.Approved_By_self,
					A.Approved_Date_Self,
					A.Approved_By_ISA,
					A.Approved_Date_ISA,
					A.Approved_By_SHA,
					A.Approved_Date_SHA,
					A.IP_Mac_No,
					A.Enrollment_Status AS ENROLLMENT_STATUS,
					A.Is_Blocklist AS ENROLLMENT_BLOCKED,
					A.Enrollment_From,
					A.Enrollment_To,
					A.Created_by,
					A.Created_Date,
					A.IsVerified,
					--A.Verified_by,
					--A.Verified_Date,
					ISNULL(B.MUHCS_ID,'') AS MUCHS_ID,
					ISNULL(B.ABHA_ID,'') AS ABHA_ID,
					ISNULL(B.PMJAY_ID,'') AS PMJAY_ID,
					F.VALUE_DESC AS EKYC_STATUS
					,A.Photo_File
					FROM Member_Registration_Details A
					LEFT JOIN Member_Details B ON A.Member_Registration_no=B.Member_Registration_no
					LEFT JOIN LOOKUP_VALUE C ON C.VALUE_ID=A.Gender AND C.[TYPE_ID]='11'
					LEFT JOIN LOOKUP_VALUE D ON D.VALUE_ID=A.Relation AND D.[TYPE_ID]='12'
					LEFT JOIN BIS_MEMBER_AADHAAR_DETAILS E ON A.Member_Registration_no=E.MEMBER_REGISTRATION_NO
					LEFT JOIN LOOKUP_VALUE F ON F.VALUE_ID=A.Enrollment_Status AND F.[TYPE_ID]='18'
					WHERE A.Created_by = @BENEFICIARY_MOBILE AND A.Beneficiary_Type='1' AND ISNULL(A.Enrollment_Status,'') !=''
					AND (( ISNULL(@SEARCHBY,'') ='' AND A.Created_by=@BENEFICIARY_MOBILE) OR
						  (@SEARCHBY = '1' AND B.MUHCS_ID = @SEARCHVALUE)   OR 
						  (@SEARCHBY = '2' AND A.Family_ID = @SEARCHVALUE) OR 
						  (@SEARCHBY = '3' AND A.Aadhar_no = @SEARCHVALUE) OR 
						  (@SEARCHBY = '4' AND A.Source_ID = @SEARCHVALUE) OR 
						  (@SEARCHBY = '5' AND A.Source_ID = @SEARCHVALUE) OR 
						  (@SEARCHBY = '6' AND A.Source_ID = @SEARCHVALUE) OR 
						  (@SEARCHBY = '7' AND cast(A.Enrollment_Id as varchar) = @SEARCHVALUE))
					ORDER BY A.Enrollment_Id ASC,A.Relation ASC;
			END
			ELSE IF(@BENEFICIARY_TYPE='O')
			BEGIN
				SELECT DISTINCT
					A.Member_Seq_ID ,
				A.Enrollment_Id AS ENROLLMENT_ID,
				A.Offline_Enrollment_Id AS OFF_ENROLLMENT_ID,
				A.Member_Registration_no AS MEMBER_ID,
				A.Member_Name AS MEMBER_NAME,
				A.FatherSpouse_Name AS FATHER_NAME,
				A.Gender AS GENDER_CODE,
				C.VALUE_DESC AS GENDER,
				A.Relation AS RELATION_CODE,
				D.VALUE_DESC AS RELATION,
				A.Mother_Name AS MOTHER_NAME,
				CONVERT(VARCHAR, A.DateOfBirth, 103) AS DOB,
				A.Age,
				A.Photo,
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
				(CASE WHEN ISNULL(@ENROLLMENTID,'') !='' THEN A.Payment_Refid ELSE '' END) AS Payment_Refid,
				A.Insurance_wallet,
				A.Approved_By_self,
				A.Approved_Date_Self,
				A.Approved_By_ISA,
				A.Approved_Date_ISA,
				A.Approved_By_SHA,
				A.Approved_Date_SHA,
				A.IP_Mac_No,
				A.Enrollment_Status AS ENROLLMENT_STATUS,
				A.Is_Blocklist AS ENROLLMENT_BLOCKED,
				A.Enrollment_From,
				A.Enrollment_To,
				A.Created_by,
				A.Created_Date,
				A.IsVerified,
				--A.Verified_by,
				--A.Verified_Date,
				ISNULL(B.MUHCS_ID,'') AS MUCHS_ID,
				ISNULL(B.ABHA_ID,'') AS ABHA_ID,
				ISNULL(B.PMJAY_ID,'') AS PMJAY_ID,
				F.VALUE_DESC AS EKYC_STATUS,
				B.MUHCS_Status
				,A.Photo_File
				FROM Member_Registration_Details A
				LEFT JOIN Member_Details B ON A.Member_Registration_no=B.Member_Registration_no
				LEFT JOIN LOOKUP_VALUE C ON C.VALUE_ID=A.Gender AND C.[TYPE_ID]='11'
				LEFT JOIN LOOKUP_VALUE D ON D.VALUE_ID=A.Relation AND D.[TYPE_ID]='12'
				LEFT JOIN BIS_MEMBER_AADHAAR_DETAILS E ON A.Member_Registration_no=E.MEMBER_REGISTRATION_NO
				LEFT JOIN LOOKUP_VALUE F ON F.VALUE_ID=A.Enrollment_Status AND F.[TYPE_ID]='18'
				WHERE ISNULL(A.Enrollment_Status,'') !=''
				AND (( @SEARCHBY = '1' AND B.MUHCS_ID = @SEARCHVALUE)   OR 
					  (@SEARCHBY = '2' AND A.Family_ID = @SEARCHVALUE) OR 
					  (@SEARCHBY = '3' AND A.Aadhar_no = @SEARCHVALUE) OR 
					  (@SEARCHBY = '4' AND A.Source_ID = @SEARCHVALUE) OR 
					  (@SEARCHBY = '5' AND A.Source_ID = @SEARCHVALUE) OR 
					  (@SEARCHBY = '6' AND A.Source_ID = @SEARCHVALUE) OR 
					  (@SEARCHBY = '7' AND cast(A.Enrollment_Id as varchar) = @SEARCHVALUE))
				ORDER BY A.Enrollment_Id ASC,A.Relation ASC;
			END
		END
    END TRY
	BEGIN CATCH
	SET @ERRORNUMBER=ERROR_NUMBER();
	SET @ERRORMSG=ERROR_MESSAGE();
	INSERT INTO ErrorLog  VALUES(GETDATE(),'SP','BIS_FETCHMEMBERS_VERIFICATION',@ERRORNUMBER,@ERRORMSG);
	END CATCH
END
GO


