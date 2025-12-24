using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

public class EditPreauthDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public EditPreauthDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    /*smart Card Verification*/
    public DataTable LoadMembInfo(string Policyno)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            //string sql = "SELECT * FROM PAYER_MEMBDEMOGRAPHIC PM INNER JOIN PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID where pp.POLICYNO=?";
            string sql = "SELECT * FROM PAYER_MEMBDEMOGRAPHIC PM INNER JOIN PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID left outer join tbl_enrolmentType e on e.EnrolmentTypeID = pm.EnrolmentType left outer join Tbl_PmjayFlag j on j.PmjayFlagID = pm.PMJAYFLAG where pm.URN=? ORDER BY pm.ISPRIMARY DESC,pm.AGE desc";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vpolicyno", Policyno);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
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
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    //

    public DataTable LoadFamilyCardMembInfo(string familycardno)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT * FROM PAYER_MEMBDEMOGRAPHIC PM INNER JOIN PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID left outer join Tbl_EnrolmentType t on t.EnrolmentTypeID=pm.EnrolmentType left outer join Tbl_PmjayFlag j on j.PmjayFlagID = pm.PMJAYFLAG where PM.IDCARD_NO=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IDCARD_NO", familycardno);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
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
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public string LoadEntitycode(string memberid)
    {
        OleDbDataAdapter adpt = null;
        string entitycode = "";
        OleDbCommand cmd = null;
        try
        {
            string sql = "select ENTITYCODE from PAYER_MEMBDEMOGRAPHIC where  MEMBERID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MEMBERID", memberid);
            conn.Open();
            entitycode = Convert.ToString(cmd.ExecuteScalar());
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
        }
        return entitycode;
    }

    public DataTable getPatientDemographicInfo(string refno, string entitycode)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string query = @"SELECT REFNO,TPA_CODE,PR_TPAID,CURRENT_STATUS[DRAFT STATUS],CMCHIS_TYPE,
                            PATIENT_NAME,AGE,DATE_OF_BIRTH,GENDER,FAMILY_HEAD_NAME,
                            PAYER_ZONE,FAMILY_TYPE,FAMILY_CARD_TYPE,FAMILY_CARD_NO,
                            CASTE,RELATION_WITH_HEAD,MARITAL_STATUS,IS_CHILD,PATIENT_DISTRICT,
                            PATIENT_STATE,PATIENT_TALUK,PATIENT_VILLAGE,PINCODE,
                            PATIENT_COUNTRY,MOBILE,EMAIL,ADDRESS,pd.EnrolmentType,pd.AADHAR_CARD_NO,pd.AADHAARSEEDING,t.*,f.* FROM OP_PREAUTH_DRAFT pd 
                            left outer join Tbl_EnrolmentType t on t.EnrolmentTypeID=pd.EnrolmentType left outer join Tbl_PmjayFlag f on f.PmjayFlagID = pd.PMJAYFLAG
                            WHERE TPA_CODE=?  AND REFNO=? ";
                           //OR FAMILY_CARD_NO=? OR PR_TPAID=? ";

            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@vREFNO", refno);

            //cmd.Parameters.AddWithValue("@vFAMILY_CARD_NO", refno);
            //cmd.Parameters.AddWithValue("@vPR_TPAID", refno);

            cmd.CommandTimeout = 1000;

            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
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
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void EditPatientDemographicInfo(OPPreauthDraftBO ObPreauthDraftBO, object[] DraftAuditTrail)
    {

        OleDbCommand Cmd = null;
        conn.Open();
        using (OleDbTransaction tran = conn.BeginTransaction())
        {
            try
            {

                Cmd = new OleDbCommand("Usp_OP_PreAuthEdit", conn, tran);
                Cmd.CommandType = CommandType.StoredProcedure;
                Cmd.Parameters.AddWithValue("@VPRTPAID", ObPreauthDraftBO.PRTPAID);
                Cmd.Parameters.AddWithValue("@VFAMILYCARD_NO", ObPreauthDraftBO.FAMILYCARDNO);
                Cmd.Parameters.AddWithValue("@VGENDER", ObPreauthDraftBO.GENDER);
                Cmd.Parameters.AddWithValue("@VFAMILYCARD_TYPE", ObPreauthDraftBO.FAMILYCARDTYPE);
                Cmd.Parameters.AddWithValue("@VPAYERZONE", ObPreauthDraftBO.PAYERZONE);

                Cmd.Parameters.AddWithValue("@vRefNo", Convert.ToString(DraftAuditTrail[0].ToString().Trim()));
                Cmd.Parameters.AddWithValue("@vTPACODE", Convert.ToString(DraftAuditTrail[1]));
                Cmd.Parameters.AddWithValue("@vPR_TPAID", Convert.ToString(DraftAuditTrail[2].ToString().Trim()));
                Cmd.Parameters.AddWithValue("@VFamilyCardNo", Convert.ToString(DraftAuditTrail[3].ToString().Trim()));
                Cmd.Parameters.AddWithValue("@vFAMILYCARDTYPE", Convert.ToString(DraftAuditTrail[4]));
                Cmd.Parameters.AddWithValue("@vPR_SEX", Convert.ToString(DraftAuditTrail[5]));
                Cmd.Parameters.AddWithValue("@vVPAYERZONE", Convert.ToString(DraftAuditTrail[6]));
                Cmd.Parameters.AddWithValue("@VUpdateBy", Convert.ToString(DraftAuditTrail[7]));
                Cmd.Parameters.AddWithValue("@vDraft_status", Convert.ToString(DraftAuditTrail[8]));
                Cmd.Parameters.AddWithValue("@UserRole", Convert.ToString(DraftAuditTrail[9]));

                //Added by Nithya on 19/10/2015
                if (ObPreauthDraftBO.ENROLMENTTYPE.Equals(0))
                {
                    Cmd.Parameters.AddWithValue("@ENROLMENTTYPE", DBNull.Value);
                }
                else
                {
                    Cmd.Parameters.AddWithValue("@ENROLMENTTYPE", ObPreauthDraftBO.ENROLMENTTYPE);
                }
                Cmd.Parameters.AddWithValue("@vAADHAR_CARD_NO", ObPreauthDraftBO.AADHARCARDNO);
                Cmd.Parameters.AddWithValue("@vAADHAARSEEDING", ObPreauthDraftBO.AADHAARSEEDING);
                Cmd.Parameters.AddWithValue("@vPMJAYFLAG", ObPreauthDraftBO.PMJAYFLAG);

                if (ObPreauthDraftBO.CMCHIS_TYPE.Length > 0)
                {
                    Cmd.Parameters.Add("@vCMCHIS_TYPE", ObPreauthDraftBO.CMCHIS_TYPE);                   
                }
                else
                {
                    Cmd.Parameters.Add("@vCMCHIS_TYPE", DBNull.Value);
                }

                Cmd.ExecuteNonQuery();
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                if (ObPreauthDraftBO != null)
                    ObPreauthDraftBO = null;

                if (DraftAuditTrail != null)
                    DraftAuditTrail = null;
                if (Cmd != null)
                {
                    Cmd.Dispose();
                }
            }
        }


    }

    public DataTable getAllPatientDemographicInfoTrail(string entitycode)
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable dt = null;
        try
        {
            string query = @"select REFNO ,HID,PayerZone, URN,CardType,FamilyCardNo,Gender,
                             UpdateBy,UpdatedOn From OP_PatientDemogrphicEditTrail 
                             where Entitycode = ? Order By UpdatedOn desc";

            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@vEntitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;

    }

    public DataTable getPatientDemographicInfoTrail(string searchKey, string entitycode)
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable dt = null;
        try
        {

            string query = @"select REFNO ,HID,PayerZone, URN,CardType,FamilyCardNo,Gender,UpdateBy,
                             UpdatedOn from OP_PatientDemogrphicEditTrail where  Entitycode = ? and
                             REFNO =? Or URN =? OR FamilyCardNo =? Order  By UpdatedOn desc";

            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@vEntitycode", entitycode);
            cmd.Parameters.AddWithValue("@vREFNO", searchKey);
            cmd.Parameters.AddWithValue("@vURN", searchKey);
            cmd.Parameters.AddWithValue("@vFamilyCardNo", searchKey);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    #endregion
}
