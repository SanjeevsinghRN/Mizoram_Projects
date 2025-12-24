using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Oracle.ManagedDataAccess.Client;
using System.Net;
using System.Net.Mail;
using System.Web.Services;
using System.Globalization;
using System.Collections;
using Encrypt;
using System.Net.Mime;
using System.Data.OleDb;
public class Payer
{
    public Payer()
    {

    }

    public static void GetPayerPolicy()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        DataTable EntityDT = new DataTable();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        string query = "SELECT POLICYID,POLICYNAME,PAYER_ZONE,INSCOMP_CODE,SUM_ASSURED,to_char(POLICY_SDATE,'dd/MM/yyyy') POLICY_SDATE,to_char(POLICY_EDATE,'dd/MM/yyyy') POLICY_EDATE  FROM PAYER_POLICY WHERE STATUS=:vSTATUS AND (entitycode=:ventitycode OR INSCOMP_CODE=:ventitycode OR INSCOMP_CODE IN(SELECT ENTITYCODE FROM ENTITY_TPA_AFFILIATION WHERE TPACODE=:ventitycode))";
        OracleCommand cmd = new OracleCommand(query, conn);
        cmd.Parameters.Add("vSTATUS", "Active");
        cmd.Parameters.Add("@ventitycode", entitycode);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        adpt.Fill(EntityDT);
        string cachekey = entitycode + "_PayerPolicy";
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }

    public static void GetPayerBranches()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        DataTable EntityDT = new DataTable();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        string query = "SELECT BRANCHCODE,BRANCHNAME,BRANCH_ZONE FROM PAYER_BRANCH WHERE entitycode=:ventitycode and STATUS=:vSTATUS ";
        OracleCommand cmd = new OracleCommand(query, conn);
        cmd.Parameters.Add("@ventitycode", entitycode);
        cmd.Parameters.Add("vSTATUS", "Active");
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        adpt.Fill(EntityDT);
        string cachekey = entitycode + "_PayerBranches";
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }
    public static void CreateFieldDoctor(string payercode, string providercode)
    {
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        string sql = "SELECT FIELDDOCID,DOCNAME,FIELDDOCID||'|'||MOBILE||'|'||EMAIL USERDATA  FROM MASTER_FIELDDOCTOR a,AFF_FIELDDOC_PROVIDER b WHERE a.FIELDDOCID=b.FIELDDOC AND  entitycode=:vpayercode AND providercode=:vprovidercode and STATUS='Y' ORDER BY DOCNAME ASC";
        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("vpayercode", payercode);
        cmd.Parameters.Add("vprovidercode", providercode);
        OracleDataAdapter oda = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        oda.Fill(dt);
        string cachkey = payercode + "_" + providercode + "_" + "FD";
        HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
    }


    public static void GetPayerPolicyScheme(string entitycode)
    {
        DataTable EntityDT = new DataTable();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        string query = "SELECT POLICYID,POLICYNAME,PAYER_ZONE FROM PAYER_POLICY WHERE STATUS=:vSTATUS AND entitycode=:ventitycode ";
        OracleCommand cmd = new OracleCommand(query, conn);
        cmd.Parameters.Add("vSTATUS", "Active");
        cmd.Parameters.Add("@ventitycode", entitycode);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        adpt.Fill(EntityDT);
        string cachekey = entitycode + "_PayerPolicy";
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }

    public static ListItem[] GetStateName()
    {
        ListItem[] StateName = new ListItem[35];
        StateName[0] = new ListItem("Select State");
        StateName[1] = new ListItem("ANDHRA PRADESH");
        StateName[2] = new ListItem("ARUNACHAL PRADESH");
        StateName[3] = new ListItem("ASSAM");
        StateName[4] = new ListItem("BIHAR");
        StateName[5] = new ListItem("CHHATTISGARH");
        StateName[6] = new ListItem("GUJARAT");
        StateName[7] = new ListItem("HARYANA");
        StateName[8] = new ListItem("HIMACHAL PRADESH");
        StateName[9] = new ListItem("JAMMU AND KASHMIR");
        StateName[10] = new ListItem("JHARKHAND");
        StateName[11] = new ListItem("KARNATAKA");
        StateName[12] = new ListItem("KERALA");
        StateName[13] = new ListItem("MADHYA PRADESH");
        StateName[14] = new ListItem("MAHARASHTRA");
        StateName[15] = new ListItem("MANIPUR");
        StateName[16] = new ListItem("MEGHALAYA");
        StateName[17] = new ListItem("MIZORAM");
        StateName[18] = new ListItem("NAGALAND");
        StateName[19] = new ListItem("ORISSA");
        StateName[20] = new ListItem("PUNJAB");
        StateName[21] = new ListItem("RAJASTHAN");
        StateName[22] = new ListItem("SIKKIM");
        StateName[23] = new ListItem("TAMIL NADU");
        StateName[24] = new ListItem("TRIPURA");
        StateName[25] = new ListItem("UTTAR PRADESH");
        StateName[26] = new ListItem("UTTRANCHAL");
        StateName[27] = new ListItem("WEST BENGAL");
        StateName[28] = new ListItem("ANDAMAN AND NICOBAR");
        StateName[29] = new ListItem("DADRA & NAGAR HAVELI");
        StateName[30] = new ListItem("DAMAN & DIU");
        StateName[31] = new ListItem("GOA");
        StateName[32] = new ListItem("LAKSHADWEEP");
        StateName[33] = new ListItem("PONDICHERRY");
        StateName[34] = new ListItem("CHANDIGARH");
        return StateName;
    }

    public static ListItem[] GetTATPreauth()
    {
        ListItem[] TATPreauth = new ListItem[6];

        TATPreauth[0] = new ListItem("Select PreAuth TAT");
        TATPreauth[1] = new ListItem("0 to 2 hour", "0-2");
        TATPreauth[2] = new ListItem("2 to 4 hour", "2-4");
        TATPreauth[3] = new ListItem("4 to 6 hour", "4-6");
        TATPreauth[4] = new ListItem("6 to 10 hour", "6-10");
        TATPreauth[5] = new ListItem("> 10 hour", "10-1440");
        return TATPreauth;
    }
    public static ListItem[] GetTATClaims()
    {
        ListItem[] GetTATClaims = new ListItem[6];

        GetTATClaims[0] = new ListItem("Select Claims TAT");
        GetTATClaims[1] = new ListItem("< 7 Days", "0-7");
        GetTATClaims[2] = new ListItem("7 to 15 Days", "7-15");
        GetTATClaims[3] = new ListItem("15 to 21 Days", "15-21");
        GetTATClaims[4] = new ListItem("21 to 30 Days", "21-30");
        GetTATClaims[5] = new ListItem("> 30 Days", "30-365");
        return GetTATClaims;
    }

    public static ListItem[] GetAccType()
    {
        ListItem[] AccType = new ListItem[3];

        AccType[0] = new ListItem("Select Account Type", "0");
        AccType[1] = new ListItem("Current", "11");
        AccType[2] = new ListItem("Savings", "10");
        return AccType;
    }

    public static void getAffEntities(string entitycode, string entitytype)
    {
        string keyEntityCodeCahe = entitycode + "_AFF";
        string selectQuery = "";
        switch (entitytype)
        {
            case "H":
                selectQuery = " select tpacode,tpaname from mastertpa where tpacode in(select tpacode from affiliation where hospcode=:ventitycode) order by LOWER(tpaname) asc";
                break;
            case "T":
                selectQuery = "select hospcode,hospname from masterhospital where hospcode in(select hospcode from affiliation where tpacode=:ventitycode) order by LOWER(hospname) asc ";
                break;
        }
        if (selectQuery.Length > 5)
        {
            OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
            try
            {
                OracleCommand cmd = new OracleCommand(selectQuery, conn);
                cmd.Parameters.Add("ventitycode", entitycode);
                OracleDataAdapter oda = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                oda.Fill(dt);
                HttpRuntime.Cache.Insert(keyEntityCodeCahe, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));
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
            }
        }
    }

    public static ListItem[] GetFMStatus()
    {
        ListItem[] FMStatus = new ListItem[4];

        FMStatus[0] = new ListItem("Select Status");
        FMStatus[1] = new ListItem("PAID");
        FMStatus[2] = new ListItem("UNPAID");
        FMStatus[3] = new ListItem("CANCELLED");
        return FMStatus;
    }

    public static bool IsDate(string calender1, string calender2)
    {
        CultureInfo culture = new CultureInfo("ru-RU");
        DateTime dt;
        if ((DateTime.TryParse(calender1, culture, DateTimeStyles.None, out dt)) && (DateTime.TryParse(calender2, culture, DateTimeStyles.None, out dt)))
        {
            return true;
        }
        else
        {
            return false;
        }
    }


    public static void GetPayerVillage(string entitycode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        DataTable dt = new DataTable();
        string selectQry = "SELECT  VILLAGEID,UPPER(VILLAGENAME) VILLAGENAME FROM MASTERVILLAGETYPE  WHERE ENTITYCODE=:vENTITYCODE ORDER BY UPPER(VILLAGENAME)";
        OracleCommand cmd = new OracleCommand(selectQry, conn);
        cmd.Parameters.Add("@entitycode", entitycode);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        try
        {
            da.Fill(dt);
            string cachekey = entitycode + "EnablePayerVillage";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerVillage";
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
            cmd.Dispose();
            dt.Dispose();
            da.Dispose();
        }

    }

    public static void GetFamilyType(string entitycode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        DataTable dt = new DataTable();
        string selectQry = "SELECT  FAMILYID,UPPER(FAMILYNAME) FAMILYNAME FROM MASTERFAMILYTYPE  WHERE ENTITYCODE=:vENTITYCODE ORDER BY UPPER(FAMILYNAME)";
        OracleCommand cmd = new OracleCommand(selectQry, conn);
        cmd.Parameters.Add("@entitycode", entitycode);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        try
        {
            da.Fill(dt);
            string cachekey = entitycode + "EnablePayerFamilyType";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerFamilyType";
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
            cmd.Dispose();
            dt.Dispose();
            da.Dispose();
        }
    }

    public static void GetCardType(string entitycode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        DataTable dt = new DataTable();
        string selectQry = "SELECT  CARDID,UPPER(CARDTYPE) CARDTYPE FROM MASTERCARDTYPE  WHERE ENTITYCODE=:vENTITYCODE ORDER BY UPPER(CARDTYPE)";
        OracleCommand cmd = new OracleCommand(selectQry, conn);
        cmd.Parameters.Add("@entitycode", entitycode);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        try
        {
            da.Fill(dt);
            string cachekey = entitycode + "EnablePayerCardType";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerCardType";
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
            cmd.Dispose();
            dt.Dispose();
            da.Dispose();
        }

    }

    public static void GetPayerDistrict(string entitycode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        DataTable dt = new DataTable();
        string selectQry = "SELECT DISTRICT FROM ENTITY_DISTRICT WHERE entitycode=:ventitycode";
        OracleCommand cmd = new OracleCommand(selectQry, conn);
        cmd.Parameters.Add("@entitycode", entitycode);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        try
        {
            da.Fill(dt);
            string cachekey = entitycode + "EnablePayerDistrict";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                PowerUser.GetEntityDistrict(entitycode);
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
            cmd.Dispose();
            dt.Dispose();
            da.Dispose();
        }

    }

    public static void GetPayerInsuranceAff(string entitycode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        DataTable dt = new DataTable();
        string selectQry = "SELECT INSCOMPCODE,INSCOMPNAME FROM MASTERINSURANCECOMPANY WHERE INSCOMPCODE IN(SELECT INSCOMPCODE FROM ENTITY_INSURANCE_AFFILIATION WHERE ENTITYCODE=:vENTITYCODE)";
        OracleCommand cmd = new OracleCommand(selectQry, conn);
        cmd.Parameters.Add("@entitycode", entitycode);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        try
        {
            da.Fill(dt);
            string cachekey = entitycode + "EnablePayerInsuranceAff";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerInsuranceAff";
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
            cmd.Dispose();
            dt.Dispose();
            da.Dispose();
        }

    }

    public static void GetPayerTPAAff(string entitycode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        DataTable dt = new DataTable();
        string selectQry = "SELECT TPACODE,TPANAME FROM MASTERTPA WHERE TPACODE IN(SELECT TPACODE FROM ENTITY_TPA_AFFILIATION WHERE ENTITYCODE=:vENTITYCODE)";
        OracleCommand cmd = new OracleCommand(selectQry, conn);
        cmd.Parameters.Add("@entitycode", entitycode);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        try
        {
            da.Fill(dt);
            string cachekey = entitycode + "EnablePayerTPAAff";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerTPAAff";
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
            cmd.Dispose();
            dt.Dispose();
            da.Dispose();
        }

    }

    public static void GetGroupMaster(string entitycode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        DataTable dt = new DataTable();

        OracleDataAdapter da;

        string selectQry = "SELECT  GROUPID,GROUPNAME,GROUPDESC,ENTRYBY,TO_CHAR(ENTRYDATE,'dd/MM/yyyy HH12:MI:SS AM')ENTRYDATE  FROM GROUPMASTER  WHERE ENTITYCODE=:vENTITYCODE ORDER BY LOWER(GROUPNAME)";
        OracleCommand cmd = new OracleCommand(selectQry, conn);
        cmd.Parameters.Add("@entitycode", entitycode);
        da = new OracleDataAdapter(cmd);
        try
        {
            da.Fill(dt);
            string cachekey = entitycode + "EnablePayerGroupMaster";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerGroupMaster";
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
            cmd.Dispose();
            dt.Dispose();
            da.Dispose();
        }
    }

    public static string[] CalculateSumAssured(string policy, string memberid, string entitycode, string submittime)
    {
        string query = "";
        //if (policy.Length > 2)
        //{
        //    query = "SELECT SUMASSURED,TOTALCLAIMAMT,REMAMT FROM PAYER_MEMEBRPOLICY_INFO  WHERE entitycode=:ventitycode AND policyno=:vpolicyno";
        //}
        //else if (memberid.Length > 2)
        //{
        //    query = "SELECT SUMASSURED,TOTALCLAIMAMT,REMAMT FROM (SELECT ENTITYCODE,POLICYNO,SUMASSURED,TOTALCLAIMAMT,REMAMT, trim(SUBSTR(str, INSTR(str, '|', 1, LEVEL) + 1,INSTR(str, '|', 1, LEVEL + 1) - INSTR(str, '|', 1, LEVEL) - 1)) MEMBERIDS , LEVEL lv, lag(LEVEL, 1, 0) OVER (PARTITION BY POLICYNO ORDER BY LEVEL) lg FROM (SELECT ENTITYCODE,POLICYNO,SUMASSURED,TOTALCLAIMAMT,REMAMT,'|'||MEMBERIDS||'|' str FROM PAYER_MEMEBRPOLICY_INFO WHERE entitycode=:ventitycode AND MEMBERIDS LIKE  '%'||:vMEMBERIDS||'%') CONNECT BY INSTR(str, '|', 1, LEVEL) > 0) WHERE lv != lg AND MEMBERIDS=:vMEMBERIDS";

        //}      

        query = " SELECT c.SUMASSURED,TOTALCLAIMAMT,REMAMT,c.MEMBERIDS, a.policyno,b.STATUS,a.POLICY_SDATE,a.POLICY_CLOSEDATE,TOTALPREAUTHOPEN,TOTALCLAIMOPEN FROM  PAYER_MEMBDEMOGRAPHIC b,PAYER_MEMBPOLICY a,PAYER_MEMEBRPOLICY_INFO c WHERE a.MEMBERID=b.MEMBERID AND b.entitycode=c.entitycode AND c.policyno=a.policyno AND b.entitycode=:ventitycode AND (c.policyno=:vpolicyno OR b.memberid=:vmemberid)";

        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        OracleCommand cmd1 = new OracleCommand(query, conn);
        decimal[] retvalue = new decimal[3] { 0, 0, 0 };

        string[] retvalue1 = new string[6] { "", "0", "0", "0", "0", "0" };

        if (query.Length > 10)
        {
            //if (policy.Length > 2)
            //{
            //    cmd1.Parameters.Add("ventitycode", entitycode);
            //    cmd1.Parameters.Add("vpolicy", policy);
            //}
            //else if (memberid.Length > 2)
            //{
            //    cmd1.Parameters.Add("ventitycode", entitycode);
            //    cmd1.Parameters.Add("vmemberid", memberid);
            //    cmd1.Parameters.Add("vmemberid", memberid);
            //}

            cmd1.Parameters.Add("ventitycode", entitycode);
            cmd1.Parameters.Add("vpolicy", policy);
            cmd1.Parameters.Add("vmemberid", memberid);

            OracleDataAdapter da1 = new OracleDataAdapter(cmd1);
            DataTable dt1 = new DataTable();
            try
            {
                da1.Fill(dt1);

                decimal Pol_SummAssured = 0;
                decimal Rem_Amt = 0;
                decimal total_claimAmt = 0;
                string isvalidmember = "No";

                string status = "";
                string policy_start = "";
                string policy_end = "";
                string preauthopen = "";
                string claimopen = "";

                if (dt1.Rows.Count > 0)
                {
                    decimal.TryParse(Convert.ToString(dt1.Rows[0].ItemArray.GetValue(0)), out Pol_SummAssured);
                    decimal.TryParse(Convert.ToString(dt1.Rows[0].ItemArray.GetValue(1)), out total_claimAmt);
                    decimal.TryParse(Convert.ToString(dt1.Rows[0].ItemArray.GetValue(2)), out Rem_Amt);

                    status = Convert.ToString(dt1.Rows[0].ItemArray.GetValue(5));
                    policy_start = Convert.ToString(dt1.Rows[0].ItemArray.GetValue(6));
                    policy_end = Convert.ToString(dt1.Rows[0].ItemArray.GetValue(7));
                    preauthopen = Convert.ToString(dt1.Rows[0].ItemArray.GetValue(8));
                    claimopen = Convert.ToString(dt1.Rows[0].ItemArray.GetValue(9));
                    string[] memberlist = Convert.ToString(dt1.Rows[0].ItemArray.GetValue(3)).Split('|');
                    for (int i = 0; i < memberlist.Length; i++)
                    {
                        if (memberlist[i] == memberid)
                        {
                            if (status == "Active")
                            {
                                DateTime subtime = new DateTime();
                                DateTime polstartdate = new DateTime();
                                DateTime polenddate = new DateTime();

                                DateTime.TryParse(submittime, out subtime);
                                DateTime.TryParse(policy_start, out polstartdate);
                                DateTime.TryParse(policy_end, out polenddate);

                                if (subtime >= polstartdate && subtime <= polenddate.AddDays(1))
                                {
                                    isvalidmember = "Yes" + " - " + "Live";
                                }
                                else
                                {
                                    isvalidmember = "Yes" + " - " + "Expired(" + polenddate.ToString("dd/MM/yyyy") + ")";
                                }
                            }
                            break;
                        }
                    }
                }

                retvalue1[0] = isvalidmember;
                retvalue1[1] = Convert.ToString(Pol_SummAssured);
                retvalue1[2] = Convert.ToString(total_claimAmt);
                retvalue1[3] = Convert.ToString(Pol_SummAssured - total_claimAmt);
                retvalue1[4] = preauthopen;
                retvalue1[5] = claimopen;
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
                cmd1.Dispose();
                da1.Dispose();
                dt1.Dispose();
            }


        }
        return retvalue1;
    }

    public static void CreateRoomTypeMasterCache(string entityCode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string selectQry = "SELECT a.ROOMTYPE,b.ENTITYNAME FROM ROOMTYPEMASTER a,HSENTITY_VIEW b WHERE a.ENTITYCODE=b.ENTITYCODE and a.ENTITYCODE=:vENTITYCODE ORDER BY ROOMTYPE";
        OracleCommand cmd = new OracleCommand(selectQry, conn);
        cmd.Parameters.Add("@vENTITYCODE", entityCode);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        string Cachekey = entityCode + "Enable_RoomtypeMaster";
        if (dt.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(Cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            string cachekey1 = entityCode + "_RoomtypeMaster";
            HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        else
        {
            HttpRuntime.Cache.Insert(Cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }

    public static void CreateClaimsAdjudicationEnableCache(string entityCode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string selectQry = "SELECT VSTATUS FROM ENTITY_CLAIMADJUDI_ENGINE WHERE ENTITYCODE=:vENTITYCODE";

        OracleCommand cmd = new OracleCommand(selectQry, conn);
        cmd.Parameters.Add("@vENTITYCODE", entityCode);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string claimEnable = "N";
        string Cachekey = entityCode + "_ClaimsAdjudicationEnable";
        if (dt.Rows.Count > 0)
        {
            claimEnable = Convert.ToString(dt.Rows[0].ItemArray.GetValue(0));
        }

        HttpRuntime.Cache.Insert(Cachekey, claimEnable, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void GetPayerPolicyAgents(string entitycode)
    {       
        DataTable EntityDT = new DataTable();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        string query = "SELECT AGENTID,AGENT_NAME,BRANCH_ZONE,BRANCH_CODE  FROM PAYER_AGENT WHERE ENTITYCODE=:vENTITYCODE and STATUS=:vstatus";
        OracleCommand cmd = new OracleCommand(query, conn);
        cmd.Parameters.Add("@ventitycode", entitycode);
        cmd.Parameters.Add("vSTATUS", "Active");
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        adpt.Fill(EntityDT);
        string cachekey = entitycode + "_PayerPolicyAgents";
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }

    public static void GetEntityCorporateCache(string entityCode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        
        string sql = "SELECT CORPCODE,CORPNAME FROM CORPORATE_ENTITY WHERE ENTITYCODE=:vENTITYCODE ORDER BY LOWER(CORPNAME)";
        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entityCode);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        try
        {
            adpt.Fill(dt);

            cmd.Dispose();
            adpt.Dispose();
            DataRow dRow = dt.NewRow();
            dRow["CORPCODE"] = "0";
            dRow["CORPNAME"] = "Select Corporate";
            dt.Rows.InsertAt(dRow, 0);
            string cachekey = entityCode + "EnableEntityCorporate";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                cachekey = "EntityCorporate_" + entityCode;
                HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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
            cmd.Dispose();
            dt.Dispose();
            adpt.Dispose();
        }

    }

    
    public static void GetEntityTaluk(string entitycode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        DataTable dt = new DataTable();
        string selectQry = "SELECT Talukname FROM ENTITY_TALUK WHERE entitycode=:vENTITYCODE order by Talukname";
        OracleCommand cmd = new OracleCommand(selectQry, conn);
        cmd.Parameters.Add("@entitycode", entitycode);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        try
        {
            da.Fill(dt);
            string cachekey = entitycode + "EnablePayerTaluk";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerTaluk";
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
            cmd.Dispose();
            dt.Dispose();
            da.Dispose();
        }

    }

    public static bool GetYeshswiniTPACode(string entitycodeY)
    {
        string[] tpacode = { "T_15020", "T_15080" };
        bool ret_value = false;
        for (int i = 0; i < tpacode.Length; i++)
        {
            if (entitycodeY == tpacode[i])
            {
                ret_value = true;
                break;
            }
        }
        return ret_value;
    }

    public static void GetEnablePayerFieldDoctor(string entityCode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);

        string sql = "SELECT FIELDDOCID,DOCNAME FROM MASTER_FIELDDOCTOR WHERE entitycode=:ventitycode AND STATUS='Y'";
        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entityCode);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        try
        {
            adpt.Fill(dt);
            cmd.Dispose();
            adpt.Dispose();
            string cachekey = entityCode + "EnablePayerFieldDoctor";
            if (dt.Rows.Count > 1)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);                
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
            cmd.Dispose();
            dt.Dispose();
            adpt.Dispose();
        }

    }

    public static void GetDistrictMapper(string entityCode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);

        string sql = "SELECT * FROM DISTRICT_MAPPER WHERE entitycode=:vENTITYCODE ";
        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entityCode);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        try
        {
            adpt.Fill(dt);
            cmd.Dispose();
            adpt.Dispose();
            string cachekey = entityCode + "EnableDistrictMapper";           
            if (dt.Rows.Count > 1)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                cachekey = entityCode + "DistrictMapper";
                HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);            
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
            cmd.Dispose();
            dt.Dispose();
            adpt.Dispose();
        }

    }

    public static void PreauthClaimLockCache(string entitycode)
    {
        string SqlQuery = "select PREAUTH,CLAIMS from PPN_CLAIMLOCK where entitycode=?";
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        OleDbCommand cmd = new OleDbCommand(SqlQuery, conn);
        cmd.Parameters.AddWithValue("ventitycode", entitycode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        da.Dispose();
        if (dt.Rows.Count > 0)
        { }
        else
        {
            DataRow row = dt.NewRow();
            row["PREAUTH"] = 10;
            row["CLAIMS"] = 10;
            dt.Rows.Add(row);
        }
        string cachkey = entitycode + "PrauthClaimLock";
        HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);

    }

    public static void GetAgingMaster(string entitycode)
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        DataTable dt = new DataTable();
        OleDbDataAdapter da;

        string selectQry = "select * from PAYER_AGINGMASTER where ENTITYCODE=?";
        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("@entitycode", entitycode);
        da = new OleDbDataAdapter(cmd);
        try
        {
            da.Fill(dt);
            string cachekey = entitycode + "EnableAgingMaster";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_AgingMaster";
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
            cmd.Dispose();
            dt.Dispose();
            da.Dispose();
        }

    }


    public static void GetPenaltyMaster(string entitycode)
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        DataTable dt = new DataTable();

        OleDbDataAdapter da;

        string selectQry = "SELECT  A.POLICYID,B.POLICYNAME,DELAYSTARTRANGE,DELAYENDRANGE,PENALTY,UPDATEDBY,TO_CHAR(UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME  FROM MASTERPENALTY A ,PAYER_POLICY B  WHERE A.POLICYID=B.POLICYID AND A.ENTITYCODE=?  "+
                           " UNION SELECT  A.POLICYID ,'All' POLICYNAME , DELAYSTARTRANGE,DELAYENDRANGE,PENALTY,UPDATEDBY,TO_CHAR(UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME  FROM MASTERPENALTY A   WHERE  A.ENTITYCODE=? AND A.POLICYID='0' ";
        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("@entitycode", entitycode);
        cmd.Parameters.AddWithValue("@entitycode", entitycode);
        da = new OleDbDataAdapter(cmd);
        try
        {
           da.Fill(dt);
           string cachekey = entitycode + "EnablePenaltyMaster";
           
           string cachekey1 = entitycode + "_PenaltyMaster";
           HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        
        }
        catch (Exception ex)
        { }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            cmd.Dispose();
            dt.Dispose();
            da.Dispose();
        }
    }

}
