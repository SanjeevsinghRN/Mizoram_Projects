using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;  

/// <summary>
/// Summary description for AgentPayoutDAL
/// </summary>
public class AgentPayoutDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public AgentPayoutDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillPayoutPaymentDal(string agentid)
    {
        OleDbDataAdapter adpt = null;
        DataTable Agentdt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT P.TRANSACTIONID,P.AGENTID,P.INSCOMP_CODE,Q.PAYOUTAMOUNT,P.POLICYID,P.POLICYCARDNO,P.INSCOMPNAME,P.POLICYNAME,(CASE WHEN P.SALECARDTYE ='0' THEN 'New' WHEN P.SALECARDTYE ='1' THEN 'ReNew' ELSE 'TopUp' END)SALECARDTYE,TO_CHAR(P.SALE_DATE,'dd/mm/yyyy')SALE_DATE,P.SALE_DATE SALE_DATE1,(CASE WHEN P.COMMISIONTYPE='A' THEN 'Absolute' WHEN P.COMMISIONTYPE ='P' THEN '%' ELSE P.COMMISIONTYPE END)COMMISIONTYPE,DECODE(P.COMMISIONTYPE,'A',P.CARDNEWSALE,'P',(P.NETPAYABLEAMT*(P.CARDNEWSALE/100))) COMISSION,p.CARDNEWSALE,P.CARDPREMIUM,P.NETPAYABLEAMT,P.CARDNEWSALE,P.CUSTOMER_NAME,(CASE WHEN P.PAY_METHORD='0' THEN 'Cash' WHEN P.PAY_METHORD='1' THEN 'Cheque' WHEN P.PAY_METHORD ='2' THEN 'Direct Debit' WHEN P.PAY_METHORD='3' THEN 'EFT/RTGS' WHEN P.PAY_METHORD='4' THEN 'Credit Card' WHEN P.PAY_METHORD='5' THEN 'Debit Card' ELSE P.PAY_METHORD END)PAY_METHORD,P.DISCOUNT,P.TAX,P.NET_PAYABLE,P.CREDITCARDNO,P.CARDTRANID,P.EXP_DATE FROM " +
                         " (SELECT M.CUSTOMER_NAME,M.TRANSACTIONID,M.AGENTID,M.INSCOMP_CODE,M.POLICYID,M.POLICYCARDNO,M.CARDPREMIUM,M.NETPAYABLEAMT,M.DISCOUNT,M.TAX,M.NET_PAYABLE,M.PAY_METHORD,M.SALE_DATE,M.CREDITCARDNO,M.CARDTRANID,M.EXP_DATE,M.POLICYNAME ,M.INSCOMPNAME,DECODE(M.SALECARDTYPE,NULL,N.SALECARDTYE,M.SALECARDTYPE) SALECARDTYE ,DECODE(M.CARDNEWSALE,NULL,N.CARDNEWSALE,M.CARDNEWSALE) CARDNEWSALE,DECODE(M.COMMISIONTYPE,NULL,N.COMMISIONTYPE,M.COMMISIONTYPE) COMMISIONTYPE FROM (SELECT T.*,R.SALECARDTYE,R.COMMISIONTYPE,R.CARDNEWSALE FROM (SELECT A.TRANSACTIONID,A.CUSTOMER_NAME,A.AGENTID,A.INSCOMP_CODE,A.POLICYID,A.CARDPREMIUM,A.POLICYCARDNO,A.SALECARDTYPE,A.NETPAYABLEAMT,A.DISCOUNT,A.TAX,A.NET_PAYABLE,A.PAY_METHORD,A.SALE_DATE,A.CREDITCARDNO,A.CARDTRANID,A.EXP_DATE,B.POLICYNAME ,C.INSCOMPNAME FROM AGENT_CARDSALETRANSACTION A LEFT OUTER JOIN PAYER_POLICY B ON A.POLICYID =B.POLICYID LEFT OUTER JOIN MASTERINSURANCECOMPANY C ON A.INSCOMP_CODE=C.INSCOMPCODE WHERE A.AGENTID=?)T " +
                          " LEFT OUTER JOIN (SELECT R.SALECARDTYE ,R.CARDNEWSALE,R.COMMISIONTYPE,R.POLICYID,R.AGENTID,R.INSURANCECOMP,R.FROMDATE,R.TODATE FROM CARDSALEPAYOUTRULES R)R ON (T.AGENTID=R.AGENTID AND T.INSCOMP_CODE= R.INSURANCECOMP AND T.POLICYID=R.POLICYID AND R.SALECARDTYE=T.SALECARDTYPE AND T.SALE_DATE BETWEEN R.FROMDATE AND R.TODATE ))M LEFT OUTER JOIN (SELECT R.SALECARDTYE ,R.CARDNEWSALE,R.COMMISIONTYPE,R.POLICYID,R.AGENTID,R.INSURANCECOMP,R.FROMDATE,R.TODATE FROM CARDSALEPAYOUTRULES R WHERE SALECARDTYE='3' )N ON (M.AGENTID=N.AGENTID AND M.INSCOMP_CODE= N.INSURANCECOMP AND M.POLICYID=N.POLICYID AND M.SALECARDTYE IS NULL AND M.SALE_DATE BETWEEN N.FROMDATE AND N.TODATE))P LEFT OUTER JOIN AGENTPAIDAMOUNT Q ON P.TRANSACTIONID=Q.TRANSACTIONID ORDER BY TRANSACTIONID desc "; 
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vAgentid", agentid);
            Agentdt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(Agentdt);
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
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
        }
        return Agentdt;
    }
    public void AgentpaidamountDal(AgentPaidAmount AGENTPAID, string userid)
    {
        OleDbCommand cmd=null;
        try
        {
            cmd = new OleDbCommand();
            cmd.Connection = conn;
            cmd.CommandText = "AGENTPAYOUTUPDATEAMOUNT";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vTRANSACTIONID",AGENTPAID.TRANSID);
            cmd.Parameters.AddWithValue("@vAGENTID",AGENTPAID.AGENTID);
            cmd.Parameters.AddWithValue("@vPOLICYCARDNO",AGENTPAID.POLICYCARDNO);
            cmd.Parameters.AddWithValue("@vPAYOUTAMOUNT", Convert.ToDouble(AGENTPAID.TOTALAMT));
            cmd.Parameters.AddWithValue("@vENTEREDBY", userid);
            cmd.Parameters.AddWithValue("@vENTITYCODE",AGENTPAID.ENTITYCODE);
            conn.Open();
            cmd.ExecuteNonQuery();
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
            if (cmd != null) cmd.Dispose();
        }
    }
    public void InsertPayOutComisionDal(AgentPayOutInfoBO AgentPaid)
    {
        DataTable Agentdt = null;
        OleDbCommand cmd = null;
        OleDbCommand cmd2 = null;
        try
        {
            string sql = "INSERT INTO AgentPAYOUTINFO(PAYMENTID,AGENTID,PAIDAMT,TDS,NETAMT,PAYMENTMETHOD,CHEQUE_EFT_NO,CHEQUE_EFT_DT,REMARKS,ENTRYBY,ENTRYDATE,ENTITYCODE) VALUES (SEQ_PAYERMEMBER.NEXTVAL,?,?,?,?,?,?,TO_DATE(?,'dd/MM/yyyy'),?,?,SYSDATE,?)";
            string sql2 = "UPDATE AgentTotalCommisionInfo SET PAIDAMT=NVL(PAIDAMT,0) + ? WHERE AGENTID=? AND ENTITYCODE=?";

            cmd = new OleDbCommand(sql,conn);
            cmd2 = new OleDbCommand(sql2, conn);
            cmd.Parameters.AddWithValue("vAGENTID", AgentPaid.AGENTID);
            cmd.Parameters.AddWithValue("vPAIDAMT", AgentPaid.PAIDAMT);
            cmd.Parameters.AddWithValue("vTDS", AgentPaid.TDS);
            cmd.Parameters.AddWithValue("vNETAMT", AgentPaid.NETAMT);
            cmd.Parameters.AddWithValue("vPAYMENTMETHOD", AgentPaid.PAYMENTMETHOD);
            cmd.Parameters.AddWithValue("vCHEQUE_EFT_NO", AgentPaid.CHEQUE_EFT_NO);
            cmd.Parameters.AddWithValue("vCHEQUE_EFT_DT", AgentPaid.CHEQUE_EFT_DT);
            cmd.Parameters.AddWithValue("vREMARKS", AgentPaid.REMARKS);
            cmd.Parameters.AddWithValue("vENTRYBY", AgentPaid.ENTRYBY);
            cmd.Parameters.AddWithValue("vENTITYCODE", AgentPaid.ENTITYCODE);

            cmd2.Parameters.AddWithValue("vPAIDAMT1", AgentPaid.PAIDAMT);
            cmd2.Parameters.AddWithValue("vAGENTID1", AgentPaid.AGENTID);
            cmd2.Parameters.AddWithValue("vENTITYCODE1", AgentPaid.ENTITYCODE);

            conn.Open();
            cmd.ExecuteNonQuery();
            cmd2.ExecuteNonQuery();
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
            if (cmd != null) cmd.Dispose();
            if (cmd2 != null) cmd2.Dispose();
        }
    }
    public DataTable FillPayoutComisionDal(string entityCode, string Agentid)
    {
        OleDbDataAdapter adpt = null;
        DataTable Agentdt = null;
        OleDbCommand cmd = null;
        string sql = "SELECT PAYMENTID,PAIDAMT,TDS,NETAMT,PAYMENTMETHOD,CHEQUE_EFT_NO,TO_CHAR(CHEQUE_EFT_DT,'dd/MM/yyyy') CHEQUE_EFT_DT,CASE WHEN LENGTH(REMARKS)>20 THEN SUBSTR(REMARKS,0,20)||'...' ELSE REMARKS END REMARKS,ENTRYBY,TO_CHAR(ENTRYDATE,'dd/MM/yyyy HH:MI:SS AM') ENTRYDATE FROM AgentPAYOUTINFO WHERE AGENTID=? AND ENTITYCODE=? ORDER BY ENTRYDATE DESC";
        try
        {
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vAGENTID", Agentid);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
            adpt = new OleDbDataAdapter(cmd);
            Agentdt = new DataTable();
            adpt.Fill(Agentdt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if(conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
        }
        return Agentdt;
    }
    public void InsertPayoutDal(AgentPaidAmount AgentAmount, string userid)
    {
        DataTable Agentdt = null;
        OleDbCommand cmd = null;
        OleDbCommand cmd2 = null;
       try
        {
            cmd = new OleDbCommand();
            cmd.Connection = conn;
            cmd.CommandText = "AGENTPAYOUTAMOUNT";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vTRANSACTIONID", AgentAmount.TRANSID);
            cmd.Parameters.AddWithValue("@vAGENTID", AgentAmount.AGENTID);
            cmd.Parameters.AddWithValue("@vPOLICYCARDNO", AgentAmount.POLICYCARDNO);
            cmd.Parameters.AddWithValue("@vPAYOUTAMOUNT", Convert.ToDouble(AgentAmount.TOTALAMT));
            cmd.Parameters.AddWithValue("@vENTEREDBY", userid);
            cmd.Parameters.AddWithValue("@vENTITYCODE", AgentAmount.ENTITYCODE);
            conn.Open();
            cmd.ExecuteNonQuery();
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
            if (cmd != null) cmd.Dispose();
        }
    }
    #endregion
}
