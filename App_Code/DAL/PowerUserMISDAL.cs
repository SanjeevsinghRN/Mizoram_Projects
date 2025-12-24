using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;

/// <summary>
/// Summary description for PowerUserMISDAL
/// </summary>
public class PowerUserMISDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public PowerUserMISDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    #region Data Mis
    public DataTable FillGridView(string entitycode, string userRole)
    {
        //default GridView bind function
        string conquery = "";
        DataTable globalDataTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string query_main = "";
        try
        {
            if (userRole.Contains("LabSync Power User"))
            {
                query_main = "SELECT a.*,b.CREATEDBY FROM (SELECT  entitytype_display,entityname,entitycode,entitytype,city,userrole,Total,Active,Total-Active Inactive FROM (SELECT (CASE(SUBSTRING(entitycode,0,2)) WHEN 'L_' THEN 'Lab' WHEN 'V_' THEN 'Vendor' END) entitytype_display,entitycode,MAX(entityname) entityname,MAX(entitytype) entitytype,userrole,MAX(city) city,COUNT(userid) AS Total,(SELECT COUNT(userid) FROM HS_SUSER_VIEW WHERE active='Y' AND userrole=a.userrole  AND entitycode=a.entitycode) AS Active FROM HS_SUSER_VIEW a GROUP BY entitycode,userrole)a)a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE)";
            }
            else
            {
                query_main = "SELECT a.*,b.CREATEDBY FROM (SELECT  entitytype_display,entityname,entitycode,entitytype,city,userrole,Total,Active,Total-Active Inactive FROM (SELECT MAX(entitytype_display) entitytype_display,entitycode,MAX(entityname) entityname,MAX(entitytype) entitytype,userrole,MAX(city) city,COUNT(userid) AS Total,(SELECT COUNT(userid) FROM HS_SUSER_VIEW WHERE active='Y' AND userrole=a.userrole  AND entitycode=a.entitycode) AS Active FROM HS_SUSER_VIEW a GROUP BY entitycode,userrole)a)a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE)";
                //query_main = "SELECT a.*,b.CREATEDBY FROM (SELECT  entitytype_display,entityname,entitycode,entitytype,city,userrole,Total,Active,Total-Active Inactive FROM (SELECT MAX(CASE WHEN ENTITYTYPE_DISPLAY IS NULL THEN 'HEALTH SPRINT' ELSE ENTITYTYPE_DISPLAY END ) ENTITYTYPE_DISPLAY,entitycode,MAX(entityname) entityname,MAX(entitytype) entitytype,userrole,MAX(city) city,COUNT(userid) AS Total,(SELECT COUNT(userid) FROM HS_SUSER_VIEW WHERE active='Y' AND userrole=a.userrole  AND entitycode=a.entitycode) AS Active FROM HS_SUSER_VIEW a GROUP BY entitycode,userrole))a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE)";
            }
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery = " where CREATEDBY=? ";
                }
            }
            query_main = query_main + conquery + " ORDER BY a.entityname";
            cmd = new OleDbCommand(query_main, conn);
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    cmd.Parameters.AddWithValue("@vCREATEDBY", entitycode);
                }
            }
            adpt = new OleDbDataAdapter(cmd);
            globalDataTable = new DataTable();
            adpt.Fill(globalDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;
    }

    public DataTable GeneratePowerUserMIS(string entitycode, string userRole, string entityname, string entitytype, string zone, string role, string status)
    {
        string conquery = "";
        string condition = "";
        string query_main = "";
        OleDbDataAdapter dataAdapter = null;
        DataTable newdt = new DataTable();
        OleDbCommand cmd = null;
        try
        {
            if (entitytype.Length > 0)
            {
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    condition += " and  entitytype =?";
                }
                else if (userRole.Contains("LabSync Power User"))
                {
                    condition += " and  SUBSTRING(entitycode,0,2) =?";
                }
            }
            if (entityname.Length > 1)
            {
                condition += " and  entitycode =? ";
            }
            if (zone.Length > 1)
            {
                condition += " and  city =? ";
            }
            if (role.Length > 1)
            {
                condition += " and  userrole =?";
            }
            if (status.Length > 1)
            {
                if (status == "Active")
                {
                    condition += " and active>0";
                }
                if (status == "Inactive")
                {
                    condition += " and (Total-Active)>0";
                }
            }
            if (userRole.Contains("LabSync Power User"))
            {
                query_main = " SELECT a.*,b.CREATEDBY FROM (SELECT entitytype_display,entitytype,entityname,entitycode,city,userrole,Total,Active,Total-Active Inactive FROM (SELECT (CASE(SUBSTRING(entitycode,0,2)) WHEN 'L_' THEN 'Lab' WHEN 'V_' THEN 'Vendor' END) entitytype_display,MAX(entitytype) entitytype,entitycode,MAX(entityname) entityname,userrole,MAX(city) city,COUNT(userid) AS Total,(SELECT COUNT(userid) FROM HS_SUSER_VIEW WHERE active='Y' AND userrole=a.userrole AND entitycode=a.entitycode) AS Active FROM HS_SUSER_VIEW a GROUP BY entitycode,userrole) WHERE entitytype IS NOT NULL " + condition + "  ORDER BY entityname)a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE)";
            }
            else
            {
                query_main = " SELECT a.*,b.CREATEDBY FROM (SELECT entitytype_display,entitytype,entityname,entitycode,city,userrole,Total,Active,Total-Active Inactive FROM (SELECT MAX(entitytype_display) entitytype_display,MAX(entitytype) entitytype,entitycode,MAX(entityname) entityname,userrole,MAX(city) city,COUNT(userid) AS Total,(SELECT COUNT(userid) FROM HS_SUSER_VIEW WHERE active='Y' AND userrole=a.userrole AND entitycode=a.entitycode) AS Active FROM HS_SUSER_VIEW a GROUP BY entitycode,userrole)a WHERE entitytype IS NOT NULL " + condition + " )a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE)";
            }
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery = " where CREATEDBY=? ";
                }
            }
            query_main = query_main + conquery + " ORDER BY entityname";
            cmd = new OleDbCommand(query_main, conn);
            if (entitytype.Length > 0)
            {
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    cmd.Parameters.AddWithValue("@entitytype", entitytype);
                }
                else if (userRole.Contains("LabSync Power User"))
                {
                    cmd.Parameters.AddWithValue("@entitytype", entitytype + "_");
                }
            }
            if (entityname.Length > 1)
            {
                cmd.Parameters.AddWithValue("@entityname", entityname);
            }
            if (zone.Length > 1)
            {
                cmd.Parameters.AddWithValue("@city", zone);
            }
            if (role.Length > 1)
            {
                cmd.Parameters.AddWithValue("@userrole", role);
            }
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    cmd.Parameters.AddWithValue("@vCREATEDBY", entitycode);
                }
            }
            dataAdapter = new OleDbDataAdapter(cmd);
            dataAdapter.Fill(newdt);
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

            if (dataAdapter != null)
            {
                dataAdapter.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return newdt;
    }
     #endregion

    #region grafical mis
    public DataTable EntitywiseCreateChart(string entitycode, string userRole)
    {
        string conquery = "";
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            sql = "SELECT a.* FROM (SELECT  entitytype,entityname,entitycode,Total FROM (SELECT MAX(entitytype_display) entitytype,entitycode,MAX(entityname) entityname,COUNT(userid) AS Total FROM HS_SUSER_VIEW a  GROUP BY entitycode)a) a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE)";
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery = " where CREATEDBY=?";
                }
            }
            sql = sql + conquery + " ORDER BY TOTAL DESC";
            cmd = new OleDbCommand(sql, conn);
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    cmd.Parameters.AddWithValue("@vCREATEDBY", entitycode);
                }
            }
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

    public DataTable CreateRolewiseChart(string entitycode, string userRole)
    {
        string conquery = "";
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery = "  and CREATEDBY=? ";
                }
            }
            if (userRole.Contains("Power User") || userRole.Contains("Super"))
            {
                if (userRole.Contains("LabSync Power User"))
                {
                    sql = "SELECT userrole RoleName,COUNT(userrole) userole,MAX(a.entitycode)entitycode FROM HS_SUSER_VIEW a,power_entityview b WHERE a.entitycode=b.entitycode " + conquery + " GROUP BY userrole ORDER BY userrole";
                }
                else if (userRole.Contains("Power User"))
                {
                    if (!userRole.Contains("HS"))
                    {
                        sql = "SELECT userrole RoleName,COUNT(userrole) userole,MAX(a.entitycode)entitycode FROM HSUSER_VIEW a,power_entityview b WHERE a.ENTITYCODE=b.ENTITYCODE " + conquery + "  GROUP BY userrole ORDER BY userrole";
                    }
                    else
                    {
                        sql = "SELECT userrole RoleName,COUNT(userrole) userole,MAX(a.entitycode)entitycode FROM HSUSER_VIEW a where userrole is not null  GROUP BY userrole ORDER BY userrole ";
                    }
                }
            }
            cmd = new OleDbCommand(sql, conn);
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    cmd.Parameters.AddWithValue("@vCREATEDBY", entitycode);
                }
            }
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

    public DataTable CreateGraphsEntitytypeUserWisePieCahrt(string entitycode, string userRole)
    {
        string conquery = "";
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery = " and CREATEDBY=? ";
                }
            }
            if (userRole.Contains("Power User") || userRole.Contains("Super"))
            {
                if (userRole.Contains("LabSync Power User"))
                {
                    sql = "SELECT (CASE(SUBSTRING(b.entitycode,0,2)) WHEN 'L_' THEN 'LAB' WHEN 'V_' THEN 'Vendor' END) entitytype,SUBSTRING(b.entitycode,0,1) entitytype1,MAX(a.entitycode)entitycode,MAX(a.entityname)entityname ,COUNT(userid) AS Total FROM HS_SUSER_VIEW a,power_entityview b WHERE a.ENTITYCODE=b.ENTITYCODE " + conquery + " GROUP BY b.entitycode  ";
                }
                else
                {
                    sql = "SELECT MAX(entitytype)entitytype,MAX(entityname)entityname,MAX(entitytype1)entitytype1,entitycode,COUNT(userid) AS Total FROM(SELECT (CASE(a.entitytype) WHEN 'HS' THEN 'HEALTH SPRINT' ELSE  b.entitytype_display END) entitytype,a.entitycode,(CASE(a.entitytype) WHEN 'HS' THEN 'HEALTH SPRINT' ELSE  b.entityname END) entityname,(CASE(a.entitytype) WHEN 'HS' THEN 'HS' ELSE  b.entitytype END) entitytype1,userid FROM LOGINDETAILS a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE)where a.ENTITYCODE is not null " + conquery + " )a GROUP BY entitycode";
                }
            }
            cmd = new OleDbCommand(sql, conn);
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    cmd.Parameters.AddWithValue("@vCREATEDBY", entitycode);
                }
            }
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

    public DataTable CreateGraphsEntitytypeWisePieCahrt(string entitycode, string userRole)
    {
        string EntityType = "";
        string sql = "";
        string conquery = "";
        DataTable dt2 = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        try
        {
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery = " and CREATEDBY=?";
                }
            }
            if (userRole.Contains("Power User") || userRole.Contains("Super"))
            {
                if (userRole.Contains("LabSync Power User"))
                {
                    sql = " SELECT (CASE(SUBSTRING(entitycode,0,2)) WHEN 'L_' THEN 'LAB' WHEN 'V_' THEN 'Vendor' end) entitytype,(CASE(SUBSTRING(entitycode,0,2)) WHEN 'L_' THEN 'L' WHEN 'V_' THEN 'V' END) entitytype1, COUNT(entitycode) COUNT FROM power_entityview  WHERE entitytype is not null  " + conquery + " GROUP BY SUBSTRING(entitycode,0,2) ";
                }
                else
                {
                    sql = " SELECT MAX(entitytype_display)entitytype, COUNT(entitytype)COUNT,entitytype entitytype1 FROM power_entityview WHERE entitytype is not null  " + conquery + " GROUP BY entitytype";
                }
            }
            cmd = new OleDbCommand(sql, conn);
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    cmd.Parameters.AddWithValue("@vCREATEDBY", entitycode);
                }
            }

            da = new OleDbDataAdapter(cmd);
            da.Fill(dt2);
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
        return dt2;
    }

    public DataTable CreateGraphsEntityWiseActiveInactivePie(string entitycode, string userRole)
    {
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string conquery = "";
        try
        {

            string sql = "SELECT a.*,b.CREATEDBY FROM (SELECT  entitytype,entityname,entitycode,Total,Active,Total-Active Inactive FROM (SELECT MAX(entitytype_display) entitytype,entitycode,MAX(entityname) entityname,COUNT(userid) AS Total,(SELECT COUNT(userid) FROM HS_SUSER_VIEW WHERE active='Y' AND entitycode=a.entitycode) AS Active FROM HS_SUSER_VIEW a GROUP BY entitycode)a) a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE)";
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery = " where CREATEDBY=?";
                }
            }
            sql = sql + conquery + " ORDER BY TOTAL DESC";
            cmd = new OleDbCommand(sql, conn);
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    cmd.Parameters.AddWithValue("@vCREATEDBY", entitycode);
                }
            }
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

    public DataTable CreateGraphsLocationWiseEntityPie(string entitycode, string userRole)
    {
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string locationname = "";
        string conquery = "";
        string sql = "";
        try
        {
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery = " and CREATEDBY=? ";
                }
            }
            if (userRole.Contains("Power User") || userRole.Contains("Super"))
            {
                if (userRole.Contains("LabSync Power User"))
                {
                    sql = "SELECT COUNT(ENTITYCODE) Total ,UPPER(CITY) CITY FROM (SELECT (CASE(SUBSTRING(entitycode,0,2)) WHEN 'L_' THEN 'LAB' WHEN 'V_' THEN 'Vendor' END) entitytype, ENTITYCODE,LOWER(LOC) city FROM power_entityview WHERE LOC is not null  " + conquery + " ORDER BY CITY) WHERE CITY IS NOT NULL GROUP BY CITY ORDER BY city";
                }
                else
                {
                    sql = "SELECT COUNT(ENTITYCODE)Total ,UPPER(LOC) city FROM power_entityview WHERE LOC IS NOT NULL AND UPPER(LOC) NOT IN ('SELECT YOUR CITY') " + conquery + "  GROUP BY UPPER(LOC) ORDER BY city";
                }
            }
            cmd = new OleDbCommand(sql, conn);
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    cmd.Parameters.AddWithValue("@vCREATEDBY", entitycode);
                }
            }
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

    public DataTable GenerateGraphactiveinactive(string entitycode, string userRole, string entitycode1)
    {
        string conquery = "";
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string query = "";
        //entitycode = Convert.ToString(Request.QueryString["entitycode"]).Trim();
        //string userRole = Session["userrole"].ToString().Trim();
        //string entitycode1 = Convert.ToString(Session["entitycode"]);
        try
        {
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery = " and CREATEDBY=?";
                }
            }
            if (userRole.Contains("Power User") || userRole.Contains("Super"))
            {
                if (userRole.Contains("LabSync Power User"))
                {
                    query = "SELECT a.* FROM (SELECT entityname,entitycode,USERCNT,Active,userrole FROM (SELECT MAX(entityname) entityname,MAX(entitycode) entitycode,COUNT(userid) AS USERCNT,Active,userrole   FROM HS_SUSER_VIEW a WHERE entitycode='" + entitycode + "'   GROUP BY userrole,active)a)a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE)a WHERE a.ENTITYCODE is not null " + conquery + " ORDER BY LOWER(userrole)";
                }
                else
                {
                    query = " SELECT MAX(entityname) entityname,MAX(entitycode) entitycode,COUNT(userid) AS USERCNT,Active,userrole FROM(SELECT a.entitycode,(CASE(a.entitytype) WHEN 'HS' THEN 'Health Sprint' ELSE  b.entityname END) entityname,userid,Active,userrole FROM LOGINDETAILS a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE) where a.ENTITYCODE is not null " + conquery + " and  a.entitycode='" + entitycode + "' )a  GROUP BY userrole,active ORDER BY LOWER(userrole)";
                }
            }
            cmd = new OleDbCommand(query, conn);
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    cmd.Parameters.AddWithValue("@vCREATEDBY", entitycode1);
                }
            }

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

    public DataTable GenerateGraphHistroGram(string entitycode, string userRole, string entitytype, string location)
    {
        string conquery = "";
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        //entitycode = Convert.ToString(Request.QueryString["entitycode"]).Trim();
        //string userRole = Session["userrole"].ToString().Trim();
        //string entitycode1 = Convert.ToString(Session["entitycode"]);
        try
        {
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery = " and CREATEDBY=?";
                }
            }
            if (userRole.Contains("Power User") || userRole.Contains("Super"))
            {
                if (userRole.Contains("LabSync Power User"))
                {
                    if (entitytype.Length>0)
                    {
                        sql = "SELECT a.* FROM (SELECT  entitytype,entityname,entitycode,entitytype1,Total FROM (SELECT MAX(entitytype_display) entitytype,MAX(entitytype) entitytype1,entitycode,MAX(entityname) entityname,COUNT(userid) AS Total FROM HS_SUSER_VIEW a WHERE SUBSTRING(entitycode,0,1) ='" + entitytype + "'  GROUP BY entitycode)A ) a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE) WHERE b.entitytype is not null " + conquery + " ORDER BY TOTAL DESC ";
                    }
                    if (location.Length>0)
                    {
                        sql = "SELECT a.* FROM (SELECT  entitytype,entityname,entitycode,Total FROM (SELECT MAX(entitytype_display) entitytype,entitycode,MAX(entityname) entityname,COUNT(userid) AS Total FROM HS_SUSER_VIEW a WHERE UPPER(city)='" + location + "' GROUP BY entitycode)  ORDER BY TOTAL DESC) a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE) WHERE b.entitytype is not null " + conquery + "";
                    }
                }
                else
                {
                    if (entitytype.Length > 0)
                    {
                        sql = "SELECT MAX(entitytype)entitytype,MAX(entityname)entityname,MAX(entitytype1)entitytype1,entitycode,COUNT(userid) AS Total FROM(SELECT (CASE(a.entitytype) WHEN 'HS' THEN 'Health Sprint' ELSE  b.entitytype_display END) entitytype,a.entitycode,(CASE(a.entitytype) WHEN 'HS' THEN 'Health Sprint' ELSE  b.entityname END) entityname,(CASE(a.entitytype) WHEN 'HS' THEN 'HS' ELSE  b.entitytype END) entitytype1,userid FROM LOGINDETAILS a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE) where a.entitytype='" + entitytype + "' " + conquery + "  )a GROUP BY entitycode ORDER BY TOTAL DESC";
                    }
                    if (location.Length > 0)
                    {
                        sql = "SELECT MAX(entitytype)entitytype,MAX(entityname)entityname,entitycode,COUNT(userid)Total FROM (SELECT a.entitycode,a.entitytype, (CASE(a.entitytype) WHEN 'HS' THEN 'Health Sprint' ELSE  b.entityname END) entityname,(CASE(a.entitytype) WHEN 'HS' THEN 'BANGALORE' ELSE LOC END)  City,userid FROM LOGINDETAILS a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE) WHERE a.entitytype IS NOT NULL " + conquery + ")a where upper(city)='" + location + "'  GROUP BY entitycode ORDER BY Total DESC";
                    }
                }
            }
            cmd = new OleDbCommand(sql, conn);
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    cmd.Parameters.AddWithValue("@vCREATEDBY", entitycode);
                }
            }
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
    #endregion
    #endregion
}
