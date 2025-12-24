

CREATE Procedure [dbo].[TMS_FETCHMEMBERS_DETAILS](
  --  @ENTITYCODE VARCHAR(25) = NULL, 
	@SEARCHBY VARCHAR(1)=NULL,
	@SEARCHVALUE VARCHAR(15)=NULL
)
AS 
BEGIN
    SET NOCOUNT OFF;
	DECLARE @ERRORNUMBER int ,@ERRORMSG VARCHAR(1000)
    BEGIN TRY
	
		
				SELECT DISTINCT
    A.Member_Seq_ID AS MemberSeqId,
    A.Enrollment_Id AS EnrollmentId,
    B.Offline_Enrollment_Id AS OfflineEnrollmentId,
    A.Member_Registration_no AS MemberRegistrationNo,
    A.Member_Name AS MemberName,
    A.FatherSpouse_Name AS FatherSpouseName,
    A.Gender AS Gender,
    C.VALUE_DESC AS GenderText,
    A.Relation AS Relation,
    D.VALUE_DESC AS RelationText,
    A.Mother_Name AS MotherName,
    CONVERT(VARCHAR, A.DateOfBirth, 103) AS DateOfBirth,
    B.Age AS Age,
    A.Mobile_no AS MobileNo,
    A.Aadhar_no AS AadhaarNo,   -- Changed to match model property
    A.Family_ID AS FamilyId,    -- Changed to match model property
    A.Ration_Card_Type AS RationCardType,
    A.Beneficiary_Type AS BeneficiaryType,
    A.Source_Type AS SourceType,
	F.VALUE_DESC AS SourceTypeName,
    A.Source_ID AS SourceId,
    A.State_ID AS StateId,
    B.District_ID AS DistrictId,
    A.SubDistrict_ID AS SubDistrictId,
    A.Block_ID AS BlockId,
    B.Village_ID AS VillageId,
    A.Member_Address AS MemberAddress,
    A.PinCode AS PinCode,
    B.Renewal_Date AS VerificationDate,
   -- A.Expiry_Dates AS ExpiryDates,
    --A.Verification_Mode AS VerificationMode,
    A.Premium_Paid AS PremiumPaid,
   -- A.Designation AS Designation,
    --A.Date_of_Appointment AS DateOfAppointment,
   -- A.Pay_Level AS PayLevel,
    A.Payment_Refid AS PaymentRefid,
    A.Insurance_wallet AS InsuranceWallet,
    A.Approved_By_self AS ApprovedBySelf,
    A.Approved_Date_Self AS ApprovedDateSelf,
    A.Approved_By_ISA AS ApprovedByIsa,
    A.Approved_Date_ISA AS ApprovedDateIsa,
    A.Approved_By_SHA AS ApprovedBySha,
    A.Approved_Date_SHA AS ApprovedDateSha,
    B.IP_Mac_No AS Ipno,
    A.Enrollment_Status AS EnrollmentStatus,
    A.Is_Blocklist AS IsBlocklist,
    A.Enrollment_From AS EnrollmentFrom,
    A.Enrollment_To AS EnrollmentTo,
    A.Created_by AS CreatedBy,
    A.Created_Date AS CreatedDate,
    --A.IsVarifyied AS IsVarifyied,
    --A.Verified_by AS VerifiedBy,
    --A.Verified_Date AS VerifiedDate,
    ISNULL(B.MUHCS_ID, '') AS MUCHS_ID,
    ISNULL(B.ABHA_ID, '') AS ABHA_ID,
    ISNULL(B.PMJAY_ID, '') AS PMJAY_ID
   
FROM 
    Member_Details B
    LEFT JOIN Member_Registration_Details A ON A.Member_Registration_no = B.Member_Registration_no
    LEFT JOIN LOOKUP_VALUE C ON C.VALUE_ID=A.Gender AND C.[TYPE_ID]='11'
	LEFT JOIN LOOKUP_VALUE D ON D.VALUE_ID=A.Relation AND D.[TYPE_ID]='12'
    LEFT JOIN BIS_MEMBER_AADHAAR_DETAILS E ON A.Member_Registration_no = E.MEMBER_REGISTRATION_NO
	LEFT JOIN LOOKUP_VALUE F ON F.VALUE_ID=A.Source_Type AND F.[TYPE_ID]='17'
  --  LEFT JOIN BIS_MEMBER_REGISTRATION_FORMTRANS F ON A.Member_Registration_no = F.MEMBER_REGISTRATION_NO
  --  LEFT JOIN BIS_MEMBER_REGISTRATION_FORMHISTORY G ON A.Member_Registration_no = G.MEMBER_REGISTRATION_NO AND G.CURRENT_LEVEL = (
    --    SELECT MAX(FH.CURRENT_LEVEL) 
    --    FROM BIS_MEMBER_REGISTRATION_FORMHISTORY FH 
   --     WHERE FH.MEMBER_REGISTRATION_NO = A.Member_Registration_no
  --  )
WHERE 
    ISNULL(A.Is_Blocklist, '') != 'Y'
    AND ((@SEARCHBY = '1' AND B.MUHCS_ID = @SEARCHVALUE) 
         OR (@SEARCHBY = '2' AND A.Family_ID = @SEARCHVALUE)
         OR (@SEARCHBY = '3' AND A.Aadhar_no = @SEARCHVALUE)
         OR (@SEARCHBY = '4' AND A.Source_ID = @SEARCHVALUE)
         OR (@SEARCHBY = '5' AND A.Source_ID = @SEARCHVALUE)
         OR (@SEARCHBY = '6' AND A.Source_ID = @SEARCHVALUE)
         OR (@SEARCHBY = '7' AND CAST(A.Enrollment_Id AS VARCHAR) = @SEARCHVALUE))
ORDER BY A.Relation ASC;

			
		
    END TRY
	BEGIN CATCH
	SET @ERRORNUMBER=ERROR_NUMBER();
	SET @ERRORMSG=ERROR_MESSAGE();
	INSERT INTO ErrorLog  VALUES(GETDATE(),'SP','TMS_FETCHMEMBERS_DETAILS',@ERRORNUMBER,@ERRORMSG);
	END CATCH
END
GO


