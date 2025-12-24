CREATE PROCEDURE [dbo].[BIS_MEMBER_DETAILS_APPROVAL]
(
    @Member_Seq_ID BIGINT=null,
	@Enrollment_Id BIGINT=null,
	@Offline_Enrollment_Id BIGINT=NULL,
    @Member_Registration_no NVARCHAR(15)=null,
    @Member_Name VARCHAR(80),
	@FatherSpouse_Name varchar(80)=null,
    @Gender INT=null,
    @Relation INT=null,
	@Mother_Name varchar(80)=null,
	@DateOfBirth datetime=null,
	@Age int=null,
    @Mobile_no CHAR(11)=null,
    @Aadhar_no CHAR(11)=null,
    @Family_ID VARCHAR(30)=null,
    @Ration_Card_Type INT=null,
    @Beneficiary_Type INT=null,
    @Source_Type INT=null,
    @State_ID INT=null,
    @District_ID INT=null,
	@SubDistrict_ID INT=null,
    @Block_ID INT=null,
    @Village_ID INT=null,
    @Member_Address VARCHAR(50)=null,
    @Member_Address1 VARCHAR(50)=null,
    @Member_Address2 VARCHAR(50)=null,
    @PinCode VARCHAR(6)=null,
	@Photo VARBINARY(MAX)=null,
	@Enrollment_Status VARCHAR(1)=null,
	@Is_Blocklist VARCHAR(1)=null,
	@Approver_Level int=null,
	@Approver_Status char(1)=null,
	@Approver_Remarks nvarchar(500)=null,
	@Weightage	numeric(5,2) = null,
    @Created_by VARCHAR(50)=null,
	@Created_Date DATETIME=null,
	--@actiontype VARCHAR(50)=null,
	--@ISAChkname char(1)=null,
	--@ISAChkFname char(1)=null,
	--@ISAChkGender char(1)=null,
	--@ISAChkDOB char(1)=null,
	--@ISAChkAddress char(1)=null,
	@Output  varchar(50) out
)
AS
BEGIN
	DECLARE @ERRORNUMBER int ,@ERRORMSG VARCHAR(MAX)
	 DECLARE @Template NVARCHAR(MAX)
    DECLARE @FinalMessage NVARCHAR(MAX)
DECLARE	@MUHCS_ID VARCHAR(30)

	BEGIN TRY
			IF EXISTS(select 1 from BIS_MEMBER_REGISTRATION_ALLOCATION WHERE [MEMBER_REGISTRATION_NO]=@Member_Registration_no AND CURRENT_LEVEL=@Approver_Level)
			BEGIN
				DECLARE @HISTORY_ID SMALLINT=0;
				SELECT @HISTORY_ID=ISNULL(COUNT(1),0)+1 FROM Member_Registration_Details_Audit WHERE Member_Registration_no=@Member_Registration_no;

				IF(@Approver_Status='A')
				BEGIN
					UPDATE BIS_MEMBER_REGISTRATION_ALLOCATION 
						SET CURRENT_STATUS=@Approver_Status
						,WEIGHTAGE=@Weightage,IS_FINAL='Y'
						--,ASSIGNED_TO=(CASE WHEN @Approver_Level='3' THEN @Created_by ELSE ASSIGNED_TO END)
						,ENROLLMENT_STATUS='4',COMMENTS=@Approver_Remarks
					WHERE Member_Registration_no=@Member_Registration_No AND CURRENT_LEVEL=@Approver_Level
					AND ISNULL(ASSIGNED_TO,'')=@Created_by;

					UPDATE [dbo].[Member_Registration_Details]
					SET 
						--Member_Name=@Member_Name,
						--FatherSpouse_Name=@FatherSpouse_Name,
						--Gender=@Gender,
						--DateOfBirth=@DateOfBirth,
						--Member_Address=@Member_Address,
						--Photo=@PHOTO,
						Approved_By_ISA = (CASE WHEN @Approver_Level=2 THEN 'Y' ELSE Approved_By_ISA END),
						Approved_Date_ISA = (CASE WHEN @Approver_Level=2 THEN GETDATE() ELSE Approved_Date_ISA END),
						Approved_By_SHA = (CASE WHEN @Approver_Level=3 THEN 'Y' ELSE Approved_By_SHA END),
						Approved_Date_SHA = (CASE WHEN @Approver_Level=3 THEN GETDATE() ELSE Approved_Date_SHA END),
						Enrollment_Status=4, 
						IsVerified = 1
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
					,IsVerified,Photo_File)
				select TOP 1 Member_Seq_ID
					,@HISTORY_ID
					,Enrollment_Id
					,Offline_Enrollment_Id
					,Member_Registration_no
					,@Member_Name
					,@FatherSpouse_Name
					,@Mother_Name
					,@Gender
					,@Relation
					,@DateOfBirth
					,@Age
					,@Photo
					,@Mobile_no
					,Aadhar_no
					,Family_ID
					,Ration_Card_Type
					,Beneficiary_Type
					,Source_Type
					,Source_ID
					,@State_ID
					,@District_ID
					,@SubDistrict_ID
					,@Block_ID
					,@Village_ID
					,@Member_Address
					,@PinCode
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
					,IsVerified ,Photo_File
				from Member_Registration_Details where Member_Registration_no=@Member_Registration_no;

					IF NOT EXISTS (SELECT 1 FROM Member_Details WHERE Member_Registration_no = @Member_Registration_No)
					BEGIN
						DECLARE @SUM_ASSURED_AMT NUMERIC(9,2)=0.00;
						DECLARE @POLICY_START_DATE DATETIME,@POLICY_END_DATE DATETIME,@POLICY_RENEW_DATE DATETIME
						
						IF(@Source_Type = 5)
						BEGIN
							SELECT TOP 1 @POLICY_START_DATE=POLICY_STARTDATE,@POLICY_END_DATE=POLICY_ENDDATE FROM MUHCS_POLICY_MASTER A 
							INNER JOIN Member_Registration_Details B ON A.POLICY_CODE=B.Policy_Code WHERE B.Member_Registration_no=@Member_Registration_no
							SET @POLICY_RENEW_DATE=DATEADD(DAY,1,@POLICY_END_DATE);
						END
						ELSE
						BEGIN
							SET @POLICY_START_DATE=GETDATE()
							SET @POLICY_END_DATE=DATEADD(YEAR,100,@POLICY_START_DATE);
							SET @POLICY_RENEW_DATE=DATEADD(DAY,1,@POLICY_END_DATE);
						END

						select TOP 1 @SUM_ASSURED_AMT=SUM_ASSURED from PAYER_HEALTHSCHEME_CATEGORY_MAPPING A 
						INNER JOIN Member_Registration_Details B ON A.SchemeID=B.Scheme_ID AND A.CATEGORY_ID=B.Source_Type WHERE B.Member_Registration_no=@Member_Registration_no;
						
						INSERT INTO Member_Details
						(
							MUHCS_ID
							,PMJAY_ID
							,ABHA_ID
							,Member_Seq_ID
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
							,MUHCS_Status
							,MUHCS_Policy_From
							,MUHCS_Policy_To
							,Renewal_Date
							,Scheme_ID	
							,Policy_Code	
							,Enrollment_Type	
							,Ration_Card_Number	
							,Old_Family_ID	
							,H_Aadhar_No
							,Created_by
							,Created_Date
							,IsVerified,Photo_File
						)
						SELECT
							'MUHCS0' + CONVERT(VARCHAR, NEXT VALUE FOR SEQ_MEMBER)
							,NULL
							,NULL
							,B.Member_Seq_ID
							,B.Enrollment_Id
							,B.Offline_Enrollment_Id
							,B.Member_Registration_no
							,B.Member_Name
							,B.FatherSpouse_Name
							,B.Mother_Name
							,B.Gender
							,B.Relation
							,B.DateOfBirth
							,B.Age
							,B.Photo
							,B.Mobile_no
							,B.Aadhar_no
							,B.Family_ID
							,B.Ration_Card_Type
							,B.Beneficiary_Type
							,B.Source_Type
							,B.Source_ID
							,B.State_ID
							,B.District_ID
							,B.SubDistrict_ID
							,B.Block_ID
							,B.Village_ID
							,B.Member_Address
							,B.PinCode
							,B.Premium_Paid
							,B.Payment_Refid
							,@SUM_ASSURED_AMT--500000--B.Insurance_wallet
							,B.IP_Mac_No
							,'A'
							,@POLICY_START_DATE--GETDATE()
							,@POLICY_END_DATE--DATEADD(DAY,365,GETDATE())
							,@POLICY_RENEW_DATE--DATEADD(DAY,366,GETDATE())
							,A.Scheme_ID	
							,A.Policy_Code	
							,A.Enrollment_Type	
							,A.Ration_Card_Number	
							,A.Old_Family_ID	
							,A.H_Aadhar_No
							,B.Created_by
							,GETDATE()
							,B.IsVerified,A.Photo_File
						FROM Member_Registration_Details A
						INNER JOIN Member_Registration_Details_Audit B ON A.Member_Registration_no=B.Member_Registration_no 
							AND B.History_ID=(SELECT MAX(H.History_ID) FROM Member_Registration_Details_Audit H WHERE H.Member_Registration_no= @Member_Registration_No)
						WHERE A.Member_Registration_no = @Member_Registration_No;
					END;

IF @Mobile_no IS NOT NULL
BEGIN

					  -- Get the template
    SELECT @Template = MESSAGETEMPLATE 
    FROM SMSTEMPLATE 
    WHERE STATUS = 'Verification_Success'

    IF @Template IS NULL
    BEGIN
        SET @Output = 'Template not found.'
        RETURN
    END


	 select @MUHCS_ID = MUHCS_ID from Member_Details  where member_registration_no=@Member_Registration_no;

	   -- Replace placeholders
	   SET @FinalMessage = @Template
    SET @FinalMessage = REPLACE(@FinalMessage, '{#name#}', @Member_Name)
    SET @FinalMessage = REPLACE(@FinalMessage, '{#muhcs_id#}', @MUHCS_ID)
    SET @FinalMessage = REPLACE(@FinalMessage, '{#download_link#}', 'http://3.109.241.251/MIZORAMUAT/Connect/Login.aspx')
   

	 EXEC BIS_INSERT_SMS_LOG  @FinalMessage,@Mobile_no,'Verification_Success' ;
	 END;

					set @Output='success';


				END
				ELSE IF(@Approver_Status='R')
				BEGIN
					UPDATE BIS_MEMBER_REGISTRATION_ALLOCATION SET CURRENT_STATUS=@Approver_Status,WEIGHTAGE=@Weightage
						,IS_FINAL=(CASE @Approver_Level WHEN '2' THEN 'N' ELSE 'Y' END)
						--,ASSIGNED_TO=(CASE WHEN @Approver_Level='3' THEN @Created_by ELSE '' END)
						,ENROLLMENT_STATUS=(CASE WHEN @Approver_Level='2' THEN '3' WHEN @Approver_Level='3' THEN '5' ELSE '' END)
						,COMMENTS=@Approver_Remarks
					WHERE Member_Registration_no=@Member_Registration_No AND CURRENT_LEVEL=@Approver_Level
					AND ISNULL(ASSIGNED_TO,'')=@Created_by;

					UPDATE [dbo].[Member_Registration_Details]
					SET 
						Approved_By_ISA = (CASE WHEN @Approver_Level=2 THEN 'N' ELSE Approved_By_ISA END),
						Approved_Date_ISA = (CASE WHEN @Approver_Level=2 THEN GETDATE() ELSE Approved_Date_ISA END),
						Approved_By_SHA = (CASE WHEN @Approver_Level=3 THEN 'N' ELSE Approved_By_SHA END),
						Approved_Date_SHA = (CASE WHEN @Approver_Level=3 THEN GETDATE() ELSE Approved_Date_SHA END),
						Enrollment_Status=(CASE WHEN @Approver_Level=2 THEN '3' WHEN @Approver_Level='3' THEN '5' ELSE '' END), 
						IsVerified = (CASE WHEN @Approver_Level=2 THEN 0 WHEN @Approver_Level='3' THEN 1 ELSE null END)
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
					,IsVerified)
				select TOP 1 Member_Seq_ID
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
				from Member_Registration_Details where Member_Registration_no=@Member_Registration_no;

					IF(@Approver_Level=2)
					BEGIN
						insert into BIS_MEMBER_REGISTRATION_ALLOCATION(TRANS_ID,MEMBER_REGISTRATION_NO,CURRENT_LEVEL,CURRENT_STATUS,WEIGHTAGE,IS_FINAL,ASSIGNED_TO,ALLOCATED_ROLE,ASSIGNED_DATE,ENROLLMENT_STATUS,COMMENTS)
						select NEXT VALUE FOR SEQ_BIS_ALLOCATION,MEMBER_REGISTRATION_NO,3,'',WEIGHTAGE,'',NULL,'SHA BIS',GETDATE(),ENROLLMENT_STATUS,NULL 
						from BIS_MEMBER_REGISTRATION_ALLOCATION
						WHERE Member_Registration_no=@Member_Registration_No AND CURRENT_LEVEL=@Approver_Level
					END
					
					set @Output='success';
				END
			END
			ELSE
			BEGIN
				Set @Output='Member Allocattion Not Available';				
			END			
		END TRY
		BEGIN CATCH
			SET @ERRORNUMBER=ERROR_NUMBER();
			SET @ERRORMSG=ERROR_MESSAGE();
			INSERT INTO ErrorLog  VALUES(GETDATE(),'SP','BIS_MEMBER_DETAILS_APPROVAL',@ERRORNUMBER,@ERRORMSG);
			Set @Output= ERROR_NUMBER()+ERROR_MESSAGE();
		END CATCH
END;