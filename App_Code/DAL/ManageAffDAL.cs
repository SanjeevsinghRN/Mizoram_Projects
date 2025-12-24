using System;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;

public class ManageAffDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region PUBLIC METHODS
    public ManageAffDAL()
    {
        
         //TODO: Add constructor logic here;
        
    }

    public DataTable FillAffiliationGrid(string creatorid, string entitycode, string entitytype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        
        DataTable dt = null;
        try
        {
            string sql = "";

            switch (entitytype)
            {
                case "H":

                    sql = "SELECT M.TPACODE ENTITYCODE,M.TPANAME ENTITYNAME,1 AFFILIATED FROM AFFILIATION A,MASTERTPA M WHERE A.TPACODE=M.TPACODE AND HOSPCODE=? UNION SELECT TPACODE ENTITYCODE,TPANAME ENTITYNAME,2 AFFILIATED FROM MASTERTPA WHERE NOT EXISTS(SELECT TPACODE FROM AFFILIATION WHERE MASTERTPA.TPACODE=AFFILIATION.TPACODE AND HOSPCODE=?) ORDER BY AFFILIATED,ENTITYNAME ASC ";

                    break;
                case "T":

                    sql = "select M.HOSPCODE ENTITYCODE,M.HOSPNAME ENTITYNAME,1 AFFILIATED from AFFILIATION A,MASTERHOSPITAL M where A.HOSPCODE=M.HOSPCODE AND TPACODE=?  union select HOSPCODE ENTITYCODE,HOSPNAME ENTITYNAME,2 AFFILIATED from MASTERHOSPITAL where NOT EXISTS(SELECT HOSPCODE from AFFILIATION where MASTERHOSPITAL.HOSPCODE=AFFILIATION.HOSPCODE AND TPACODE=?) order by AFFILIATED,ENTITYNAME ASC";

                    break;
                case "I":
                case "C":
                    sql = "SELECT M.HOSPCODE ENTITYCODE,M.HOSPNAME ENTITYNAME,1 AFFILIATED FROM AFFILIATION A,MASTERHOSPITAL M WHERE A.HOSPCODE=M.HOSPCODE AND TPACODE=? UNION SELECT M.DCLABCODE ENTITYCODE,M.DCLABNAME ENTITYNAME,1 AFFILIATED FROM AFFILIATION A,MASTERDCLAB M WHERE A.HOSPCODE=M.DCLABCODE AND TPACODE=? UNION SELECT HOSPCODE ENTITYCODE,HOSPNAME ENTITYNAME,2 AFFILIATED FROM MASTERHOSPITAL WHERE NOT EXISTS(SELECT HOSPCODE FROM AFFILIATION WHERE MASTERHOSPITAL.HOSPCODE=AFFILIATION.HOSPCODE AND TPACODE=? ) UNION SELECT DCLABCODE ENTITYCODE,DCLABNAME ENTITYNAME,2 AFFILIATED FROM MASTERDCLAB WHERE NOT EXISTS(SELECT HOSPCODE FROM AFFILIATION WHERE MASTERDCLAB.DCLABCODE=AFFILIATION.HOSPCODE AND TPACODE=?) ORDER BY AFFILIATED,ENTITYNAME ASC";

                    break;
                case "D":
                    sql = "SELECT M.TPACODE ENTITYCODE,M.TPANAME ENTITYNAME,1 AFFILIATED FROM AFFILIATION A,MASTERTPA M WHERE A.TPACODE=M.TPACODE AND a.HOSPCODE=? UNION SELECT M.INSCOMPCODE ENTITYCODE,M.INSCOMPNAME ENTITYNAME,1 AFFILIATED FROM AFFILIATION A,MASTERINSURANCECOMPANY M WHERE A.TPACODE=M.INSCOMPCODE AND a.HOSPCODE=? UNION SELECT TPACODE ENTITYCODE,TPANAME ENTITYNAME,2 AFFILIATED FROM MASTERTPA WHERE NOT EXISTS(SELECT TPACODE FROM AFFILIATION WHERE MASTERTPA.TPACODE=AFFILIATION.TPACODE AND hospcode=?) UNION SELECT INSCOMPCODE ENTITYCODE,INSCOMPNAME ENTITYNAME,2 AFFILIATED FROM MASTERINSURANCECOMPANY WHERE NOT EXISTS(SELECT TPACODE FROM AFFILIATION WHERE MASTERINSURANCECOMPANY.INSCOMPCODE=AFFILIATION.TPACODE AND hospcode=?) ORDER BY AFFILIATED,ENTITYNAME ASC";

                    break;
                case "V":
                    sql = "SELECT * FROM ( SELECT M.INSCOMPCODE ENTITYCODE,M.INSCOMPNAME ENTITYNAME,1 AFFILIATED,CREATORID FROM AFFILIATION A,MASTERINSURANCECOMPANY M WHERE A.HOSPCODE=M.INSCOMPCODE AND a.TPACODE=? AND SUBSTRING(A.HOSPCODE,0,2)='L_' UNION SELECT INSCOMPCODE ENTITYCODE,INSCOMPNAME ENTITYNAME,2 AFFILIATED,CREATORID FROM MASTERINSURANCECOMPANY  WHERE NOT EXISTS (SELECT HOSPCODE FROM AFFILIATION WHERE MASTERINSURANCECOMPANY.INSCOMPCODE=AFFILIATION.HOSPCODE AND  TPACODE=? AND SUBSTRING(AFFILIATION.HOSPCODE,0,2)='L_' ) AND SUBSTRING(INSCOMPCODE,0,2)='L_'  ) AA WHERE CREATORID=? ORDER BY AA.AFFILIATED,AA.ENTITYNAME ASC";

                    break;
                case "L":
                    sql = "select * from (SELECT M.INSCOMPCODE ENTITYCODE,M.INSCOMPNAME ENTITYNAME,1 AFFILIATED,CREATORID FROM AFFILIATION A,MASTERINSURANCECOMPANY M WHERE A.TPACODE=M.INSCOMPCODE AND HOSPCODE=? AND SUBSTRING(A.TPACODE,0,2)='V_'  UNION  SELECT INSCOMPCODE ENTITYCODE,INSCOMPNAME ENTITYNAME,2 AFFILIATED,CREATORID FROM MASTERINSURANCECOMPANY WHERE NOT EXISTS(SELECT TPACODE FROM AFFILIATION WHERE MASTERINSURANCECOMPANY.INSCOMPCODE=AFFILIATION.TPACODE AND HOSPCODE=? AND SUBSTRING(AFFILIATION.TPACODE,0,2)='V_' ) AND SUBSTRING(INSCOMPCODE,0,2)='V_'  )AA WHERE CREATORID=? ORDER BY AA.AFFILIATED,AA.ENTITYNAME ASC";

                    break;
                case "AT":

                    sql = "SELECT M.TPACODE ENTITYCODE,M.TPANAME ENTITYNAME,1 AFFILIATED FROM AFFILIATION A,MASTERTPA M WHERE A.TPACODE=M.TPACODE AND HOSPCODE=? UNION SELECT TPACODE ENTITYCODE,TPANAME ENTITYNAME,2 AFFILIATED FROM MASTERTPA WHERE NOT EXISTS(SELECT TPACODE FROM AFFILIATION WHERE MASTERTPA.TPACODE=AFFILIATION.TPACODE AND HOSPCODE=?) ORDER BY AFFILIATED,ENTITYNAME ASC ";

                    break;
                case "HD":
                    sql = "SELECT M.TPACODE ENTITYCODE,M.TPANAME ENTITYNAME,1 AFFILIATED FROM AFFILIATION_DEAN A,MASTERTPA M WHERE A.TPACODE=M.TPACODE AND DEANCODE=? UNION SELECT TPACODE ENTITYCODE,TPANAME ENTITYNAME,2 AFFILIATED_DEAN FROM MASTERTPA WHERE NOT EXISTS(SELECT TPACODE FROM AFFILIATION_DEAN WHERE MASTERTPA.TPACODE=AFFILIATION_DEAN.TPACODE AND DEANCODE=?) ORDER BY AFFILIATED,ENTITYNAME ASC ";
                    break;
                default:

                    break;
            }
            if (sql.Length > 5)
            {
                cmd = new OleDbCommand(sql, conn);

                cmd.Parameters.AddWithValue("@entitycode1", entitycode);
                cmd.Parameters.AddWithValue("@entitycode2", entitycode);
                if (entitytype == "I" || entitytype == "C" || entitytype == "D")
                {
                    cmd.Parameters.AddWithValue("@entitycode3", entitycode);
                    cmd.Parameters.AddWithValue("@entitycode4", entitycode);
                }
                if (entitytype == "V" || entitytype == "L")
                {
                    cmd.Parameters.AddWithValue("@creatorid", creatorid);
                }
                adpt = new OleDbDataAdapter(cmd);
                dt = new DataTable();
                adpt.Fill(dt);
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
        }
        return dt;
    }

    public void RefreshManageAffEntityNames(string entitytype, string entitycode)
    {
        DataTable getAffTPAdT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string aff_entity_query = "";
        try
        {
            switch (entitytype)
            {
                case "H":
                   
                    aff_entity_query = "select tpacode,tpaname from mastertpa where tpacode in(select tpacode from affiliation where hospcode=?) ORDER BY tpaname ASC";
                    break;
                case "T":
                  
                    aff_entity_query = "select hospcode,hospname from masterhospital where hospcode in(select hospcode from affiliation where tpacode=?) ORDER BY hospname ASC";
                    break;
                case "D":
                 
                    aff_entity_query = "SELECT tpacode entitycode,tpaname entityname FROM MASTERTPA WHERE tpacode IN(SELECT tpacode FROM AFFILIATION WHERE hospcode=?) UNION SELECT INSCOMPCODE entitycode,INSCOMPNAME entityname FROM MASTERINSURANCECOMPANY WHERE INSCOMPCODE IN(SELECT tpacode FROM AFFILIATION WHERE hospcode=?) ORDER BY entityname ASC";
                    break;
                case "I":
                  
                    aff_entity_query = "SELECT hospcode entitycode,hospname entityname FROM MASTERHOSPITAL WHERE hospcode IN(SELECT hospcode FROM AFFILIATION WHERE tpacode=?) UNION SELECT DCLABCODE entitycode,DCLABNAME entityname FROM MASTERDCLAB WHERE DCLABCODE IN(SELECT hospcode FROM AFFILIATION WHERE tpacode=?) ORDER BY entityname ASC";
                    break;
                case "C":
                   
                    aff_entity_query = "SELECT hospcode entitycode,hospname entityname FROM MASTERHOSPITAL WHERE hospcode IN(SELECT hospcode FROM AFFILIATION WHERE tpacode=?) UNION SELECT DCLABCODE entitycode,DCLABNAME entityname FROM MASTERDCLAB WHERE DCLABCODE IN(SELECT hospcode FROM AFFILIATION WHERE tpacode=?) ORDER BY entityname ASC";
                    break;
                case "L":
                  
                    aff_entity_query = "SELECT INSCOMPCODE,INSCOMPNAME  FROM MASTERINSURANCECOMPANY WHERE INSCOMPCODE IN(SELECT tpacode FROM AFFILIATION WHERE hospcode=?) ORDER BY INSCOMPNAME ASC";
                    break;
                case "V":
                   
                    aff_entity_query = "SELECT INSCOMPCODE,INSCOMPNAME  FROM MASTERINSURANCECOMPANY WHERE INSCOMPCODE IN(SELECT hospcode FROM AFFILIATION WHERE tpacode=?) ORDER BY INSCOMPNAME ASC";
                    break;

                default:

                    break;

            }
            if (aff_entity_query.Length > 5)
            {

                cmd = new OleDbCommand(aff_entity_query, conn);
                cmd.Parameters.AddWithValue("@entitycode1", entitycode);
                if (entitytype == "D" || entitytype == "I" || entitytype == "C")
                {
                    cmd.Parameters.AddWithValue("@entitycode2", entitycode);
                }
                getAffTPAdT = new DataTable();
                adpt = new OleDbDataAdapter(cmd);
                adpt.Fill(getAffTPAdT);
                string keyEntityCodeCahe = entitycode + "_AFF";
                HttpRuntime.Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }

        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        
    }

    public DataTable CheckManageAffEntity(string entitytype, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        string selquery = "";
        try
        {
            switch (entitytype)
            {
                case "H":
                    selquery = "SELECT TPACODE FROM AFFILIATION WHERE HOSPCODE=?";
                   
                    break;
                case "T":
                    selquery = "SELECT a.HOSPCODE FROM AFFILIATION a inner join MASTERHOSPITAL m on m.hospcode = a.hospcode  WHERE a.TPACODE=?";
                   
                    break;
                case "D":
                    selquery = "SELECT TPACODE FROM AFFILIATION WHERE HOSPCODE=?";
                   
                    break;
                case "I":
                    selquery = "SELECT HOSPCODE FROM AFFILIATION WHERE TPACODE=?";
                    
                    break;
                case "C":
                    selquery = "SELECT HOSPCODE FROM AFFILIATION WHERE TPACODE=?";
                    
                    break;
                case "L":
                    selquery = "SELECT TPACODE FROM AFFILIATION WHERE HOSPCODE=?";
                    
                    break;
                case "V":
                    selquery = "SELECT HOSPCODE FROM AFFILIATION WHERE TPACODE=?";
                    
                    break;
                case "AT":
                    selquery = "SELECT TPACODE FROM AFFILIATION WHERE HOSPCODE=?";

                    break;
                case "HD":
                    selquery = "SELECT TPACODE FROM AFFILIATION_DEAN WHERE DEANCODE=?";
                    break;                    
                default:
                    break;

            }
            if (selquery.Length > 5)
            {
                cmd = new OleDbCommand(selquery, conn);
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                adpt = new OleDbDataAdapter(cmd);
                dt = new DataTable();
                adpt.Fill(dt);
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
        }
        return dt;
    }

    public void UpdateManageAffEntityNames(string entitytype,DataTable table)
    {
        
            SqlCommand cmd1 = null;
            try
            {
                cmd1 = new SqlCommand("POWERAFF_MANAGE$AFFILIATE_ENTITY", conn1);
                cmd1.CommandType = CommandType.StoredProcedure;
                SqlParameter param = cmd1.Parameters.AddWithValue("@entitycodeArr", SqlDbType.Structured);
                param.Value = table;
                cmd1.Parameters.AddWithValue("@entitytype", entitytype);
                conn1.Open();
                cmd1.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (cmd1 != null) cmd1.Dispose();
                if (conn1.State != ConnectionState.Closed)
                {
                    conn1.Close();
                }
            }
    }

    

    public void DeleteManageAffEntityNames(string entitytype, string entitycode, DataTable table)
    {
        SqlCommand cmd1 = null;
        try
        {
            cmd1 = new SqlCommand("POWERAFF_MANAGE$DELETE_AFFILIATION", conn1);
            cmd1.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd1.Parameters.AddWithValue("@entitycodeArr", SqlDbType.Structured);
            param.Value = table;
            cmd1.Parameters.AddWithValue("@entitycode", entitycode);
            cmd1.Parameters.AddWithValue("@entitytype", entitytype);
            conn1.Open();
            cmd1.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd1 != null) cmd1.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public DataTable GetEntityNames()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT ENTITYTYPE,ENTITYTYPE_DISPLAY FROM ENTITYTYPEINFORMATION where entitytype not in ('HS') order by ENTITYTYPE_DISPLAY asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
            return EntityDT;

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
        
    }

    public DataTable GetEntityManageAff(string entitytype, string entitycode, string userRole)
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "";
            if (userRole.Contains("Lab"))
            {
                sql = "SELECT M.INSCOMPCODE ENTITYCODE,M.INSCOMPNAME ENTITYNAME,1 AFFILIATED FROM AFFILIATION A,MASTERINSURANCECOMPANY M WHERE A.TPACODE=M.INSCOMPCODE AND HOSPCODE=? AND SUBSTRING(A.TPACODE,0,2)='V_'  UNION  SELECT INSCOMPCODE ENTITYCODE,INSCOMPNAME ENTITYNAME,2 AFFILIATED FROM MASTERINSURANCECOMPANY WHERE NOT EXISTS(SELECT TPACODE FROM AFFILIATION WHERE MASTERINSURANCECOMPANY.INSCOMPCODE=AFFILIATION.TPACODE AND HOSPCODE=? AND SUBSTRING(AFFILIATION.TPACODE,0,2)='V_' ) AND SUBSTRING(INSCOMPCODE,0,2)='V_' ORDER BY AFFILIATED,ENTITYNAME ASC";
            }
            else if (userRole.Contains("Vendor"))
            {
                sql = "SELECT M.INSCOMPCODE ENTITYCODE,M.INSCOMPNAME ENTITYNAME,1 AFFILIATED FROM AFFILIATION A,MASTERINSURANCECOMPANY M WHERE A.HOSPCODE=M.INSCOMPCODE AND a.TPACODE=? AND SUBSTRING(A.HOSPCODE,0,2)='L_' UNION SELECT INSCOMPCODE ENTITYCODE,INSCOMPNAME ENTITYNAME,2 AFFILIATED FROM MASTERINSURANCECOMPANY WHERE NOT EXISTS(SELECT HOSPCODE FROM AFFILIATION WHERE MASTERINSURANCECOMPANY.INSCOMPCODE=AFFILIATION.HOSPCODE AND TPACODE=? AND SUBSTRING(AFFILIATION.HOSPCODE,0,2)='L_') AND SUBSTRING(INSCOMPCODE,0,2)='L_' ORDER BY AFFILIATED,ENTITYNAME ASC";
            }
            else
            {
                switch (entitytype)
                {
                    case "H":
                        sql = "SELECT M.TPACODE ENTITYCODE,M.TPANAME ENTITYNAME,1 AFFILIATED FROM AFFILIATION A,MASTERTPA M WHERE A.TPACODE=M.TPACODE AND HOSPCODE=? UNION SELECT TPACODE ENTITYCODE,TPANAME ENTITYNAME,2 AFFILIATED FROM MASTERTPA WHERE NOT EXISTS(SELECT TPACODE FROM AFFILIATION WHERE MASTERTPA.TPACODE=AFFILIATION.TPACODE AND HOSPCODE=?) ORDER BY AFFILIATED,ENTITYNAME ASC ";
                        break;
                    case "T":
                        sql = "select M.HOSPCODE ENTITYCODE,M.HOSPNAME ENTITYNAME,1 AFFILIATED,M.Deaff_Reason from AFFILIATION A,MASTERHOSPITAL M where A.HOSPCODE=M.HOSPCODE AND TPACODE=?  union select HOSPCODE ENTITYCODE,HOSPNAME ENTITYNAME,2 AFFILIATED ,Deaff_Reason from MASTERHOSPITAL where NOT EXISTS(SELECT HOSPCODE from AFFILIATION where MASTERHOSPITAL.HOSPCODE=AFFILIATION.HOSPCODE AND TPACODE=?) order by AFFILIATED,ENTITYNAME ASC";
                        break;
                    case "I":
                    case "C":
                        sql = "SELECT M.HOSPCODE ENTITYCODE,M.HOSPNAME ENTITYNAME,1 AFFILIATED FROM AFFILIATION A,MASTERHOSPITAL M WHERE A.HOSPCODE=M.HOSPCODE AND TPACODE=? UNION SELECT M.DCLABCODE ENTITYCODE,M.DCLABNAME ENTITYNAME,1 AFFILIATED FROM AFFILIATION A,MASTERDCLAB M WHERE A.HOSPCODE=M.DCLABCODE AND TPACODE=? UNION SELECT HOSPCODE ENTITYCODE,HOSPNAME ENTITYNAME,2 AFFILIATED FROM MASTERHOSPITAL WHERE NOT EXISTS(SELECT HOSPCODE FROM AFFILIATION WHERE MASTERHOSPITAL.HOSPCODE=AFFILIATION.HOSPCODE AND TPACODE=?) UNION SELECT DCLABCODE ENTITYCODE,DCLABNAME ENTITYNAME,2 AFFILIATED FROM MASTERDCLAB WHERE NOT EXISTS(SELECT HOSPCODE FROM AFFILIATION WHERE MASTERDCLAB.DCLABCODE=AFFILIATION.HOSPCODE AND TPACODE=?) ORDER BY AFFILIATED,ENTITYNAME ASC";
                        break;
                    case "D":
                        sql = "SELECT M.TPACODE ENTITYCODE,M.TPANAME ENTITYNAME,1 AFFILIATED FROM AFFILIATION A,MASTERTPA M WHERE A.TPACODE=M.TPACODE AND a.HOSPCODE=? UNION SELECT M.INSCOMPCODE ENTITYCODE,M.INSCOMPNAME ENTITYNAME,1 AFFILIATED FROM AFFILIATION A,MASTERINSURANCECOMPANY M WHERE A.TPACODE=M.INSCOMPCODE AND a.HOSPCODE=? UNION SELECT TPACODE ENTITYCODE,TPANAME ENTITYNAME,2 AFFILIATED FROM MASTERTPA WHERE NOT EXISTS(SELECT TPACODE FROM AFFILIATION WHERE MASTERTPA.TPACODE=AFFILIATION.TPACODE AND hospcode=?) UNION SELECT INSCOMPCODE ENTITYCODE,INSCOMPNAME ENTITYNAME,2 AFFILIATED FROM MASTERINSURANCECOMPANY WHERE NOT EXISTS(SELECT TPACODE FROM AFFILIATION WHERE MASTERINSURANCECOMPANY.INSCOMPCODE=AFFILIATION.TPACODE AND hospcode=?) ORDER BY AFFILIATED,ENTITYNAME ASC";
                        break;
                }
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitycode1", entitycode);
            cmd.Parameters.AddWithValue("@entitycode2", entitycode);
            EntityAdpt = new OleDbDataAdapter(cmd);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
            return EntityDT;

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

    }

    public DataTable GetAffiliatedHospDetails(string hospcode)           //  Used for op preauth
    {
        DataTable dt = null;
        SqlDataAdapter da = null;
        SqlCommand cmd = null;
        try
        {
            string selectQry = "select LOC,HNO,PHONE1 from MASTERHOSPITAL where HOSPCODE=@HOSPCODE";
            cmd = new SqlCommand(selectQry, conn1);
            cmd.Parameters.AddWithValue("@HOSPCODE", hospcode);
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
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


    public DataTable GetAllEntity()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT ENTITYTYPE,ENTITYTYPE_DISPLAY FROM ENTITYTYPEINFORMATION where entitytype not in ('HS','B','D','p') order by ENTITYTYPE_DISPLAY asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
            return EntityDT;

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

    }

    public DataTable GetUserIdExpenditure(string userid)
    {
        OleDbCommand cmd = null;
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT userid FROM LOGINDETAILS where entitytype ='T' and  (USERROLE like '%Expenditure%' or USERROLE like '%Master Viewer%' ) and userid =? order by userid asc";
            cmd = new OleDbCommand(selectQuery, conn);

            cmd.Parameters.AddWithValue("@USERID", userid);
            EntityAdpt = new OleDbDataAdapter(cmd);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
            return EntityDT;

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

    }

    public DataTable FillExpenditureAffiliationGrid(string userid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;

        DataTable dt = null;
        try
        {
            string sql = "";
            sql = "select z.id,z.name , case when a.dist_name IS NOT null then 'Y' else 'N' end available "
                    + " from tbl_ghexpenses_zone z "
                    + " left outer join(select DIST_NAME from tbl_ghexpenses_affilation where USER_ID = ?) "
                    + "  a on a.DIST_NAME = z.name ";
            
            if (sql.Length > 5)
            {
                cmd = new OleDbCommand(sql, conn);

                cmd.Parameters.AddWithValue("@USER_ID", userid);
                
                adpt = new OleDbDataAdapter(cmd);
                dt = new DataTable();
                adpt.Fill(dt);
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
        }
        return dt;
    }

    public DataTable CheckManageExpenditureAff(string USERID)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        string selquery = "";
        try
        {
            selquery = "SELECT DIST_NAME,User_id FROM tbl_ghexpenses_affilation WHERE User_id=?";             
            if (selquery.Length > 5)
            {
                cmd = new OleDbCommand(selquery, conn);
                cmd.Parameters.AddWithValue("@User_id", USERID);
                adpt = new OleDbDataAdapter(cmd);
                dt = new DataTable();
                adpt.Fill(dt);
            }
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
        return dt;
    }
    public void DeleteManageExpenditureAff(string USERID, DataTable table)
    {
        SqlCommand cmd1 = null;
        try
        {
            cmd1 = new SqlCommand("POWERAFF_DELETE_EXPENDITRE_AFFILIATION", conn1);
            cmd1.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd1.Parameters.AddWithValue("@districtArr", SqlDbType.Structured);
            param.Value = table;
            cmd1.Parameters.AddWithValue("@user_id", USERID); 
            conn1.Open();
            cmd1.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd1 != null) cmd1.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public void UpdateManageExpenditureAff(string USERID, DataTable table)
    {

        SqlCommand cmd1 = null;
        try
        {
            cmd1 = new SqlCommand("POWERAFF_MANAGE_EXPENDITRE_AFFILIATION", conn1);
            cmd1.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd1.Parameters.AddWithValue("@districtArr", SqlDbType.Structured);
            param.Value = table;
            cmd1.Parameters.AddWithValue("@user_id", USERID);
            conn1.Open();
            cmd1.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd1 != null) cmd1.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }
    #endregion
    
}
