using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;

public class PolicyDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    double dblVal = 0;
    #endregion

    #region CONSTRUCTOR
    public PolicyDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertUpdateMemberPolicy(Payer_MemebrPolicy_Info objMemebrPolicy_Info)
    {
        OleDbCommand cmd = null;

        try
        {
            cmd = new OleDbCommand("PPN_MEMPOL_INSUPDATE", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@vENTITYCODE", objMemebrPolicy_Info.EntityCode);
            cmd.Parameters.AddWithValue("@vPOLICYNO", objMemebrPolicy_Info.PolicyNo);
            cmd.Parameters.AddWithValue("@vSUMASSURED", objMemebrPolicy_Info.SumAssured);
            cmd.Parameters.AddWithValue("@vFAMILYTYPE", objMemebrPolicy_Info.FamilyType);
            cmd.Parameters.AddWithValue("@vCARDTYPE", objMemebrPolicy_Info.CardType);
            cmd.Parameters.AddWithValue("@vINSURANCE", objMemebrPolicy_Info.Insurance);
            cmd.Parameters.AddWithValue("@vINSURANCE_NAME", objMemebrPolicy_Info.InsuranceName);
            cmd.Parameters.AddWithValue("@vTPA", objMemebrPolicy_Info.TPA);
            cmd.Parameters.AddWithValue("@vCARDNO", objMemebrPolicy_Info.CardNo);
            cmd.Parameters.AddWithValue("@vGROUPID", objMemebrPolicy_Info.GroupID);
            cmd.Parameters.AddWithValue("@vGROUPNAME", objMemebrPolicy_Info.GroupName);
            cmd.Parameters.AddWithValue("@vPREMIUM_AMT", objMemebrPolicy_Info.Premium_Amt);
            cmd.Parameters.AddWithValue("@vZONENAME", objMemebrPolicy_Info.ZoneName);
            cmd.Parameters.AddWithValue("@vBRANCHOFFICE", objMemebrPolicy_Info.BranchOffice);
            cmd.Parameters.AddWithValue("@vPOLAGENT", objMemebrPolicy_Info.PolAgent);
            cmd.Parameters.AddWithValue("@vPOLNOMINEE", objMemebrPolicy_Info.PolNominee);
            cmd.Parameters.AddWithValue("@vNOMINEERELATION", objMemebrPolicy_Info.NomineeRelation);
            cmd.Parameters.AddWithValue("@vVILLAGE", objMemebrPolicy_Info.Village);
            cmd.Parameters.AddWithValue("@vPOLICYPRODUCT", objMemebrPolicy_Info.PolicyProduct);
            cmd.Parameters.AddWithValue("@vPOLICY_SDATE", objMemebrPolicy_Info.Policy_SDate);
            cmd.Parameters.AddWithValue("@POLICY_CLOSEDATE", objMemebrPolicy_Info.Policy_CloseDate);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public Payer_MemebrPolicy_Info GetMemberPolicyInfo(String PolicyNo, String EntityCode)
    {
        OleDbCommand Cmd = null;
        OleDbDataReader Odr = null;
        Payer_MemebrPolicy_Info objBO = null;

        try
        {
            string query = "SELECT * FROM PAYER_MEMEBRPOLICY_INFO WHERE upper(POLICYNO) = ? AND UPPER(ENTITYCODE) = ? ";
            Cmd = new OleDbCommand(query, conn);
            Cmd.Parameters.AddWithValue("@vPOLICYNO", PolicyNo);
            Cmd.Parameters.AddWithValue("@vENTITYCODE", EntityCode.ToUpper());
            conn.Open();
            Odr = Cmd.ExecuteReader();

            if (Odr.Read())
            {
                objBO = new Payer_MemebrPolicy_Info();
                objBO.EntityCode = (Odr["ENTITYCODE"] == DBNull.Value ? "" : Odr["ENTITYCODE"].ToString());
                objBO.PolicyNo = (Odr["POLICYNO"] == DBNull.Value ? "" : Odr["POLICYNO"].ToString());
                objBO.SumAssured = (Odr["SUMASSURED"] == DBNull.Value ? 0 : Convert.ToDouble(Odr["SUMASSURED"]));
                objBO.FamilyType = (Odr["FAMILYTYPE"] == DBNull.Value ? "" : Odr["FAMILYTYPE"].ToString());
                objBO.CardType = (Odr["CARDTYPE"] == DBNull.Value ? "" : Odr["CARDTYPE"].ToString());
                objBO.Insurance = (Odr["INSURANCE"] == DBNull.Value ? "" : Odr["INSURANCE"].ToString());
                objBO.TPA = (Odr["TPA"] == DBNull.Value ? "" : Odr["TPA"].ToString());
                objBO.CardNo = (Odr["CARDNO"] == DBNull.Value ? "" : Odr["CARDNO"].ToString());
                objBO.GroupID = (Odr["GROUPID"] == DBNull.Value ? "" : Odr["GROUPID"].ToString());
                objBO.GroupName = (Odr["GROUPNAME"] == DBNull.Value ? "" : Odr["GROUPNAME"].ToString());
                objBO.Premium_Amt = (Odr["PREMIUM_AMT"] == DBNull.Value ? 0 : Convert.ToDouble(Odr["PREMIUM_AMT"]));
                objBO.ZoneName = (Odr["ZONENAME"] == DBNull.Value ? "" : Odr["ZONENAME"].ToString());
                objBO.BranchOffice = (Odr["BRANCHOFFICE"] == DBNull.Value ? "" : Odr["BRANCHOFFICE"].ToString());
                objBO.PolAgent = (Odr["POLAGENT"] == DBNull.Value ? "" : Odr["POLAGENT"].ToString());
                objBO.PolNominee = (Odr["POLNOMINEE"] == DBNull.Value ? "" : Odr["POLNOMINEE"].ToString());
                objBO.NomineeRelation = (Odr["NOMINEERELATION"] == DBNull.Value ? "" : Odr["NOMINEERELATION"].ToString());
                objBO.Village = (Odr["VILLAGE"] == DBNull.Value ? "" : Odr["VILLAGE"].ToString());
                objBO.PolicyProduct = (Odr["POLICYPRODUCT"] == DBNull.Value ? "" : Odr["POLICYPRODUCT"].ToString());
                objBO.Policy_SDate = (Odr["POLICY_SDATE"] == DBNull.Value ? new DateTime() : Convert.ToDateTime(Odr["POLICY_SDATE"]));
                objBO.Policy_CloseDate = (Odr["POLICY_CLOSEDATE"] == DBNull.Value ? new DateTime() : Convert.ToDateTime(Odr["POLICY_CLOSEDATE"]));
            }
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (Odr != null)
            {
                Odr.Close();
                Odr.Dispose();
            }

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return objBO;
    }

    public DataTable FillPolicy(string strQry, string entitycode, string InsTPA)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter polda = null;
        DataTable poldt = null;

        try
        {
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vstatus", "Active");
            if (InsTPA.Trim().Length > 0)
            {
                cmd.Parameters.AddWithValue("@vINSCOMP_CODE", InsTPA);
            }

            polda = new OleDbDataAdapter(cmd);
            poldt = new DataTable();
            polda.Fill(poldt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (polda != null) polda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return poldt;
    }

    public DataTable FillPolicyData(string entitytype, string entitycode, string searchstr)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string query = string.Empty;
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            switch (entitytype)
            {
                case "I":
                    query = "SELECT POLICYID,POLICYNAME,PAYER_ZONE,MEM_TYPE,CASE WHEN PREM_FREQUENCY='Monthly' THEN PREM_MONTHLY WHEN PREM_FREQUENCY='Quarterly' THEN PREM_QUARTERLY WHEN PREM_FREQUENCY='Half Yearly' THEN PREM_HALFYEARLY WHEN PREM_FREQUENCY='Yearly' THEN PREM_YEARLY WHEN PREM_FREQUENCY='One Time' THEN PREM_ONETIME END PREMIUM,PREM_FREQUENCY,convert(varchar(10),POLICY_SDATE,103) SDATE,convert(varchar(10),POLICY_EDATE,103) EDATE,POLICY_DES_NAME,POLICY_DES_MOB,STATUS,CASE WHEN LEN(POLICY_DESC)>20 THEN SUBSTRING(POLICY_DESC,1,20) ELSE POLICY_DESC END POLICY_DESC,'' INSCOMPNAME FROM PAYER_POLICY where UPPER(entitycode)=? OR UPPER(INSCOMP_CODE)=? ";
                    break;
                case "T":
                    query = "SELECT POLICYID,POLICYNAME,PAYER_ZONE,MEM_TYPE,CASE WHEN PREM_FREQUENCY='Monthly' THEN PREM_MONTHLY WHEN PREM_FREQUENCY='Quarterly' THEN PREM_QUARTERLY WHEN PREM_FREQUENCY='Half Yearly' THEN PREM_HALFYEARLY WHEN PREM_FREQUENCY='Yearly' THEN PREM_YEARLY WHEN PREM_FREQUENCY='One Time' THEN PREM_ONETIME END PREMIUM,PREM_FREQUENCY,convert(varchar(10),POLICY_SDATE,103) SDATE,convert(varchar(10),POLICY_EDATE,103) EDATE,POLICY_DES_NAME,POLICY_DES_MOB,STATUS,CASE WHEN LEN(POLICY_DESC)>20 THEN SUBSTRING(POLICY_DESC,1,20) ELSE POLICY_DESC END POLICY_DESC,INSCOMPNAME FROM PAYER_POLICY a left outer join MASTERINSURANCECOMPANY b on(a.INSCOMP_CODE=b.INSCOMPCODE) where (entitycode=? OR INSCOMP_CODE IN(SELECT ENTITYCODE FROM ENTITY_TPA_AFFILIATION WHERE UPPER(TPACODE)=?)) ";
                    break;
            }

            if (searchstr.Length > 2)
            {
                query = query + " and(UPPER(POLICYNAME) LIKE ? OR UPPER(PAYER_ZONE) LIKE ? OR UPPER(MEM_TYPE) LIKE ?  OR UPPER(POLICY_DES_NAME) LIKE ? OR UPPER(PREM_FREQUENCY) LIKE ? OR UPPER(STATUS)=? )  ";

            }
            query += " ORDER BY POLICYNAME asc";

            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);

            if (searchstr.Length > 2)
            {
                string searchstr1 = "%" + searchstr + "%";
                searchstr1 = searchstr1.ToUpper();
                cmd.Parameters.AddWithValue("vPOLICYNAME", searchstr1);
                cmd.Parameters.AddWithValue("vPAYER_ZONE", searchstr1);
                cmd.Parameters.AddWithValue("vMEM_TYPE", searchstr1);
                cmd.Parameters.AddWithValue("vPOLICY_DES_NAME", searchstr1);
                cmd.Parameters.AddWithValue("vPREM_FREQUENCY", searchstr1);
                cmd.Parameters.AddWithValue("vSTATUS", searchstr);

            }
            da = new OleDbDataAdapter(cmd);
            if (query.Length > 10)
            {
                da.Fill(dt);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillPolicyDetails(string policyid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string strQry = "SELECT POLICYNAME,REL_POLICY,PAYER_ZONE,MEM_TYPE,MEM_GENDER,MEM_AGEGROUP,PREM_FREQUENCY,PREM_YEARLY,PREM_HALFYEARLY,PREM_QUARTERLY,PREM_MONTHLY,PREM_ONETIME,convert(varchar(10),POLICY_SDATE,103) POLICY_SDATE,convert(varchar(10),POLICY_EDATE,103) POLICY_EDATE,POLICY_DES_NAME,POLICY_DES_MOB,POLICY_DES_EMAIL,POLICY_DES_PHONE,POLICY_DESC,POLICY_LINERISK,POLICY_OBJ,SP_TERMS_CLAUSER,STATUS,CREATEDATE,CREATEBY,SUM_ASSURED,WPINCEPTION,WP,WPREM,PREM_YEARLY1,PREM_HALFYEARLY1,PREM_QUARTERLY1 ,PREM_MONTHLY1,PREM_ONETIME1,NOCLAIMBONUS,INSCOMP_CODE,IRDANO,FLOATER_COVERAGE_FAMILY1,FLOATER_COVERAGE_FAMILY2,FLOATER_COVERAGE_MEMBER1,FLOATER_COVERAGE_MEMBER2,FLOATER_COVERAGE_CORP1,FLOATER_COVERAGE_CORP2,FLOATER_REMARKS  ,BUFFER_COVERAGE_FAMILY1,BUFFER_COVERAGE_FAMILY2,BUFFER_COVERAGE_MEMBER1,BUFFER_COVERAGE_MEMBER2,BUFFER_COVERAGE_CORP1,BUFFER_COVERAGE_CORP2,BUFFER_REMARKS from PAYER_POLICY WHERE POLICYID=?";
            dt = new DataTable();
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("POLICYID", policyid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void UpdatePolicyStatus(string status, string userid, string policyid)
    {
        OleDbCommand cmd = null;
        try
        {
            string strQry = "UPDATE PAYER_POLICY SET STATUS=?,EN_DIS_REM=?,EN_DIS_DATE=getdate(),EN_DIS_BY=? WHERE POLICYID=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("STATUS", status);
            cmd.Parameters.AddWithValue("EN_DIS_REM", "");
            cmd.Parameters.AddWithValue("EN_DIS_BY", userid);
            cmd.Parameters.AddWithValue("POLICYID", policyid);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
    }

    public DataTable GetPayerPolicy(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable EntityDT = null;
        try
        {
            string strQry = "SELECT POLICYID,POLICYNAME,PAYER_ZONE,INSCOMP_CODE,SUM_ASSURED,convert(varchar(10), POLICY_SDATE,103) POLICY_SDATE,convert(varchar(10), POLICY_EDATE,103) POLICY_EDATE  FROM PAYER_POLICY WHERE STATUS=? AND (entitycode=? OR INSCOMP_CODE=? OR INSCOMP_CODE IN(SELECT ENTITYCODE FROM ENTITY_TPA_AFFILIATION WHERE TPACODE=?))";
            EntityDT = new DataTable();
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vSTATUS", "Active");
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(EntityDT);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (EntityDT != null) EntityDT.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable FillPolicies(string entitycode, string InsComp)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter polda = null;
        DataTable poldt = null;
        string condQuery = "";
        try
        {
            if (InsComp.Trim().Length > 0)
            {
                condQuery = " AND UPPER(INSCOMP_CODE)=? ";
            }
            string selectquery = "SELECT POLICYID,POLICYNAME FROM PAYER_POLICY  WHERE  UPPER(entitycode)=? and status=? " + condQuery + " ORDER BY POLICYNAME";
            poldt = new DataTable();
            cmd = new OleDbCommand(selectquery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vstatus", "Active");
            if (InsComp.Trim().Length > 0)
            {
                cmd.Parameters.AddWithValue("@vINSCOMP_CODE", InsComp);
            }
            polda = new OleDbDataAdapter(cmd);
            polda.Fill(poldt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (polda != null) polda.Dispose();
            if (poldt != null) poldt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return poldt;
    }

    public void policyProductInsertUpdate(PayerPolicyBO objPolicyBO, int flag)
    {
        OleDbCommand polcmd = null;
        OleDbParameter polidParam = null;
        try
        {
            polcmd = conn.CreateCommand();
            polcmd.CommandText = "PAYERPOLICYMANAGE";
            polcmd.CommandType = CommandType.StoredProcedure;
            polcmd.Parameters.AddWithValue("@vFLAG", flag);

            polidParam = new OleDbParameter("@vPOLICYID", OleDbType.VarChar);
            polidParam.Direction = ParameterDirection.InputOutput;
            polidParam.Size = 20;
            polidParam.Value = objPolicyBO.POLICYID;
            polcmd.Parameters.Add(polidParam);
            polcmd.Parameters.AddWithValue("@vPOLICYNAME", objPolicyBO.POLICYNAME);
            polcmd.Parameters.AddWithValue("@vREL_POLICY", objPolicyBO.REL_POLICY);
            polcmd.Parameters.AddWithValue("@vPAYER_ZONE", objPolicyBO.PAYER_ZONE);

            polcmd.Parameters.AddWithValue("@vMEM_TYPE", objPolicyBO.MEM_TYPE);
            polcmd.Parameters.AddWithValue("@vMEM_GENDER", objPolicyBO.MEM_GENDER);
            polcmd.Parameters.AddWithValue("@vMEM_AGEGROUP", objPolicyBO.MEM_AGEGROUP);
            polcmd.Parameters.AddWithValue("@vSUM_ASSURED", objPolicyBO.SUM_ASSURED);

            polcmd.Parameters.AddWithValue("@vPREM_FREQUENCY", objPolicyBO.PREM_FREQUENCY);
            polcmd.Parameters.AddWithValue("@vPREM_YEARLY", objPolicyBO.PREM_YEARLY);
            if (objPolicyBO.PREM_HALFYEARLY == dblVal)
            {
                polcmd.Parameters.AddWithValue("@vPREM_HALFYEARLY", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@vPREM_HALFYEARLY", objPolicyBO.PREM_HALFYEARLY);
            }
            if (objPolicyBO.PREM_QUARTERLY == dblVal)
            {
                polcmd.Parameters.AddWithValue("@vPREM_QUARTERLY", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@vPREM_QUARTERLY", objPolicyBO.PREM_QUARTERLY);
            }

            if (objPolicyBO.PREM_MONTHLY == dblVal)
            {
                polcmd.Parameters.AddWithValue("@vPREM_MONTHLY", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@vPREM_MONTHLY", objPolicyBO.PREM_MONTHLY);
            }
            if (objPolicyBO.PREM_ONETIME == dblVal)
            {
                polcmd.Parameters.AddWithValue("@vPREM_ONETIME", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@vPREM_ONETIME", objPolicyBO.PREM_ONETIME);
            }
            polcmd.Parameters.AddWithValue("@vPOLICY_SDATE", objPolicyBO.POLICY_SDATE);
            polcmd.Parameters.AddWithValue("@vPOLICY_EDATE", objPolicyBO.POLICY_EDATE);

            polcmd.Parameters.AddWithValue("@vPOLICY_DES_NAME", objPolicyBO.POLICY_DES_NAME);
            polcmd.Parameters.AddWithValue("@vPOLICY_DES_MOB", objPolicyBO.POLICY_DES_MOB);
            polcmd.Parameters.AddWithValue("@vPOLICY_DES_EMAIL", objPolicyBO.POLICY_DES_EMAIL);
            polcmd.Parameters.AddWithValue("@vPOLICY_DES_PHONE", objPolicyBO.POLICY_DES_PHONE);

            polcmd.Parameters.AddWithValue("@vPOLICY_DESC", objPolicyBO.POLICY_DESC);
            polcmd.Parameters.AddWithValue("@vPOLICY_LINERISK", objPolicyBO.POLICY_LINERISK);
            polcmd.Parameters.AddWithValue("@vPOLICY_OBJ", objPolicyBO.POLICY_OBJ);
            polcmd.Parameters.AddWithValue("@vSP_TERMS_CLAUSER", objPolicyBO.SP_TERMS_CLAUSER);

            polcmd.Parameters.AddWithValue("@vSTATUS", objPolicyBO.STATUS);
            polcmd.Parameters.AddWithValue("@vCREATEBY", objPolicyBO.CREATEBY);
            polcmd.Parameters.AddWithValue("@vEntitycode", objPolicyBO.ENTITYCODE);
            polcmd.Parameters.AddWithValue("@vINSCOMPCODE", objPolicyBO.INSCOMP_CODE);

            polcmd.Parameters.AddWithValue("@vIRDANO", objPolicyBO.IRDANO);
            if (objPolicyBO.WPINCEPTION == dblVal)
            {
                polcmd.Parameters.AddWithValue("@vWPINCEPTION", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@vWPINCEPTION", objPolicyBO.WPINCEPTION);
            }
            if (objPolicyBO.WP == dblVal)
            {
                polcmd.Parameters.AddWithValue("@vWP", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@vWP", objPolicyBO.WP);
            }
            polcmd.Parameters.AddWithValue("@vWPREMARKS", objPolicyBO.WPREM);

            if (objPolicyBO.PREM_YEARLY1 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@vPREM_YEARLY1", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@vPREM_YEARLY1", objPolicyBO.PREM_YEARLY1);
            }
            if (objPolicyBO.PREM_HALFYEARLY1 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@vPREM_HALFYEARLY1", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@vPREM_HALFYEARLY1", objPolicyBO.PREM_HALFYEARLY1);
            }
            if (objPolicyBO.PREM_QUARTERLY1 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@vPREM_QUARTERLY1", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@vPREM_QUARTERLY1", objPolicyBO.PREM_QUARTERLY1);
            }
            if (objPolicyBO.PREM_MONTHLY1 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@vPREM_MONTHLY1", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@vPREM_MONTHLY1", objPolicyBO.PREM_MONTHLY1);
            }

            if (objPolicyBO.PREM_ONETIME1 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@vPREM_ONETIME1", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@vPREM_ONETIME1", objPolicyBO.PREM_ONETIME1);
            }
            if (objPolicyBO.NOCLAIMBONUS == dblVal)
            {
                polcmd.Parameters.AddWithValue("@vNOCLAIMBONUS", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@vNOCLAIMBONUS", objPolicyBO.NOCLAIMBONUS);
            }

            if (objPolicyBO.FLOATER_COVERAGE_FAMILY1 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@vFLOATER_COVERAGE_FAMILY1", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@vFLOATER_COVERAGE_FAMILY1", objPolicyBO.FLOATER_COVERAGE_FAMILY1);
            }

            if (objPolicyBO.FLOATER_COVERAGE_FAMILY2 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@vFLOATER_COVERAGE_FAMILY2", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@vFLOATER_COVERAGE_FAMILY2", objPolicyBO.FLOATER_COVERAGE_FAMILY2);
            }


            if (objPolicyBO.FLOATER_COVERAGE_MEMBER1 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@FLOATER_COVERAGE_MEMBER1", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@FLOATER_COVERAGE_MEMBER1", objPolicyBO.FLOATER_COVERAGE_MEMBER1);
            }

            if (objPolicyBO.FLOATER_COVERAGE_MEMBER2 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@FLOATER_COVERAGE_MEMBER2", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@FLOATER_COVERAGE_MEMBER2", objPolicyBO.FLOATER_COVERAGE_MEMBER2);
            }

            if (objPolicyBO.FLOATER_COVERAGE_CORP1 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@FLOATER_COVERAGE_CORP1", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@FLOATER_COVERAGE_CORP1", objPolicyBO.FLOATER_COVERAGE_CORP1);
            }
            if (objPolicyBO.FLOATER_COVERAGE_CORP2 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@FLOATER_COVERAGE_CORP2", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@FLOATER_COVERAGE_CORP2", objPolicyBO.FLOATER_COVERAGE_CORP2);
            }

            polcmd.Parameters.Add("@FLOATER_REMARKS", OleDbType.VarChar, 500).Value = objPolicyBO.FLOATER_REMARKS;
            if (objPolicyBO.BUFFER_COVERAGE_FAMILY1 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@BUFFER_COVERAGE_FAMILY1", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@BUFFER_COVERAGE_FAMILY1", objPolicyBO.BUFFER_COVERAGE_FAMILY1);
            }
            if (objPolicyBO.BUFFER_COVERAGE_FAMILY2 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@BUFFER_COVERAGE_FAMILY2", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@BUFFER_COVERAGE_FAMILY2", objPolicyBO.BUFFER_COVERAGE_FAMILY2);
            }
            if (objPolicyBO.BUFFER_COVERAGE_MEMBER1 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@BUFFER_COVERAGE_MEMBER1", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@BUFFER_COVERAGE_MEMBER1", objPolicyBO.BUFFER_COVERAGE_MEMBER1);
            }

            if (objPolicyBO.BUFFER_COVERAGE_MEMBER2 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@BUFFER_COVERAGE_MEMBER2", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@BUFFER_COVERAGE_MEMBER2", objPolicyBO.BUFFER_COVERAGE_MEMBER2);
            }
            if (objPolicyBO.BUFFER_COVERAGE_CORP1 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@BUFFER_COVERAGE_CORP1", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@BUFFER_COVERAGE_CORP1", objPolicyBO.BUFFER_COVERAGE_CORP1);
            }
            if (objPolicyBO.BUFFER_COVERAGE_CORP2 == dblVal)
            {
                polcmd.Parameters.AddWithValue("@BUFFER_COVERAGE_CORP2", DBNull.Value);
            }
            else
            {
                polcmd.Parameters.AddWithValue("@BUFFER_COVERAGE_CORP2", objPolicyBO.BUFFER_COVERAGE_CORP2);
            }
            polcmd.Parameters.Add("@BUFFER_REMARKS", OleDbType.VarChar, 500).Value = objPolicyBO.BUFFER_REMARKS;

            conn.Open();
            polcmd.ExecuteNonQuery();
            if (flag == 1)
            {
                if (Convert.ToString(polidParam.Value).Length > 3)
                {
                    objPolicyBO.POLICYID = Convert.ToString(polidParam.Value);
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

            polcmd.Dispose();
        }
    }

    public DataTable FillMemberDeatails(string memberid)
    {
        DataTable dtTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "SELECT a.FLOATER_COVERAGE_FAMILY,a.FLOATER_COVERAGE_MEMBER,a.FLOATER_COVERAGE_CORP ,a.FLOATER_REMARKS,a.BUFFER_COVERAGE_FAMILY,a.BUFFER_COVERAGE_MEMBER,a.BUFFER_COVERAGE_CORP,a.BUFFER_REMARKS,c.INSCOMP_CODE,a.*,CONVERT(VARCHAR(10),APPDATE,103) APPDATE1,CONVERT(VARCHAR(10),a.POLICY_SDATE,103) POLICY_SDATE1,CONVERT(VARCHAR(10),a.POLICY_CLOSEDATE,103) POLICY_CLOSEDATE1,CONVERT(VARCHAR(10),a.FIRST_PREMDATE,103) FIRST_PREMDATE1,b.BRANCHZONE,WPINCEPTION,WP,WPREM,b.RELATIONID_EMP,b.RELATION_EMP,NOCLAIMBONUS,CONVERT(VARCHAR(10),LASTUPDATETIME,103) LASTUPDATETIME1  FROM PAYER_MEMBPOLICY a ,PAYER_MEMBDEMOGRAPHIC b,PAYER_POLICY c  where a.MEMBERID=b.MEMBERID AND a.POLICYTYPE=c.POLICYID and UPPER(a.MEMBERID)=? ";
        try
        {
            dtTable = new DataTable();
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (dtTable != null) dtTable.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }

    public DataTable FillPolicy(String entitycode, String InsCompCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter polda = null;
        DataTable poldt = null;
        string strQry = "SELECT POLICYID,POLICYNAME FROM PAYER_POLICY  WHERE entitycode=? and status=?  AND INSCOMP_CODE=?  ORDER BY POLICYNAME";
        try
        {
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vstatus", "Active");
            cmd.Parameters.AddWithValue("@vINSCOMP_CODE", InsCompCode);
            polda = new OleDbDataAdapter(cmd);
            poldt = new DataTable();
            polda.Fill(poldt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (poldt != null) poldt.Dispose();
            if (polda != null) polda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return poldt;
    }

    public void payerPolicyUpdate(string PremiumDueDates, string relationcode, string relationEmp, string isPrimary, PayerMembPolicyBO objPolicyBO)
    {
        OleDbCommand cmd = conn.CreateCommand();
        try
        {
            cmd.CommandText = "PAYERMEMBPOLICY_UPDATE";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@vMEMBERID", objPolicyBO.MEMBERID);
            cmd.Parameters.AddWithValue("@vAPPNO", objPolicyBO.APPNO);
            cmd.Parameters.AddWithValue("@vAPPDATE", objPolicyBO.APPDATE);
            cmd.Parameters.AddWithValue("@vPOLICYNO", objPolicyBO.POLICYNO);

            if (objPolicyBO.POLICYPREMIUM != 0)
            {
                cmd.Parameters.AddWithValue("@vPOLICYPREMIUM", objPolicyBO.POLICYPREMIUM);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vPOLICYNO", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vPOLICYTYPE", objPolicyBO.POLICYTYPE);
            if (objPolicyBO.POLSUMASSURED != 0)
                cmd.Parameters.AddWithValue("@vPOLSUM_ASSURED", objPolicyBO.POLSUMASSURED);
            else
                cmd.Parameters.AddWithValue("@vPOLSUM_ASSURED", DBNull.Value);
            cmd.Parameters.AddWithValue("@vMEMBTYPE", objPolicyBO.MEMBTYPE);

            cmd.Parameters.AddWithValue("@vCORPORATE", objPolicyBO.CORPORATE);
            cmd.Parameters.AddWithValue("@vPOLICY_SDATE", objPolicyBO.POLICYSDATE);
            cmd.Parameters.AddWithValue("@vPOLICY_CLOSEDATE", objPolicyBO.POLICYCLOSEDATE);
            cmd.Parameters.AddWithValue("@vFIRST_PREMDATE", objPolicyBO.FIRSTPREMDATE);

            cmd.Parameters.AddWithValue("@vPREM_FREQUENCY", objPolicyBO.PREM_FREQUENCY);
            cmd.Parameters.AddWithValue("@vPOLICY_REMARKS", objPolicyBO.POLICY_REMARKS);
            cmd.Parameters.AddWithValue("@vPOLICY_SPTERMS", objPolicyBO.POLICY_SPTERMS);
            cmd.Parameters.AddWithValue("@vPREM_DUEDATE", PremiumDueDates);

            cmd.Parameters.AddWithValue("@vEMP_NO", objPolicyBO.EMP_NO);
            cmd.Parameters.AddWithValue("@vRELATIONID_EMP", relationcode);
            cmd.Parameters.AddWithValue("@vRELATION_EMP", relationEmp);
            cmd.Parameters.AddWithValue("@vISPRIMARY", isPrimary);

            if (objPolicyBO.NOCLAIMBONUS_PERC != 0)
                cmd.Parameters.AddWithValue("@vNOCLAIMBONUS_PERC", objPolicyBO.NOCLAIMBONUS_PERC);
            else
                cmd.Parameters.AddWithValue("@vNOCLAIMBONUS_PERC", DBNull.Value);
            if (objPolicyBO.TOTACCUREDBONUS != 0)
                cmd.Parameters.AddWithValue("@vTOTACCUREDBONUS", objPolicyBO.TOTACCUREDBONUS);
            else
                cmd.Parameters.AddWithValue("@vTOTACCUREDBONUS", DBNull.Value);
            if (objPolicyBO.FLOATER_COVERAGE_FAMILY != 0)
                cmd.Parameters.AddWithValue("@vFLOATER_COVERAGE_FAMILY1", objPolicyBO.FLOATER_COVERAGE_FAMILY);
            else
                cmd.Parameters.AddWithValue("@vFLOATER_COVERAGE_FAMILY1", DBNull.Value);
            if (objPolicyBO.FLOATER_COVERAGE_MEMBER != 0)
                cmd.Parameters.AddWithValue("@FLOATER_COVERAGE_MEMBER1", objPolicyBO.FLOATER_COVERAGE_MEMBER);
            else
                cmd.Parameters.AddWithValue("@FLOATER_COVERAGE_MEMBER1", DBNull.Value);

            if (objPolicyBO.FLOATER_COVERAGE_CORP != 0)
                cmd.Parameters.AddWithValue("@FLOATER_COVERAGE_CORP1", objPolicyBO.FLOATER_COVERAGE_CORP);
            else
                cmd.Parameters.AddWithValue("@FLOATER_COVERAGE_CORP1", DBNull.Value);
            cmd.Parameters.AddWithValue("@FLOATER_REMARKS", objPolicyBO.FLOATER_REMARKS);

            if (objPolicyBO.BUFFER_COVERAGE_FAMILY != 0)
                cmd.Parameters.AddWithValue("@BUFFER_COVERAGE_FAMILY1", objPolicyBO.BUFFER_COVERAGE_FAMILY);
            else
                cmd.Parameters.AddWithValue("@BUFFER_COVERAGE_FAMILY1", DBNull.Value);
            if (objPolicyBO.BUFFER_COVERAGE_MEMBER != 0)
                cmd.Parameters.AddWithValue("@BUFFER_COVERAGE_MEMBER1", objPolicyBO.BUFFER_COVERAGE_MEMBER);
            else
                cmd.Parameters.AddWithValue("@BUFFER_COVERAGE_MEMBER1", DBNull.Value);

            if (objPolicyBO.BUFFER_COVERAGE_CORP != 0)
                cmd.Parameters.AddWithValue("@BUFFER_COVERAGE_CORP1", objPolicyBO.BUFFER_COVERAGE_CORP);
            else
                cmd.Parameters.AddWithValue("@BUFFER_COVERAGE_CORP1", DBNull.Value);
            cmd.Parameters.AddWithValue("@BUFFER_REMARKS", objPolicyBO.BUFFER_REMARKS);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            cmd.Dispose();
            objPolicyBO = null;
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

    }

    public void MemberPolicyRules(string status, PayerMemberPolicyRulesBO objPolRule)
    {

        string strSql = string.Empty;
        OleDbCommand cmd = null;

        try
        {
            if (status.Equals("Update"))
                strSql = "UPDATE PAYER_MEMBPOLICY_RULES SET ISCOVERAGE=?,COMPARERULE=?,BASEVALUE=?,BVPERCENT=?,BVABS=?,WPRINCEPTION=?,WPR=?,SECTIONCODE=?,SECTIONID=?,RULE_REMARKS=?,MEMB_PREM_ZONE=? ,MEMB_PROVIDER_ZONE=?,COPAY_NETWORK=?,COPAY_NON_NETWORK=? WHERE RULEID=? AND POLICYNO=? AND INSCOMPCODE=? AND POLICYID=?";
            else
                strSql = "INSERT INTO PAYER_MEMBPOLICY_RULES(ISCOVERAGE,COMPARERULE,BASEVALUE,BVPERCENT,BVABS,WPRINCEPTION,WPR,SECTIONCODE,SECTIONID,RULE_REMARKS,MEMB_PREM_ZONE ,MEMB_PROVIDER_ZONE,COPAY_NETWORK,COPAY_NON_NETWORK,RULEID,POLICYNO,INSCOMPCODE,POLICYID) VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";

            cmd = new OleDbCommand(strSql, conn);
            cmd.Parameters.AddWithValue("vISCOVERAGE", objPolRule.ISCOVERAGE);
            cmd.Parameters.AddWithValue("vCOMPARERULE", objPolRule.COMPARERULE);
            cmd.Parameters.AddWithValue("vBASEVALUE", objPolRule.BASEVALUE);
            if (objPolRule.BVPERCENT == 0)
                cmd.Parameters.AddWithValue("vBVPERCENT", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("vBVPERCENT", objPolRule.BVPERCENT);

            if (objPolRule.BVABS == 0)
                cmd.Parameters.AddWithValue("BVABS", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("BVABS", objPolRule.BVABS);
            if (objPolRule.BVABS == 0)
                cmd.Parameters.AddWithValue("vWPRINCEPTION", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("vWPRINCEPTION", objPolRule.BVABS);
            if (objPolRule.WPR == 0)
                cmd.Parameters.AddWithValue("vWPR", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("vWPR", objPolRule.WPR);
            cmd.Parameters.AddWithValue("vSECTIONCODE", objPolRule.SECTIONCODE);

            cmd.Parameters.AddWithValue("vSECTIONID", objPolRule.SECTIONID);
            cmd.Parameters.AddWithValue("vRULE_REMARKS", objPolRule.RULE_REMARKS);
            cmd.Parameters.AddWithValue("vMEMB_PREM_ZONE", objPolRule.MEMB_PREM_ZONE);
            cmd.Parameters.AddWithValue("vMEMB_PROVIDER_ZONE", objPolRule.MEMB_PROVIDER_ZONE);

            if (objPolRule.COPAY_NETWORK == 0)
                cmd.Parameters.AddWithValue("vCOPAY_NETWORK", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("vCOPAY_NETWORK", objPolRule.COPAY_NETWORK);
            if (objPolRule.COPAY_NON_NETWORK == 0)
                cmd.Parameters.AddWithValue("vCOPAY_NON_NETWORK", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("vCOPAY_NON_NETWORK", objPolRule.COPAY_NON_NETWORK);
            if (objPolRule.RULEID == 0)
                cmd.Parameters.AddWithValue("vRULEID", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("vRULEID", objPolRule.RULEID);
            cmd.Parameters.AddWithValue("vPOLICYNO", objPolRule.PolicyNo);

            cmd.Parameters.AddWithValue("vINSCOMPCODE", objPolRule.InsCompCode);
            cmd.Parameters.AddWithValue("vPOLICYID", objPolRule.PolicyId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            objPolRule = null;
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable FillMemberPolicyDeatails(string memberid)
    {
        DataTable dtTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "SELECT a.FLOATER_COVERAGE_FAMILY,a.FLOATER_COVERAGE_MEMBER,a.FLOATER_COVERAGE_CORP ,a.FLOATER_REMARKS,a.BUFFER_COVERAGE_FAMILY,a.BUFFER_COVERAGE_MEMBER,a.BUFFER_COVERAGE_CORP,a.BUFFER_REMARKS,c.INSCOMP_CODE,a.*,CONVERT(VARCHAR(10),APPDATE,103) APPDATE1,CONVERT(VARCHAR(10),a.POLICY_SDATE,103) POLICY_SDATE1,CONVERT(VARCHAR(10),a.POLICY_CLOSEDATE,103) POLICY_CLOSEDATE1,CONVERT(VARCHAR(10),a.FIRST_PREMDATE,103) FIRST_PREMDATE1,b.BRANCHZONE,WPINCEPTION,WP,WPREM,b.RELATIONID_EMP,b.RELATION_EMP,NOCLAIMBONUS,CONVERT(VARCHAR(10),LASTUPDATETIME,103) LASTUPDATETIME1  FROM PAYER_MEMBPOLICY a ,PAYER_MEMBDEMOGRAPHIC b,PAYER_POLICY c  where a.MEMBERID=b.MEMBERID AND a.POLICYTYPE=c.POLICYID and UPPER(a.MEMBERID)=? ";
        try
        {
            dtTable = new DataTable();
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (dtTable != null) dtTable.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }

    public void MemberPremiumInsertUpdate(PolicyMemberPremiumBO objPremiumBO, int flag)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "POLICYPREMIUM_UPDATE";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vFLAG", flag);

            cmd.Parameters.AddWithValue("@vENTITYCODE", objPremiumBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@vPOLICYNO", objPremiumBO.POLICYNO);
            cmd.Parameters.AddWithValue("@vMEMBERID", objPremiumBO.MEMBERID);
            cmd.Parameters.AddWithValue("@vPREM_AMT", objPremiumBO.PREM_AMT);

            cmd.Parameters.AddWithValue("@vPREM_DATE", objPremiumBO.PREM_DATE);
            cmd.Parameters.AddWithValue("@vPAY_METHOD", objPremiumBO.PAY_METHOD);
            cmd.Parameters.AddWithValue("@vCHEQUENO", objPremiumBO.CHEQUENO);
            cmd.Parameters.AddWithValue("@vMICR", objPremiumBO.MICR);

            cmd.Parameters.AddWithValue("@vBANKCODE", objPremiumBO.BANKCODE);
            if (objPremiumBO.PREM_DUEDATE != null)
            {
                cmd.Parameters.AddWithValue("@vPREM_DUEDATE", objPremiumBO.PREM_DUEDATE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vPREM_DUEDATE", "");
            }
            if (objPremiumBO.CARDEXPIRY.Length > 3)
            {
                cmd.Parameters.AddWithValue("@VCARDEXPIRY", objPremiumBO.CARDEXPIRY);
            }
            else
            {
                //cmd.Parameters.AddWithValue("@VCARDEXPIRY", "");
                cmd.Parameters.AddWithValue("@VCARDEXPIRY", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vTraID", objPremiumBO.TRANSACTIONID);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

    }

    public void MemberPremiumDelete(string TransactionId)
    {
        OleDbCommand cmd = null;
        string strQry = "";

        try
        {
            strQry = "DELETE  FROM POLICYMEMBERPREMIUM WHERE TRANSACTIONID=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vTRANSACTIONID", TransactionId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

    }

    public DataTable GetPremiumDueDates(string memberid)
    {
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT convert(varchar(10),POLICY_SDATE,103) POLICY_SDATE,PREM_FREQUENCY,convert(varchar(10),POLICY_CLOSEDATE,103) POLICY_CLOSEDATE FROM PAYER_MEMBPOLICY WHERE MEMBERID=? ";
            dt = new DataTable();
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return dt;
    }

    public DataTable FillPremiumDetails(string memberid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable MembDt = null;
        try
        {
            string strSql = "SELECT m.TRANSACTIONID,m.ENTITYCODE,m.POLICYNO,m.MEMBERID,m.PREM_AMT,convert(VARCHAR(10),m.PREM_DATE,103) PREM_DATE,m.PAY_METHOD,m.CHEQUENO,m.MICR,m.BANKCODE,convert(VARCHAR(10),m.PREM_DUEDATE,103) PREM_DUEDATE,convert(VARCHAR(10),m.CARDEXPIRY,103) CARDEXPIRY,b.ENTITYNAME FROM  POLICYMEMBERPREMIUM m LEFT OUTER JOIN MASTERBANK b ON b.ENTITYCODE=m.BANKCODE  WHERE m.memberid=?";
            MembDt = new DataTable();
            cmd = new OleDbCommand(strSql, conn);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(MembDt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (MembDt != null) MembDt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return MembDt;
    }

    public string GetPolicyNo(string memberid)
    {
        string policyno = string.Empty;
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        try
        {
            string strSql = "SELECT POLICYNO FROM PAYER_MEMBPOLICY WHERE MEMBERID=?";
            dt = new DataTable();
            cmd = new OleDbCommand(strSql, conn);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                policyno = dr["POLICYNO"].ToString().Trim();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return policyno;
    }

    public DataTable GetMemberPremiumReceipt(string memberid, string transactionid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        string strSql = "SELECT ab.*,bc.LOGO FROM (SELECT a.ENTITYCODE,a.memberid,a.membername,c.POLICYNO,b.BANKCODE,d.POLICYNAME,convert(varchar(10),c.POLICY_SDATE,103) POLICY_SDATE,convert(varchar(10),c.POLICY_CLOSEDATE,103) POLICY_CLOSEDATE,c.POLICYPREMIUM,c.PREM_FREQUENCY,b.PREM_AMT,convert(varchar(10),b.PREM_DATE,103) PREM_DATE,b.PAY_METHOD,b.CHEQUENO,b.MICR,convert(varchar(10),b.PREM_DUEDATE,103) PREM_DUEDATE,m.entityname FROM PAYER_MEMBDEMOGRAPHIC a,POLICYMEMBERPREMIUM b LEFT OUTER JOIN MASTERBANK m ON m.ENTITYCODE=b.BANKCODE,PAYER_MEMBPOLICY c,PAYER_POLICY d WHERE c.POLICYTYPE=d.POLICYID AND a.MEMBERID=b.MEMBERID AND a.MEMBERID=c.MEMBERID AND a.MEMBERID=? AND  b.TRANSACTIONID=?) ab LEFT OUTER JOIN ENTITY_LOGO bc ON(ab.ENTITYCODE=bc.ENTITYCODE)";
        try
        {
            dt = new DataTable();
            cmd = new OleDbCommand(strSql, conn);
            cmd.Parameters.AddWithValue("@vmemberid", memberid);
            cmd.Parameters.AddWithValue("@vtransactionid", transactionid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable getFamilyTypeInfo(string policyno, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string strQry = "SELECT FAMILYTYPE,CARDTYPE,GROUPID,GROUPNAME,CARDNO,INSURANCE,TPA,POLNOMINEE,NOMINEERELATION,NPS_NO,GRADE from PAYER_MEMEBRPOLICY_INFO where UPPER(POLICYNO)=? AND UPPER(ENTITYCODE)=?";
        try
        {
            dt = new DataTable();
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vPolicyNo", policyno);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void MemberPolicyInfoUpdate(Payer_MemebrPolicy_Info objPolInfoBO, int flag)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        string sql = "UPDATE PAYER_MEMEBRPOLICY_INFO SET FAMILYTYPE=?,CARDTYPE=?,GROUPNAME=?,GROUPID=?,CARDNO=?,INSURANCE=?,TPA=?,POLNOMINEE=?,NOMINEERELATION=? where ENTITYCODE=? and POLICYNO=?";
        string sql2 = "UPDATE PAYER_MEMBPOLICY SET INSCOMPCODE=?,INSCOMPNAME=? WHERE  POLICYNO=? AND MEMBERID IN(SELECT a.MEMBERID FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND a.entitycode=? AND POLICYNO=?)";
        try
        {
            cmd = new OleDbCommand(sql, conn);
            cmd1 = new OleDbCommand(sql2, conn);

            cmd.Parameters.AddWithValue("vFAMILYTYPE", objPolInfoBO.FamilyType);
            cmd.Parameters.AddWithValue("vCARDTYPE", objPolInfoBO.CardType);
            cmd.Parameters.AddWithValue("vGROUPTYPE", objPolInfoBO.GroupName);
            cmd.Parameters.AddWithValue("vGROUPID", objPolInfoBO.GroupID);

            cmd.Parameters.AddWithValue("vCARDNO", objPolInfoBO.CardNo);
            cmd.Parameters.AddWithValue("vINSURANCE", objPolInfoBO.Insurance);
            cmd.Parameters.AddWithValue("vTPA", objPolInfoBO.TPA);
            cmd.Parameters.AddWithValue("vPOLNOMINEE", objPolInfoBO.PolNominee);

            cmd.Parameters.AddWithValue("vNOMINEERELATION", objPolInfoBO.NomineeRelation);
            //cmd.Parameters.AddWithValue("vNPS_NO", objPolInfoBO.NPS_NO);
            //cmd.Parameters.AddWithValue("vGrade", objPolInfoBO.GRADE);
            cmd.Parameters.AddWithValue("vENTITYCODE", objPolInfoBO.EntityCode);

            cmd.Parameters.AddWithValue("vpolicyno", objPolInfoBO.PolicyNo);

            cmd1.Parameters.AddWithValue("vINSCOMPCODE", objPolInfoBO.Insurance);
            cmd1.Parameters.AddWithValue("vINSCOMPNAME", objPolInfoBO.InsuranceName);
            cmd1.Parameters.AddWithValue("vPOLICYNO", objPolInfoBO.PolicyNo);
            cmd1.Parameters.AddWithValue("vENTITYCODE", objPolInfoBO.EntityCode);

            cmd1.Parameters.AddWithValue("vPOLICYNO1", objPolInfoBO.PolicyNo);

            conn.Open();
            cmd.ExecuteNonQuery();

            if (flag == 1)
            {
                cmd1.ExecuteNonQuery();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }


    }

    public DataTable GetInsuranceCompanyPolicy(string insCompCode)
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            EntityDT = new DataTable();
            string query = "SELECT POLICYID,POLICYNAME,PAYER_ZONE,INSCOMP_CODE,SUM_ASSURED,convert(varchar(10),POLICY_SDATE,103) POLICY_SDATE,convert(varchar(10),POLICY_EDATE,103) POLICY_EDATE  FROM PAYER_POLICY  WHERE INSCOMP_CODE=? ORDER BY POLICYNAME";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@vINSCompCode", insCompCode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (EntityDT != null) EntityDT.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable GeneratePolicyMIS(string entitycode, string entitytype, string Age1, string Age2, string Gender, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string TpaCode, string InsCode, string AgentCode)
    {
        DataTable globalDataTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string condition = "";
            string condition1 = "";
            string commonquery = "";
            int totalcnt = 15;

            if (BranchZone.Length > 0)
            {
                condition += " AND BRANCHZONE=?";
            }
            if (BranchCode.Length > 0)
            {
                condition += " AND BRANCHCODE=?";
            }
            if (PolicyType.Length > 0)
            {
                condition += " AND POLICYTYPE=?";
            }
            if (Corporate.Length > 0)
            {
                condition += " AND CORPORATE=?";
            }
            if (MembType.Length > 0)
            {
                condition += " AND MEMBTYPE=?";
            }
            if (status.Length > 0)
            {
                condition += " AND a.STATUS=?";
            }
            if (Village.Length > 0)
            {
                condition += " AND MEMB_VILLAGE=?";
            }
            if (District.Length > 0)
            {
                condition += " AND MEMB_DISTRICT=?";
            }
            if (Gender.Length > 0)
            {
                condition += " AND GENDER =? ";
            }
            if (entitycode.Length > 0)
            {
                condition += " AND a.ENTITYCODE =? ";
            }
            if (InsCode.Length > 0)
            {
                condition += " AND INSCOMPCODE =? ";
            }
            if (AgentCode.Length > 0)
            {
                condition += " AND AGENTCODE=?";
            }

            if (Age1.Length > 0 && Age2.Length > 0)
            {
                condition1 += " AND (CASE WHEN CHARINDEX('Years',age)='4' THEN REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='3' THEN '0' + REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='0' THEN '0' END END END) between ''+?+'' and ''+?+'' ";
            }
            if (FamilyType.Length > 0)
            {
                condition1 += " AND b.familytype=? ";
            }
            if (CardType.Length > 0)
            {
                condition1 += " AND b.cardtype=? ";
            }
            if (GroupID.Length > 0)
            {
                condition1 += " AND b.GROUPID=?";
            }


            switch (entitytype)
            {
                case "T":
                    commonquery = "SELECT policytype,Branchzone,(active+inactive)COUNT,active,inactive,policypremium,ISNULL(claimamount,'0')claimamt FROM(SELECT policytype,Branchzone, SUM(cast(Active as int))active,SUM(cast(Inactive as int))inactive,SUM(policypremium)policypremium,SUM(cast(claimamount as int))claimamount FROM(SELECT policytype,Branchzone,MEMBERID,MAX(POLICYNO)POLICYNO,MAX(entitycode)entitycode,ISNULL(SUM(POLICYPREMIUM),'0')POLICYPREMIUM,SUM(cast(Active as int))Active,SUM(cast(Inactive as int))Inactive FROM(SELECT a.*,b.familytype,b.cardtype,b.groupid,b.groupname FROM(SELECT policyname policytype,Branchzone,a.MEMBERID,POLICYNO,a.entitycode,(case a.status when 'Active' then POLICYPREMIUM else '0' end) POLICYPREMIUM,(case a.status when 'Active' then '1' else '0' end)Active,(case a.status when 'Inactive' then '1' else '0' end)Inactive, GENDER,AGE,(CASE WHEN CHARINDEX('Years',age)='4' THEN REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='3' THEN '0' + REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='0' THEN '0' END END END) agegroup FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b,PAYER_POLICY c WHERE a.MEMBERID=b.MEMBERID AND b.POLICYTYPE=c.POLICYID AND a.ENTITYCODE=? " + condition + ")a LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO b ON( a.entitycode=b.entitycode AND a.POLICYNO=b.POLICYNO )WHERE a.MEMBERID IS NOT NULL " + condition1 + ")pm GROUP BY policytype,Branchzone,MEMBERID )xy LEFT OUTER JOIN(SELECT PR_TPAID,ISNULL(SUM(cast(claimamount as int)),'0')claimamount,MAX(tpacode) tpacode FROM (SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE WHERE pr_tpacode=? GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno GROUP BY PR_TPAID) c GROUP BY PR_TPAID) mn ON (xy.entitycode=mn.tpacode AND xy.MEMBERID=mn.PR_TPAID)GROUP BY policytype,Branchzone) x ORDER BY policytype ASC ";
                    break;
                case "I":
                    commonquery = "SELECT policytype,Branchzone,(active+inactive)COUNT,active,inactive,policypremium,ISNULL(claimamount,'0')claimamt FROM (SELECT policytype,Branchzone,SUM(cast(Active as int)) active,SUM(cast(Inactive as int)) inactive,SUM(policypremium)policypremium,SUM(cast(claimamount as int))claimamount FROM (SELECT policytype,Branchzone,MEMBERID,MAX(POLICYNO)POLICYNO,MAX(entitycode)entitycode,ISNULL(SUM(POLICYPREMIUM),'0')POLICYPREMIUM,SUM(cast(Active as int))Active,SUM(cast(Inactive as int))Inactive FROM(SELECT a.*,b.familytype,b.cardtype,b.groupid,b.groupname FROM(SELECT policyname policytype,Branchzone,a.MEMBERID,POLICYNO,a.entitycode,INSCOMPCODE,(case a.status when 'Active' then POLICYPREMIUM else '0' end)POLICYPREMIUM,(case a.status when 'Active' then '1' else '0' end)Active,(case a.status when 'Inactive' then '1' else '0' end)Inactive,GENDER,AGE,(CASE WHEN CHARINDEX('Years',age)='4' THEN REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='3' THEN '0' + REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='0' THEN '0' END END END) agegroup FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b,PAYER_POLICY c WHERE a.MEMBERID=b.MEMBERID  AND b.POLICYTYPE=c.POLICYID   AND INSCOMPCODE=? " + condition + ")a LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO b ON( a.entitycode=b.entitycode AND a.POLICYNO=b.POLICYNO ) WHERE a.MEMBERID IS NOT NULL " + condition1 + ")pm GROUP BY policytype,Branchzone,MEMBERID )xy LEFT OUTER JOIN(SELECT PR_TPAID,ISNULL(SUM(cast(claimamount as int)),'0')claimamount,MAX(tpacode) tpacode FROM (SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno GROUP BY PR_TPAID)C GROUP BY PR_TPAID) mn ON (xy.entitycode=mn.tpacode AND xy.MEMBERID=mn.PR_TPAID)GROUP BY policytype,Branchzone)X ORDER BY policytype ASC";

                    break;
            }

            globalDataTable = new DataTable();
            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE", PolicyType);
            }
            if (Corporate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vCORPORATE", Corporate);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE", MembType);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS", status);
            }
            if (Village.Length > 0)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", Village);
            }
            if (District.Length > 0)
            {
                cmd.Parameters.AddWithValue("@DISTRICT", District);
            }
            if (Gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vGENDER", Gender);
            }

            if (entitycode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            }
            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode", InsCode);
            }
            if (AgentCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vAGENTCODE", AgentCode);
            }

            if (Age1.Length > 0 && Age2.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vage1", Age1);
                cmd.Parameters.AddWithValue("@vage2", Age2);
            }
            if (FamilyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", FamilyType);
            }
            if (CardType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@CARDTYPE", CardType);
            }
            if (GroupID.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vGROUPID", GroupID);
            }
            cmd.Parameters.AddWithValue("@entitycode1", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(globalDataTable);

        }
        catch (Exception ex)
        {
            throw ex;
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

    public DataTable GeneratePolicyFamilyMIS(string entitycode, string entitytype, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string MembType, string Village, string District, string TpaCode, string InsCode, string AgentCode, string FromDate, string ToDate)
    {
        DataTable globalDataTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string condition = "";
            string condition1 = "";
            string commonquery = "";
            string dateQuery = "";
            //int totalcnt = 15;

            if (BranchZone.Length > 0)
            {
                condition += " AND BRANCHZONE=?";
            }
            if (BranchCode.Length > 0)
            {
                condition += " AND BRANCHCODE=?";
            }
            if (PolicyType.Length > 0)
            {
                condition += " AND POLICYTYPE=?";
            }

            if (MembType.Length > 0)
            {
                condition += " AND MEMBTYPE=?";
            }

            if (Village.Length > 0)
            {
                condition += " AND MEMB_VILLAGE=?";
            }
            if (District.Length > 0)
            {
                condition += " AND MEMB_DISTRICT=?";
            }
            if (entitycode.Length > 0)
            {
                condition += " AND a.ENTITYCODE =? ";
            }
            if (InsCode.Length > 0)
            {
                condition += " AND INSCOMPCODE =? ";
            }
            if (AgentCode.Length > 0)
            {
                condition += " AND AGENTCODE=?";
            }

            if (FamilyType.Length > 0)
            {
                condition1 += " AND y.familytype=? ";
            }
            if (CardType.Length > 0)
            {
                condition1 += " AND y.cardtype=? ";
            }
            if (GroupID.Length > 0)
            {
                condition1 += " AND y.GROUPID=?";
            }
            if ((FromDate.ToString().Length == 10) && (ToDate.ToString().Length == 10) && (FromDate.ToString().Contains("/")) && (ToDate.ToString().Contains("/")))
            {
                dateQuery = @" and b.POLICY_SDATE between convert(date,?,103) and  convert(date,?,103)";
            }

            switch (entitytype)
            {
                case "T":
                    commonquery = "SELECT POLICYNO,MAX(POLICYTYPE) POLICYTYPE,MAX(MEMBTYPE) MEMBTYPE,MAX(BRANCHZONE) BRANCHZONE,MAX(BRANCHNAME) BRANCHNAME,MAX(AGENT) AGENTNAME,SUM(ISNULL(POLICYPREMIUM,0)) POLICYPREMIUM,SUM(ISNULL(claimamount,0)) claimamount,MAX(POLICY_SDATE) POLICY_SDATE,MAX(POLICY_CLOSEDATE) POLICY_CLOSEDATE,MAX(NEXTPREMDATE) NEXTPREMDATE,MAX(MEMB_DISTRICT) MEMB_DISTRICT,MAX(MEMB_VILLAGE) MEMB_VILLAGE ,MAX(familytype) familytype, MAX(POLNOMINEE) POLNOMINEE,MAX(NOMINEERELATION) NOMINEERELATION, MAX(cardtype) cardtype,MAX(groupid) groupid,MAX(groupname) groupname FROM (SELECT ab.*,bc.claimamount FROM (SELECT x.*,y.familytype,y.POLNOMINEE,y.NOMINEERELATION,y.cardtype,y.groupid,y.groupname FROM (SELECT a.MEMBERID,b.POLICYNO,c.policyname POLICYTYPE,b.MEMBTYPE,a.MEMB_MOB,a.AGENTNAME AGENT,a.BRANCHZONE,a.BRANCHNAME,a.AGENTNAME,b.POLICYPREMIUM,a.STATUS,a.entitycode,convert(varchar,b.POLICY_SDATE,103) POLICY_SDATE,convert(varchar,b.POLICY_CLOSEDATE,103) POLICY_CLOSEDATE,b.POLICY_CLOSEDATE dateorder1,(case b.PREM_FREQUENCY when 'Monthly' then Convert(varchar,dateadd(day,30, Convert(datetime,FIRST_PREMDATE,103)),103) when 'Quarterly' then Convert(varchar,dateadd(day ,90 ,Convert(datetime,FIRST_PREMDATE,103)),103) when'Half Yearly' then Convert(varchar,dateadd(day ,180,Convert(datetime,FIRST_PREMDATE,103)),103) when 'Yearly' then Convert(varchar,dateadd(day,365,Convert(datetime,FIRST_PREMDATE,103)),103) else '' end)NEXTPREMDATE,MEMB_DISTRICT,MEMB_VILLAGE FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b,PAYER_POLICY c WHERE a.MEMBERID=b.MEMBERID AND b.POLICYTYPE=c.POLICYID AND a.ENTITYCODE=? " + condition + " " + dateQuery + ")x LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO y ON( x.entitycode=y.entitycode AND x.POLICYNO=y.POLICYNO ) WHERE x.memberid IS NOT NULL " + condition1 + ")ab LEFT OUTER JOIN( SELECT PR_TPAID,SUM(cast(claimamount as int))claimamount,MAX(tpacode) tpacode FROM( SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE WHERE pr_tpacode=? GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno GROUP BY PR_TPAID)r2 GROUP BY PR_TPAID) bc ON(ab.entitycode=bc.tpacode AND ab.MEMBERID=bc.PR_TPAID) )r3 GROUP BY policyno ";
                    break;
                case "I":
                    commonquery = "SELECT POLICYNO,MAX(POLICYTYPE) POLICYTYPE,MAX(MEMBTYPE) MEMBTYPE,MAX(BRANCHZONE) BRANCHZONE,MAX(BRANCHNAME) BRANCHNAME,MAX(AGENT) AGENTNAME,SUM(ISNULL(POLICYPREMIUM,0)) POLICYPREMIUM,SUM(ISNULL(claimamount,0)) claimamount,MAX(POLICY_SDATE) POLICY_SDATE,MAX(POLICY_CLOSEDATE) POLICY_CLOSEDATE,MAX(NEXTPREMDATE) NEXTPREMDATE,MAX(MEMB_DISTRICT) MEMB_DISTRICT,MAX(MEMB_VILLAGE) MEMB_VILLAGE ,MAX(familytype) familytype,MAX(POLNOMINEE) POLNOMINEE,MAX(NOMINEERELATION) NOMINEERELATION,MAX(cardtype) cardtype,MAX(groupid) groupid,MAX(groupname) groupname FROM (SELECT ab.*,bc.claimamount FROM (SELECT x.*,y.familytype,y.POLNOMINEE, y.NOMINEERELATION,y.cardtype,y.groupid,y.groupname FROM (SELECT a.MEMBERID,b.POLICYNO,c.policyname POLICYTYPE,b.MEMBTYPE,a.MEMB_MOB,a.AGENTNAME AGENT,a.BRANCHZONE,a.BRANCHNAME,a.AGENTNAME,b.POLICYPREMIUM,a.STATUS,a.entitycode,convert(varchar,b.POLICY_SDATE,103) POLICY_SDATE,convert(varchar,b.POLICY_CLOSEDATE,103) POLICY_CLOSEDATE,b.POLICY_CLOSEDATE dateorder1,(case b.PREM_FREQUENCY when 'Monthly' then Convert(varchar,dateadd(day,30, Convert(datetime,FIRST_PREMDATE,103)),103) when 'Quarterly' then Convert(varchar,dateadd(day ,90 ,Convert(datetime,FIRST_PREMDATE,103)),103) when'Half Yearly' then Convert(varchar,dateadd(day ,180,Convert(datetime,FIRST_PREMDATE,103)),103) when 'Yearly' then Convert(varchar,dateadd(day,365,Convert(datetime,FIRST_PREMDATE,103)),103) else '' end)NEXTPREMDATE,MEMB_DISTRICT,MEMB_VILLAGE FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b,PAYER_POLICY c WHERE a.MEMBERID=b.MEMBERID AND b.POLICYTYPE=c.POLICYID AND INSCOMPCODE=? " + condition + " " + dateQuery + " )x LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO y ON( x.entitycode=y.entitycode AND x.POLICYNO=y.POLICYNO ) WHERE x.memberid IS NOT NULL " + condition1 + " )ab LEFT OUTER JOIN(SELECT PR_TPAID,SUM(cast(claimamount as int))claimamount,MAX(tpacode) tpacode FROM( SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE WHERE pr_tpacode=? GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno GROUP BY PR_TPAID)r2 GROUP BY PR_TPAID) bc ON(ab.entitycode=bc.tpacode AND ab.MEMBERID=bc.PR_TPAID) )r3 GROUP BY policyno ";
                    break;
            }


            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE", PolicyType);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE", MembType);
            }

            if (Village.Length > 0)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", Village);
            }
            if (District.Length > 0)
            {
                cmd.Parameters.AddWithValue("@DISTRICT", District);
            }
            if (entitycode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ventitycode1", entitycode);
            }
            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode", InsCode);
            }
            if (AgentCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vAGENTCODE", AgentCode);
            }
            if ((FromDate.ToString().Length >= 10) && (ToDate.ToString().Length >= 10))
            {
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
            }
            if (FamilyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", FamilyType);
            }
            if (CardType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@CARDTYPE", CardType);
            }
            if (GroupID.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vGROUPID", GroupID);
            }
            cmd.Parameters.AddWithValue("@ventitycode2", entitycode);
            globalDataTable = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(globalDataTable);

        }
        catch (Exception ex)
        {
            throw ex;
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

    public DataTable FillGroupMemberPolicyData(string memberid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            string query = "SELECT A.APPNO,CONVERT(VARCHAR(10),A.APPDATE,103) APPDATE,A.POLICYNO,A.POLICYPREMIUM,A.POLICYTYPE,A.POLSUM_ASSURED,A.MEMBTYPE,A.CORPORATE,CONVERT(VARCHAR(10),A.POLICY_SDATE,103) POLICY_SDATE,CONVERT(VARCHAR(10),A.POLICY_CLOSEDATE,103) POLICY_CLOSEDATE,CONVERT(VARCHAR(10),A.FIRST_PREMDATE,103) FIRST_PREMDATE,A.PREM_FREQUENCY,A.POLICY_REMARKS,A.INSCOMPCODE,A.EMP_NO,B.BRANCHCODE,B.AGENTCODE,B.AGENT_MOB, B.DEPENDANTS_NO,B.MEMB_PHOTO FROM PAYER_MEMBPOLICY A,PAYER_MEMBDEMOGRAPHIC B WHERE A.MEMBERID=B.MEMBERID AND A.MEMBERID=? ";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    public DataTable FillPolicyProduct(String entitycode, String InsCompCode, string condQuery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter polda = null;
        DataTable poldt = null;
        try
        {
            string strQry = "SELECT POLICYID,POLICYNAME FROM PAYER_POLICY  WHERE entitycode=? and status=? " + condQuery + " ORDER BY POLICYNAME";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vstatus", "Active");
            cmd.Parameters.AddWithValue("@vINSCOMP_CODE", InsCompCode);
            polda = new OleDbDataAdapter(cmd);
            poldt = new DataTable();
            polda.Fill(poldt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (polda != null) polda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return poldt;
    }


    public bool IsMainMemberAvail(string policyno, string entitycode)
    {
        OleDbDataReader dr = null;
        OleDbCommand cmd = null;
        bool result = false;
        int count = 0;

        try
        {
            string sql = " SELECT COUNT(A.MEMBERID) COUNT FROM PAYER_MEMBPOLICY A,PAYER_MEMBDEMOGRAPHIC B WHERE A.MEMBERID=B.MEMBERID AND RELATION_EMP='Self/Employee' AND UPPER(A.POLICYNO)=UPPER(?) AND B.ENTITYCODE=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPOLICYNO", policyno);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            conn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                count = Convert.ToInt16(dr["COUNT"]);
            }
            dr.Close();
            conn.Close();
            if (count != 0)
                result = true;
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
            if (dr != null) dr.Close();
        }
        return result;
    }

    public DataTable fillpolicyenddate(string entitycode, string policy_no)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string selectqry = "SELECT CONVERT(varchar(10),POLICY_SDATE,103) POLICY_SDATE,CONVERT(varchar(10),POLICY_EDATE,103) POLICY_EDATE FROM PAYER_POLICY  WHERE entitycode=? and status='Active'  and policyid=? ";
            cmd = new OleDbCommand(selectqry, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("vpolicyid", policy_no);

            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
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

    public DataTable mainmemberpolicydate(string entitycode, string policyno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string selectqry = @" SELECT CONVERT(varchar(10),POLICY_SDATE,103) POLICY_SDATE1,CONVERT(varchar(10),POLICY_CLOSEDATE,103) POLICY_CLOSEDATE1 
                            FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID  AND a.ENTITYCODE=? AND UPPER(POLICYNO)=UPPER(?) and RELATION_EMP='Self/Employee' ";
            cmd = new OleDbCommand(selectqry, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("vpolicyid", policyno);

            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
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

    public DataTable FillPremiumOnlineAccesss(string memberid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string qry = @"SELECT m.TRANSACTIONID,m.ENTITYCODE,m.POLICYNO,m.MEMBERID,m.PREM_AMT,CONVERT(VARCHAR(10), m.PREM_DATE,103) PREM_DATE,m.PAY_METHOD,m.CHEQUENO,m.MICR,m.BANKCODE,
                         CONVERT(VARCHAR(10),m.PREM_DUEDATE,103)  PREM_DUEDATE,CONVERT(VARCHAR(10),m.CARDEXPIRY,103) CARDEXPIRY,b.ENTITYNAME 
                         FROM  POLICYMEMBERPREMIUM m LEFT OUTER JOIN MASTERBANK b ON b.ENTITYCODE=m.BANKCODE  WHERE m.memberid=?";
            cmd = new OleDbCommand(qry, conn);
            cmd.Parameters.AddWithValue("vmemberid", memberid);

            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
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

    public DataTable GetProdutDetails(string ENTITYCODE)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT POLICYID,POLICYNAME FROM PAYER_POLICY WHERE ENTITYCODE=? order by POLICYNAME";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", ENTITYCODE);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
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

    public string GetMemberPolicyProductId(string policyid, string MemberId, string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataReader odr = null;
        string retPolicyId = "";
        try
        {
            string strQry = "";
            
            if (policyid.Trim().Length > 3)
            {
                strQry = @"Select PM.POLICYNO,P.POLICYID,P.POLICYNAME From PAYER_MEMEBRPOLICY_INFO PM Inner Join PAYER_MEMBPOLICY PMP On (PM.POLICYPRODUCT = PMP.POLICYTYPE)
                            Inner Join PAYER_POLICY P On PM.POLICYPRODUCT = P.POLICYID Where PM.POLICYNO =@policyid And PM.ENTITYCODE=@entitycode";
            }
            else
            {
                strQry = @"Select MEMBERID,POLICYTYPE POLICYID,POLICYNO From PAYER_MEMBPOLICY PM Left Outer Join PAYER_POLICY P On PM.POLICYTYPE=P.POLICYID Where MEMBERID=@MemberId And P.ENTITYCODE=@entitycode";
            }
            cmd = new SqlCommand(strQry, conn1);
            if (policyid.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@policyid", policyid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@MemberId", MemberId);
            }
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            conn1.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                retPolicyId = odr["POLICYID"].ToString();
            }

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return retPolicyId;
    }


    public DataTable GetHealthSchemeInfo(string ENTITYCODE, string SCHEMEID)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string sql = "Select * From PAYER_HEALTHSCHEME Where GETDATE() between FROMDATE AND TODATE And ENTITYCODE=? And SCHEMEID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", ENTITYCODE);
            cmd.Parameters.AddWithValue("@SCHEMEID", SCHEMEID);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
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

    public DataTable GetPayerHealthScheme(string entitycode, string schemeId)
    {
        OleDbCommand cmd = null;
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT *,CONVERT(VARCHAR(10), CONVERT(DATE,FROMDATE,105) ,105) + ' - ' + CONVERT(VARCHAR(10), CONVERT(DATE,TODATE,105) ,105) POLICYPERIOD FROM PAYER_HEALTHSCHEME WHERE  entitycode=? And SCHEMEID=?";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@SCHEMEID", schemeId);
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
    #endregion
}
