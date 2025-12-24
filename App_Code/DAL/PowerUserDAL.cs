using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Web;
using System.Net;
using System.Net.Mail;
using System.Web.Services;
/// <summary>
/// Summary description for PowerUserDAL
/// </summary>
public class PowerUserDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public PowerUserDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public  DataTable GetALLLabsyncLabs(string entitycode)
    {
        DataTable EntityDT =null;
        OleDbCommand cmd =null;
        OleDbDataAdapter EntityAdpt=null;
        try
        {
            string selectQuery = "SELECT ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET FROM power_entityview WHERE ENTITYTYPE='C' AND createdby=? AND SUBSTRING(entitycode,1,2)='L_'   ORDER BY ENTITYNAME ASC";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            EntityDT = new DataTable();
            EntityAdpt = new OleDbDataAdapter(cmd);
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (EntityAdpt != null) { EntityAdpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable GetALLLabsyncVendor(string entitycode)
    {
        OleDbCommand cmd = null;
        DataTable EntityDT =null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            EntityDT = new DataTable();
            string selectQuery = "SELECT  ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET FROM power_entityview WHERE ENTITYTYPE='C' AND createdby=? AND SUBSTRING(entitycode,1,2)='V_'  ORDER BY ENTITYNAME ASC";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            EntityAdpt = new OleDbDataAdapter(cmd);
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public void isvroleEnable_Entity(string entitycode)
    {

        bool emailsend = false;
        bool isenable = false;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        DataTable dt = new DataTable();
        double cachexp = 1;
        string sql = "SELECT entitycode, entityname, vstatus FROM ENTITY_VROLE  where entitycode=? and vstatus=?";
        cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ventitycode", entitycode.Trim());
        cmd.Parameters.AddWithValue("@vstatus", "Y");
        try
        {
            conn.Open();
            odr = cmd.ExecuteReader();
            emailsend = true;
            if (odr.Read())
                isenable = true;
            conn.Close();
        }
        finally
        {
            cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (emailsend)
            {
                string cachekey = "VRoleEnable_" + entitycode;
                HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(cachexp), TimeSpan.Zero);
            }
        }

    }

    public  void isPayerPlatformEnable(string entitycode)
    {
        bool isenable = false;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        string sql = "SELECT ENTITYCODE,PLATFORM FROM ENTITY_INVOICE WHERE  ENTITYCODE=? AND LOWER(PLATFORM)=LOWER(?)";
        cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode.Trim());
        cmd.Parameters.AddWithValue("@vPLATFORM", "Payer Information System");
        try
        {
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                isenable = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            cmd.Dispose();
            odr.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            string cachekey = "PISEnable_" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }

    }

    public  void ishCommPlatformEnable(string entitycode)
    {
        bool isenable = false;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        string sql = "SELECT ENTITYCODE,PLATFORM FROM ENTITY_INVOICE WHERE  ENTITYCODE=? AND LOWER(PLATFORM)=LOWER(?)";
        cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode.Trim());
        cmd.Parameters.AddWithValue("@vPLATFORM", "hComm");
        try
        {
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                isenable = true;
            }
            conn.Close();

        }
        catch (Exception ex)
        {

        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            cmd.Dispose();
            odr.Dispose();
            string cachekey = "hCommEnable_" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }

    }

    public  void GetHealthschemeSumAssured(string entitycode)
    {
        double sumassured = 0;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        string sql = "SELECT SUM_ASSURED FROM PAYER_HEALTHSCHEME WHERE entitycode=?";
        cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ventitycode", entitycode.Trim());
        try
        {
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                if (Double.TryParse(Convert.ToString(odr["SUM_ASSURED"]), out sumassured))
                {
                    sumassured = Convert.ToDouble(Convert.ToString(odr["SUM_ASSURED"]));
                }
            }
            conn.Close();
        }
        catch (Exception ex)
        {

        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            cmd.Dispose();
            odr.Dispose();
            string cachekey = "PolicySumAssured_" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, sumassured, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }

    }

    public  void GetEntityDistrict(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            DataTable Gdt = new DataTable();
            string query_main = " SELECT DISTRICT FROM ENTITY_DISTRICT WHERE entitycode=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(Gdt);
            DataTable DistDt = Gdt.Clone();
            string[] Districts = null;
            if (Gdt.Rows.Count > 0)
            {
                DataRow Grow = Gdt.Rows[0];
                Districts = Grow["DISTRICT"].ToString().Split('|');
                Array.Sort((Array)Districts);

                for (int i = 0; i < Districts.Length; i++)
                {
                    Grow = DistDt.NewRow();
                    Grow["DISTRICT"] = Districts[i];
                    DistDt.Rows.Add(Grow);
                }
                string Cachekey = "EntityDistrict_" + entitycode;
                HttpRuntime.Cache.Insert(Cachekey, DistDt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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

    public  void GetPayerWelfareBoard(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            DataTable Gdt = new DataTable();
            string query_main = " SELECT BOARDNAME FROM PAYER_WELFAREBOARD WHERE entitycode=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(Gdt);
            DataTable DistDt = Gdt.Clone();
            string[] Districts = null;
            if (Gdt.Rows.Count > 0)
            {
                DataRow Grow = Gdt.Rows[0];
                Districts = Grow["BOARDNAME"].ToString().Split('|');
                Array.Sort((Array)Districts);
                for (int i = 0; i < Districts.Length; i++)
                {
                    Grow = DistDt.NewRow();
                    Grow["BOARDNAME"] = Districts[i];
                    DistDt.Rows.Add(Grow);
                }
                string Cachekey = "PayerWelfareBoard_" + entitycode;
                HttpRuntime.Cache.Insert(Cachekey, DistDt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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


    public  void ClaimsValidationEngineEnable_Entity(string entitycode)
    {
        bool emailsend = false;
        bool isenable = false;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        DataTable dt = new DataTable();
        double cachexp = 1;
        string sql = "SELECT entitycode, entityname, vstatus FROM PPN_VALIDATIONENGINE_ENABLE  where entitycode=? and vstatus=? ";
        cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ventitycode", entitycode.Trim());
        cmd.Parameters.AddWithValue("@vstatus", "Y");
        try
        {
            conn.Open();
            odr = cmd.ExecuteReader();
            emailsend = true;
            if (odr.Read())
                isenable = true;
            cmd.Dispose();
            conn.Close();
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (emailsend)
            {
                string cachekey = "VEngineEnable_" + entitycode;
                HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(cachexp), TimeSpan.Zero);
            }
        }
    }

    public  void GetCPTorPackagecode(string payercode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        try
        {
            // string sql = "SELECT cptcodes,GROUPS,PAYERCODE FROM (SELECT ICDCODE cptcodes, DESCRIPTION GROUPS,''PAYERCODE FROM ICD10PCS UNION ALL SELECT PROCEDURECODE cptcodes,PROCEDURE_DESCRIPTION GROUPS,PAYERCODE FROM PACKAGEDESCRIPTION WHERE payercode=:vpayercode)  ORDER BY GROUPS";
            string sql = "SELECT PROCEDURECODE cptcodes,PROCEDURE_DESCRIPTION as GROUPS FROM PACKAGEDESCRIPTION WHERE payercode=? ORDER BY PROCEDURE_DESCRIPTION";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vPAYERCODE", payercode);
            oda = new OleDbDataAdapter(cmd);
            DataTable dt = new DataTable();
            oda.Fill(dt);
            string cachekey = payercode + "_PackageCodes";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public  void GetPayerPolicySection(string payercode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        try
        {
            string sql = "SELECT SECTIONID,(SECTIONCODE +':'+SECTIONDESC) SECTIONCODE FROM PPN_POLICYSECTION WHERE entitycode=? order by sectioncode asc";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", payercode);
            oda = new OleDbDataAdapter(cmd);
            DataTable dt = new DataTable();
            oda.Fill(dt);
            string cachekey = payercode + "_PayerPolicySection";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public  void GetPayerValidationRules()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        try
        {
            string sql = "SELECT RULEID,RULENAME,TABLENAME,FIELDNAME,RULEDESC,REPLACE(FIELDNAME,'|',',') FIELDNAME1 FROM PPN_CLAIMVALIDATION_RULES order by Rulename asc";
            cmd = new OleDbCommand(sql, conn);
            oda = new OleDbDataAdapter(cmd);
            DataTable dt = new DataTable();
            oda.Fill(dt);
            string cachekey = "MasterPayerVRules";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }


    public  void GetPayerAffRuleSection(string payercode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        try
        {
            string sql = "SELECT a.RULEID,RULENAME,SECTIONCODE,a.SECTIONID FROM PAYER_SECTIONRULE_AFF a,PPN_CLAIMVALIDATION_RULES b,PPN_POLICYSECTION c WHERE a.ruleid=b.ruleid and a.sectionid=c.SECTIONID AND a.ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vENTITYCODE", payercode);
            oda = new OleDbDataAdapter(cmd);
            DataTable dt = new DataTable();
            oda.Fill(dt);
            string cachekey = payercode + "_PayerAffRuleSection";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }
    public  void ClaimsheadroleEnable_Entity(string entitycode)
    {
        bool emailsend = false;
        bool isenable = false;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        DataTable dt = new DataTable();
        double cachexp = 1;
        string sql = "SELECT ENTITYCODE,ENTITYNAME,VSTATUS FROM ENTITY_CLAIMHEADROLE  where entitycode=? and vstatus=? ";
        cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ventitycode", entitycode.Trim());
        cmd.Parameters.AddWithValue("@vstatus", "Y");
        try
        {
            conn.Open();
            odr = cmd.ExecuteReader();
            emailsend = true;
            if (odr.Read())
                isenable = true;

        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (emailsend)
            {
                string cachekey = "CLAIMSHEADEnable_" + entitycode;
                HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(cachexp), TimeSpan.Zero);
            }
        }

    }

    public  void GetPayerSpecialClaimType(string entitycode)
    {
        string sql = "SELECT CLAIMTYPEID,CLAIMTYPE,NOPERPOLICY,VALUEPERPOLICY,NOPERMEMBER,VALUEPERMEMBER from PAYER_SPECIALCLAIMTYPE where ENTITYCODE=? ";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("ventitycode", entitycode);
        OleDbDataAdapter oda = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        try
        {
            oda.Fill(dt);
            string cachekey = entitycode + "_EnablePayerSpecialClaimType";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerSpecialClaimType";
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        { }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (dt != null) dt.Dispose();
            if (oda != null) oda.Dispose();
        }
    }

    public  void GetPEDMASTER()
    {
        string cachekey = "";
        OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM PEDMASTER ORDER BY PED ", conn);
        DataTable dt = new DataTable();
        try
        {
            oda.Fill(dt);
            cachekey = "ENABLEPEDMASTER_";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = "PEDMASTER_";
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        { }
        finally
        {

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (dt != null) dt.Dispose();
            if (oda != null) oda.Dispose();
        }
    }

    public void GetTaxRates(string entityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        try
        {
            string cacheKey = entityCode + "_TAX";
            string selectQry = "SELECT ENTITYCODE,TAXTYPE,TAXDESC,RATE1,RATE2,RATE3,RATE4,'' ENTITYNAME FROM MASTERTAX WHERE ENTITYCODE=? ORDER BY TAXDESC";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
            da = new OleDbDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count < 3)
            {
                DataRow taxRow = dt.NewRow();
                taxRow["ENTITYCODE"] = entityCode;
                dt.Rows.Add(taxRow);
            }

            HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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
    }
    #endregion
}
