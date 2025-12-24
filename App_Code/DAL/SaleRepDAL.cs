using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Data.OleDb;
using System.Globalization;

/// <summary>
/// Summary description for SaleRepDAL
/// </summary>
public class SaleRepDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    #region PRIVATE FIELDS
    #endregion

    #region CONSTRUCTOR
    public SaleRepDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS

    public void InsertAgentLoginDetailDal(logindetails LoginBo, string creatorid, string entitycode, string entitytype, string creatorrole)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "USERMANAGEMENT.CREATE_LOGIN";
            cmd.Parameters.AddWithValue("@USERID_VAR", LoginBo.USERID);
            cmd.Parameters.AddWithValue("@USERNAME_VAR", LoginBo.USERNAME);
            cmd.Parameters.AddWithValue("@PASSWORD_VAR", LoginBo.PASSWORD);
            cmd.Parameters.AddWithValue("@CREATORID_VAR", creatorid);
            cmd.Parameters.AddWithValue("@CREATORROLE_VAR", creatorrole);
            if (LoginBo.EMAIL.Length < 3)
            {
                string Email1 = "nithya.k@remedinet.com";
                cmd.Parameters.AddWithValue("@EMAIL_VAR", Email1);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EMAIL_VAR", LoginBo.EMAIL);
            }
            cmd.Parameters.AddWithValue("@SECURITYQUESTION_VAR", "Whats your favorite color ?");
            cmd.Parameters.AddWithValue("@SECURITYANSWER_VAR", "Blue");
            cmd.Parameters.AddWithValue("@USERROLE_VAR", LoginBo.USERROLE);
            cmd.Parameters.AddWithValue("@ENTITYCODE_VAR", entitycode);
            cmd.Parameters.AddWithValue("@ENTITYTYPE_VAR", entitytype);

            cmd.Parameters.AddWithValue("@LASTNAME_VAR", "");
            cmd.Parameters.AddWithValue("@DOB_VAR", "");
            cmd.Parameters.AddWithValue("@ADDRESS_VAR", "");
            cmd.Parameters.AddWithValue("@CITY_VAR", "");
            cmd.Parameters.AddWithValue("@STATE_VAR", "");
            cmd.Parameters.AddWithValue("@PINCODE_VAR", "");
            cmd.Parameters.AddWithValue("@COUNTRY_VAR", "");
            cmd.Parameters.AddWithValue("@PHONE_VAR", "");
            cmd.Parameters.AddWithValue("@MOBILE_VAR", "");

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
            cmd.Dispose();
        }
    }
    public void AgentActiveDal(string userid, string Astatus, char status)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        try
        {
            string sql = "UPDATE LOGINDETAILS SET ACTIVE=? WHERE userid=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vSTATUS", status);
            cmd.Parameters.AddWithValue("vUSERID", userid);
            string sql1 = " UPDATE PAYER_AGENT SET STATUS=? WHERE AGENTID=? ";
            cmd1 = new OleDbCommand(sql1, conn);
            cmd1.Parameters.AddWithValue("vAGENTSTATUS", Astatus);
            cmd1.Parameters.AddWithValue("vAgentID", userid);
            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            conn.Close();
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
            cmd.Dispose();
            cmd1.Dispose();
        }

    }
    public void SalesActiveDal(string userid, string Astatus, char status)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        try
        {
            string sql = "UPDATE LOGINDETAILS SET ACTIVE=? WHERE userid=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vSTATUS", status);
            cmd.Parameters.AddWithValue("vUSERID", userid);
            string sql1 = " UPDATE SALESREP_MASTER SET STATUS=? WHERE SALEREPID=? ";
            cmd1 = new OleDbCommand(sql1, conn);
            cmd1.Parameters.AddWithValue("vSALESSTATUS", Astatus);
            cmd1.Parameters.AddWithValue("vSALESREPID", userid);
            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            conn.Close();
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
            cmd.Dispose();
            cmd1.Dispose();
        }

    }
    public DataTable FillSaleRepDetailDal(string searchstr, string userid)
    {
        OleDbDataAdapter adpt = null;
        DataTable Saledt = null;
        OleDbCommand cmd = null;
        string type = "string";
        string condquery = "";
        try
        {
            if (searchstr.Length > 2)
            {
                long mob;
                //DateTime outdate;
                CultureInfo cul = new CultureInfo("ru-RU");

                 if (Int64.TryParse(searchstr, out mob))
                {
                    condquery += " AND ( a.SALESREP_MOB  LIKE '%'||?||'%' OR a.SALESREPIDNO LIKE '%'||?||'%')";
                    type = "number";
                }
                else
                {
                    condquery += " AND (UPPER(a.SALESREP_NAME) LIKE  '%'||?||'%' OR UPPER(b.BRANCHNAME) LIKE  '%'||?||'%' OR UPPER(a.BRANCH_ZONE)  LIKE '%'||?||'%' OR  a.SALEREPID LIKE '%'||?||'%' OR  UPPER(a.SALESREPIDNO) LIKE '%'||?||'%')";
                }
            }
            string sql = "SELECT A.SALESREP_NAME,A.SALEREPID,A.BRANCH_ZONE,B.BRANCHNAME,A.SALESREP_MOB,A.PHONE,A.SALECITY,A.EMAIL,A.SALESREP_MGR,(CASE WHEN A.MGR_MOB =0 THEN NULL  ELSE A.MGR_MOB END)MGR_MOB,A.STATUS,C.USERID userexist,C.ACTIVE ISUSERACTIVE,A.SALESREPIDNO FROM SALESREP_MASTER A LEFT OUTER JOIN LOGINDETAILS C ON A.SALEREPID=C.USERID LEFT OUTER JOIN PAYER_BRANCH B ON A.BRANCH_CODE=B.BRANCHCODE WHERE A.CREATEBY=?" + condquery + " order by SALESREP_NAME asc";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", userid);
            if (searchstr.Length > 2)
            {
                if (type.Equals("number"))
                {
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                }
                else
                {
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                }
            }
            adpt = new OleDbDataAdapter(cmd);
            Saledt = new DataTable();
            adpt.Fill(Saledt);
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
            cmd.Dispose();
            adpt.Dispose();
        }
        return Saledt;
    }
    public void InsertSalesRepType(string entitycode, string SalesRepType,string userid)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "INSERT INTO SALEREPTYPEMASTER(ENTITYCODE,SALEREPTYPE,SALEREPTYPEID,UPDATEDBY,UPDATETIME) VALUES(?,?,SEQ_PAYERAGENT.NEXTVAL,?,SYSDATE)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            cmd.Parameters.AddWithValue("@vSALEREPTYPE", SalesRepType);
            cmd.Parameters.AddWithValue("@UPDATEDBY", userid);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
    public void DeleteSalesRepType(string SRTypeid, string userid)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("DELETE FROM SALEREPTYPEMASTER WHERE SALEREPTYPEID=? and UPDATEDBY=?", conn);
            cmd.Parameters.AddWithValue("@vSALEREPTYPEID", SRTypeid);
            cmd.Parameters.AddWithValue("@vUserid", userid);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
    public string Insert_Update_SalesRepDetails(SalesRepBO vSR, string VFlag, string vSALEREPID, string UserId)
    {
        string vSalesRepCode = string.Empty;
        OleDbCommand Cmd = null;
        CultureInfo culture = new CultureInfo("ru-RU");
        try
        {            
            Cmd = new OleDbCommand("SALESREPMANAGE", conn);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@vflag", VFlag);
            Cmd.Parameters.AddWithValue("@vSALEREPID", vSALEREPID);
            Cmd.Parameters.AddWithValue("@vSALESREP_NAME", vSR._SALESREP_NAME);
            Cmd.Parameters.AddWithValue("@vSALESREP_MOB", vSR._SALESREP_MOB);
            Cmd.Parameters.AddWithValue("@vBRANCH_ZONE", vSR._BRANCH_ZONE);
            Cmd.Parameters.AddWithValue("@vBRANCH_CODE", vSR._BRANCH_CODE);
            Cmd.Parameters.AddWithValue("@vSALESREP_MGR", vSR._SALESREP_MGR);
            Cmd.Parameters.AddWithValue("@vMGR_MOB", vSR._MGR_MOB);
            Cmd.Parameters.AddWithValue("@vGENDER", vSR._GENDER);
            Cmd.Parameters.AddWithValue("@vIDCARD_TYPE", vSR._IDCARD_TYPE);
            Cmd.Parameters.AddWithValue("@vIDCARD_NO", vSR._IDCARD_NO.Trim());
            Cmd.Parameters.AddWithValue("@vMARITALSTATAUS", vSR._MARITALSTATAUS);
            Cmd.Parameters.AddWithValue("@vFATHER", vSR._FATHER.Trim());
            Cmd.Parameters.AddWithValue("@vMOTHER", vSR._MOTHER.Trim());
            Cmd.Parameters.AddWithValue("@vHUSBAND", vSR._HUSBAND.Trim());
            Cmd.Parameters.AddWithValue("@vSALESADDRESS", vSR._SALESADDRESS);
            Cmd.Parameters.AddWithValue("@vSALECITY", vSR._SALECITY.Trim());
            Cmd.Parameters.AddWithValue("@vPINCODE", vSR._PINCODE);
            Cmd.Parameters.AddWithValue("@vSTATE", vSR._STATE.Trim());
            Cmd.Parameters.AddWithValue("@vCOUNTRY", vSR._COUNTRY.Trim());
            Cmd.Parameters.AddWithValue("@vPHONE", vSR._PHONE.Trim());
            Cmd.Parameters.AddWithValue("@vFAX", vSR._FAX.Trim());
            Cmd.Parameters.AddWithValue("@vEMAIL", vSR._EMAIL.Trim());
            Cmd.Parameters.AddWithValue("@vALT_EMAIL", vSR._ALT_EMAIL.Trim());
            Cmd.Parameters.AddWithValue("@vSTARTDATE", vSR._STARTDATE.Trim());
            Cmd.Parameters.AddWithValue("@vCLOSEDATE", vSR._CLOSEDATE.Trim());
            Cmd.Parameters.AddWithValue("@vSALES_BANK", vSR._SALES_BANK.Trim());
            Cmd.Parameters.AddWithValue("@vBANK_MICR", vSR._BANK_MICR.Trim());
            Cmd.Parameters.AddWithValue("@vSALE_ACCNO", vSR._SALE_ACCNO.Trim());
            Cmd.Parameters.AddWithValue("@vBANK_CITY", vSR._BANK_CITY.Trim());
            Cmd.Parameters.AddWithValue("@vREMARKS", vSR._REMARKS.Trim());
            Cmd.Parameters.AddWithValue("@vSTATUS", vSR._STATUS);
            Cmd.Parameters.AddWithValue("@vCREATEBY", UserId);
            Cmd.Parameters.AddWithValue("@vENTITYCODE", vSR._ENTITYCODE);
            Cmd.Parameters.AddWithValue("@vSALESREPTYPEID", vSR._SALESREPTYPEID);
            Cmd.Parameters.AddWithValue("@vSALESREPIDNO", vSR._SALESREPIDNO);
          
            OleDbParameter SRcode = null;
            SRcode = new OleDbParameter("@vSalesRep_Code", OleDbType.VarChar);
            SRcode.Direction = ParameterDirection.InputOutput;
            SRcode.Size = 30;
            Cmd.Parameters.Add(SRcode);
            conn.Open();
            Cmd.ExecuteNonQuery();
            conn.Close();
            vSalesRepCode = SRcode.Value.ToString();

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
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
        }
        return vSalesRepCode;
    }
    public DataTable LoadSalesRepDetails(string SaleRepId)
    {
        DataTable agentdt = new DataTable();
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT vPA.*,AT.SALEREPTYPE,TO_CHAR(STARTDATE,'DD/MM/YYYY') STARTDATE1,TO_CHAR(CLOSEDATE,'DD/MM/YYYY') CLOSEDATE1 FROM SALESREP_MASTER vPA LEFT OUTER JOIN SALEREPTYPEMASTER AT ON vPA.SALESREPTYPEID = AT.SALEREPTYPEID  WHERE SALEREPID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vSALEREPID", SaleRepId);
            OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(agentdt);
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
        return agentdt;
    }
    public void Update_SalesRepDisableDetails(string status, SalesRepBO vSR, string SaleRepId)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "UPDATE SALESREP_MASTER SET STATUS=?,EN_DIS_REM=?,EN_DIS_DATE=SYSDATE,EN_DIS_BY=? WHERE SALEREPID=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vSTATUS", status);
            cmd.Parameters.AddWithValue("@vEN_DIS_REM", vSR._EN_DIS_REM);
            cmd.Parameters.AddWithValue("@vEN_DIS_BY", vSR._EN_DIS_BY);
            cmd.Parameters.AddWithValue("@vSALEREPID", SaleRepId);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
    public void UploadPhoto(string Photo_URL, string SALEREPID)
    {
        OleDbCommand CmdProfile = null;
        try
        {
            string UpdateLoginProfile = "UPDATE SALESREP_MASTER SET SALESREP_PHOTO=? WHERE SALEREPID=?";
            CmdProfile = new OleDbCommand(UpdateLoginProfile, conn);
            CmdProfile.Parameters.AddWithValue("@IMAGE_VAR", Photo_URL);
            CmdProfile.Parameters.AddWithValue("@vSALEREPID", SALEREPID);
            conn.Open();
            CmdProfile.ExecuteNonQuery();
            conn.Close();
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
            if (CmdProfile != null) CmdProfile.Dispose();
        }
    
     }
    #endregion
}
     

