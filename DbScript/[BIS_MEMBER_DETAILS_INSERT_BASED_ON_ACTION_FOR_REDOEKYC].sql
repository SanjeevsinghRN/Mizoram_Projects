

CREATE PROCEDURE [dbo].[BIS_MEMBER_DETAILS_INSERT_BASED_ON_ACTION_FOR_REDOEKYC]
    @Member_Registration_No NVARCHAR(15),
    @Verified_By VARCHAR(50),
    @Verified_Status VARCHAR(20),
    @Verified_Level VARCHAR(20),
    @Weightage DECIMAL(9,2),
    @Output VARCHAR(50) OUT
AS
BEGIN
    BEGIN TRY
		DECLARE @HISTORY_ID SMALLINT=0;
		SELECT @HISTORY_ID=ISNULL(COUNT(1),0)+1 FROM Member_Registration_Details_Audit WHERE Member_Registration_no=@Member_Registration_no;
        -- Insert data from Member_Registration_Details to Member_Details if Action_Type is 'a'
            IF (@Verified_Status = 'A')
            BEGIN
				UPDATE [dbo].[Member_Registration_Details]
				SET 
					Approved_By_Self = 'Y',
					Approved_Date_Self = GETDATE(),
					Approved_By_ISA = NULL,
					Approved_Date_ISA = NULL,
					Approved_By_SHA = NULL,
					Approved_Date_SHA = NULL,
					Enrollment_Status=4, -- Status 4 indicates Verified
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
					,getdate()
					,IsVerified 
				from Member_Registration_Details where Member_Registration_no=@Member_Registration_no;
            END
        ELSE IF (@Verified_Status = 'R')
        BEGIN
			UPDATE [dbo].[Member_Registration_Details]
				SET 
					Approved_By_Self = 'N',
					Approved_Date_Self = NULL,
					Approved_By_ISA = NULL,
					Approved_Date_ISA = NULL,
					Approved_By_SHA = NULL,
					Approved_Date_SHA = NULL,
					Enrollment_Status=(CASE WHEN @Verified_Level=1 THEN 2 WHEN @Verified_Level=2 THEN 3 WHEN @Verified_Level=3 THEN 5 ELSE 0 END),
					IsVerified = (CASE WHEN @Verified_Level=3 THEN 1 ELSE 0 END)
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
				,getdate()
				,IsVerified 
			from Member_Registration_Details where Member_Registration_no=@Member_Registration_No;
			
			update BIS_MEMBER_REGISTRATION_ALLOCATION set IS_FINAL='N' where  Member_Registration_no=@Member_Registration_No and IS_FINAL='Y'

			INSERT INTO BIS_MEMBER_REGISTRATION_ALLOCATION(TRANS_ID,MEMBER_REGISTRATION_NO,CURRENT_LEVEL,CURRENT_STATUS,WEIGHTAGE,IS_FINAL,ASSIGNED_TO,ALLOCATED_ROLE,ASSIGNED_DATE,ENROLLMENT_STATUS)
			select NEXT VALUE FOR SEQ_BIS_ALLOCATION,MEMBER_REGISTRATION_NO,2,'',@Weightage,'',NULL,'ISA BIS',NULL,ENROLLMENT_STATUS
			from Member_Registration_Details where Member_Registration_no=@Member_Registration_No;
        END
	  SET @Output = 'Success';
    END TRY
    BEGIN CATCH
	 DECLARE @ERROR_NUMBER INT;
        -- Set the error message if an exception occurs
		SET @ERROR_NUMBER=ERROR_NUMBER();
        SET @Output = ERROR_MESSAGE();
		--Inserting data to the Error Log table
		INSERT INTO ErrorLog  VALUES(GETDATE(),'SP','BIS_MEMBER_DETAILS_INSERT_BASED_ON_ACTION_FOR_REDOEKYC',@ERROR_NUMBER,@Output);
    END CATCH
END
GO


