using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Collections;

/// <summary>
/// Summary description for couriercompanyDAL
/// </summary>
public class CorporateNewDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    OleDbCommand cmd = null;
    DataTable dt = null;
    #endregion

    #region CONSTRUCTOR
    public CorporateNewDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveCorporateDetailDal(Corporate_EntityBO CorprorateBo, string Pass, string HidFlag, string UserRole)
    {

        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "CORPORATE_MANAGEENTITY";
            cmd.Parameters.AddWithValue("@vflag", HidFlag);
            cmd.Parameters.AddWithValue("@vCORPCODE", CorprorateBo.CORPCODE);
            cmd.Parameters.AddWithValue("@vCORPNAME", CorprorateBo.CORPNAME);
            cmd.Parameters.AddWithValue("@vENTITYCODE", CorprorateBo.ENTITYCODE);
            cmd.Parameters.AddWithValue("@vADDRESS", CorprorateBo.ADDRESS);
            cmd.Parameters.AddWithValue("@vLOC", CorprorateBo.LOC);
            cmd.Parameters.AddWithValue("@vPINCODE", CorprorateBo.AREACODE);
            cmd.Parameters.AddWithValue("@vSTATE", CorprorateBo.STATE);
            cmd.Parameters.AddWithValue("@vCOUNTRY", CorprorateBo.COUNTRY);
            cmd.Parameters.AddWithValue("@vCONTACPERS", CorprorateBo.CONTACPERS);
            cmd.Parameters.AddWithValue("@vHRPERS", CorprorateBo.HRPERS);
            cmd.Parameters.AddWithValue("@vPHONE", CorprorateBo.PHONE1);
            cmd.Parameters.AddWithValue("@vMOBILE", CorprorateBo.PHONE2);
            cmd.Parameters.AddWithValue("@vFAX", CorprorateBo.FAX);
            cmd.Parameters.AddWithValue("@vEMAIL", CorprorateBo.EMAIL);
            cmd.Parameters.AddWithValue("@vWEBADDRESS", CorprorateBo.WEBADDRESS);
            cmd.Parameters.AddWithValue("@vCREATEDBY", CorprorateBo.CREATEDBY);
            cmd.Parameters.AddWithValue("@vIndustry", CorprorateBo.INDUSTRY);
            cmd.Parameters.AddWithValue("@vSubIndustry", CorprorateBo.SUBINDUSTRY);
            cmd.Parameters.AddWithValue("@vPANNO", CorprorateBo.PANNO);
            cmd.Parameters.AddWithValue("@vTANNO", CorprorateBo.TANNO);
            cmd.Parameters.AddWithValue("@vTAXREGNO", CorprorateBo.TAXREGNO);
            cmd.Parameters.AddWithValue("@vALTCONTACTNO", CorprorateBo.ALTCONTACTNO);
            cmd.Parameters.AddWithValue("@vALTEMAILID", CorprorateBo.ALTEMAILID);
            cmd.Parameters.AddWithValue("@vALTADDRESS", CorprorateBo.ALTADDRESS);
            cmd.Parameters.AddWithValue("@vPASSWORD", Pass);
            cmd.Parameters.AddWithValue("@vUSERROLE", UserRole);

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
            if (cmd != null) cmd.Dispose();
        }
    }

    public string FillCorporateDetailDal(Corporate_EntityBO CorprorateBo)
    {
        string Query_main = "";
        string flag = "";
        OleDbDataAdapter adpt = null;
        try
        {
            Query_main = "SELECT a.ENTITYNAME CORPNAME,b.*,CASE WHEN b.CORPCODE IS NULL THEN 'EI' ELSE 'EU' END FLAG FROM HSENTITY_VIEW a LEFT OUTER JOIN CORPORATE_ENTITY b ON (a.ENTITYCODE=b.CORPCODE AND b.ENTITYCODE=?) WHERE a.ENTITYCODE=? AND a.ENTITYTYPE='C'";
            cmd = new OleDbCommand(Query_main, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", CorprorateBo.ENTITYCODE);
            cmd.Parameters.AddWithValue("@vCORPCODE", CorprorateBo.CORPCODE);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow entityrow = dt.Rows[0];
                flag = Convert.ToString(entityrow["FLAG"]);
                CorprorateBo.CORPNAME = entityrow["CORPNAME"].ToString();
                CorprorateBo.ADDRESS = entityrow["ADDRESS"].ToString();
                CorprorateBo.AREACODE = entityrow["AREACODE"].ToString();
                CorprorateBo.CONTACPERS = entityrow["CONTACPERS"].ToString(); ;
                CorprorateBo.HRPERS = entityrow["HRPERS"].ToString();
                CorprorateBo.PHONE1 = entityrow["PHONE1"].ToString();
                CorprorateBo.PHONE2 = entityrow["PHONE2"].ToString();
                CorprorateBo.STATE = entityrow["STATE"].ToString();
                CorprorateBo.COUNTRY = entityrow["COUNTRY"].ToString();
                CorprorateBo.SUBINDUSTRY = entityrow["SUBINDUSTRY"].ToString();
                CorprorateBo.INDUSTRY = entityrow["INDUSTRY"].ToString();
                CorprorateBo.LOC = entityrow["LOC"].ToString();
                CorprorateBo.FAX = entityrow["FAX"].ToString();
                CorprorateBo.EMAIL = entityrow["EMAIL"].ToString();
                CorprorateBo.WEBADDRESS = entityrow["WEBADDRESS"].ToString();
                CorprorateBo.PANNO = entityrow["PANNO"].ToString();
                CorprorateBo.TANNO = entityrow["TANNO"].ToString();
                CorprorateBo.TAXREGNO = entityrow["TAXREGNO"].ToString();
                CorprorateBo.ALTADDRESS = entityrow["ALTADDRESS"].ToString();
                CorprorateBo.ALTCONTACTNO = entityrow["ALTCONTACTNO"].ToString();
                CorprorateBo.ALTEMAILID = entityrow["ALTEMAILID"].ToString();
                CorprorateBo.ENTITYCODE = entityrow["CORPNAME"].ToString();
                CorprorateBo.CORPCODE = entityrow["ADDRESS"].ToString();
            }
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
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (cmd != null) cmd.Dispose();
        }
        return flag;
    }

    public DataTable FillCorprateGVDal(string EntityCode, string Search, string Entity, string Role)
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable dt = null;
        string serachkey = Search;
        string entitytype = Entity;
        string userrole = Role;
        string conquery = "";
        string query_main = "";
        string type = "string";
        long mob;
        try
        {
            if (serachkey.Length > 2)
            {
                if (Int64.TryParse(Search, out mob))
                {
                    conquery += " WHERE((a.PHONE1) like '%'+?+'%' OR (a.PHONE2) like '%'+ ? +'%')";
                    type = "number";
                }
                else
                {
                    conquery += " WHERE ( UPPER(a.CORPORATENAME) like '%'+ ? +'%'  OR UPPER(a.LOC) like '%'+ ? +'%'  OR UPPER(a.EMAIL) like '%'+?+'%' OR  UPPER(a.ADDRESS) like '%'+?+'%' OR UPPER(a.CONTACPERS) like '%'+?+'%' ) ";
                }
            }
            if (entitytype.Equals("H"))
            {
                query_main = "SELECT a.* FROM (SELECT a.ENTITYCODE CORPORATECODE,a.ENTITYNAME CORPORATENAME,b.CORPCODE,b.CONTACPERS,b.PHONE1,b.PHONE2,b.EMAIL,b.ADDRESS,b.LOC FROM HSENTITY_VIEW a LEFT OUTER JOIN CORPORATE_ENTITY b ON (a.ENTITYCODE=b.CORPCODE AND b.ENTITYCODE=?) WHERE a.ENTITYTYPE='C') a LEFT OUTER JOIN  (SELECT PR_CORP CORPCODE FROM HCOMMPATIENTINFODETAILS WHERE (PR_CORP IS NOT NULL) AND  HOSPCODE=? GROUP BY PR_CORP) b ON a.CORPORATECODE=b.CORPCODE ";
            }
            else //if TPA
            {
                query_main = "SELECT a.* FROM (SELECT a.ENTITYCODE CORPORATECODE,a.ENTITYNAME CORPORATENAME,b.CORPCODE,b.CONTACPERS,b.PHONE1,b.PHONE2,b.EMAIL,b.ADDRESS,b.LOC FROM HSENTITY_VIEW a LEFT OUTER JOIN CORPORATE_ENTITY b ON (a.ENTITYCODE=b.CORPCODE AND b.ENTITYCODE=?) WHERE a.ENTITYTYPE='C') a LEFT OUTER JOIN  (SELECT b.CORPORATE CORPCODE FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE  (a.MEMBERID=b.MEMBERID) AND b.CORPORATE IS NOT NULL AND a.ENTITYCODE=? GROUP BY b.CORPORATE )b ON a.CORPORATECODE=b.CORPCODE ";
            }

            query_main = query_main + conquery + " ORDER BY a.CORPORATENAME asc";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", EntityCode);
            cmd.Parameters.AddWithValue("@vENTITYCODE", EntityCode);
            if (serachkey.Length > 2)
            {
                if (type.Equals("number"))
                {
                    cmd.Parameters.AddWithValue("@param1", serachkey);
                    cmd.Parameters.AddWithValue("@param2", serachkey);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@param3", serachkey);
                    cmd.Parameters.AddWithValue("@param4", serachkey);
                    cmd.Parameters.AddWithValue("@param5", serachkey);
                    cmd.Parameters.AddWithValue("@param6", serachkey);
                    cmd.Parameters.AddWithValue("@param7", serachkey);
                }
            }
            dt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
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
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (cmd != null) cmd.Dispose();
        }
        return dt;
    }

    public DataTable GetALLCorporate()
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT  ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET FROM HSENTITY_VIEW WHERE ENTITYTYPE='C' ORDER BY ENTITYNAME asc";
            cmd = new OleDbCommand(selectQuery, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;

    }
    #endregion
}
