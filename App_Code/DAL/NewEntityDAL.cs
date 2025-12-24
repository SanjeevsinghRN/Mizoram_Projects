using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;

public class NewEntityDAL
{
    #region PRIVATE FIELDS
    PowerEntityViewBO BO = new PowerEntityViewBO();
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region PUBLIC METHODS

    public NewEntityDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public string InsertPowerEntity(PowerEntityViewBO BO, PmJayHospitalBO PmJayHospBO, string jsonPmjay)
    {
        string referrNo = string.Empty;
        OleDbCommand cmd = conn.CreateCommand();
        try
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "Power_MANAGEENTITY";
            cmd.Parameters.AddWithValue("@vflag", "INSERT");
            cmd.Parameters.AddWithValue("@vENTITYCODE", "");
            cmd.Parameters.AddWithValue("@vENTITYTYPE", BO.ENTITYTYPE);
            cmd.Parameters.AddWithValue("@vSUBENTITYTYPE", BO.SUBENTITYTYPE);
            cmd.Parameters.AddWithValue("@vENTITYNAME", BO.ENTITYNAME);
            cmd.Parameters.AddWithValue("@vADDRESS", BO.ADDRESS);
            cmd.Parameters.AddWithValue("@vLOC", BO.LOC);
            cmd.Parameters.AddWithValue("@vPINCODE", BO.PINCODE);
            cmd.Parameters.AddWithValue("@vSTATE", BO.STATE);
            cmd.Parameters.AddWithValue("@vCOUNTRY", BO.COUNTRY);
            cmd.Parameters.AddWithValue("@vPHONE", BO.PHONE1);
            cmd.Parameters.AddWithValue("@vMOBILE", BO.MOBILE);
            cmd.Parameters.AddWithValue("@vFAX", BO.FAX);
            cmd.Parameters.AddWithValue("@vEMAIL", BO.EMAIL);
            cmd.Parameters.AddWithValue("@vWEBADDRESS", BO.WEBADDRESS);

            cmd.Parameters.AddWithValue("@vENTITYCREATEDBY", BO.ENTITYCREATEDBY);
            cmd.Parameters.AddWithValue("@vISSMS", "N");
            cmd.Parameters.AddWithValue("@vIndustry", BO.Industry);
            cmd.Parameters.AddWithValue("@vSubIndustry", BO.SubIndustry);
            cmd.Parameters.AddWithValue("@vUserid", BO.Userid);
            cmd.Parameters.AddWithValue("@vusername", BO.username);
            cmd.Parameters.AddWithValue("@vPassword", BO.Password);
            cmd.Parameters.AddWithValue("@vuserrole", BO.userrole);
            cmd.Parameters.AddWithValue("@vCreatedby", Convert.ToString(BO.Createdby));
            cmd.Parameters.AddWithValue("@vCreatorrole", Convert.ToString(BO.Creatorrole));
            cmd.Parameters.AddWithValue("@vSecQuestion", BO.SecQuestion);
            cmd.Parameters.AddWithValue("@vSecAnswer", BO.SecAnswer);
            cmd.Parameters.AddWithValue("@vuserPhone", BO.userPhone);
            cmd.Parameters.AddWithValue("@vusermobile", BO.usermobile);
            cmd.Parameters.AddWithValue("@vuserFax", BO.userFax);
            cmd.Parameters.AddWithValue("@vuserEmail", BO.userEmail);
            cmd.Parameters.AddWithValue("@vPANNO", BO.PANNO);
            cmd.Parameters.AddWithValue("@vTANNO", BO.TANNO);
            cmd.Parameters.AddWithValue("@vTAXREGNO", BO.TAXREGNO);
            cmd.Parameters.AddWithValue("@vALTCONTACTNO", BO.ALTCONTACTNO);
            cmd.Parameters.AddWithValue("@vALTEMAILID", BO.ALTEMAILID);
            cmd.Parameters.AddWithValue("@vALTADDRESS", BO.ALTADDRESS);
            cmd.Parameters.AddWithValue("@vOWNERTYPE", BO.OWNERTYPE);
            if (BO.SERVICETYPE.Length > 0)
            {
                cmd.Parameters.AddWithValue("@SERVICETYPE", BO.SERVICETYPE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@SERVICETYPE", DBNull.Value);
            }
            if (BO.DEPARTMENT.Length > 2)
            {
                cmd.Parameters.AddWithValue("@DEPARTMENT", BO.DEPARTMENT);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DEPARTMENT", DBNull.Value);
            }
            if (BO.DISTRICT.Length > 0)
            {
                cmd.Parameters.AddWithValue("@DISTRICT_CODE", BO.DISTRICT);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DISTRICT_CODE", DBNull.Value);
            }
            if (BO.BLOCK.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BLOCK_CODE", BO.BLOCK);
            }
            else
            {
                cmd.Parameters.AddWithValue("@BLOCK_CODE", DBNull.Value);
            }
            if (BO.GROUPID.Length > 0)
            {
                cmd.Parameters.AddWithValue("@GROUPID", BO.GROUPID);
            }
            else
            {
                cmd.Parameters.AddWithValue("@GROUPID", DBNull.Value);
            }
            if (BO.ninID.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ninID", BO.ninID);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ninID", DBNull.Value);
            }

            if (BO.Latitude.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Latitude", BO.Latitude);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Latitude", DBNull.Value);
            }

            if (BO.Longitude.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Longitude", BO.Longitude);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Longitude", DBNull.Value);
            }

            if (BO.hospDistrictCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospDistrictCode", BO.hospDistrictCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospDistrictCode", DBNull.Value);
            }

            if (BO.hospStatus.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospStatus", BO.hospStatus);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospStatus", DBNull.Value);
            }

            if (BO.hospEmpnlDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospEmpnlDate", BO.hospEmpnlDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospEmpnlDate", DBNull.Value);
            }

            if (BO.hospStatusUpdtDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospStatusUpdtDate", BO.hospStatusUpdtDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospStatusUpdtDate", DBNull.Value);
            }

            if (BO.hospBlockUlbCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospBlockUlbCode", BO.hospBlockUlbCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospBlockUlbCode", DBNull.Value);
            }

            if (BO.hospVillageCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospVillageCode", BO.hospVillageCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospVillageCode", DBNull.Value);
            }

            if (BO.hospSpecialityType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospSpecialityType", BO.hospSpecialityType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospSpecialityType", DBNull.Value);
            }

            if (BO.hospEstablishmentYear.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospEstablishmentYear", BO.hospEstablishmentYear);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospEstablishmentYear", DBNull.Value);
            }

            if (BO.hospSubType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospSubType", BO.hospSubType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospSubType", DBNull.Value);
            }


            if (BO.pancardHolderName.Length > 0)
            {
                cmd.Parameters.AddWithValue("@pancardHolderName", BO.pancardHolderName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@pancardHolderName", DBNull.Value);
            }

            if (BO.hospLegalEntityName.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospLegalEntityName", BO.hospLegalEntityName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospLegalEntityName", DBNull.Value);
            }

            if (BO.hospLegalEntityRegNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospLegalEntityRegNo", BO.hospLegalEntityRegNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospLegalEntityRegNo", DBNull.Value);
            }

            if (BO.hospLegalEntityRegDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospLegalEntityRegDate", BO.hospLegalEntityRegDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospLegalEntityRegDate", DBNull.Value);
            }

            if (BO.hospHeadName.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospHeadName", BO.hospHeadName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospHeadName", DBNull.Value);
            }

            if (BO.hospHeadIdProofNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospHeadIdProofNo", BO.hospHeadIdProofNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospHeadIdProofNo", DBNull.Value);
            }


            if (BO.hospHeadContactNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospHeadContactNo", BO.hospHeadContactNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospHeadContactNo", DBNull.Value);
            }

            if (BO.hospHeadEmail.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospHeadEmail", BO.hospHeadEmail);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospHeadEmail", DBNull.Value);
            }

            if (BO.hospSpocName.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospSpocName", BO.hospSpocName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospSpocName", DBNull.Value);
            }

            if (BO.hospSpocIdProofNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospSpocIdProofNo", BO.hospSpocIdProofNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospSpocIdProofNo", DBNull.Value);
            }

            if (BO.hospSpocContactNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospSpocContactNo", BO.hospSpocContactNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospSpocContactNo", DBNull.Value);
            }

            if (BO.hospSpocEmail.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospSpocEmail", BO.hospSpocEmail);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospSpocEmail", DBNull.Value);
            }

            if (BO.nabhAccrediationNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@nabhAccrediationNo", BO.nabhAccrediationNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@nabhAccrediationNo", DBNull.Value);
            }

            if (BO.nabhAccrediationValidUpto.Length > 0)
            {
                cmd.Parameters.AddWithValue("@nabhAccrediationValidUpto", BO.nabhAccrediationValidUpto);
            }
            else
            {
                cmd.Parameters.AddWithValue("@nabhAccrediationValidUpto", DBNull.Value);
            }

            if (BO.rsbyRegNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@rsbyRegNo", BO.rsbyRegNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@rsbyRegNo", DBNull.Value);
            }

            if (BO.esicRegNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@esicRegNo", BO.esicRegNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@esicRegNo", DBNull.Value);
            }

            if (BO.cghsRegNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@cghsRegNo", BO.cghsRegNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@cghsRegNo", DBNull.Value);
            }

            if (BO.totalBedStrength.Length > 0)
            {
                cmd.Parameters.AddWithValue("@totalBedStrength", BO.totalBedStrength);
            }
            else
            {
                cmd.Parameters.AddWithValue("@totalBedStrength", DBNull.Value);
            }

            if (BO.inPatientBeds.Length > 0)
            {
                cmd.Parameters.AddWithValue("@inPatientBeds", BO.inPatientBeds);
            }
            else
            {
                cmd.Parameters.AddWithValue("@inPatientBeds", DBNull.Value);
            }

            if (BO.generalWardBeds.Length > 0)
            {
                cmd.Parameters.AddWithValue("@generalWardBeds", BO.generalWardBeds);
            }
            else
            {
                cmd.Parameters.AddWithValue("@generalWardBeds", DBNull.Value);
            }

            if (BO.hospEmpanelReason.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospEmpanelReason", BO.hospEmpanelReason);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospEmpanelReason", DBNull.Value);
            }

            if (BO.hospEmpanelRemarks.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospEmpanelRemarks", BO.hospEmpanelRemarks);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospEmpanelRemarks", DBNull.Value);
            }

            if (BO.hospEmpanelDocument.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospEmpanelDocument", BO.hospEmpanelDocument);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospEmpanelDocument", DBNull.Value);
            }

            if (BO.EmpanelRefNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@EMPANEL_REFNO", BO.EmpanelRefNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EMPANEL_REFNO", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@JSON", jsonPmjay);
            cmd.Parameters.Add("@REFFNO_OUTPUT", OleDbType.VarChar, 50).Direction = ParameterDirection.Output;
 
            conn.Open();
            cmd.ExecuteNonQuery();

            referrNo = cmd.Parameters["@REFFNO_OUTPUT"].Value.ToString();
        }
        catch (Exception ex)
        {
           throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }

        return referrNo;
    }

    public string UpdatePowerEntity(PowerEntityViewBO BO, PmJayHospitalBO PmJayHospBO, string jsonPmjay)
    {
        string referrNo = string.Empty;
        OleDbCommand cmd = conn.CreateCommand();
        try
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "Power_MANAGEENTITY";
            cmd.Parameters.AddWithValue("@vflag", "UPDATE");
            cmd.Parameters.AddWithValue("@vENTITYCODE", BO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@vENTITYTYPE", BO.ENTITYTYPE);
            cmd.Parameters.AddWithValue("@vSUBENTITYTYPE", BO.SUBENTITYTYPE);
            cmd.Parameters.AddWithValue("@vENTITYNAME", BO.ENTITYNAME);
            cmd.Parameters.AddWithValue("@vADDRESS", BO.ADDRESS);
            cmd.Parameters.AddWithValue("@vLOC", BO.LOC);
            cmd.Parameters.AddWithValue("@vPINCODE", BO.PINCODE);
            cmd.Parameters.AddWithValue("@vSTATE", BO.STATE);
            cmd.Parameters.AddWithValue("@vCOUNTRY", BO.COUNTRY);
            cmd.Parameters.AddWithValue("@vPHONE", BO.PHONE1);
            cmd.Parameters.AddWithValue("@vMOBILE", BO.MOBILE);
            cmd.Parameters.AddWithValue("@vFAX", BO.FAX);
            cmd.Parameters.AddWithValue("@vEMAIL", BO.EMAIL);
            cmd.Parameters.AddWithValue("@vWEBADDRESS", BO.WEBADDRESS);

            cmd.Parameters.AddWithValue("@vENTITYCREATEDBY", BO.ENTITYCREATEDBY);
            cmd.Parameters.AddWithValue("@vISSMS", "N");
            cmd.Parameters.AddWithValue("@vIndustry", BO.Industry);
            cmd.Parameters.AddWithValue("@vSubIndustry", BO.SubIndustry);
            cmd.Parameters.AddWithValue("@vUserid", "");
            cmd.Parameters.AddWithValue("@vusername", "");
            cmd.Parameters.AddWithValue("@vPassword", "");
            cmd.Parameters.AddWithValue("@vuserrole", "");
            cmd.Parameters.AddWithValue("@vCreatedby", BO.Createdby);
            cmd.Parameters.AddWithValue("@vCreatorrole", "");
            cmd.Parameters.AddWithValue("@vSecQuestion", "");
            cmd.Parameters.AddWithValue("@vSecAnswer", "");
            cmd.Parameters.AddWithValue("@vuserPhone", "");
            cmd.Parameters.AddWithValue("@vusermobile", "");
            cmd.Parameters.AddWithValue("@vuserFax", "");
            cmd.Parameters.AddWithValue("@vuserEmail", "");

            cmd.Parameters.AddWithValue("@vPANNO", BO.PANNO);
            cmd.Parameters.AddWithValue("@vTANNO", BO.TANNO);
            cmd.Parameters.AddWithValue("@vTAXREGNO", BO.TAXREGNO);
            cmd.Parameters.AddWithValue("@vALTCONTACTNO", BO.ALTCONTACTNO);
            cmd.Parameters.AddWithValue("@vALTEMAILID", BO.ALTEMAILID);
            cmd.Parameters.AddWithValue("@vALTADDRESS", BO.ALTADDRESS);
            cmd.Parameters.AddWithValue("@OWNERTYPE", BO.OWNERTYPE);
            if (BO.SERVICETYPE.Length > 0)
            {
                cmd.Parameters.AddWithValue("@SERVICETYPE", BO.SERVICETYPE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@SERVICETYPE", DBNull.Value);
            }
            if (BO.DEPARTMENT.Length > 2)
            {
                cmd.Parameters.AddWithValue("@DEPARTMENT", BO.DEPARTMENT);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DEPARTMENT", DBNull.Value);
            }
            if (BO.DISTRICT.Length > 0)
            {
                cmd.Parameters.AddWithValue("@DISTRICT_CODE", BO.DISTRICT);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DISTRICT_CODE", DBNull.Value);
            }
            if (BO.BLOCK.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BLOCK_CODE", BO.BLOCK);
            }
            else
            {
                cmd.Parameters.AddWithValue("@BLOCK_CODE", DBNull.Value);
            }
            if (BO.GROUPID.Length > 0)
            {
                cmd.Parameters.AddWithValue("@GROUPID", BO.GROUPID);
            }
            else
            {
                cmd.Parameters.AddWithValue("@GROUPID", DBNull.Value);
            }
            if (BO.ninID.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ninID", BO.ninID);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ninID", DBNull.Value);
            }

            if (BO.Latitude.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Latitude", BO.Latitude);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Latitude", DBNull.Value);
            }

            if (BO.Longitude.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Longitude", BO.Longitude);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Longitude", DBNull.Value);
            }

            if (BO.hospDistrictCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospDistrictCode", BO.hospDistrictCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospDistrictCode", DBNull.Value);
            }

            if (BO.hospStatus.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospStatus", BO.hospStatus);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospStatus", DBNull.Value);
            }

            if (BO.hospEmpnlDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospEmpnlDate", BO.hospEmpnlDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospEmpnlDate", DBNull.Value);
            }

            if (BO.hospStatusUpdtDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospStatusUpdtDate", BO.hospStatusUpdtDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospStatusUpdtDate", DBNull.Value);
            }

            if (BO.hospBlockUlbCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospBlockUlbCode", BO.hospBlockUlbCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospBlockUlbCode", DBNull.Value);
            }

            if (BO.hospVillageCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospVillageCode", BO.hospVillageCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospVillageCode", DBNull.Value);
            }

            if (BO.hospSpecialityType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospSpecialityType", BO.hospSpecialityType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospSpecialityType", DBNull.Value);
            }

            if (BO.hospEstablishmentYear.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospEstablishmentYear", BO.hospEstablishmentYear);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospEstablishmentYear", DBNull.Value);
            }

            if (BO.hospSubType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospSubType", BO.hospSubType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospSubType", DBNull.Value);
            }


            if (BO.pancardHolderName.Length > 0)
            {
                cmd.Parameters.AddWithValue("@pancardHolderName", BO.pancardHolderName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@pancardHolderName", DBNull.Value);
            }

            if (BO.hospLegalEntityName.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospLegalEntityName", BO.hospLegalEntityName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospLegalEntityName", DBNull.Value);
            }

            if (BO.hospLegalEntityRegNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospLegalEntityRegNo", BO.hospLegalEntityRegNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospLegalEntityRegNo", DBNull.Value);
            }

            if (BO.hospLegalEntityRegDate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospLegalEntityRegDate", BO.hospLegalEntityRegDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospLegalEntityRegDate", DBNull.Value);
            }

            if (BO.hospHeadName.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospHeadName", BO.hospHeadName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospHeadName", DBNull.Value);
            }

            if (BO.hospHeadIdProofNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospHeadIdProofNo", BO.hospHeadIdProofNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospHeadIdProofNo", DBNull.Value);
            }


            if (BO.hospHeadContactNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospHeadContactNo", BO.hospHeadContactNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospHeadContactNo", DBNull.Value);
            }

            if (BO.hospHeadEmail.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospHeadEmail", BO.hospHeadEmail);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospHeadEmail", DBNull.Value);
            }

            if (BO.hospSpocName.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospSpocName", BO.hospSpocName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospSpocName", DBNull.Value);
            }

            if (BO.hospSpocIdProofNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospSpocIdProofNo", BO.hospSpocIdProofNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospSpocIdProofNo", DBNull.Value);
            }

            if (BO.hospSpocContactNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospSpocContactNo", BO.hospSpocContactNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospSpocContactNo", DBNull.Value);
            }

            if (BO.hospSpocEmail.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospSpocEmail", BO.hospSpocEmail);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospSpocEmail", DBNull.Value);
            }

            if (BO.nabhAccrediationNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@nabhAccrediationNo", BO.nabhAccrediationNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@nabhAccrediationNo", DBNull.Value);
            }

            if (BO.nabhAccrediationValidUpto.Length > 0)
            {
                cmd.Parameters.AddWithValue("@nabhAccrediationValidUpto", BO.nabhAccrediationValidUpto);
            }
            else
            {
                cmd.Parameters.AddWithValue("@nabhAccrediationValidUpto", DBNull.Value);
            }

            if (BO.rsbyRegNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@rsbyRegNo", BO.rsbyRegNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@rsbyRegNo", DBNull.Value);
            }

            if (BO.esicRegNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@esicRegNo", BO.esicRegNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@esicRegNo", DBNull.Value);
            }

            if (BO.cghsRegNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@cghsRegNo", BO.cghsRegNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@cghsRegNo", DBNull.Value);
            }

            if (BO.totalBedStrength.Length > 0)
            {
                cmd.Parameters.AddWithValue("@totalBedStrength", BO.totalBedStrength);
            }
            else
            {
                cmd.Parameters.AddWithValue("@totalBedStrength", DBNull.Value);
            }

            if (BO.inPatientBeds.Length > 0)
            {
                cmd.Parameters.AddWithValue("@inPatientBeds", BO.inPatientBeds);
            }
            else
            {
                cmd.Parameters.AddWithValue("@inPatientBeds", DBNull.Value);
            }

            if (BO.generalWardBeds.Length > 0)
            {
                cmd.Parameters.AddWithValue("@generalWardBeds", BO.generalWardBeds);
            }
            else
            {
                cmd.Parameters.AddWithValue("@generalWardBeds", DBNull.Value);
            }

            if (BO.hospEmpanelReason.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospEmpanelReason", BO.hospEmpanelReason);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospEmpanelReason", DBNull.Value);
            }

            if (BO.hospEmpanelRemarks.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospEmpanelRemarks", BO.hospEmpanelRemarks);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospEmpanelRemarks", DBNull.Value);
            }

            if (BO.hospEmpanelDocument.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospEmpanelDocument", BO.hospEmpanelDocument);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospEmpanelDocument", DBNull.Value);
            }

            if (BO.EmpanelRefNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@EMPANEL_REFNO", BO.EmpanelRefNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EMPANEL_REFNO", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@JSON", jsonPmjay);
            cmd.Parameters.Add("@REFFNO_OUTPUT", OleDbType.VarChar, 50).Direction = ParameterDirection.Output;
            conn.Open();
            cmd.ExecuteNonQuery();

            referrNo= cmd.Parameters["@REFFNO_OUTPUT"].Value.ToString();
        }
        catch (Exception ex)
        {
           throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return referrNo;
    }

    public PowerEntityViewBO RetrivePowerEntity(string entitycode, string entitytype, string historyid)
    {
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        DataTable dt = null;
        DataRow entityrow=null;
        try
        {
            dt = new DataTable();
            //string query_main = "SELECT a.*,b.COUNTRY,b.INDUSTRY,b.SUBINDUSTRY,PANNO,TANNO,TAXREGNO,ALTCONTACTNO,ALTEMAILID,ALTADDRESS  FROM POWER_ENTITYVIEW a LEFT OUTER JOIN LABSYNC_ENTITIES b ON(a.ENTITYCODE=b.ENTITYCODE) WHERE a.entitycode=? AND a.entitytype=?";
            //string query_main = "SELECT a.*,b.COUNTRY,b.INDUSTRY,b.SUBINDUSTRY,PANNO,TANNO,TAXREGNO,ALTCONTACTNO,ALTEMAILID,ALTADDRESS,OWNERTYPE  FROM POWER_ENTITYVIEW a LEFT OUTER JOIN LABSYNC_ENTITIES b ON(a.ENTITYCODE=b.ENTITYCODE) WHERE a.entitycode=? AND a.entitytype=?";
            //string query_main = "SELECT a.*,b.COUNTRY,b.INDUSTRY,b.SUBINDUSTRY,PANNO,TANNO,TAXREGNO,ALTCONTACTNO,ALTEMAILID,ALTADDRESS,c.ENTITY_STATUS  FROM POWER_ENTITYVIEW a LEFT OUTER JOIN LABSYNC_ENTITIES b ON(a.ENTITYCODE=b.ENTITYCODE) LEFT OUTER JOIN Entity_Disable_Enable c ON(a.ENTITYCODE=c.ENTITYCODE AND c.HID=?)  WHERE a.entitycode=? AND a.entitytype=?";
            cmd = new SqlCommand("POWER_MANAGEENTITY_VIEW", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@ventitytype", entitytype);
            if (!String.IsNullOrEmpty(historyid) && historyid.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vhistoryid", historyid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vhistoryid", DBNull.Value);
            }

            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                BO = new PowerEntityViewBO();
                entityrow = dt.Rows[0];
                BO.ENTITYNAME = entityrow["entityname"].ToString();
                BO.ADDRESS = entityrow["HNO"].ToString();
                BO.LOC=entityrow["LOC"].ToString();
                BO.PINCODE =Convert.ToInt64(entityrow["AREACODE"].ToString());
                BO.STATE = entityrow["STREET"].ToString();
                BO.COUNTRY= entityrow["COUNTRY"].ToString();
                BO.PHONE1 = entityrow["PHONE1"].ToString();
                BO.PHONE2 = entityrow["PHONE2"].ToString();
                BO.FAX = entityrow["FAX"].ToString();
                BO.EMAIL= entityrow["EMAIL"].ToString();
                BO.WEBADDRESS = entityrow["WEBADDRESS"].ToString();
                BO.Industry = entityrow["INDUSTRY"].ToString();
                BO.SubIndustry = entityrow["SUBINDUSTRY"].ToString();
                BO.PANNO = entityrow["PANNO"].ToString();
                BO.TANNO = entityrow["TANNO"].ToString();
                BO.TAXREGNO = entityrow["TAXREGNO"].ToString();
                BO.ALTCONTACTNO = entityrow["ALTCONTACTNO"].ToString();
                BO.ALTEMAILID = entityrow["ALTEMAILID"].ToString();
                BO.ALTADDRESS= entityrow["ALTADDRESS"].ToString();
                BO.OWNERTYPE = entityrow["OWNERTYPE"].ToString();

                BO.SERVICETYPE = entityrow["SERVICETYPE"].ToString();
                BO.DEPARTMENT = entityrow["DEPARTMENT"].ToString();
                BO.DISTRICT = entityrow["DISTRICT_CODE"].ToString();
                BO.BLOCK = entityrow["BLOCK_CODE"].ToString();
                BO.GROUPID = entityrow["GROUPID"].ToString();
                BO.ninID = entityrow["ninID"].ToString();

                BO.Latitude = entityrow["Latitude"].ToString();
                BO.Longitude = entityrow["Longitude"].ToString();

                BO.hospDistrictCode = entityrow["hospDistrictCode"].ToString();
                BO.hospStatus = entityrow["hospStatus"].ToString();
                BO.hospEmpnlDate = entityrow["hospEmpnlDate"].ToString();
                BO.hospStatusUpdtDate = entityrow["hospStatusUpdtDate"].ToString();
                BO.hospBlockUlbCode = entityrow["hospBlockUlbCode"].ToString();
                BO.hospVillageCode = entityrow["hospVillageCode"].ToString();
                BO.hospSpecialityType = entityrow["hospSpecialityType"].ToString();
                BO.hospEstablishmentYear = entityrow["hospEstablishmentYear"].ToString();
                BO.hospSubType = entityrow["hospSubType"].ToString();
                BO.pancardHolderName = entityrow["pancardHolderName"].ToString();
                BO.hospLegalEntityName = entityrow["hospLegalEntityName"].ToString();
                BO.hospLegalEntityRegNo = entityrow["hospLegalEntityRegNo"].ToString();
                BO.hospLegalEntityRegDate = entityrow["hospLegalEntityRegDate"].ToString();
                BO.hospHeadName = entityrow["hospHeadName"].ToString();
                BO.hospHeadIdProofNo = entityrow["hospHeadIdProofNo"].ToString();
                BO.hospHeadContactNo = entityrow["hospHeadContactNo"].ToString();
                BO.hospHeadEmail = entityrow["hospHeadEmail"].ToString();
                BO.hospSpocName = entityrow["hospSpocName"].ToString();
                BO.hospSpocIdProofNo = entityrow["hospSpocIdProofNo"].ToString();
                BO.hospSpocContactNo = entityrow["hospSpocContactNo"].ToString();
                BO.hospSpocEmail = entityrow["hospSpocEmail"].ToString();
                BO.nabhAccrediationNo = entityrow["nabhAccrediationNo"].ToString();
                BO.nabhAccrediationValidUpto = entityrow["nabhAccrediationValidUpto"].ToString();
                BO.rsbyRegNo = entityrow["rsbyRegNo"].ToString();
                BO.esicRegNo = entityrow["esicRegNo"].ToString();
                BO.cghsRegNo = entityrow["cghsRegNo"].ToString();
                BO.totalBedStrength = entityrow["totalBedStrength"].ToString();
                BO.inPatientBeds = entityrow["inPatientBeds"].ToString();
                BO.generalWardBeds = entityrow["generalWardBeds"].ToString();
                BO.hospEmpanelReason = entityrow["hospEmpanelReason"].ToString();
                BO.hospEmpanelRemarks = entityrow["hospEmpanelRemarks"].ToString();
                BO.hospEmpanelDocument = entityrow["hospEmpanelDocument"].ToString();

                BO.EmpanelRefNo = entityrow["EMPANEL_REFNO"].ToString();

                //if (entitytype.Equals("H"))
                //{
                //    DataTable dtH = new DataTable();
                //    string qry = "select SERVICETYPE,DEPARTMENT from MASTERHOSPITAL where HOSPCODE=?";
                //    cmd = new OleDbCommand(qry, conn);
                //    cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                //    adpt = new OleDbDataAdapter(cmd);
                //    adpt.Fill(dtH);
                //    if (dtH.Rows.Count > 0)
                //    {
                //        BO.SERVICETYPE = dtH.Rows[0]["SERVICETYPE"].ToString();
                //        BO.DEPARTMENT = dtH.Rows[0]["DEPARTMENT"].ToString();
                //    }
                //}
                //if (entitytype.Equals("AT"))
                //{
                //    DataTable dtH = new DataTable();
                //    string qry = "select SERVICETYPE,DEPARTMENT,DISTRICT_CODE,BLOCK_CODE from MASTERAAT where AATCODE=?";
                //    cmd = new OleDbCommand(qry, conn);
                //    cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                //    adpt = new OleDbDataAdapter(cmd);
                //    adpt.Fill(dtH);
                //    if (dtH.Rows.Count > 0)
                //    {
                //        BO.SERVICETYPE = dtH.Rows[0]["SERVICETYPE"].ToString();
                //        BO.DEPARTMENT = dtH.Rows[0]["DEPARTMENT"].ToString();
                //        BO.DISTRICT = dtH.Rows[0]["DISTRICT_CODE"].ToString();
                //        BO.BLOCK = dtH.Rows[0]["BLOCK_CODE"].ToString();
                //    }
                //}
            }
        }
        catch (Exception ex)
        {
           throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (dt != null) dt.Dispose();
            if (entityrow != null) entityrow = null;
        }
        return BO;
    }
    public DataTable GetALLHospitals_New(string tpacode)
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = @"SELECT HOSPCODE ENTITYCODE, HOSPNAME ENTITYNAME, ISSMS, HNO, LOC, STREET, GROUPID, ownertype, Department, servicetype 
                               FROM MASTERHOSPITAL 
                               WHERE HOSPCODE IN (
                                   SELECT HOSPCODE FROM AFFILIATION WHERE TPACODE = ?)
                               ORDER BY HOSPNAME ASC";

            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.SelectCommand.Parameters.AddWithValue("?", tpacode); // OleDb uses '?' placeholders

            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable GetALLHospitals()
    {
        DataTable EntityDT = null; ;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT HOSPCODE ENTITYCODE,HOSPNAME ENTITYNAME,ISSMS,HNO,LOC,STREET,GROUPID,ownertype,Department,servicetype FROM MASTERHOSPITAL ORDER BY HOSPNAME ASC";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }
    public DataTable GetAllCallCenter()
    {
        DataTable EntityDT = null; ;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT CALLCENTERCODE ENTITYCODE,CALLCENTERNAME ENTITYNAME,ISSMS,HNO,LOC,STREET FROM MASTERCALLCENTER ORDER BY CALLCENTERNAME ASC";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }
    public DataTable GetAllAAT()
    {
        DataTable EntityDT = null; ;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT AATCODE ENTITYCODE,AATNAME ENTITYNAME,ISSMS,HNO,LOC,STREET FROM MASTERAAT ORDER BY AATNAME ASC";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }
    public DataTable GetALLTPA()
    {
        DataTable EntityDT = null;
        SqlDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT TPACODE ENTITYCODE,TPANAME ENTITYNAME,ISSMS,HNO,LOC,STREET FROM MASTERTPA ORDER BY TPANAME ASC";
            EntityAdpt = new SqlDataAdapter(selectQuery, conn1);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
           throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return EntityDT;

    }

    public DataTable GetALLInsuranceCompany()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT  ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET FROM HSENTITY_VIEW WHERE ENTITYTYPE='I' ORDER BY ENTITYNAME asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
            //return EntityDT;
        }
        catch (Exception ex)
        {
           throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable GetALLCorporate()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT  ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET FROM HSENTITY_VIEW WHERE ENTITYTYPE='C' ORDER BY ENTITYNAME asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
           throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;

    }

    public DataTable GetALLPharmacy()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT  ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET,AREACODE,PHONE1,PHONE2,EMAIL,WEBADDRESS FROM HSENTITY_VIEW WHERE ENTITYTYPE='P' ORDER BY ENTITYNAME asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
           throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;

    }

    public DataTable GetALLBloodBank()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT  ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET FROM HSENTITY_VIEW WHERE ENTITYTYPE='B' ORDER BY ENTITYNAME asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
           throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable GetALLDCLabs()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT DCLABCODE ENTITYCODE,DCLABNAME ENTITYNAME,ISSMS,HNO,LOC,STREET FROM MASTERDCLAB ORDER BY DCLABNAME asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
            //return EntityDT;
        }
        catch (Exception ex)
        {
           throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable GetALLLabsyncLabs(string entitycode)
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        OleDbCommand cmd = null;
        try
        {
            string selectQuery = "SELECT ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET FROM power_entityview WHERE ENTITYTYPE='C' AND createdby=:ventitycode AND SUBSTR(entitycode,0,2)='L_'   ORDER BY ENTITYNAME ASC";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            EntityDT = new DataTable();
            EntityAdpt = new OleDbDataAdapter(cmd);
            EntityAdpt.Fill(EntityDT);

        }
        catch (Exception ex)
        {
           throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable GetALLLabsyncVendor(string entitycode)
    {
        DataTable EntityDT =null;
        OleDbDataAdapter EntityAdpt = null;
        OleDbCommand cmd = null;
        try
        {
            string selectQuery = "SELECT  ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET FROM power_entityview WHERE ENTITYTYPE='C' AND createdby=:ventitycode AND SUBSTR(entitycode,0,2)='V_'  ORDER BY ENTITYNAME ASC";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            EntityAdpt = new OleDbDataAdapter(cmd);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable GetAffEntityNameType(string entitytype, string CREATEDBY)
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT ENTITYCODE,ENTITYNAME FROM power_entityview WHERE entitytype=? and CREATEDBY=? ORDER BY ENTITYNAME";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitytype", entitytype);
            cmd.Parameters.AddWithValue("@CREATEDBY", CREATEDBY);
            EntityAdpt = new OleDbDataAdapter(cmd);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable GetAffEntityNameType1(string entitytype, string entitycode)
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT ENTITYCODE,ENTITYNAME FROM power_entityview WHERE entitytype=? and ENTITYCODE=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitytype", entitytype);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            EntityAdpt = new OleDbDataAdapter(cmd);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable GetPayerTPAAff(string entitycode)
    {
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string selectQry = "SELECT TPACODE,TPANAME FROM MASTERTPA WHERE TPACODE IN(SELECT TPACODE FROM ENTITY_TPA_AFFILIATION WHERE ENTITYCODE=?)";
        try
        {
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (dt != null) dt.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetPayerInsuranceAff(string entitycode)
    {
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string selectQry = "SELECT INSCOMPCODE,INSCOMPNAME FROM MASTERINSURANCECOMPANY WHERE INSCOMPCODE IN(SELECT INSCOMPCODE FROM ENTITY_INSURANCE_AFFILIATION WHERE ENTITYCODE=?)";
        try
        {
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
           // if (dt != null) dt.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillEntitydetails(string Textsearch)
    {
        string conquery = "";
        string query_main = "";
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string userRole = HttpContext.Current.Session["userrole"].ToString().Trim();
        string serachkey = Textsearch.Trim().ToLower();
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable globalDataTable = new DataTable();

        try
        {
            if (serachkey.Contains("'"))
            {
                serachkey = serachkey.Replace("'", "''");
            }

            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery = " and CREATEDBY=? ";
                }
            }
            if (serachkey.Length > 2)
            {
                conquery = conquery + " and ( LOWER(ENTITYNAME) like '%'+?+'%' or LOWER(ENTITYCODE) like '%'+?+'%' OR LOWER(LOC) like '%'+?+'%' OR LOWER(ENTITYTYPE_DISPLAY) like '%'+?+'%'  OR LOWER(PHONE1) like '%'+?+'%'  OR LOWER(EMAIL) like '%'+?+'%') ";
            }
            if (userRole.Contains("LabSync Power User"))
            {
                query_main = "SELECT ENTITYCODE,ENTITYNAME,ENTITYTYPE,(case(substring(ENTITYCODE,0,2)) when 'L_' Then 'Lab' when 'V_' THEN 'Vendor' END) ENTITYTYPE_DISPLAY,LOC,PHONE1,EMAIL FROM POWER_ENTITYVIEW WHERE (substring(ENTITYCODE,0,2) ='L_'  OR substring(ENTITYCODE,0,2) ='V_') and entitycode IS NOT NULL";
            }
            else
            {
                query_main = "SELECT ENTITYCODE,ENTITYNAME,ENTITYTYPE,ENTITYTYPE_DISPLAY,LOC,PHONE1,EMAIL FROM POWER_ENTITYVIEW WHERE ENTITYCODE IS NOT NULL";
            }

            query_main = query_main + conquery + " order by ENTITYNAME asc";
            cmd = new OleDbCommand(query_main, conn);
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    cmd.Parameters.AddWithValue("@CREATEDBY", entitycode);

                }
            }
            if (serachkey.Length > 2)
            {
                cmd.Parameters.AddWithValue("@param1", serachkey);
                cmd.Parameters.AddWithValue("@param2", serachkey);
                cmd.Parameters.AddWithValue("@param3", serachkey);
                cmd.Parameters.AddWithValue("@param4", serachkey);
                cmd.Parameters.AddWithValue("@param5", serachkey);
                cmd.Parameters.AddWithValue("@param6", serachkey);
            }
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(globalDataTable);

        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return globalDataTable;

    }

    public DataTable getaffTPA(string entitycode)
    {
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            string selectQuery = "select tpacode,tpaname from mastertpa where tpacode in(select tpacode from affiliation where hospcode=@entitycode)";
            //string selectQuery = "select tpacode,tpaname from mastertpa where tpacode in(select PAYERCODE from CST_AFFILIATION where PROVIDERCODE = ? and SERVICETYPE='OP') order by TPANAME asc";
            dt = new DataTable();
            cmd = new SqlCommand(selectQuery, conn1);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(dt);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable getaffTPA1(string entitycode)
    {
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            //string selectQuery = "select tpacode,tpaname from mastertpa where tpacode in(select tpacode from affiliation where hospcode= ?)";
            string selectQuery = "select tpacode,tpaname from mastertpa where tpacode in(select PAYERCODE from CST_AFFILIATION where PROVIDERCODE = @entitycode and SERVICETYPE='OP') order by TPANAME asc";
            dt = new DataTable();
            cmd = new SqlCommand(selectQuery, conn1);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(dt);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable GetAffspcl(string entitycode)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        string selectQry = "";
        try
        {
            selectQry = "select PKG_CATEGORY from PACKAGE_SPECIALITY  where ENTITYCODE = @entitycode group by PKG_CATEGORY";
            dt = new DataTable();
            cmd = new SqlCommand(selectQry, conn1);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        { }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public void getAffEntities(string entitycode, string entitytype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;

        try
        {
            string keyEntityCodeCahe = entitycode + "_AFF";
            string selectQuery = "";

            switch (entitytype)
            {
                case "H":
                    selectQuery = " select tpacode,tpaname from mastertpa where tpacode in(select tpacode from affiliation where hospcode=?) order by LOWER(tpaname) asc";
                    break;

                case "T":
                    selectQuery = "select hospcode,hospname from masterhospital where hospcode in(select hospcode from affiliation where tpacode=?) order by LOWER(hospname) asc ";
                    break;
            }

            if (selectQuery.Length > 5)
            {
                cmd = new OleDbCommand(selectQuery, conn);
                cmd.Parameters.AddWithValue("ventitycode", entitycode);
                oda = new OleDbDataAdapter(cmd);
                dt = new DataTable();
                oda.Fill(dt);
                HttpRuntime.Cache.Insert(keyEntityCodeCahe, dt, null, DateTime.MaxValue, TimeSpan.FromHours(1));
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable GetPayerTPAAff2(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string selectQry = "";
        try
        {
            selectQry = "select tpacode,tpaname from mastertpa where tpacode in(select tpacode from affiliation where hospcode='" + entitycode + "') order by tpaname asc";
            dt = new DataTable();
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    
    public DataTable GetAffHospitals(string entitycode)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        string selectQry = "";
        try
        {
            selectQry = "select hospcode,hospname from masterhospital where hospcode in(select hospcode from affiliation where tpacode=@entitycode)";
            dt = new DataTable();
            cmd = new SqlCommand(selectQry, conn1);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        { }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
    public DataTable GetLocHospitals(string entitycode,string loc)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        string selectQry = "";
        try
        {
            selectQry = "select hospcode,hospname from masterhospital where hospcode in(select hospcode from affiliation where tpacode=@entitycode) and loc='" + loc + "'";
            dt = new DataTable();
            cmd = new SqlCommand(selectQry, conn1);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        { }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
    public DataTable GetINSCompName()
    {
        DataTable DT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            DT = new DataTable();
            string selectQuery = "select inscompcode,inscompname,ISSMS,HNO,LOC,STREET from MASTERINSURANCECOMPANY ORDER BY inscompname asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.Fill(DT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return DT;
    }

    public DataTable getProviderDetails(string entitycode)
    {
        DataTable getAffHospDT = null;
        string selectQuery = "";
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        try
        {
            getAffHospDT = new DataTable();
            selectQuery = "select hospcode,hospname from masterhospital where hospcode in(select hospcode from affiliation where tpacode=@entitycode)";
            cmd = new SqlCommand(selectQuery, conn1);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da = new SqlDataAdapter(cmd);
            da.Fill(getAffHospDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (da != null)
            {
                da.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return getAffHospDT;
    }

    public bool ValidateCorpName(String CorpName)
    {
        bool CorpNameExist = false;
        OleDbCommand Cmd = null;
        OleDbDataReader Odr = null;
        try
        {
            String query = "SELECT INSCOMPCODE FROM MASTERINSURANCECOMPANY WHERE INSCOMPNAME = ?";
            Cmd = new OleDbCommand(query, conn);
            Cmd.Parameters.AddWithValue("@vINSCOMPNAME", CorpName);
            conn.Open();
            Odr = Cmd.ExecuteReader();

            if (Odr.Read())
            {
                CorpNameExist = true;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (Odr != null) Odr.Dispose();

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return CorpNameExist;
    }

    public DataTable GetDiagnosticCenterDetails(string entitycode)
    {
        DataTable getAffHospDT = null;
        string selectQuery = "";
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        try
        {
            getAffHospDT = new DataTable();
            //selectQuery = "select distinct b.DCCODE,a.DCLABNAME from MASTERDCLAB a ,OP_AFFILIATION b where a.DCLABCODE=b.DCCODE and b.TPACODE=? order by a.DCLABNAME ASC";  // based on OP_AFFILIATION
            //selectQuery = "select distinct b.HOSPCODE,a.DCLABNAME from MASTERDCLAB a ,AFFILIATION b where a.DCLABCODE=b.HOSPCODE and b.TPACODE=? order by a.DCLABNAME ASC";  // based on AFFILIATION
            selectQuery = "select distinct a.HOSPCODE, a.HOSPNAME DCLABNAME from MASTERHOSPITAL a ,CST_AFFILIATION b where a.HOSPCODE=b.PROVIDERCODE and b.PAYERCODE=@PAYERCODE AND b.SERVICETYPE='OP' order by DCLABNAME ASC";    // 05.02.2013 based on CST Affiliation 
            cmd = new SqlCommand(selectQuery, conn1);
            cmd.Parameters.AddWithValue("@PAYERCODE", entitycode);
            da = new SqlDataAdapter(cmd);
            da.Fill(getAffHospDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (da != null)
            {
                da.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return getAffHospDT;
    }

    public DataTable GetAllDiagnosticCenter()
    {
        DataTable getAffHospDT = null;
        string selectQuery = "";
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        try
        {
            getAffHospDT = new DataTable();
            selectQuery = "select DCLABCODE ENTITYCODE,DCLABNAME ENTITYNAME,ISSMS, HNO,LOC,STREET  from  MASTERDCLAB ORDER BY DCLABNAME ASC";
            cmd = new SqlCommand(selectQuery, conn1);
            da = new SqlDataAdapter(cmd);
            da.Fill(getAffHospDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (da != null)
            {
                da.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return getAffHospDT;
    }

    public int GetMaxHid(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        int hid = 0;
        try
        {
            string Query = "select isnull(max(isnull(HID,0)),0)+1 from Entity_Disable_Enable where entitycode=?";
            cmd = new OleDbCommand(Query, conn);
            oda = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            dt = new DataTable();
            oda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                hid = Convert.ToInt32(dt.Rows[0].ItemArray.GetValue(0));
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return hid;
    }

    public void InsertEntityDisableEnable(string entitycode, int history_id, string entity_status, string disabletype, string enabletype, string upload_file, string disableremarks, string userid, string btntype)
    {
        OleDbCommand cmd = null;
        string enablequery = "";
        try
        {
            enablequery = "INSERT INTO entity_disable_enable (ENTITYCODE,HID,ENTITY_STATUS,DISABLE_TYPE,UPLOAD_FILE,DISABLE_REMARKS,entity_statusby,entity_statuson) VALUES (?,?,?,?,?,?,?,GETDATE())";

            cmd = new OleDbCommand(enablequery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vHID", history_id);
            cmd.Parameters.AddWithValue("@ventity_status", entity_status);
            if (btntype == "Disable")
            {
                cmd.Parameters.AddWithValue("@vdisabletype", disabletype);
            }
            else if (btntype == "Enable")
            {
                cmd.Parameters.AddWithValue("@vdisabletype", enabletype);
            }
            cmd.Parameters.AddWithValue("@vupload_file", upload_file);
            cmd.Parameters.AddWithValue("@vdisableremarks", disableremarks);
            cmd.Parameters.AddWithValue("@vuserid", userid);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public PowerEntityViewBO RetrivePowerEntityForEnableDisable(string entitycode, string entitytype)
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable dt = null;
        DataRow entityrow = null;
        int hid = 0;
        try
        {
            hid = GetHid(entitycode);
            dt = new DataTable();
            //string query_main = "SELECT a.*,b.COUNTRY,b.INDUSTRY,b.SUBINDUSTRY,PANNO,TANNO,TAXREGNO,ALTCONTACTNO,ALTEMAILID,ALTADDRESS  FROM POWER_ENTITYVIEW a LEFT OUTER JOIN LABSYNC_ENTITIES b ON(a.ENTITYCODE=b.ENTITYCODE) WHERE a.entitycode=? AND a.entitytype=?";
            string query_main = "SELECT a.*,b.COUNTRY,b.INDUSTRY,b.SUBINDUSTRY,PANNO,TANNO,TAXREGNO,ALTCONTACTNO,ALTEMAILID,ALTADDRESS,c.ENTITY_STATUS  FROM POWER_ENTITYVIEW a LEFT OUTER JOIN LABSYNC_ENTITIES b ON(a.ENTITYCODE=b.ENTITYCODE) LEFT OUTER JOIN Entity_Disable_Enable c ON(a.ENTITYCODE=c.ENTITYCODE AND c.HID=?)  WHERE a.entitycode=? AND a.entitytype=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@vHID", hid);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@ventitytype", entitytype);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                BO = new PowerEntityViewBO();
                entityrow = dt.Rows[0];
                BO.ENTITYNAME = entityrow["entityname"].ToString();
                BO.ADDRESS = entityrow["HNO"].ToString();
                BO.LOC = entityrow["LOC"].ToString();
                BO.PINCODE = Convert.ToInt64(entityrow["AREACODE"].ToString());
                BO.STATE = entityrow["STREET"].ToString();
                BO.COUNTRY = entityrow["COUNTRY"].ToString();
                BO.PHONE1 = entityrow["PHONE1"].ToString();
                BO.PHONE2 = entityrow["PHONE2"].ToString();
                BO.FAX = entityrow["FAX"].ToString();
                BO.EMAIL = entityrow["EMAIL"].ToString();
                BO.WEBADDRESS = entityrow["WEBADDRESS"].ToString();
                BO.Industry = entityrow["INDUSTRY"].ToString();
                BO.SubIndustry = entityrow["SUBINDUSTRY"].ToString();
                BO.PANNO = entityrow["PANNO"].ToString();
                BO.TANNO = entityrow["TANNO"].ToString();
                BO.TAXREGNO = entityrow["TAXREGNO"].ToString();
                BO.ALTCONTACTNO = entityrow["ALTCONTACTNO"].ToString();
                BO.ALTEMAILID = entityrow["ALTEMAILID"].ToString();
                BO.ALTADDRESS = entityrow["ALTADDRESS"].ToString();
                BO.ENTITYSTATUS = entityrow["ENTITY_STATUS"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (dt != null) dt.Dispose();
            if (entityrow != null) entityrow = null;
        }
        return BO;
    }

    private int GetHid(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        int hid = 0;
        try
        {
            string Query = "select max(HID) from Entity_Disable_Enable where entitycode=?";
            cmd = new OleDbCommand(Query, conn);
            oda = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            dt = new DataTable();
            oda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string a = dt.Rows[0][0].ToString();
                //if (dt.Rows[0].ItemArray.GetValue(0).Equals(""))
                if(a.Equals(""))
                {
                    hid = 1;
                }
                else
                {
                    hid = Convert.ToInt32(dt.Rows[0].ItemArray.GetValue(0));
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return hid;
    }

    public DataTable GetAdminMailId(string entitycode, string userid)
    {
        DataTable dt = null;
        string selectQuery = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        try
        {
            dt = new DataTable();
            selectQuery = "SELECT a.email_to,b.email_cc FROM (SELECT a.email email_to FROM LOGINDETAILS a WHERE entitycode=? AND USERROLE='Admin') a, (SELECT b.email email_cc FROM LOGINDETAILS b WHERE userid=?) b";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vuserid", userid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
	
	public string getProviderName(string providerId)
    {

        OleDbCommand cmd = null;
        string providerName = null;
        try
        {
            string sql = @"select HOSPNAME from MASTERHOSPITAL where HOSPCODE = ?";
            conn.Open();
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vprovidercode", providerId);
            providerName = Convert.ToString(cmd.ExecuteScalar());

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

            if (cmd != null)
            {
                cmd.Dispose();
            }

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return providerName;

    }
	
    public DataTable GetProviderHospitals(string tpacode, string providerType)
    {
        DataTable EntityDT = null; ;
        OleDbDataAdapter EntityAdpt = null;
        OleDbCommand cmd = null;
        try
        {
            string selectQuery = "SELECT M.HOSPCODE,M.HOSPNAME FROM AFFILIATION A INNER JOIN "
                    +" MASTERHOSPITAL M ON  M.HOSPCODE= A.HOSPCODE WHERE TPACODE=? and "
                    +" Upper(M.OWNERTYPE)=? ORDER BY M.HOSPCODE,M.HOSPNAME ASC";
            
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@tpacode", tpacode);
            cmd.Parameters.AddWithValue("@providerType", providerType);
            EntityAdpt = new OleDbDataAdapter(cmd);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

	public string getEntityName(string payercode)
    {

        OleDbCommand cmd = null;
        string payerName = string.Empty;
        try
        {
            string sql = @"SELECT TPANAME FROM MASTERTPA WHERE TPACODE= ?";
            conn.Open();
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vpayercode", payercode);
            payerName = Convert.ToString(cmd.ExecuteScalar());

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return payerName;

    }

    public DataTable GetGroupName(string entitytype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT * FROM GroupName where entitytype=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitytype", entitytype);

            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable getHospitalGeoDetails(string entitycode)
    {
        DataTable getAffHospDT = null;
        string selectQuery = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        try
        {
            getAffHospDT = new DataTable();
            selectQuery = "select hospcode,hospname,ownertype,hno,LOC,areacode,Latitude,Longitude from masterhospital where Latitude is not null and Longitude is not null and hospcode in(select hospcode from affiliation where tpacode=?)";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(getAffHospDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return getAffHospDT;
    }

    public void UploadHosiptalEmpanelDocument(string hospCode, string hospEmpanelDocument)
    {
        SqlCommand cmd = null;
        try
        {
            string enablequery = "USP_HOSPITAL_FILE_UPLOAD"; //"update masterhospital set hospEmpanelDocument=@vhospEmpanelDocument where hospcode=@vhospCode";
            cmd = new SqlCommand(enablequery, conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            if (hospEmpanelDocument.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vhospEmpanelDocument", hospEmpanelDocument);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vhospEmpanelDocument", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vhospCode", hospCode);

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable RetrivePowerEntityHistory(string entitycode, string entitytype)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        try
        {
            dt = new DataTable();
            cmd = new SqlCommand("POWER_MANAGEENTITY_VIEW_HISTORY", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitytype", entitytype);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (da != null)
            {
                da.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable GetAllHospitalDean()
    {
        DataTable EntityDT = null; ;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT DEANCODE ENTITYCODE,DEANNAME ENTITYNAME,ISSMS,HNO,LOC,STREET,GROUPID,ownertype,Department,servicetype FROM MASTERHOSPITALDEAN ORDER BY DEANNAME ASC";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable getaffTPA_Dean(string entitycode)
    {
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            string selectQuery = "select tpacode,tpaname from mastertpa where tpacode in(select tpacode from affiliation_dean where DEANCODE=@entitycode)";
            dt = new DataTable();
            cmd = new SqlCommand(selectQuery, conn1);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(dt);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable GetAllHospitalWithDean()
    {
        DataTable EntityDT = null; ;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT HOSPCODE ENTITYCODE,HOSPNAME ENTITYNAME,ISSMS,HNO,LOC,STREET,GROUPID,ownertype,Department,servicetype FROM MASTERHOSPITAL union SELECT DEANCODE ENTITYCODE,DEANNAME ENTITYNAME,ISSMS,HNO,LOC,STREET,GROUPID,ownertype,Department,servicetype FROM MASTERHOSPITALDEAN ORDER BY ENTITYNAME ASC";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }


    public DataTable getLgdDistrict(string stateCode, string districtName)
    {
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            dt = new DataTable();
            cmd = new SqlCommand("USP_LGD_DISTRICT_MASTER", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@STATECODE", stateCode);
            cmd.Parameters.AddWithValue("@DISTRICTNAME", districtName);
            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(dt);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
    #endregion
}