using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;


/// <summary>
/// Summary description for CampDoctorDAL
/// </summary>
public class CampDoctorDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLconn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
	public CampDoctorDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable GetSubSpeciality(string specialityid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            string strQry = "select sub_specialityid,sub_specialityname from MEDICAL_SUB_SPECIALITY where specialityid=? AND sub_specialityid<>0 order by sub_specialityname asc";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vspecialityid", specialityid);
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public string[] SaveCampDoctor(CampDoctorBO objCampDoctorBO, string fielddocid, string encriptpassword, string creatorid, string creatorrole, string entitytype)
    {
        string[] str = new string[2];
        OleDbCommand Cmd = null;
        try
        {
            Cmd = new OleDbCommand("PPN_MANAGE_FIELDDOCTORS", conn);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@v_fielddocid", fielddocid);
            Cmd.Parameters.AddWithValue("@vENTITYCODE", objCampDoctorBO.ENTITYCODE);
            Cmd.Parameters.AddWithValue("@vDOCNAME", objCampDoctorBO.DOCNAME);
            Cmd.Parameters.AddWithValue("@vDOC_MGR", objCampDoctorBO.DOC_MGR);
            Cmd.Parameters.AddWithValue("@vMGR_MOB", objCampDoctorBO.MGR_MOB);
            Cmd.Parameters.AddWithValue("@vSPECIALITY", objCampDoctorBO.SPECIALITY);
            Cmd.Parameters.AddWithValue("@vSUB_SPECIALITY", objCampDoctorBO.SUB_SPECIALITY);
            Cmd.Parameters.AddWithValue("@vEDUCATION", objCampDoctorBO.EDUCATION);
            Cmd.Parameters.AddWithValue("@vEDU_MEDICALCOLLEGE", objCampDoctorBO.EDU_MEDICALCOLLEGE);
            Cmd.Parameters.AddWithValue("@vHIGHER_EDUCATION", objCampDoctorBO.HIGHER_EDUCATION);
            Cmd.Parameters.AddWithValue("@vHIGHEREDU_MEDICALCOLLEGE", objCampDoctorBO.HIGHEREDU_MEDICALCOLLEG);
            Cmd.Parameters.AddWithValue("@vADDRESS", objCampDoctorBO.ADDRESS);
            Cmd.Parameters.AddWithValue("@vREGNO", objCampDoctorBO.REGNO);
            Cmd.Parameters.AddWithValue("@vCITY", objCampDoctorBO.CITY);
            Cmd.Parameters.AddWithValue("@vPINCODE", objCampDoctorBO.PINCODE);
            Cmd.Parameters.AddWithValue("@vSTATE", objCampDoctorBO.STATE);
            Cmd.Parameters.AddWithValue("@vCOUNTRY", objCampDoctorBO.COUNTRY);
            Cmd.Parameters.AddWithValue("@vEMAIL", objCampDoctorBO.EMAIL);
            Cmd.Parameters.AddWithValue("@vPHONE", objCampDoctorBO.PHONE);
            Cmd.Parameters.AddWithValue("@vMOBILE", objCampDoctorBO.MOBILE);
            Cmd.Parameters.AddWithValue("@vALT_PHONE", objCampDoctorBO.ALT_PHONE);
            Cmd.Parameters.AddWithValue("@vALT_MOBILE", objCampDoctorBO.ALT_MOBILE);
            Cmd.Parameters.AddWithValue("@vALT_EMAIL", objCampDoctorBO.ALT_EMAIL);
            Cmd.Parameters.AddWithValue("@vPANNO", objCampDoctorBO.PANNO);
            Cmd.Parameters.AddWithValue("@vTANNO", objCampDoctorBO.TANNO);
            Cmd.Parameters.AddWithValue("@vSERVTAXNO", objCampDoctorBO.SERVTAXNO);
            Cmd.Parameters.AddWithValue("@vDOC_PROFILE", objCampDoctorBO.DOC_PROFILE);

            Cmd.Parameters.AddWithValue("@vENTITYTYPE", entitytype);
            Cmd.Parameters.AddWithValue("@vSECURITYQUESTION", "Whats your favorite color ?");
            Cmd.Parameters.AddWithValue("@vSECURITYANSWER", "Blue");
            Cmd.Parameters.AddWithValue("@vPASSWORD", encriptpassword);
            Cmd.Parameters.AddWithValue("@vCREATORID", creatorid);
            Cmd.Parameters.AddWithValue("@vCREATORROLE", creatorrole);
            Cmd.Parameters.AddWithValue("@vUSERROLE", "FieldDoctor");

            OleDbParameter IsLoginCreted = new OleDbParameter("@vIsLoginCreted", OleDbType.VarChar);
            IsLoginCreted.Direction = ParameterDirection.Output;
            IsLoginCreted.Size = 10;
            Cmd.Parameters.Add(IsLoginCreted);

            OleDbParameter LoginId = new OleDbParameter("@vFdLoginID", OleDbType.VarChar);
            LoginId.Direction = ParameterDirection.Output;
            LoginId.Size = 30;
            Cmd.Parameters.Add(LoginId);
            conn.Open();
            Cmd.ExecuteNonQuery();
            conn.Close();
            str[0] = IsLoginCreted.Value.ToString();
            str[1] = LoginId.Value.ToString();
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
            if (Cmd != null) {Cmd.Dispose(); }
        }
        return str;
    }

    public DataTable CreateEntityEmailCOnfig(string entitycode)
    {
        DataTable EntityDT = null;
        OleDbCommand Cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            EntityDT = new DataTable();
            Cmd = new OleDbCommand("select * from hr_ENTITYEMAILCONFIG where entitycode=?", conn);
            Cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            EntityAdpt = new OleDbDataAdapter(Cmd);
            EntityAdpt.Fill(EntityDT);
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
            if (Cmd != null) { Cmd.Dispose(); }
            if (EntityAdpt != null) { EntityAdpt.Dispose(); }
        }
        return EntityDT;
    }

    public void  ActivateCampDoctor(string status, string fielddocid)
    {     
         OleDbCommand cmd= null;
         OleDbCommand cmd1 = null;
        try
        {
            string sql = "UPDATE MASTER_FIELDDOCTOR SET STATUS=?  WHERE FIELDDOCID=?";
            string sql1 = "UPDATE LOGINDETAILS SET ACTIVE=?  WHERE USERID=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vSTATUS", status);
            cmd.Parameters.AddWithValue("@vFIELDDOCID", fielddocid);
            conn.Open();
            cmd.ExecuteNonQuery();
            //conn.Open();
            cmd1 = new OleDbCommand(sql1, conn);          
            cmd1.Parameters.AddWithValue("@vSTATUS1", status);           
            cmd1.Parameters.AddWithValue("@vFIELDDOCID1", fielddocid);           
            cmd1.ExecuteNonQuery();
            conn.Close();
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
            if (cmd != null) { cmd.Dispose(); }
            if (cmd1 != null) { cmd1.Dispose(); }
        }
    }

    public DataTable FillFieldDocDetails(string fielddocid)
    {
        DataTable EntityDT = null;
        OleDbCommand Cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            EntityDT = new DataTable();
            Cmd = new OleDbCommand("SELECT * FROM  MASTER_FIELDDOCTOR WHERE FIELDDOCID=?", conn);
            Cmd.Parameters.AddWithValue("@ventitycode", fielddocid);
            EntityAdpt = new OleDbDataAdapter(Cmd);
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (Cmd != null) { Cmd.Dispose(); }
            if (EntityAdpt != null) { EntityAdpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable SearchDetails(string entitycode, string searchstr)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string condquery = "";
        string type = "";
        try
        {
            long mob;
            if (Int64.TryParse(searchstr, out mob))
            {
                condquery += " AND ( MOBILE LIKE '%'+?+'%' OR PHONE LIKE '%'+?+'%' )";
                type = "number";
            }
            else
            {
                condquery = " and ( UPPER(DOCNAME) like '%'+?+'%' or UPPER(EMAIL) like '%'+?+'%' or UPPER(CITY) like '%'+?+'%' or UPPER(DOC_MGR) like '%'+?+'%' )";
            }

            string sql = " SELECT FIELDDOCID,DOCNAME,MOBILE,PHONE,EMAIL,CITY,DOC_MGR,STATUS FROM MASTER_FIELDDOCTOR where ENTITYCODE=? " + condquery + " order by DOCNAME asc ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (searchstr.Length > 2)
            {
                if (type.Equals("number"))
                {
                    cmd.Parameters.AddWithValue("@param1", searchstr);
                    cmd.Parameters.AddWithValue("@param1", searchstr);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@param2", searchstr);
                    cmd.Parameters.AddWithValue("@param3", searchstr);
                    cmd.Parameters.AddWithValue("@param4", searchstr);
                    cmd.Parameters.AddWithValue("@param5", searchstr);
                }
            }
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetFieldDoctors(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            conn.Open();
            string strQry = "SELECT FIELDDOCID,DOCNAME  FROM MASTER_FIELDDOCTOR WHERE ENTITYCODE=? and STATUS='Y' ORDER BY DOCNAME ASC ";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillAffiliationGrid(string fielddoc)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;    
        try
        {
            string affiliated = "SELECT MAX(ENTITYNAME)ENTITYNAME,a.PROVIDERCODE ENTITYCODE,MAX(LOC)LOC FROM AFF_FIELDDOC_PROVIDER a, hsentity_view b WHERE a.PROVIDERCODE=b.ENTITYCODE  AND a.FIELDDOC=? GROUP BY FIELDDOC,PROVIDERCODE";
            cmd = new OleDbCommand(affiliated, conn);     
            cmd.Parameters.AddWithValue("@vFIELDDOC", fielddoc);
            dt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {         
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillAffiliationGrid1(string entitycode, string fielddoc)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string query = "SELECT ENTITYNAME,hospcode ENTITYCODE,LOC FROM AFFILIATION a,hsentity_view b WHERE a.HOSPCODE=b.ENTITYCODE AND tpacode=? AND b.ENTITYCODE NOT IN (SELECT a.PROVIDERCODE ENTITYCODE FROM AFF_FIELDDOC_PROVIDER a, hsentity_view b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.FIELDDOC=?)";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@vFIELDDOC", fielddoc);
            dt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable UpdateAffiliationGrid(string fielddoc)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string query = "SELECT a.PROVIDERCODE ENTITYCODE  FROM AFF_FIELDDOC_PROVIDER a, hsentity_view b WHERE a.PROVIDERCODE=b.ENTITYCODE  AND a.FIELDDOC=?";
            cmd = new OleDbCommand(query, conn); 
            cmd.Parameters.AddWithValue("@vFIELDDOC", fielddoc);
            dt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void UpdateDoctorAff(string EntityCode, DataTable Dt, string status)
    {
        SqlCommand affcmd = null;
        SqlCommand delcmd = null;
        try
        {
            conn1.Open();
            if (status == "Update")
            {
                affcmd = new SqlCommand("Ppn_Afffielddoc_Provider$AFFILIATE_PROVIDER_FIELDDOC", conn1);
                affcmd.CommandType = CommandType.StoredProcedure;
                affcmd.Parameters.AddWithValue("@FIELDDOCID_VAR", EntityCode);
                SqlParameter param = affcmd.Parameters.AddWithValue("@PROVIDERCODE_VAR", SqlDbType.Structured);
                param.Value = Dt;
                affcmd.ExecuteNonQuery();
            }

            else if (status == "Del")
            {               
                delcmd = new SqlCommand();
                delcmd.Connection = conn1;
                delcmd.CommandText = "Ppn_Afffielddoc_Provider$UNAFFILIATE_PROVIDER_FIELDDOC";
                delcmd.CommandType = CommandType.StoredProcedure;
                delcmd.Parameters.AddWithValue("@FIELDDOCID_VAR", EntityCode);
                SqlParameter param = delcmd.Parameters.AddWithValue("@PROVIDERCODE_VAR", SqlDbType.Structured);
                param.Value = Dt;
                delcmd.ExecuteNonQuery();
            }
            conn1.Close();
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
            if (affcmd != null) { affcmd.Dispose(); }
            if (delcmd != null) { delcmd.Dispose(); }

        }
    }

    public DataTable CreateFieldDoctor(string payercode, string providercode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string sql = "SELECT FIELDDOCID,DOCNAME,FIELDDOCID+'|'+MOBILE+'|'+EMAIL USERDATA  FROM MASTER_FIELDDOCTOR a,AFF_FIELDDOC_PROVIDER b WHERE a.FIELDDOCID=b.FIELDDOC AND  entitycode=? AND providercode=? and STATUS='Y' ORDER BY DOCNAME ASC";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vpayercode", payercode);
            cmd.Parameters.AddWithValue("@vprovidercode", providercode);
            dt = new DataTable();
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;       
    }

      public DataTable getAffHospitals(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            conn.Open();
            string strQry = "select hospcode,hospname from masterhospital where hospcode in(select hospcode from affiliation where tpacode=?) order by hospname asc";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
   

     public DataTable PrevAffiliationCount(string fielddoc)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;    
        try
        {
            string affiliated = "SELECT a.PROVIDERCODE ENTITYCODE  FROM AFF_FIELDDOC_PROVIDER a, hsentity_view b WHERE a.PROVIDERCODE=b.ENTITYCODE  AND a.FIELDDOC=?";
            cmd = new OleDbCommand(affiliated, conn);     
            cmd.Parameters.AddWithValue("@vFIELDDOC", fielddoc);
            dt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {         
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    public DataTable FillAffiliationProvoiderGrid(string entitycode, string docname)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;    
        try
        {
            string affiliated = "SELECT FIELDDOCID,DOCNAME,MOBILE,EMAIL FROM MASTER_FIELDDOCTOR a,AFF_FIELDDOC_PROVIDER b WHERE a.FIELDDOCID=b.FIELDDOC AND  entitycode=? AND providercode=? AND STATUS='Y' ORDER BY DOCNAME ASC";
            cmd = new OleDbCommand(affiliated, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@providercode", docname);
            dt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {         
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    
    #endregion
    
}
