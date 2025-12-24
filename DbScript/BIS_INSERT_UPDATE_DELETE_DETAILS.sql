CREATE PROCEDURE [dbo].[BIS_INSERT_UPDATE_DELETE_DETAILS]
(
    @Member_Seq_ID BIGINT=null,
	@Enrollment_Id BIGINT=null,
	@Offline_Enrollment_Id BIGINT=null,
    @Member_Registration_no NVARCHAR(15),
    @Member_Name VARCHAR(80),
	@FatherSpouse_Name varchar(80)=null,
    @Gender INT=null,
    @Relation INT=null,
	@Mother_Name varchar(80)=null,
	@DateOfBirth datetime=null,
	@Age int=null,
    @Mobile_no CHAR(11)=null,
    @Aadhar_no NVARCHAR(12)=null,
    @Family_ID VARCHAR(12)=null,
    @Ration_Card_Type INT=null,
    @Beneficiary_Type INT=null,
    @Source_Type Nvarchar(10)=null,
	@Source_ID Varchar(80)=null,
    @State_ID INT=null,
    @District_ID INT=null,
	@SubDistrict_ID INT=null,
    @Block_ID INT=null,
    @Village_ID INT=null,
    @Member_Address VARCHAR(50)=null,
    @Member_Address1 VARCHAR(50)=null,
    @Member_Address2 VARCHAR(50)=null,
    @PinCode VARCHAR(6)=null,
    @Verification_Date DATETIME=null,
    @Expiry_Dates DATETIME=null,
    @Verification_Mode INT=null,
    @PMJAY_ID VARCHAR(50)=null,
    @ABHA_ID VARCHAR(50)=null,
    @MUHCS_ID VARCHAR(50)=null,
    @Premium_Paid DECIMAL(18, 0)=null,
    @Designation INT=null,
    @Date_of_Appointment DATETIME=null,
    @Pay_Level INT=null,
	@Payment_RefId Nvarchar(100)=null,
    @Insurance_wallet DECIMAL(18, 0)=null,
	@Approved_By_Self VARCHAR(50)=null,
    @Approved_Date_Self DATETIME=null,
    @Approved_By_ISA VARCHAR(50)=null,
    @Approved_Date_ISA DATETIME=null,
    @Approved_By_SHA VARCHAR(50)=null,
    @Approved_Date_SHA DATETIME=null,
	@Enrollment_Status Varchar(1)=null,
	@Is_Blocklist Varchar(1)=null,
	@Enrollment_From DateTime=Null,
	@Enrollment_To  DateTime=Null,
    @IP_Mac_No VARCHAR(50)=null,
    @Created_by VARCHAR(50)=null,
    @IsVerified INT=null,
	@Verified_by varchar(50)=null,
	@Verified_Date datetime=null,
    @actiontype VARCHAR(50)=null,
	@ModificationSeq int=null,
	@XmlText Xml=null,
	@EnrollmentType char(1)=null,
	@SchemeID varchar(20) = null,
	@PolicyCode varchar(20)=null,	
	@Output NVARCHAR(15) out
)
AS
BEGIN
    DECLARE @ERRORNUMBER INT, @ERRORMSG VARCHAR(MAX)
BEGIN TRY
    DECLARE @Handle INT;
	DECLARE @HISTORY_ID SMALLINT=0;
	SELECT @HISTORY_ID=COUNT(1)+1 FROM Member_Registration_Details_Audit WHERE Member_Registration_no=@Member_Registration_no;
    DECLARE @TBL_FILEDATA AS TABLE (
        CategoryType NVARCHAR(30),
        [FileName] NVARCHAR(255),
        FileType NVARCHAR(30),
        FilePath NVARCHAR(255),
        FileStatus NVARCHAR(10),
		[Member_Comments] NVARCHAR(500)
    );
	IF @XmlText IS NOT NULL
    BEGIN
        EXEC sp_xml_preparedocument @Handle OUTPUT, @XmlText;
        INSERT INTO @TBL_FILEDATA (CategoryType, [FileName], FileType, FilePath, FileStatus, Member_Comments)
        SELECT 
            Category_Type,
            Member_Filename,
            Member_FileType,
            Member_FilePath,
            Member_FileStatus,
            Member_Comments
        FROM OPENXML(@Handle, '/ArrayOfBIS_MemberAttachmentDetails/BIS_MemberAttachmentDetails', 2)
        WITH (
            Category_Type NVARCHAR(30),
            Member_Filename NVARCHAR(255),
            Member_FileType NVARCHAR(30),
            Member_FilePath NVARCHAR(255),
            Member_FileStatus NVARCHAR(10),
            Member_Comments NVARCHAR(500)
        );
        EXEC sp_xml_removedocument @Handle;
    END
	SELECT TOP 1 @Enrollment_From=ENROLLMENT_STARTDATE,@Enrollment_To=ENROLLMENT_ENDDATE FROM MUHCS_POLICY_MASTER WHERE POLICY_CODE=@PolicyCode

	IF @actiontype = 'insert' -- INSERT Operation
    BEGIN
		BEGIN TRY
			IF NOT EXISTS(SELECT 1 FROM Member_Registration_Details WHERE Member_Registration_no=@Member_Registration_no)
			BEGIN
				SET @Member_Seq_ID = next value for SEQ_MEMBER;
				--SET @Member_Registration_no=CAST(YEAR(GETDATE()) AS VARCHAR(4))+ RIGHT('000000000' + CAST((@Member_Seq_ID) AS VARCHAR(12)), 11);
				INSERT INTO [dbo].[Member_Registration_Details]
				(
					Member_Seq_ID,
					[Enrollment_Id],
					[Offline_Enrollment_Id],
					Member_Registration_no,
					Member_Name,
					FatherSpouse_Name,
					Gender,
					Relation,
					Mother_Name,
					DateOfBirth,
					Age,
					Mobile_no,
					Aadhar_no,
					Family_ID,
					Ration_Card_Type,
					Beneficiary_Type,
					Source_Type,
					Source_ID,
					State_ID,
					District_ID,
					SubDistrict_ID,
					Block_ID,
					Village_ID,
					Member_Address,
					--Member_Address1,
					--Member_Address2,
					PinCode,
					--Verification_Date,
					--Expiry_Dates,
					--Verification_Mode,
					Premium_Paid,
					--Designation,
					--Date_of_Appointment,
					--Pay_Level,
					Payment_Refid,
					Insurance_wallet,
					Approved_By_Self,
					Approved_Date_Self,
					Approved_By_ISA,
					Approved_Date_ISA,
					Approved_By_SHA,
					Approved_Date_SHA,
					Enrollment_Status,
					Is_Blocklist,
					Enrollment_From,
					Enrollment_To,
					IP_Mac_No,
					Created_by,
					Created_Date,
					IsVerified,
					enrollment_type,
					Scheme_ID,
					Policy_Code
					,H_Aadhar_No
					--,Verified_by
					--,Verified_Date
				)
				VALUES
				(
					@Member_Seq_ID,
					@Enrollment_Id,
					@Offline_Enrollment_Id,
					@Member_Registration_no,
					@Member_Name,
					@FatherSpouse_Name,
					@Gender,
					@Relation,
					@Mother_Name,
					@DateOfBirth,
					@Age,
					@Mobile_no,
					@Aadhar_no,
					@Family_ID,
					@Ration_Card_Type,
					@Beneficiary_Type,
					@Source_Type,
					@Source_ID,
					@State_ID,
					@District_ID,
					@SubDistrict_ID,
					@Block_ID,
					@Village_ID,
					@Member_Address,
					--@Member_Address1,
					--@Member_Address2,
					@PinCode,
					--@Verification_Date,
					--@Expiry_Dates,
					--@Verification_Mode,
					@Premium_Paid,
					--@Designation,
					--@Date_of_Appointment,
					--@Pay_Level,
					@Payment_RefId,
					@Insurance_wallet,
					@Approved_By_Self,
					@Approved_Date_Self,
					@Approved_By_ISA,
					@Approved_Date_ISA,
					@Approved_By_SHA,
					@Approved_Date_SHA,
					@Enrollment_Status,
					@Is_Blocklist,
					@Enrollment_From,
					@Enrollment_To,
					@IP_Mac_No,
					@Created_by,
					GETDATE(),
					@IsVerified,
					@EnrollmentType,
					@SchemeID,
					@PolicyCode,
					CONVERT(VARCHAR(64),HASHBYTES('SHA2_256',cast(@Aadhar_no AS VARCHAR(MAX))),2)
					--,@Verified_by
					--,@Verified_Date
				);
				INSERT INTO Member_Registration_Details_Audit(Member_Seq_ID
					,History_ID
					,Enrollment_Id
					,Offline_Enrollment_Id
					,Member_Registration_no
					,Member_Name
					,FatherSpouse_Name
					,Mother_Name
					,Gender
					,Relation
					,DateOfBirth
					,Age
					,Photo
					,Mobile_no
					,Aadhar_no
					,Family_ID
					,Ration_Card_Type
					,Beneficiary_Type
					,Source_Type
					,Source_ID
					,State_ID
					,District_ID
					,SubDistrict_ID
					,Block_ID
					,Village_ID
					,Member_Address
					,PinCode
					,Premium_Paid
					,Payment_Refid
					,Insurance_wallet
					,IP_Mac_No
					,Approved_By_Self
					,Approved_Date_Self
					,Approved_By_ISA
					,Approved_Date_ISA
					,Approved_By_SHA
					,Approved_Date_SHA
					,Enrollment_Status
					,Is_Blocklist
					,Enrollment_From
					,Enrollment_To
					,Created_by
					,Created_Date
					,IsVerified,
					Enrollment_Type,
					Scheme_ID,
					Policy_Code
					,H_Aadhar_No)
				select Member_Seq_ID
					,@HISTORY_ID
					,Enrollment_Id
					,Offline_Enrollment_Id
					,Member_Registration_no
					,Member_Name
					,FatherSpouse_Name
					,Mother_Name
					,Gender
					,Relation
					,DateOfBirth
					,Age
					,Photo
					,Mobile_no
					,Aadhar_no
					,Family_ID
					,Ration_Card_Type
					,Beneficiary_Type
					,Source_Type
					,Source_ID
					,State_ID
					,District_ID
					,SubDistrict_ID
					,Block_ID
					,Village_ID
					,Member_Address
					,PinCode
					,Premium_Paid
					,Payment_Refid
					,Insurance_wallet
					,IP_Mac_No
					,Approved_By_Self
					,Approved_Date_Self
					,Approved_By_ISA
					,Approved_Date_ISA
					,Approved_By_SHA
					,Approved_Date_SHA
					,Enrollment_Status
					,Is_Blocklist
					,Enrollment_From
					,Enrollment_To
					,Created_by
					,Created_Date
					,IsVerified
					,@EnrollmentType
					,Scheme_ID
					,Policy_Code
					,H_Aadhar_No
				from Member_Registration_Details 
				Where Member_Registration_no=@Member_Registration_no
				-- Insert file data into BIS_MEMBER_ATTACHMENT_DETAILS
                IF @XmlText IS NOT NULL
                    BEGIN
                        INSERT INTO BIS_MEMBER_ATTACHMENT_DETAILS
                        (
                            MEMBER_REGISTRATION_NO,
                            CATEGORY_TYPE,
                            MEMBER_FILENAME,
                            MEMBER_FILETYPE,
                            MEMBER_FILEPATH,
                            MEMBER_FILE_STATUS,
                            MEMBER_COMMENTS,
                            CREATED_ON,
                            CREATED_BY
                        )
                        SELECT 
                            @Member_Registration_no,
                            CategoryType,
                            [FileName],
                            [FileType],
                            [FilePath],
                            [FileStatus],
                            [Member_Comments],
                            GETDATE(),
                            @Created_by
                        FROM @TBL_FILEDATA;
                    END
				set @Output=@Member_Registration_no;
			END
			ELSE
			BEGIN
				Set @Output=0;
				SET @ERRORNUMBER=ERROR_NUMBER();
				SET @ERRORMSG=ERROR_MESSAGE();
				INSERT INTO ErrorLog  VALUES(GETDATE(),'SP','BIS_INSERT_UPDATE_DELETE_DETAILS',@ERRORNUMBER,@ERRORMSG);
			END
		END TRY
		BEGIN CATCH --something went wrong during the saving data
			Set @Output= 0
			SET @ERRORNUMBER=ERROR_NUMBER();
			SET @ERRORMSG=ERROR_MESSAGE();
			INSERT INTO ErrorLog  VALUES(GETDATE(),'SP','BIS_INSERT_UPDATE_DELETE_DETAILS',@ERRORNUMBER,@ERRORMSG);
		END CATCH
    END
    ELSE IF @actiontype = 'update' -- UPDATE Operation
    BEGIN
		BEGIN Try
			if exists(select 1 from [Member_Registration_Details] where  Member_Registration_no = @Member_Registration_no)
			BEGIN
				UPDATE [dbo].[Member_Registration_Details]
				SET 
					Member_Name = @Member_Name,
					FatherSpouse_Name=@FatherSpouse_Name,
					Gender = @Gender,
					Relation = @Relation,
					Mother_Name=@Mother_Name,
					DateOfBirth=@DateOfBirth,
					Age=@Age,
					Mobile_no = @Mobile_no,
					Aadhar_no = @Aadhar_no,
					Family_ID = @Family_ID,
					Ration_Card_Type = @Ration_Card_Type,
					Beneficiary_Type = @Beneficiary_Type,
					Source_Type = @Source_Type,
					Source_ID = @Source_ID,
					State_ID = @State_ID,
					District_ID = @District_ID,
					Block_ID = @Block_ID,
					Village_ID = @Village_ID,
					Member_Address = @Member_Address,
					--Member_Address1 = @Member_Address1,
					--Member_Address2 = @Member_Address2,
					PinCode = @PinCode,
					--Verification_Date = @Verification_Date,
					--Expiry_Dates = @Expiry_Dates,
					--Verification_Mode = @Verification_Mode,
					Premium_Paid = @Premium_Paid,
					--Designation = @Designation,
					--Date_of_Appointment = @Date_of_Appointment,
					--Pay_Level = @Pay_Level,
					Payment_Refid=@Payment_RefId,
					Insurance_wallet = @Insurance_wallet,
					Approved_By_ISA = @Approved_By_ISA,
					Approved_Date_ISA = @Approved_Date_ISA,
					Approved_By_SHA = @Approved_By_SHA,
					Approved_Date_SHA = @Approved_Date_SHA,
					IP_Mac_No = @IP_Mac_No,
					Created_by = @Created_by,
					Created_Date = GETDATE(),
					IsVerified = @IsVerified,
					--,Verified_by=@Verified_by
					--,Verified_Date=@Verified_Date
					Enrollment_Type=@EnrollmentType,
					Scheme_ID=@SchemeID,
					Policy_Code=@PolicyCode
					,H_Aadhar_No=CONVERT(VARCHAR(64),HASHBYTES('SHA2_256',cast(@Aadhar_no AS VARCHAR(MAX))),2)
				WHERE Member_Registration_no = @Member_Registration_no;

				INSERT INTO Member_Registration_Details_Audit(Member_Seq_ID
					,History_ID
					,Enrollment_Id
					,Offline_Enrollment_Id
					,Member_Registration_no
					,Member_Name
					,FatherSpouse_Name
					,Mother_Name
					,Gender
					,Relation
					,DateOfBirth
					,Age
					,Photo
					,Mobile_no
					,Aadhar_no
					,Family_ID
					,Ration_Card_Type
					,Beneficiary_Type
					,Source_Type
					,Source_ID
					,State_ID
					,District_ID
					,SubDistrict_ID
					,Block_ID
					,Village_ID
					,Member_Address
					,PinCode
					,Premium_Paid
					,Payment_Refid
					,Insurance_wallet
					,IP_Mac_No
					,Approved_By_Self
					,Approved_Date_Self
					,Approved_By_ISA
					,Approved_Date_ISA
					,Approved_By_SHA
					,Approved_Date_SHA
					,Enrollment_Status
					,Is_Blocklist
					,Enrollment_From
					,Enrollment_To
					,Created_by
					,Created_Date
					,IsVerified
					,Enrollment_Type
					,Scheme_ID
					,Policy_Code
					,H_Aadhar_No)
				select Member_Seq_ID
					,@HISTORY_ID
					,Enrollment_Id
					,Offline_Enrollment_Id
					,Member_Registration_no
					,Member_Name
					,FatherSpouse_Name
					,Mother_Name
					,Gender
					,Relation
					,DateOfBirth
					,Age
					,Photo
					,Mobile_no
					,Aadhar_no
					,Family_ID
					,Ration_Card_Type
					,Beneficiary_Type
					,Source_Type
					,Source_ID
					,State_ID
					,District_ID
					,SubDistrict_ID
					,Block_ID
					,Village_ID
					,Member_Address
					,PinCode
					,Premium_Paid
					,Payment_Refid
					,Insurance_wallet
					,IP_Mac_No
					,Approved_By_Self
					,Approved_Date_Self
					,Approved_By_ISA
					,Approved_Date_ISA
					,Approved_By_SHA
					,Approved_Date_SHA
					,Enrollment_Status
					,Is_Blocklist
					,Enrollment_From
					,Enrollment_To
					,Created_by
					,Created_Date
					,IsVerified
					,@EnrollmentType
					,Scheme_ID
					,Policy_Code
					,H_Aadhar_No
				from Member_Registration_Details
				Where Member_Registration_no=@Member_Registration_no
				---- if the file is not exists adding that file to attchament details for particular Registration number
				IF @XmlText IS NOT NULL
				BEGIN
					MERGE INTO BIS_MEMBER_ATTACHMENT_DETAILS AS target
					USING @TBL_FILEDATA AS source
					ON target.MEMBER_REGISTRATION_NO = @Member_Registration_no
					AND target.CATEGORY_TYPE = source.CategoryType
					AND target.MEMBER_FILETYPE = source.FileType
					WHEN NOT MATCHED BY TARGET
					THEN
					    INSERT (MEMBER_REGISTRATION_NO, CATEGORY_TYPE, MEMBER_FILENAME, MEMBER_FILETYPE, MEMBER_FILEPATH, MEMBER_FILE_STATUS, MEMBER_COMMENTS, CREATED_ON, CREATED_BY)
					    VALUES (@Member_Registration_no, source.CategoryType, source.FileName, source.FileType, source.FilePath, source.FileStatus, source.Member_Comments, GETDATE(), @Created_by);
					--updating the file details based on the category type and regitration number
					UPDATE BIS_MEMBER_ATTACHMENT_DETAILS 
					    SET
					        MEMBER_FILENAME = A.FileName,
					        MEMBER_FILE_STATUS = A.FileStatus,
					        MEMBER_FILEPATH = A.FilePath,
					        MODIFIED_BY = @Created_by,
					        MODIFIED_ON = GETDATE()
					    FROM @TBL_FILEDATA A
					    JOIN BIS_MEMBER_ATTACHMENT_DETAILS B ON A.CategoryType = B.CATEGORY_TYPE AND A.FileType = B.MEMBER_FILETYPE
					    WHERE B.MEMBER_REGISTRATION_NO = @Member_Registration_no;
				END

				set @Output=@Member_Registration_no;
			END
			ELSE
			BEGIN --if user not found
				set @Output=0
				SET @ERRORNUMBER=ERROR_NUMBER();
				SET @ERRORMSG=ERROR_MESSAGE();
				INSERT INTO ErrorLog  VALUES(GETDATE(),'SP','BIS_INSERT_UPDATE_DELETE_DETAILS',@ERRORNUMBER,@ERRORMSG);
			END
		END try
		BEGIN CATCH --if data unable to update
			Set @Output= 0
						SET @ERRORNUMBER=ERROR_NUMBER();
			SET @ERRORMSG=ERROR_MESSAGE();
			INSERT INTO ErrorLog  VALUES(GETDATE(),'SP','BIS_INSERT_UPDATE_DELETE_DETAILS',@ERRORNUMBER,@ERRORMSG);
		END CATCH
	END
    ELSE IF @actiontype = 'delete' -- DELETE Operation
    BEGIN
		if exists(select 1 from [Member_Registration_Details] where  Member_Registration_no = @Member_Registration_no)--check wheather the user exists or not
		BEGIN
			BEGIN Try
				DELETE FROM [dbo].[BIS_MEMBER_ATTACHMENT_DETAILS] WHERE Member_Registration_no=@Member_Registration_no
				DELETE FROM [dbo].[Member_Registration_Details] WHERE Member_Registration_no = @Member_Registration_no;
				set @Output=@Member_Registration_no --if data has deleted 
			END Try
			BEGIN CATCH
				Set @Output= 0;
			END CATCH
		END
		ELSE
		BEGIN 
			set @Output=0 --if user with the given @Member_Registration_no not available in our database
			SET @ERRORNUMBER=ERROR_NUMBER();
			SET @ERRORMSG=ERROR_MESSAGE();
			INSERT INTO ErrorLog  VALUES(GETDATE(),'SP','BIS_INSERT_UPDATE_DELETE_DETAILS',@ERRORNUMBER,@ERRORMSG);
		END
    END	
	END TRY
	BEGIN CATCH
			SET @ERRORNUMBER=ERROR_NUMBER();
			SET @ERRORMSG=ERROR_MESSAGE();
			INSERT INTO ErrorLog  VALUES(GETDATE(),'SP','BIS_INSERT_UPDATE_DELETE_DETAILS',@ERRORNUMBER,@ERRORMSG);
	END CATCH
END;
GO


