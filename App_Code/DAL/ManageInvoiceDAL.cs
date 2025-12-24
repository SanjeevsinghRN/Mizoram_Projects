using System;
using System.Data;
using System.Web;
using System.Configuration;
using System.Data.OleDb;
/// <summary>
/// Summary description for ManageInvoiceDAL
/// </summary>
public class ManageInvoiceDAL
{

    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    string hsEntitycode = "C_10180";
    #endregion

    #region CONSTRUCTOR
    public ManageInvoiceDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillEntitydetails(string searchkey, string userRole, bool jobRoleAsHR, string jobrole, string entitycode)
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string query_main = "";
        string conquery = "";
        DataTable dt = null;
        try
        {
            if (searchkey.Contains("'"))
            {
                searchkey = searchkey.Replace("'", "''");
            }
            
            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery += " and D.CREATEDBY=? ";
                }
            }
            else if (jobRoleAsHR)
            {
                if (entitycode.Equals(hsEntitycode))
                {
                    conquery += " and D.CREATEDBY=? ";
                }
                else
                {
                    conquery += " and D.CREATEDBY=? ";
                }
            }

            if (searchkey.Length > 2)
            {
               // conquery += " and ( LOWER(D.ENTITYNAME) like '%'?'%' OR LOWER(D.LOC) like '%'?'%' OR LOWER(D.ENTITYTYPE_DISPLAY) like '%'?'%' OR LOWER(D.LOC) like '%'?'%' OR LOWER(D.platform) like '%'?'%' OR LOWER(D.BUS_MODEL) like '%'?'%') ";

                conquery += " and ( LOWER(D.ENTITYNAME) like '%'+?+'%' OR LOWER(D.LOC) like '%'+?+'%' OR LOWER(D.ENTITYTYPE_DISPLAY) like '%'+?+'%' OR LOWER(D.LOC) like '%'+?+'%' OR LOWER(D.platform) like '%'+?+'%' OR LOWER(D.BUS_MODEL) like '%'+?+'%')";
            }
            if (userRole.Contains("LabSync Power User"))
            {
                query_main = @"SELECT d.* FROM (SELECT ? JOBROLE,CREATEDBY,a.ENTITYCODE,ENTITYNAME,ENTITYTYPE,ENTITYTYPE_DISPLAY,LOC,PHONE1,EMAIL,a.[PLATFORM],(CASE WHEN(a.[PLATFORM]) IS NULL THEN 1 ELSE 0 END) orderdata,BUS_MODEL,LASTINVDATE,CONVERT(VARCHAR(10), b.LASTPAYDATE,103) LASTPAYDATE FROM ( SELECT CREATEDBY,ab.ENTITYCODE,ENTITYNAME,ENTITYTYPE, ENTITYTYPE_DISPLAY,LOC,PHONE1,EMAIL,ab.[PLATFORM],BUS_MODEL,SUBSTRING(CONVERT(VARCHAR, bc.LASTINVDATE,103),4,7) LASTINVDATE FROM (SELECT a.CREATEDBY,a.ENTITYCODE,a.ENTITYNAME,a.ENTITYTYPE,(CASE(SUBSTRING(a.ENTITYCODE,1,2)) WHEN 'L_' THEN 'Lab' WHEN 'V_' THEN 'Vendor' END) ENTITYTYPE_DISPLAY,a.LOC,a.PHONE1,a.EMAIL,b.[PLATFORM],SUBSTRING(b.BUS_MODEL,1,CHARINDEX('|',b.BUS_MODEL)-1) BUS_MODEL FROM power_entityview a FULL OUTER JOIN ENTITY_INVOICE b ON(a.ENTITYCODE=b.ENTITYCODE) where (SUBSTRING(a.ENTITYCODE,1,2)='L_' OR SUBSTRING(a.ENTITYCODE,1,2)='V_') ) ab LEFT OUTER JOIN ( SELECT ENTITYCODE,[PLATFORM],max(CONVERT(varchar,'25/'+INV_MONTHYEAR,101)) LASTINVDATE FROM ENTITY_INVOICE_PAYMENT GROUP BY entitycode,[PLATFORM] ) bc ON (ab.ENTITYCODE=bc.ENTITYCODE AND ab.[PLATFORM]=bc.[PLATFORM])) a  LEFT OUTER JOIN (SELECT ENTITYCODE,[PLATFORM],MAX(PAY_DATE) LASTPAYDATE FROM ENTITY_INVOICE_PAYMENT GROUP BY entitycode,[PLATFORM]) b ON (a.ENTITYCODE=b.ENTITYCODE AND a.[PLATFORM]=b.[PLATFORM])) d   WHERE d.ENTITYCODE IS NOT NULL ";
            }
            else
            {
                query_main = @"select D.* from (SELECT ? JOBROLE,CREATEDBY,a.ENTITYCODE,ENTITYNAME,ENTITYTYPE,ENTITYTYPE_DISPLAY,LOC,PHONE1,EMAIL,a.platform,(CASE WHEN(a.platform) IS NULL THEN 1 ELSE 0 END) orderdata,BUS_MODEL,LASTINVDATE,CONVERT(VARCHAR(10),b.LASTPAYDATE,103)LASTPAYDATE FROM ( SELECT CREATEDBY,ab.ENTITYCODE,ENTITYNAME,ENTITYTYPE,ENTITYTYPE_DISPLAY,LOC,PHONE1,EMAIL,ab.platform,BUS_MODEL,SUBSTRING(CONVERT(VARCHAR,bc.LASTINVDATE,103),4,7) LASTINVDATE FROM ( SELECT a.CREATEDBY,a.ENTITYCODE,a.ENTITYNAME,a.ENTITYTYPE,a.ENTITYTYPE_DISPLAY,a.LOC,a.PHONE1,a.EMAIL,b.platform,SUBSTRING(b.BUS_MODEL,1,CHARINDEX('|',b.BUS_MODEL)-1) BUS_MODEL FROM power_entityview a FULL OUTER JOIN ENTITY_INVOICE b ON(a.ENTITYCODE=b.ENTITYCODE)) ab LEFT OUTER JOIN (SELECT ENTITYCODE,PLATFORM,MAX(CONVERT(varchar,'25/'+INV_MONTHYEAR,101)) LASTINVDATE FROM ENTITY_INVOICE_PAYMENT GROUP BY entitycode,platform ) bc ON (ab.ENTITYCODE=bc.ENTITYCODE AND ab.PLATFORM=bc.PLATFORM))a LEFT OUTER JOIN (SELECT ENTITYCODE,PLATFORM,MAX(PAY_DATE) LASTPAYDATE FROM ENTITY_INVOICE_PAYMENT GROUP BY entitycode,platform) b ON (a.ENTITYCODE=b.ENTITYCODE AND a.PLATFORM=b.PLATFORM)) D WHERE D.entitycode IS NOT NULL";
            }

            query_main = query_main + conquery + " order by D.orderdata,D.ENTITYNAME asc";
            
            cmd = new OleDbCommand(query_main, conn);
            if (jobrole.Length > 1)
            {
                 cmd.Parameters.AddWithValue("@vjobrole", jobrole);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vjobrole","");
            }

            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    cmd.Parameters.AddWithValue("@vCREATEDBY", entitycode);
                }
            }
            else if (jobRoleAsHR)
            {
                if (entitycode.Equals(hsEntitycode))
                {
                    cmd.Parameters.AddWithValue("@vCREATEDBY", "HSPRINT");
                }
                else
                {
                    cmd.Parameters.AddWithValue("@vCREATEDBY", entitycode);
                }
            }
            if (searchkey.Length > 2)
            {
                cmd.Parameters.AddWithValue("@param1", searchkey);
                cmd.Parameters.AddWithValue("@param3", searchkey);
                cmd.Parameters.AddWithValue("@param4", searchkey);
                cmd.Parameters.AddWithValue("@param5", searchkey);
                cmd.Parameters.AddWithValue("@param6", searchkey);
                cmd.Parameters.AddWithValue("@param7", searchkey);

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
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void GetHRMJobRoleAsHR(string entitycode)
    {
        DataTable EntityDT = null; 
        OleDbCommand cmd =null;
        OleDbDataAdapter adpt = null;
        try
        {
            string query = "SELECT JOBROLE FROM HR_JOBROLEASHR WHERE entitycode=?";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            EntityDT = new DataTable();
            adpt.Fill(EntityDT);
            string cachekey = entitycode + "_HRMJobAsHR";
            if (EntityDT.Rows.Count > 0)
            {
                string jobroles = EntityDT.Rows[0].ItemArray.GetValue(0).ToString();
                HttpRuntime.Cache.Insert(cachekey, jobroles, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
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
    }
    #endregion
}
