CREATE PROCEDURE [dbo].[BIS_UPDATE_MEMBER_REGISTRATION_DETAILS]
    @Member_Registration_no VARCHAR(15),
    @Member_Name VARCHAR(80) = NULL,
    @FatherSpouse_Name VARCHAR(80) = NULL,
    @Mother_Name VARCHAR(80) = NULL,
    @Gender SMALLINT = NULL,
    @Relation SMALLINT = NULL,
    @DateOfBirth DATE = NULL,
    @Age VARCHAR(3) = NULL,
    --@Photo VARBINARY(MAX) = NULL,
    @Mobile_no VARCHAR(10) = NULL,
    @Aadhar_no VARCHAR(64) = NULL,
    @Family_ID VARCHAR(15) = NULL,
    @Ration_Card_Type SMALLINT = NULL,
    @Beneficiary_Type SMALLINT = NULL,
    @Source_Type VARCHAR(5) = NULL,
    @Source_ID NVARCHAR(50) = NULL,
    @State_ID SMALLINT = NULL,
    @District_ID SMALLINT = NULL,
    @SubDistrict_ID SMALLINT = NULL,
    @Block_ID INT = NULL,
    @Village_ID INT = NULL,
    @Member_Address VARCHAR(250) = NULL,
    @PinCode VARCHAR(6) = NULL,
    @Modified_By VARCHAR(30) = NULL,
	@Output VARCHAR(50) OUT
AS
BEGIN
    SET NOCOUNT ON;
	BEGIN TRY
		DECLARE @Next_History_ID SMALLINT;

		SELECT @Next_History_ID = ISNULL(MAX(History_ID), 0) + 1
		FROM dbo.Member_Registration_Details_Audit
		WHERE Member_Registration_no = @Member_Registration_no;

		INSERT INTO dbo.Member_Registration_Details_Audit
		(
			Member_Seq_ID, History_ID, Enrollment_Id, Offline_Enrollment_Id,
			Member_Registration_no, Member_Name, FatherSpouse_Name, Mother_Name,
			Gender, Relation, DateOfBirth, Age, Photo, Mobile_no, Aadhar_no,
			Family_ID, Ration_Card_Type, Beneficiary_Type, Source_Type,
			Source_ID, State_ID, District_ID, SubDistrict_ID, Block_ID,
			Village_ID, Member_Address, PinCode, Premium_Paid, Payment_Refid,
			Insurance_wallet, IP_Mac_No, Approved_By_Self, Approved_Date_Self,
			Approved_By_ISA, Approved_Date_ISA, Approved_By_SHA, Approved_Date_SHA,
			Enrollment_Status, Is_Blocklist, Enrollment_From, Enrollment_To,
			Created_by, Created_Date, IsVerified, Scheme_ID, Policy_Code,
			Enrollment_Type, Reference_MUHCS_ID, Ration_Card_Number, Old_Family_ID
		)
		SELECT 
			Member_Seq_ID, @Next_History_ID, Enrollment_Id, Offline_Enrollment_Id,
			Member_Registration_no, Member_Name, FatherSpouse_Name, Mother_Name,
			Gender, Relation, DateOfBirth, Age, Photo, Mobile_no, Aadhar_no,
			Family_ID, Ration_Card_Type, Beneficiary_Type, Source_Type,
			Source_ID, State_ID, District_ID, SubDistrict_ID, Block_ID,
			Village_ID, Member_Address, PinCode, Premium_Paid, Payment_Refid,
			Insurance_wallet, IP_Mac_No, Approved_By_Self, Approved_Date_Self,
			Approved_By_ISA, Approved_Date_ISA, Approved_By_SHA, Approved_Date_SHA,
			Enrollment_Status, Is_Blocklist, Enrollment_From, Enrollment_To,
			Created_by, Created_Date, IsVerified, Scheme_ID, Policy_Code,
			Enrollment_Type, Reference_MUHCS_ID, Ration_Card_Number, Old_Family_ID
		FROM dbo.Member_Registration_Details
		WHERE Member_Registration_no = @Member_Registration_no;

		UPDATE dbo.Member_Registration_Details
		SET
			Member_Name        = ISNULL(@Member_Name, Member_Name),
			FatherSpouse_Name  = ISNULL(@FatherSpouse_Name, FatherSpouse_Name),
			Mother_Name        = ISNULL(@Mother_Name, Mother_Name),
			Gender             = ISNULL(@Gender, Gender),
			Relation           = ISNULL(@Relation, Relation),
			DateOfBirth        = ISNULL(@DateOfBirth, DateOfBirth),
			Age                = ISNULL(@Age, Age),
			--Photo              = ISNULL(@Photo, Photo),
			Mobile_no          = ISNULL(@Mobile_no, Mobile_no),
			Aadhar_no          = ISNULL(@Aadhar_no, Aadhar_no),
			Family_ID          = ISNULL(@Family_ID, Family_ID),
			--Ration_Card_Type   = ISNULL(@Ration_Card_Type, Ration_Card_Type),
			--Beneficiary_Type   = ISNULL(@Beneficiary_Type, Beneficiary_Type),
			--Source_Type        = ISNULL(@Source_Type, Source_Type),
			--Source_ID          = ISNULL(@Source_ID, Source_ID),
			State_ID           = ISNULL(@State_ID, State_ID),
			District_ID        = ISNULL(@District_ID, District_ID),
			SubDistrict_ID     = ISNULL(@SubDistrict_ID, SubDistrict_ID),
			Block_ID           = ISNULL(@Block_ID, Block_ID),
			Village_ID         = ISNULL(@Village_ID, Village_ID),
			Member_Address     = ISNULL(@Member_Address, Member_Address),
			PinCode            = ISNULL(@PinCode, PinCode)
			--Created_by         = ISNULL(@Modified_By, Created_by),
			--Created_Date       = GETDATE()
		WHERE Member_Registration_no = @Member_Registration_no;

		SET @Output = 'Success';
    END TRY
    BEGIN CATCH
	 DECLARE @ERROR_NUMBER INT;
        -- Set the error message if an exception occurs
		SET @ERROR_NUMBER=ERROR_NUMBER();
        SET @Output = ERROR_MESSAGE();
		--Inserting data to the Error Log table
		INSERT INTO ErrorLog  VALUES(GETDATE(),'SP','BIS_UPLOAD_MEMBER_PHOTO',@ERROR_NUMBER,@Output);
    END CATCH
END;
GO


