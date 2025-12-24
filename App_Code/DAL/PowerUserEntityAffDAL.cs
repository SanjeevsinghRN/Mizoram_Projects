using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for PowerUserEntityAffDAL
/// </summary>
public class PowerUserEntityAffDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public PowerUserEntityAffDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillEntityDetails(string role, string entitycode)
    {
        string sql = "";
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable dt = new DataTable();
        try
        {
            if (role.Contains("TPA"))
            {
                sql = "SELECT ENTITYCODE,ENTITYNAME,CREATEDBY,0 AFFILIATED,ENTITYTYPE FROM power_entityview WHERE ENTITYTYPE='T' AND CREATEDBY=? UNION SELECT ENTITYCODE,ENTITYNAME,CREATEDBY,1 AFFILIATED,ENTITYTYPE FROM power_entityview WHERE ENTITYTYPE='T' AND (CREATEDBY<>? OR CREATEDBY IS NULL) ORDER BY AFFILIATED,ENTITYNAME ASC";
                //isaddparam = true;
            }
            else if (role.Contains("Hospital"))
            {
                sql = "SELECT ENTITYCODE,ENTITYNAME,CREATEDBY,0 AFFILIATED,ENTITYTYPE FROM power_entityview WHERE ENTITYTYPE='H' AND CREATEDBY=? UNION SELECT ENTITYCODE,ENTITYNAME,CREATEDBY,1 AFFILIATED,ENTITYTYPE FROM power_entityview WHERE ENTITYTYPE='H' AND (CREATEDBY<>? OR CREATEDBY IS NULL)  ORDER BY AFFILIATED,ENTITYNAME ASC";
                //isaddparam = true;
            }
            else if (role.Contains("LabSync"))
            {
                sql = " SELECT ENTITYCODE,ENTITYNAME,CREATEDBY,0 AFFILIATED,ENTITYTYPE FROM power_entityview WHERE ENTITYTYPE='C' AND CREATEDBY=? UNION SELECT ENTITYCODE,ENTITYNAME,CREATEDBY,1 AFFILIATED,ENTITYTYPE FROM power_entityview WHERE ENTITYTYPE='C' AND (CREATEDBY<>? OR CREATEDBY IS NULL) AND (SUBSTRING(ENTITYCODE,0,2) ='L_'  OR SUBSTRING(ENTITYCODE,0,2) ='V_') ORDER BY AFFILIATED,ENTITYNAME ASC";
            }
            else
            {
                sql = " SELECT ENTITYCODE,ENTITYNAME,CREATEDBY,0 AFFILIATED,ENTITYTYPE FROM power_entityview WHERE ENTITYTYPE='C' AND CREATEDBY=? UNION SELECT ENTITYCODE,ENTITYNAME,CREATEDBY,1 AFFILIATED,ENTITYTYPE FROM power_entityview WHERE ENTITYTYPE='C' AND (CREATEDBY<>? OR CREATEDBY IS NULL) ORDER BY AFFILIATED,ENTITYNAME ASC";
            }

            if (sql.Length > 5)
            {
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("vCREATEDBY", entitycode);
                cmd.Parameters.AddWithValue("vCREATEDBY1", entitycode);
                //if (isaddparam)
                //{
                //    cmd.Parameters.AddWithValue("vCREATEDBY2", entitycode);
                //}
                adpt = new OleDbDataAdapter(cmd);
                adpt.Fill(dt);
            }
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

    public DataTable FillPowerUserEntity()
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable dt = new DataTable();
        try
        {
            string sql = "SELECT a.USERROLE +' - '+ b.ENTITYNAME ENTITYROLE,a.USERROLE +'|'+ a.ENTITYTYPE +'|'+ a.ENTITYCODE ENTITYTYPECODE FROM (SELECT USERROLE,MAX(ENTITYTYPE) ENTITYTYPE,ENTITYCODE FROM LOGINDETAILS where USERROLE LIKE '%Power User%' AND ENTITYTYPE<>'HS' group by USERROLE,ENTITYCODE) a,HSENTITY_VIEW b WHERE a.ENTITYCODE=b.ENTITYCODE AND USERROLE LIKE '%Power User%' AND a.ENTITYTYPE<>'HS' order by ENTITYROLE";
            cmd = new OleDbCommand(sql, conn);
            adpt = new OleDbDataAdapter(cmd);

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

    public void AffiliatePUserAff(string entitycode, string createdby, string entitytype)
    {
        string sql = "";
        OleDbCommand cmd = null;
        try
        {
            switch (entitytype)
            {
                case "H":
                    sql = "UPDATE MASTERHOSPITAL SET USERID=? WHERE hospcode=?";
                    break;
                case "T":
                    sql = "UPDATE MASTERTPA SET USERID=? WHERE TPACODE=?";
                    break;
                case "C":
                    sql = "UPDATE MASTERINSURANCECOMPANY SET CREATORID =? WHERE INSCOMPCODE =?";
                    break;
                case "I":
                    sql = "UPDATE MASTERINSURANCECOMPANY SET CREATORID =? WHERE INSCOMPCODE =?";
                    break;
                case "D":
                    sql = "UPDATE MASTERDCLAB SET CREATORID =? WHERE DCLABCODE =?";
                    break;
                case "P":
                    sql = "UPDATE MASTERPHARMACY SET CREATORID =? WHERE ENTITYCODE =?";
                    break;
                case "B":
                    sql = "UPDATE MASTERBLOODBANK SET CREATORID =? WHERE ENTITYCODE =?";
                    break;
            }
            if (sql.Length > 5)
            {
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("vCREATEDBY", createdby);
                cmd.Parameters.AddWithValue("ventitycode", entitycode);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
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
        }
    }
    #endregion
}
