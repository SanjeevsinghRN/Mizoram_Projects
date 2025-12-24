using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

/// <summary>
/// Summary description for PayerAgent
/// </summary>
public class PayerAgent
{
    #region PRIVATE FIELD
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    OleDbCommand cmd = null;
    OleDbDataAdapter da = null;
    DataTable dt = null;
    #endregion 

    #region METHODS
    public static ListItem[] GetCardSaleType()
    {
        ListItem[] SaleType = new ListItem[3];
        SaleType[0] = new ListItem("New");
        SaleType[1] = new ListItem("Renew");
        SaleType[2] = new ListItem("Top-Up");
        return SaleType;
    }

    public void CreateAgentTypeMasterCache(string entityCode)
    {
       try
        {
            string selectQry = "SELECT AGENTTYPE,AGENTTYPEID,UPDATEDBY,TO_CHAR(UPDATETIME,'dd/MM/yyyy HH:MI:SS AM')UPDATETIME1 FROM AGENTTYPEMASTER where ENTITYCODE=? ORDER BY AGENTTYPE";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            string Cachekey = entityCode + "Enable_AgenttypeMaster";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(Cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entityCode + "_AgenttypeMaster";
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            dt.Dispose();
            da.Dispose();
        }
    }
       public void CreateSalesRepTypeMasterCache(string userid)
    {
             
        try
        {
            string selectQry = "SELECT SALEREPTYPEID,SALEREPTYPE,UPDATEDBY,TO_CHAR(UPDATETIME,'dd/MM/yyyy HH:MI:SS AM')UPDATETIME1 FROM SALEREPTYPEMASTER where UPDATEDBY=? ORDER BY SALEREPTYPE";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@vAGENTID", userid);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            string Cachekey = userid + "Enable_SalesReptypeMaster";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(Cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = userid + "_SalesReptypeMaster";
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            dt.Dispose();
            da.Dispose();
        }
    }
        public DataTable GetAGENTCARDSALENO(string vINSCOMP_CODE, string vPOLICYID, string vAGENTID)
    {
        string Qry = "";
        dt = new DataTable();
        try
        {
            Qry = "SELECT AA.POLICYCARDNO,AA.CARDPREMIUM FROM AGENTASSIGNMENT AA WHERE AA.INSCOMP_CODE=? AND AA.POLICYID=? AND SOLD='U' AND  AGENTID=? AND SYSDATE BETWEEN AA.FROMDATE  AND AA.TODATE";
            OleDbCommand cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@vINSCOMP_CODE", vINSCOMP_CODE);
            cmd.Parameters.AddWithValue("@vPOLICYID", vPOLICYID);
            cmd.Parameters.AddWithValue("@vAGENTID", vAGENTID);
            da = new OleDbDataAdapter(cmd);
            
            da.Fill(dt);
            string cachkey = "CARDSALENO_" + vAGENTID + vINSCOMP_CODE + vPOLICYID;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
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
            if (cmd != null)
            {
                cmd.Dispose();
               
            }
            da.Dispose();
        }
        return dt;
    }
    public DataTable GetSALESREP(string AGENTID)
    {
        string Qry = "";
        dt = new DataTable();
        try
        {
            Qry = "SELECT SR.SALESREP_NAME,SR.SALEREPID FROM SALESREP_MASTER  SR  LEFT OUTER JOIN  PAYER_AGENT CS ON SR.CREATEBY=CS.AGENTID WHERE AGENTID=? AND SR.STATUS='Active' ";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@vAGENTID", AGENTID);
            da = new OleDbDataAdapter(cmd);
            
            da.Fill(dt);
            string cachkey = "SALESREPS_" + AGENTID;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            da.Dispose();
        }
        return dt;
    }
    public static ListItem[] GetCardSaleType1()
    {
        ListItem[] SaleType = new ListItem[4];
        SaleType[0] = new ListItem("All", "3");
        SaleType[1] = new ListItem("New", "0");
        SaleType[2] = new ListItem("Renew", "1");
        SaleType[3] = new ListItem("Top-Up", "2");
        return SaleType;
    }

    public static ListItem[] GetPaymentMethod()
    {
        ListItem[] Payment = new ListItem[6];
        Payment[0] = new ListItem("Cash");
        Payment[1] = new ListItem("Cheque");
        Payment[2] = new ListItem("Direct Debit");
        Payment[3] = new ListItem("EFT/RTGS");
        Payment[4] = new ListItem("Credit Card");
        Payment[5] = new ListItem("Debit Card");

        return Payment;
    }

    public string GetAgentId(string Salerep)
    {
         string Qry = "";
         string repid = "";
        try
        {
            Qry = "SELECT CREATEBY FROM SALESREP_MASTER WHERE SALEREPID= ?";
            OleDbCommand cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@vSaleRepId", Salerep);
            conn.Open();
            repid = (string)cmd.ExecuteScalar();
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
       }
      return repid;
    }
    #endregion
}
