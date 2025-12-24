using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for PowerUserMISDataDAL
/// </summary>
public class PowerUserMISDataDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public PowerUserMISDataDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS

    public DataTable BTNGenerateMIS(string Status, string EntityName,string EntityType,string Role,string Zone,string entitycode,string userRole)
    {
        string conquery = "";
        string condition = "";
        OleDbCommand cmd = null;
        DataTable newdt = null;
        string query_main = "";
        OleDbDataAdapter dataAdapter = null;
        try
        {  
            if (EntityType.Length > 0)
            {
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    condition += " and  entitytype =? ";
                }
                else if (userRole.Contains("LabSync Power User"))
                {
                    condition += " and  SUBSTRING(trim(entitycode),0,2) =? ";
                }
            }
            if (EntityName.Length > 0)
            {
                condition += " and  entitycode =? ";
            }
            if (Zone.Length> 0)
            {
                condition += " and  city =? ";
            }
            if (Role.Length > 0)
            {
                condition += " and  userrole =? ";
            }
            if (Status.Length > 0)
            {
                if (Status == "Active")
                {
                    condition += " and active>0";
                }
                if (Status == "Inactive")
                {
                    condition += " and (Total-Active)>0";
                }
            }

            if (userRole.Contains("LabSync Power User"))
            {
                query_main = " SELECT a.*,b.CREATEDBY FROM (SELECT entitytype_display,entitytype,entityname,entitycode,city,userrole,Total,Active,Total-Active Inactive FROM (SELECT (CASE(SUBSTR(entitycode,0,2)) WHEN 'L_' THEN 'Lab' WHEN 'V_' THEN 'Vendor' END) entitytype_display,MAX(entitytype) entitytype,entitycode,MAX(entityname) entityname,userrole,MAX(city) city,COUNT(userid) AS Total,(SELECT COUNT(userid) FROM HS_SUSER_VIEW WHERE active='Y' AND userrole=a.userrole AND entitycode=a.entitycode) AS Active FROM HS_SUSER_VIEW a GROUP BY entitycode,userrole)AQ WHERE entitytype IS NOT NULL " + condition + " )a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE) ORDER BY entityname";
            }
            else
            {
                query_main = " SELECT a.*,b.CREATEDBY FROM (SELECT entitytype_display,entitytype,entityname,entitycode,city,userrole,Total,Active,Total-Active Inactive FROM (SELECT MAX(entitytype_display) entitytype_display,MAX(entitytype) entitytype,entitycode,MAX(entityname) entityname,userrole,MAX(city) city,COUNT(userid) AS Total,(SELECT COUNT(userid) FROM HS_SUSER_VIEW WHERE active='Y' AND userrole=a.userrole AND entitycode=a.entitycode) AS Active FROM HS_SUSER_VIEW a GROUP BY entitycode,userrole)AQ WHERE entitytype IS NOT NULL " + condition + ")a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE) ORDER BY entityname";
            }

            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery = " where CREATEDBY=? ";
                }
            }
            query_main = query_main + conquery;
            newdt = new DataTable();
            if (query_main.Length > 10)
            {
                cmd = new OleDbCommand(query_main, conn);
                if (EntityType.Length > 0)
                {
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {
                        cmd.Parameters.AddWithValue("@entitytype", EntityType.Trim());
                    }
                    else if (userRole.Contains("LabSync Power User"))
                    {
                        cmd.Parameters.AddWithValue("@entitytype", EntityType + "_");
                    }
                }
                if (EntityName.Length > 0)
                {
                    cmd.Parameters.AddWithValue("@entityname", EntityName.Trim());
                }
                if (Zone.Length > 0)
                {
                    cmd.Parameters.AddWithValue("@city", Zone.Trim());
                }
                if (Role.Length > 0)
                {
                    cmd.Parameters.AddWithValue("@userrole", Role.Trim());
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
            //MisGridView.DataBind();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if(dataAdapter !=null)
            {
                dataAdapter.Dispose();
            }
            if (cmd!=null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return newdt;
    }

    public DataTable GetUserRole(string entitytype, string entitycode, string userRole)
    {
        DataTable roleDT = null;
        string roleQry = "";
        string ventitytype = entitytype;
        OleDbCommand cmd = null;
        OleDbDataAdapter roleAdpt = null;
        try
        {
            if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
            {
                roleQry = "select ROLE from ENTITY_URL WHERE ENTITYTYPE=? AND RACTIVE='Y' AND ROLE NOT LIKE '%Super%' ";
            }
            else if (userRole.Contains("LabSync Power User"))
            {
                ventitytype = "C";
                if (entitytype == "L")
                {
                    roleQry = " SELECT ROLE FROM ENTITY_URL WHERE ENTITYTYPE=? AND RACTIVE='Y' AND ROLE NOT LIKE '%Power%' AND ROLE LIKE '%Lab%' ";

                }
                if (entitytype == "V")
                {
                    roleQry = "SELECT ROLE FROM ENTITY_URL WHERE ENTITYTYPE=? AND RACTIVE='Y' AND ROLE NOT LIKE '%Power%' AND ROLE LIKE '%Vendor%' ";
                }
            }
            else if (userRole.Contains("Power User"))
            {
                roleQry = "select ROLE from ENTITY_URL WHERE ENTITYTYPE=? AND RACTIVE='Y' AND ROLE NOT LIKE '%Power%' AND ROLE NOT LIKE '%Super%'";
            }
            else if (userRole.Contains("Admin"))
            {
                string subtype = entitycode.Substring(0, 2);
                if (subtype == "L_")
                {
                    ventitytype = "C";
                    roleQry = " SELECT ROLE FROM ENTITY_URL WHERE ENTITYTYPE=? AND RACTIVE='Y' AND ROLE NOT LIKE '%Power%' AND ROLE LIKE '%Lab%'  ";
                }
                else if (subtype == "V_")
                {
                    ventitytype = "C";
                    roleQry = "SELECT ROLE FROM ENTITY_URL WHERE ENTITYTYPE=? AND RACTIVE='Y' AND ROLE NOT LIKE '%Power%' AND ROLE LIKE '%Vendor%' ";
                }
                else
                {
                    roleQry = "select ROLE from ENTITY_URL WHERE ENTITYTYPE=? AND RACTIVE='Y' AND ROLE NOT LIKE '%Power%' ";
                }
            }

            cmd = new OleDbCommand(roleQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYTYPE", ventitytype);
            roleAdpt = new OleDbDataAdapter(cmd);

            roleDT = new DataTable();
            roleAdpt.Fill(roleDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (roleAdpt != null)
            {
                roleAdpt.Dispose();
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
        return roleDT;
    }

    public DataTable FillGridView(string userRole, string entitycode)
    {
        DataTable dt = null;
        string conquery = "";
        string query_main = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            if (userRole.Contains("LabSync Power User"))
            {
                query_main = "SELECT c.*,b.CREATEDBY FROM (SELECT  entitytype_display,entityname,entitycode,entitytype,city,userrole,Total,Active,Total-Active Inactive FROM (SELECT (CASE(SUBSTRING(entitycode,0,2)) WHEN 'L_' THEN 'Lab' WHEN 'V_' THEN 'Vendor' END) entitytype_display,entitycode,MAX(entityname) entityname,MAX(entitytype) entitytype,userrole,MAX(city) city,COUNT(userid) AS Total,(SELECT COUNT(userid) FROM HS_SUSER_VIEW WHERE active='Y' AND userrole=a.userrole  AND entitycode=a.entitycode) AS Active FROM HS_SUSER_VIEW a GROUP BY entitycode,userrole)a)c LEFT OUTER JOIN power_entityview b ON(c.ENTITYCODE=b.ENTITYCODE)";
            }
            else
            {
                query_main = "SELECT c.*,b.CREATEDBY FROM (SELECT  entitytype_display,entityname,entitycode,entitytype,city,userrole,Total,Active,Total-Active Inactive FROM (SELECT MAX(entitytype_display) entitytype_display,entitycode,MAX(entityname) entityname,MAX(entitytype) entitytype,userrole,MAX(city) city,COUNT(userid) AS Total,(SELECT COUNT(userid) FROM HS_SUSER_VIEW WHERE active='Y' AND userrole=a.userrole  AND entitycode=a.entitycode) AS Active FROM HS_SUSER_VIEW a GROUP BY entitycode,userrole)a)c LEFT OUTER JOIN power_entityview b ON(c.ENTITYCODE=b.ENTITYCODE)";
                //query_main = "SELECT a.*,b.CREATEDBY FROM (SELECT  entitytype_display,entityname,entitycode,entitytype,city,userrole,Total,Active,Total-Active Inactive FROM (SELECT MAX(CASE WHEN ENTITYTYPE_DISPLAY IS NULL THEN 'HEALTH SPRINT' ELSE ENTITYTYPE_DISPLAY END ) ENTITYTYPE_DISPLAY,entitycode,MAX(entityname) entityname,MAX(entitytype) entitytype,userrole,MAX(city) city,COUNT(userid) AS Total,(SELECT COUNT(userid) FROM HS_SUSER_VIEW WHERE active='Y' AND userrole=a.userrole  AND entitycode=a.entitycode) AS Active FROM HS_SUSER_VIEW a GROUP BY entitycode,userrole))a LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE)";
            }
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery = " where CREATEDBY=? ";
                }
            }
            query_main = query_main + conquery + " ORDER BY c.entityname";
            cmd = new OleDbCommand(query_main, conn);
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    cmd.Parameters.AddWithValue("@vCREATEDBY", entitycode);
                }
            }
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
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
        return dt;
    }
    #endregion
}
