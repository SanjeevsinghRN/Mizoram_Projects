using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;

public class ManageUsersDAL
{

    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);

    #endregion
    
    #region PUBLIC METHODS

    public ManageUsersDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable FillUserDetails(string Textsearch, string entitycode, string userRole)
    {
        string conquery = "";
        string query_main = "";
        string serachkey = Textsearch.Trim().ToUpper();
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        DataTable globalDataTable = null;
        try
        {
            globalDataTable = new DataTable();

            if (serachkey.Contains("'"))
            {
                serachkey = serachkey.Replace("'", "''");
            }
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery = " and CREATEDBY LIKE  '%" + entitycode + "%' ";
                }
            }
            if (serachkey.Length > 2)
            {
                // conquery = conquery + " and ( (a.USERNAME) like '%'" + Textsearch + "%'  OR (a.userid) like '%" + Textsearch + "%'" + " OR (a.EMAIL) like '%" + Textsearch + " OR (a.MOBILE) like '%" + Textsearch + "%'  ) ";

                conquery = conquery + " and ( UPPER(a.USERNAME) like '%" +Textsearch +"%' or UPPER(entityname) like '%" + Textsearch +"%' OR UPPER(a.userrole) like '%" + Textsearch + "%'  OR UPPER(a.userid) like '%" + Textsearch + "%' OR UPPER(ENTITYTYPE_DISPLAY) like '%" + Textsearch + "%' OR (a.MOBILE) like '%" + Textsearch + "%' OR UPPER(a.EMAIL) like '%" + Textsearch + "%' ) ";

            }
            if (userRole.Contains("LabSync Power User"))
            {
                query_main = "SELECT a.USERID,a.USERNAME,a.USERROLE,(CASE(SUBSTRING(a.ENTITYCODE,0,2)) WHEN 'L_' THEN 'Lab' WHEN 'V_' THEN 'Vendor' END) ENTITYTYPE_DISPLAY,ENTITYNAME,active,a.LASTLOGINDATE LASTLOGINDATE1,FORMAT(a.LASTLOGINDATE, 'dd/MM/yyyy HH:mm:ss') AS LASTLOGINDATE,a.MOBILE PHONE2,a.EMAIL,c.MUHCS_ROLE  FROM LOGINDETAILS a with (nolock) , power_entityview b LEFT JOIN   ENTITY_URL c ON a.USERROLE = c.ROLE and a.ENTITYTYPE = c.ENTITYTYPE WHERE a.ENTITYCODE=b.ENTITYCODE  AND a.USERROLE not like '%Super%'";
            }
            else
            {
                query_main = "SELECT a.USERID,a.USERNAME,a.USERROLE,(CASE WHEN b.entityname is null then 'Health Sprint' else b.entityname end ) entityname,(CASE WHEN b.ENTITYTYPE_DISPLAY is null then 'HEALTH SPRINT' else b.ENTITYTYPE_DISPLAY end ) ENTITYTYPE_DISPLAY,a.MOBILE PHONE2,a.EMAIL,active,a.LASTLOGINDATE LASTLOGINDATE1,FORMAT(a.LASTLOGINDATE, 'dd/MM/yyyy HH:mm:ss') AS LASTLOGINDATE ,c.MUHCS_ROLE FROM LOGINDETAILS a   with (nolock) LEFT JOIN   ENTITY_URL c ON a.USERROLE = c.ROLE and a.ENTITYTYPE = c.ENTITYTYPE LEFT OUTER JOIN power_entityview b ON(a.ENTITYCODE=b.ENTITYCODE ) WHERE a.USERROLE not like '%Super%' ";
            }
            query_main = query_main + conquery + " and a.ENTITYTYPE = 'H'  order by USERNAME asc ";

            cmd = new SqlCommand(query_main, conn1);

            //if (userRole.Contains("Power User"))
            //{
            //    if (!userRole.Contains("HS"))
            //    {
            //        cmd.Parameters.AddWithValue("@CREATEDBY", entitycode);
            //    }
            //}
            //if (serachkey.Length > 2)
            //{
            //    cmd.Parameters.AddWithValue("@param1", serachkey);
            //    cmd.Parameters.AddWithValue("@param2", serachkey);
            //    //cmd.Parameters.AddWithValue("@param3", serachkey);
            //    //cmd.Parameters.AddWithValue("@param4", serachkey);
            //    //cmd.Parameters.AddWithValue("@param5", serachkey);
            //    //cmd.Parameters.AddWithValue("@param6", serachkey);
            //    //cmd.Parameters.AddWithValue("@param7", serachkey);
            //}
           
            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(globalDataTable);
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
        return globalDataTable;
    }

    public DataTable FilladminGridView(string entitycode, string userrole, string searchkey)
    {

        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string conquery = "";
        try
        {
            if (searchkey.Length > 2)
            {
                conquery = " and ( UPPER(a.USERNAME) like '%'+?+'%' OR UPPER(a.userrole) like '%'+?+'%' OR UPPER(a.userid) like '%'+?+'%' OR (a.Mobile)like '%'+?+'%' OR UPPER(a.EMAIL) like '%'+?+'%') order by USERNAME asc";
            }
            //bugid 14597

            // string query_main = "SELECT a.username,a.userid,a.userrole,a.ACTIVE,CONVERT(VARCHAR(10),a.LASTLOGINDATE,103)+' '+ RIGHT(CONVERT(VARCHAR(10),a.LASTLOGINDATE,100),7)LastLogin,a.lastlogindate,a.Mobile,a.EMAIL,b.MUHCS_ROLE  FROM LOGINDETAILS a LEFT JOIN   ENTITY_URL b ON a.USERROLE = b.ROLE and a.ENTITYTYPE = b.ENTITYTYPE WHERE  a.entitycode=? and a.ENTITYTYPE='T' and  (a.USERROLE like '%Hospital Power User%' or a.userrole not like '%Power%') " + conquery;
            string query_main = "SELECT a.username,a.userid,a.userrole,a.ACTIVE,FORMAT(a.LASTLOGINDATE, 'dd/MM/yyyy HH:mm:ss') AS LastLogin,a.lastlogindate,a.Mobile,a.EMAIL,b.MUHCS_ROLE  FROM LOGINDETAILS a LEFT JOIN   ENTITY_URL b ON a.USERROLE = b.ROLE and a.ENTITYTYPE = b.ENTITYTYPE WHERE  a.entitycode=? and a.ENTITYTYPE='T' and  (a.USERROLE like '%Hospital Power User%' or a.userrole not like '%Power%') " + conquery;
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (searchkey.Length > 2)
            {
                cmd.Parameters.AddWithValue("@searchkey1", searchkey);
                cmd.Parameters.AddWithValue("@param2", searchkey);
                cmd.Parameters.AddWithValue("@param3", searchkey);
                cmd.Parameters.AddWithValue("@param4", searchkey);
                cmd.Parameters.AddWithValue("@param5", searchkey);
            }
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
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    #endregion
}

