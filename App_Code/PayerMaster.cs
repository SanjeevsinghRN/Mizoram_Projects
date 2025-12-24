using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

/// <summary>
/// Summary description for PolicyPremium
/// </summary>
public class PayerMaste
{
    #region PRIVATE FIELD
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    #endregion 

    #region CONSTRUCTOR
    public PayerMaste()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region METHODS
    public void GetInsCompany_INSPolicy(string entitycode,string insCompCode)
    {
        DataTable EntityDT = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string query = "SELECT POLICYID,POLICYNAME,PAYER_ZONE,INSCOMP_CODE,SUM_ASSURED,to_char(POLICY_SDATE,'dd/MM/yyyy') POLICY_SDATE,to_char(POLICY_EDATE,'dd/MM/yyyy') POLICY_EDATE  FROM PAYER_POLICY WHERE INSCOMP_CODE=? ORDER BY POLICYNAME";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@vINSCompCode", insCompCode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(EntityDT);
            string Cachekey = "Enable_" + insCompCode + "_INSPayerPolicy";
                if(EntityDT.Rows.Count > 0)
                {
                    HttpRuntime.Cache.Insert(Cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                    string cachekey1 = insCompCode + "_INSPayerPolicy";
                    HttpRuntime.Cache.Insert(cachekey1, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                }
                else
                {
                    HttpRuntime.Cache.Insert(Cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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
            cmd.Dispose();
            EntityDT.Dispose();
            adpt.Dispose();
        }
    }

    public void GetFamilyPermiumMaster(string entitycode, string entitytype)
    {
        DataTable dt = new DataTable();
        OleDbDataAdapter da = null ;
        string selectQry = "";
        if (entitytype == "T")
        {
            selectQry = "SELECT A.ENTITYCODE,A.INSCOMP_CODE,B.INSCOMPNAME,A.POLICYID,C.POLICYNAME,A.FAMILY_TYPE,D.FAMILYNAME,A.FAMILY_MEMBERS,A.PREMIUM_FREQUENCY,A.PREMIUM_AMT,A.SUM_ASSURED,TO_CHAR(A.DATE_FROM,'dd/MM/yyyy HH12:MI:SS AM')DATE_FROM,TO_CHAR(A.DATE_TO,'dd/MM/yyyy HH12:MI:SS AM')DATE_TO,A.UPDATEDBY,TO_CHAR(A.UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME FROM FAMILY_PREMIUM_CALCULATER A INNER JOIN MASTERINSURANCECOMPANY B ON A.INSCOMP_CODE=B.INSCOMPCODE LEFT OUTER JOIN PAYER_POLICY C ON A.POLICYID = C.POLICYID LEFT OUTER JOIN MASTERFAMILYTYPE D ON A.FAMILY_TYPE =D.FAMILYID WHERE A.ENTITYCODE=? AND(A.INSCOMP_CODE !='0' AND A.POLICYID !='0' AND A.FAMILY_TYPE !='0') " +
                                         " UNION SELECT A.ENTITYCODE,A.INSCOMP_CODE,'ALL' INSCOMPNAME, A.POLICYID,'ALL' POLICYNAME,A.FAMILY_TYPE,'ALL' FAMILYNAME,A.FAMILY_MEMBERS,A.PREMIUM_FREQUENCY,A.PREMIUM_AMT,A.SUM_ASSURED,TO_CHAR(A.DATE_FROM,'dd/MM/yyyy HH12:MI:SS AM')DATE_FROM,TO_CHAR(A.DATE_TO,'dd/MM/yyyy HH12:MI:SS AM')DATE_TO,A.UPDATEDBY,TO_CHAR(A.UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME FROM FAMILY_PREMIUM_CALCULATER A  WHERE  A.ENTITYCODE=? AND  A.INSCOMP_CODE='0' AND A.POLICYID='0' AND A.FAMILY_TYPE='0'" +
                                         " UNION SELECT A.ENTITYCODE,A.INSCOMP_CODE,'ALL' INSCOMPNAME,A.POLICYID,'ALL' POLICYNAME,A.FAMILY_TYPE,D.FAMILYNAME,A.FAMILY_MEMBERS,A.PREMIUM_FREQUENCY,A.PREMIUM_AMT,A.SUM_ASSURED,TO_CHAR(A.DATE_FROM,'dd/MM/yyyy HH12:MI:SS AM')DATE_FROM,TO_CHAR(A.DATE_TO,'dd/MM/yyyy HH12:MI:SS AM')DATE_TO,A.UPDATEDBY,TO_CHAR(A.UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME FROM FAMILY_PREMIUM_CALCULATER A INNER JOIN MASTERFAMILYTYPE D ON A.FAMILY_TYPE =D.FAMILYID WHERE A.ENTITYCODE=? AND A.POLICYID='0' AND A.INSCOMP_CODE='0'" +
                                         " UNION SELECT A.ENTITYCODE,A.INSCOMP_CODE,B.INSCOMPNAME,A.POLICYID,'ALL' POLICYNAME,A.FAMILY_TYPE,'ALL' FAMILYNAME,A.FAMILY_MEMBERS,A.PREMIUM_FREQUENCY,A.PREMIUM_AMT,A.SUM_ASSURED,TO_CHAR(A.DATE_FROM,'dd/MM/yyyy HH12:MI:SS AM')DATE_FROM,TO_CHAR(A.DATE_TO,'dd/MM/yyyy HH12:MI:SS AM')DATE_TO,A.UPDATEDBY,TO_CHAR(A.UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME FROM FAMILY_PREMIUM_CALCULATER A INNER JOIN MASTERINSURANCECOMPANY B ON A.INSCOMP_CODE=B.INSCOMPCODE WHERE A.ENTITYCODE=? AND A.POLICYID='0' AND A.FAMILY_TYPE='0'" +
                                         "UNION SELECT A.ENTITYCODE,A.INSCOMP_CODE,B.INSCOMPNAME,A.POLICYID,'ALL' POLICYNAME,A.FAMILY_TYPE, D.FAMILYNAME,A.FAMILY_MEMBERS,A.PREMIUM_FREQUENCY,A.PREMIUM_AMT,A.SUM_ASSURED,TO_CHAR(A.DATE_FROM,'dd/MM/yyyy HH12:MI:SS AM')DATE_FROM,TO_CHAR(A.DATE_TO,'dd/MM/yyyy HH12:MI:SS AM')DATE_TO,A.UPDATEDBY,TO_CHAR(A.UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME FROM FAMILY_PREMIUM_CALCULATER A INNER JOIN MASTERINSURANCECOMPANY B ON A.INSCOMP_CODE=B.INSCOMPCODE INNER JOIN MASTERFAMILYTYPE D ON A.FAMILY_TYPE =D.FAMILYID WHERE A.ENTITYCODE=? AND A.POLICYID='0'"+
                                         "UNION SELECT A.ENTITYCODE,A.INSCOMP_CODE,B.INSCOMPNAME,A.POLICYID,C.POLICYNAME,A.FAMILY_TYPE,'ALL' FAMILYNAME,A.FAMILY_MEMBERS,A.PREMIUM_FREQUENCY,A.PREMIUM_AMT,A.SUM_ASSURED,TO_CHAR(A.DATE_FROM,'dd/MM/yyyy HH12:MI:SS AM')DATE_FROM,TO_CHAR(A.DATE_TO,'dd/MM/yyyy HH12:MI:SS AM')DATE_TO,A.UPDATEDBY,TO_CHAR(A.UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME FROM FAMILY_PREMIUM_CALCULATER A INNER JOIN MASTERINSURANCECOMPANY B ON A.INSCOMP_CODE=B.INSCOMPCODE RIGHT OUTER JOIN PAYER_POLICY C ON A.POLICYID = C.POLICYID  WHERE  A.ENTITYCODE=? AND  A.FAMILY_TYPE='0'";
                                        
        }
        if (entitytype == "I")
        {
            selectQry = "SELECT A.ENTITYCODE,A.INSCOMP_CODE,B.INSCOMPNAME,A.POLICYID,C.POLICYNAME,A.FAMILY_TYPE,D.FAMILYNAME,A.FAMILY_MEMBERS,A.PREMIUM_FREQUENCY,A.PREMIUM_AMT,A.SUM_ASSURED,TO_CHAR(A.DATE_FROM,'dd/MM/yyyy HH12:MI:SS AM')DATE_FROM,TO_CHAR(A.DATE_TO,'dd/MM/yyyy HH12:MI:SS AM')DATE_TO,A.UPDATEDBY,TO_CHAR(A.UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME FROM FAMILY_PREMIUM_CALCULATER A INNER JOIN MASTERINSURANCECOMPANY B ON A.INSCOMP_CODE=B.INSCOMPCODE LEFT OUTER JOIN PAYER_POLICY C ON A.POLICYID = C.POLICYID LEFT OUTER JOIN MASTERFAMILYTYPE D ON A.FAMILY_TYPE =D.FAMILYID WHERE A.ENTITYCODE=? AND(A.INSCOMP_CODE !='0' AND A.POLICYID !='0' AND A.FAMILY_TYPE !='0') " +
                                      " UNION SELECT A.ENTITYCODE,A.INSCOMP_CODE,B.INSCOMPNAME,A.POLICYID,'ALL' POLICYNAME,A.FAMILY_TYPE,'ALL' FAMILYNAME,A.FAMILY_MEMBERS,A.PREMIUM_FREQUENCY,A.PREMIUM_AMT,A.SUM_ASSURED,TO_CHAR(A.DATE_FROM,'dd/MM/yyyy HH12:MI:SS AM')DATE_FROM,TO_CHAR(A.DATE_TO,'dd/MM/yyyy HH12:MI:SS AM')DATE_TO,A.UPDATEDBY,TO_CHAR(A.UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME FROM FAMILY_PREMIUM_CALCULATER A INNER JOIN MASTERINSURANCECOMPANY B ON A.INSCOMP_CODE=B.INSCOMPCODE WHERE A.ENTITYCODE=? AND A.POLICYID='0' AND A.FAMILY_TYPE='0'" +
                                      " UNION SELECT A.ENTITYCODE,A.INSCOMP_CODE,B.INSCOMPNAME,A.POLICYID,C.POLICYNAME,A.FAMILY_TYPE,'ALL' FAMILYNAME,A.FAMILY_MEMBERS,A.PREMIUM_FREQUENCY,A.PREMIUM_AMT,A.SUM_ASSURED,TO_CHAR(A.DATE_FROM,'dd/MM/yyyy HH12:MI:SS AM')DATE_FROM,TO_CHAR(A.DATE_TO,'dd/MM/yyyy HH12:MI:SS AM')DATE_TO,A.UPDATEDBY,TO_CHAR(A.UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME FROM FAMILY_PREMIUM_CALCULATER A INNER JOIN MASTERINSURANCECOMPANY B ON A.INSCOMP_CODE=B.INSCOMPCODE INNER JOIN PAYER_POLICY C ON A.POLICYID = C.POLICYID  WHERE  A.ENTITYCODE=? AND  A.FAMILY_TYPE='0'" +
                                     " UNION SELECT A.ENTITYCODE,A.INSCOMP_CODE,B.INSCOMPNAME,A.POLICYID,'ALL' POLICYNAME,A.FAMILY_TYPE, D.FAMILYNAME,A.FAMILY_MEMBERS,A.PREMIUM_FREQUENCY,A.PREMIUM_AMT,A.SUM_ASSURED,TO_CHAR(A.DATE_FROM,'dd/MM/yyyy HH12:MI:SS AM')DATE_FROM,TO_CHAR(A.DATE_TO,'dd/MM/yyyy HH12:MI:SS AM')DATE_TO,A.UPDATEDBY,TO_CHAR(A.UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME FROM FAMILY_PREMIUM_CALCULATER A INNER JOIN MASTERINSURANCECOMPANY B ON A.INSCOMP_CODE=B.INSCOMPCODE INNER JOIN MASTERFAMILYTYPE D ON A.FAMILY_TYPE =D.FAMILYID WHERE A.ENTITYCODE=? AND A.POLICYID='0'";
									 
        }

        OleDbCommand cmd = new OleDbCommand(selectQry, conn);

        if (entitytype == "T")
        {
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
        }
        if (entitytype == "I")
        {
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
        }

        da = new OleDbDataAdapter(cmd);
        try
        {
            da.Fill(dt);
            string cachekey = entitycode + "_FamilyPremiumMaster";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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
            cmd.Dispose();
            dt.Dispose();
            da.Dispose();
        }
    }

    public void GetMemberPermiumMaster(string entitycode)
    {
        DataTable dt = new DataTable();
        OleDbDataAdapter da;
        string selectQry = " SELECT A.ENTITYCODE,A.INSCOMP_CODE,B.INSCOMPNAME,A.POLICYID,C.POLICYNAME,A.RELATION,A.AGE1,A.AGE2,A.PREMIUM_FREQUENCY,A.BENEFITRULEID,D.RULENAME,A.PREMIUM_AMT,A.SUM_ASSURED,TO_CHAR(A.DATE_FROM,'dd/MM/yyyy HH12:MI:SS AM')DATE_FROM,TO_CHAR(A.DATE_TO,'dd/MM/yyyy HH12:MI:SS AM')DATE_TO,A.UPDATEDBY,TO_CHAR(A.UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME FROM MEMBER_PREMIUM_CALCULATER A INNER JOIN MASTERINSURANCECOMPANY B ON A.INSCOMP_CODE=B.INSCOMPCODE LEFT OUTER JOIN PAYER_POLICY C ON A.POLICYID = C.POLICYID LEFT OUTER JOIN PPN_CLAIMVALIDATION_RULES D ON A.BENEFITRULEID =D.RULEID WHERE A.ENTITYCODE=? AND(A.INSCOMP_CODE !='0' AND A.POLICYID !='0' AND A.BENEFITRULEID !='0') " +
                           " UNION SELECT A.ENTITYCODE,A.INSCOMP_CODE,'ALL' INSCOMPNAME,A.POLICYID,'ALL' POLICYNAME,A.RELATION,A.AGE1,A.AGE2,A.PREMIUM_FREQUENCY,A.BENEFITRULEID,'ALL' RULENAME,A.PREMIUM_AMT,A.SUM_ASSURED,TO_CHAR(A.DATE_FROM,'dd/MM/yyyy HH12:MI:SS AM')DATE_FROM,TO_CHAR(A.DATE_TO,'dd/MM/yyyy HH12:MI:SS AM')DATE_TO,A.UPDATEDBY,TO_CHAR(A.UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME FROM MEMBER_PREMIUM_CALCULATER A WHERE A.ENTITYCODE=? AND A.INSCOMP_CODE='0' AND A.POLICYID ='0' AND A.BENEFITRULEID ='0' " +
                           " UNION SELECT A.ENTITYCODE,A.INSCOMP_CODE,B.INSCOMPNAME,A.POLICYID,'ALL' POLICYNAME,A.RELATION,A.AGE1,A.AGE2,A.PREMIUM_FREQUENCY,A.BENEFITRULEID,'ALL' RULENAME,A.PREMIUM_AMT,A.SUM_ASSURED,TO_CHAR(A.DATE_FROM,'dd/MM/yyyy HH12:MI:SS AM')DATE_FROM,TO_CHAR(A.DATE_TO,'dd/MM/yyyy HH12:MI:SS AM')DATE_TO,A.UPDATEDBY,TO_CHAR(A.UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME FROM MEMBER_PREMIUM_CALCULATER A INNER JOIN MASTERINSURANCECOMPANY B ON A.INSCOMP_CODE=B.INSCOMPCODE WHERE A.ENTITYCODE=? AND A.POLICYID='0' AND A.BENEFITRULEID ='0' " +
                           " UNION SELECT A.ENTITYCODE,A.INSCOMP_CODE,B.INSCOMPNAME,A.POLICYID,C.POLICYNAME,A.RELATION,A.AGE1,A.AGE2,A.PREMIUM_FREQUENCY,A.BENEFITRULEID,'ALL' RULENAME,A.PREMIUM_AMT,A.SUM_ASSURED,TO_CHAR(A.DATE_FROM,'dd/MM/yyyy HH12:MI:SS AM')DATE_FROM,TO_CHAR(A.DATE_TO,'dd/MM/yyyy HH12:MI:SS AM')DATE_TO,A.UPDATEDBY,TO_CHAR(A.UPDATEDTIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATEDTIME FROM MEMBER_PREMIUM_CALCULATER A INNER JOIN MASTERINSURANCECOMPANY B ON A.INSCOMP_CODE=B.INSCOMPCODE INNER JOIN PAYER_POLICY C ON A.POLICYID = C.POLICYID WHERE A.ENTITYCODE=? AND A.BENEFITRULEID ='0' ";
        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("@entitycode", entitycode);
        cmd.Parameters.AddWithValue("@entitycode", entitycode);
        cmd.Parameters.AddWithValue("@entitycode", entitycode);
        cmd.Parameters.AddWithValue("@entitycode", entitycode);
        da = new OleDbDataAdapter(cmd);
        try
        {
            da.Fill(dt);
            string cachekey = entitycode + "_MemberPremiumMaster";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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
            cmd.Dispose();
            dt.Dispose();
            da.Dispose();
        }
    }

    public void GetRuleDetails(string policyid)
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string selectqry = "SELECT a.RULEID,b.RULENAME,a.POLICYID FROM  PAYER_POLICY_RULES a INNER JOIN PPN_CLAIMVALIDATION_RULES b ON a.RULEID=b.RULEID WHERE POLICYID=?";
        OleDbCommand cmd = new OleDbCommand(selectqry, conn);
        cmd.Parameters.AddWithValue("POLICYID", policyid);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        try
        {
            da.Fill(dt);
            string Cachekey = entitycode + "Enable_" + policyid + "_PayerVRules";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(Cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_" + policyid + "_PayerVRules";
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(Cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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

            cmd.Dispose();
            da.Dispose();
        }
    }

    public void GetAgentDetails(string entitycode)
    {

    }


    public static ListItem[] GetPremiumFrequency()
    {
        ListItem[] Frequency = new ListItem[6];
        Frequency[0] = new ListItem("Select Frequency", "0");
        Frequency[1] = new ListItem("Monthly", "1");
        Frequency[2] = new ListItem("Quarterly", "2");
        Frequency[3] = new ListItem("Half Yearly", "3");
        Frequency[4] = new ListItem("Yearly", "4");
        Frequency[5] = new ListItem("One Time", "5");
        return Frequency;
    }
    #endregion
}
