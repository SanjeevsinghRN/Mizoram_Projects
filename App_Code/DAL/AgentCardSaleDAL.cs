using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Data.OleDb;
using System.Globalization;

/// <summary>
/// Summary description for AgentCardSaleDAL
/// </summary>
public class AgentCardSaleDAL
{ 
   #region PRIVATE FIELDS  
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    CultureInfo culture = new CultureInfo("ru-RU");
     int DateInterval = 30;
      #endregion

    #region CONSTRUCTOR
    public AgentCardSaleDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS

    public void InsertNewCardSalesDetails(CardSalesBO CSB0, string Flag)
    {
        OleDbCommand Cmd = null;

        try
        {
            Cmd = new OleDbCommand("UPDATEAGENTCARDDETAILS", conn);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@vFlag", Flag);
            Cmd.Parameters.AddWithValue("@vCUSTOMER_NAME", CSB0._CUSTOMER_NAME);
            Cmd.Parameters.AddWithValue("@vCUSTOMER_MOB", CSB0._CUSTOMER_MOB);
            Cmd.Parameters.AddWithValue("@vCUSTOMER_ADD", CSB0._CUSTOMER_ADD);
            Cmd.Parameters.AddWithValue("@vCUSTOMER_EMAIL", CSB0._CUSTOMER_EMAIL);
            Cmd.Parameters.AddWithValue("@vENTITYCODE", CSB0._ENTITYCODE);
            Cmd.Parameters.AddWithValue("@vAGENTID", CSB0._AGENTID);
            Cmd.Parameters.AddWithValue("@vINSCOMP_CODE ", CSB0._INSCOMP_CODE);
            Cmd.Parameters.AddWithValue("@vPOLICYID", CSB0._POLICYID);
            Cmd.Parameters.AddWithValue("@vCARDPREMIUM ", CSB0._CARDPREMIUM);
            Cmd.Parameters.AddWithValue("@vPOLICYCARDNO", CSB0._POLICYCARDNO);
            Cmd.Parameters.AddWithValue("@vSALECARDTYPE", CSB0._SALECARDTYPE);
            Cmd.Parameters.AddWithValue("@vDISCOUNT", CSB0._DISCOUNT);
            Cmd.Parameters.AddWithValue("@vTAX", CSB0._TAX);
            Cmd.Parameters.AddWithValue("@vNET_PAYABLE", CSB0._NET_PAYABLE);
            Cmd.Parameters.AddWithValue("@vPAY_METHORD", CSB0._PAY_METHORD);
            Cmd.Parameters.AddWithValue("@vSALE_DATE", Convert.ToDateTime(CSB0._SALE_DATE, culture));
            Cmd.Parameters.AddWithValue("@vSALE_REP_id", CSB0._SALE_REP_ID);
            Cmd.Parameters.AddWithValue("@vcREDITCARDNO", CSB0._CREDITCARDNO);
            Cmd.Parameters.AddWithValue("@vCARDTRANID", CSB0._CARDTRANID);
            if (CSB0._EXP_DATE != "")
            {
                Cmd.Parameters.AddWithValue("@vEXP_DATE", Convert.ToDateTime(CSB0._EXP_DATE, culture));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vEXP_DATE", CSB0._EXP_DATE);
            }
            Cmd.Parameters.AddWithValue("@vSOLD", CSB0._SOLD);
            Cmd.Parameters.AddWithValue("@vBANKIFSC", CSB0._BANKIFSC);
            conn.Open();
            Cmd.ExecuteNonQuery();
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
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
        }
    }
    public DataTable FillCardSaleDetailDal(string searchstr, string AgentId)
    {
        OleDbDataAdapter adpt = null;
        DataTable Saledt = null;
        OleDbCommand cmd = null;
        string type = "string";
        string condquery = "";
        try
        {

            if (searchstr.Length > 2)
            {
                long mob;
                CultureInfo cul = new CultureInfo("ru-RU");
                if (Int64.TryParse(searchstr, out mob))
                {
                    condquery += "( AC.CUSTOMER_MOB  LIKE '%'||?||'%' OR AC.POLICYCARDNO LIKE '%'||?||'%')";
                    type = "number";
                }
                else
                {
                    condquery += "(UPPER(AC.CUSTOMER_NAME) LIKE  '%'||?||'%' OR UPPER(PP.POLICYNAME) LIKE  '%'||?||'%' OR UPPER(IC.INSCOMPNAME)  LIKE '%'||?||'%'  OR UPPER(AC.POLICYCARDNO) LIKE '%'||?||'%')";
                }
            }
            string sql = "SELECT * FROM  (SELECT AA.POLICYCARDNO,AA.SOLD,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,CARDPREMIUM,'' TRANSACTIONID,'' CUSTOMER_NAME,NULL CUSTOMER_MOB,'' CUSTOMER_ADD,'' CUSTOMER_EMAIL,'' SALECARDTYPE,NULL DISCOUNT,NULL TAX,NULL NET_PAYABLE,'' PAY_METHORD,NULL SALE_DATE,'' SALE_REP_ID,'' CREDITCARDNO,'' CARDTRANID,NULL EXP_DATE,'' SALESREP_NAME FROM AGENTASSIGNMENT AA LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AA.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN  PAYER_POLICY PP ON  AA.POLICYID =PP.POLICYID LEFT OUTER JOIN  PAYER_AGENT PA ON  AA.AGENTID=PA.AGENTID WHERE SOLD='U' AND  AA.AGENTID=? UNION SELECT AC.POLICYCARDNO,AC.SOLD,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,AC.CARDPREMIUM,AC.TRANSACTIONID,AC.CUSTOMER_NAME,(CASE WHEN AC.CUSTOMER_MOB =0 THEN NULL  ELSE AC.CUSTOMER_MOB END)CUSTOMER_MOB,AC.CUSTOMER_ADD,AC.CUSTOMER_EMAIL,AC.SALECARDTYPE,AC.DISCOUNT,AC.TAX,AC.NET_PAYABLE,AC.PAY_METHORD,TO_CHAR(AC.SALE_DATE,'DD/MM/YYYY') SALE_DATE,AC.SALE_REP_ID,AC.CREDITCARDNO,AC.CARDTRANID,AC.EXP_DATE,SR.SALESREP_NAME FROM AGENT_CARDSALETRANSACTION AC LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AC.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN  PAYER_POLICY PP ON  AC.POLICYID =PP.POLICYID LEFT OUTER JOIN  PAYER_AGENT PA ON  AC.AGENTID=PA.AGENTID LEFT OUTER JOIN  SALESREP_MASTER SR ON  AC.SALE_REP_ID=SR.SALEREPID WHERE AC.AGENTID=? AND " + condquery + " order by TRANSACTIONID asc)  WHERE SOLD!='U'  ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vAGENTID", AgentId);
            cmd.Parameters.AddWithValue("@vAGENTID", AgentId);
            if (searchstr.Length > 2)
            {
                if (type.Equals("number"))
                {
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                }
                else
                {
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    //cmd.Parameters.AddWithValue("searchkey", searchstr);
                }
            }
            adpt = new OleDbDataAdapter(cmd);
            Saledt = new DataTable();
            adpt.Fill(Saledt);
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
            if (adpt != null) adpt.Dispose();
        }
        return Saledt;

    }
    public DataTable GetPOlicyCardDetail(string TransId, string status)
    {
        OleDbDataAdapter adpt = null;
        DataTable Saledt = null;
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (status == "Renew")
            {
                sql = "SELECT AC.TRANSACTIONID,AC.CUSTOMER_NAME,AC.CUSTOMER_MOB,AC.CUSTOMER_ADD,AC.CUSTOMER_EMAIL,AC.ENTITYCODE,AC.AGENTID,AC.INSCOMP_CODE,AC.POLICYID,AC.CARDPREMIUM,AC.POLICYCARDNO,AC.SALECARDTYPE,AC.DISCOUNT,AC.TAX,AC.NET_PAYABLE,AC.PAY_METHORD,TO_CHAR(AC.SALE_DATE,'DD/MM/YYYY') SALE_DATE1,AC.SALE_REP_ID,AC.CREDITCARDNO,AC.CARDTRANID,TO_CHAR(AC.EXP_DATE,'DD/MM/YYYY') EXP_DATE1,SOLD,BANKIFSC,SM.SALESREP_NAME FROM AGENT_CARDSALETRANSACTION AC LEFT OUTER JOIN SALESREP_MASTER SM ON AC.SALE_REP_ID=SM.SALEREPID WHERE SOLD='R' AND TRANSACTIONID=?";
            }
            else if (status == "Top-Up")
            {
                sql = "SELECT AC.TRANSACTIONID,AC.CUSTOMER_NAME,AC.CUSTOMER_MOB,AC.CUSTOMER_ADD,AC.CUSTOMER_EMAIL,AC.ENTITYCODE,AC.AGENTID,AC.INSCOMP_CODE,AC.POLICYID,AC.CARDPREMIUM,AC.POLICYCARDNO,AC.SALECARDTYPE,AC.DISCOUNT,AC.TAX,AC.NET_PAYABLE,AC.PAY_METHORD,TO_CHAR(AC.SALE_DATE,'DD/MM/YYYY') SALE_DATE1,AC.SALE_REP_ID,AC.CREDITCARDNO,AC.CARDTRANID,TO_CHAR(AC.EXP_DATE,'DD/MM/YYYY') EXP_DATE1,SOLD,BANKIFSC,SM.SALESREP_NAME FROM AGENT_CARDSALETRANSACTION AC LEFT OUTER JOIN SALESREP_MASTER SM ON AC.SALE_REP_ID=SM.SALEREPID WHERE SOLD='T' AND TRANSACTIONID=?";
            }
            else
            {
                sql = "SELECT AC.TRANSACTIONID,AC.CUSTOMER_NAME,AC.CUSTOMER_MOB,AC.CUSTOMER_ADD,AC.CUSTOMER_EMAIL,AC.ENTITYCODE,AC.AGENTID,AC.INSCOMP_CODE,AC.POLICYID,AC.CARDPREMIUM,AC.POLICYCARDNO,AC.SALECARDTYPE,AC.DISCOUNT,AC.TAX,AC.NET_PAYABLE,AC.PAY_METHORD,TO_CHAR(AC.SALE_DATE,'DD/MM/YYYY') SALE_DATE1,AC.SALE_REP_ID,AC.CREDITCARDNO,AC.CARDTRANID,TO_CHAR(AC.EXP_DATE,'DD/MM/YYYY') EXP_DATE1,AC.SOLD,BANKIFSC,SM.SALESREP_NAME FROM AGENT_CARDSALETRANSACTION AC LEFT OUTER JOIN SALESREP_MASTER SM ON AC.SALE_REP_ID=SM.SALEREPID WHERE TRANSACTIONID=?";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TransId", TransId);
            adpt = new OleDbDataAdapter(cmd);
            Saledt = new DataTable();
            adpt.Fill(Saledt);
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
            if (adpt != null) adpt.Dispose();
        }
        return Saledt;

    }
    public DataTable FillsoldANDunsoldCards(string AgentId, string CardStatus)
    {
        OleDbDataAdapter adpt = null;
        DataTable Saledt = null;
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (CardStatus == "Unsold")
            {
                sql = "SELECT * FROM  (SELECT AA.POLICYCARDNO,AA.SOLD,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,CARDPREMIUM,'' TRANSACTIONID,'' CUSTOMER_NAME,NULL CUSTOMER_MOB,'' CUSTOMER_ADD,'' CUSTOMER_EMAIL,'' SALECARDTYPE,NULL DISCOUNT,NULL TAX,NULL NET_PAYABLE,'' PAY_METHORD,NULL SALE_DATE,'' SALE_REP_ID,'' CREDITCARDNO,'' CARDTRANID,NULL EXP_DATE,'' SALESREP_NAME FROM AGENTASSIGNMENT AA LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AA.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN  PAYER_POLICY PP ON  AA.POLICYID =PP.POLICYID LEFT OUTER JOIN  PAYER_AGENT PA ON  AA.AGENTID=PA.AGENTID WHERE SOLD='U' AND  AA.AGENTID=? UNION SELECT AC.POLICYCARDNO,AC.SOLD,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,AC.CARDPREMIUM,AC.TRANSACTIONID,AC.CUSTOMER_NAME,(CASE WHEN AC.CUSTOMER_MOB =0 THEN NULL  ELSE AC.CUSTOMER_MOB END)CUSTOMER_MOB,AC.CUSTOMER_ADD,AC.CUSTOMER_EMAIL,AC.SALECARDTYPE,AC.DISCOUNT,AC.TAX,AC.NET_PAYABLE,AC.PAY_METHORD,TO_CHAR(AC.SALE_DATE,'DD/MM/YYYY')SALE_DATE,AC.SALE_REP_ID,AC.CREDITCARDNO,AC.CARDTRANID,AC.EXP_DATE,SR.SALESREP_NAME FROM AGENT_CARDSALETRANSACTION AC LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AC.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN  PAYER_POLICY PP ON  AC.POLICYID =PP.POLICYID LEFT OUTER JOIN  PAYER_AGENT PA ON  AC.AGENTID=PA.AGENTID LEFT OUTER JOIN  SALESREP_MASTER SR ON  AC.SALE_REP_ID=SR.SALEREPID WHERE AC.AGENTID=? AND AC.SOLD='U' order by CUSTOMER_NAME asc)";
            }
            else if (CardStatus == "Sold")
            {
                sql = "SELECT * FROM  (SELECT AA.POLICYCARDNO,AA.SOLD,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,CARDPREMIUM,'' TRANSACTIONID,'' CUSTOMER_NAME,NULL CUSTOMER_MOB,'' CUSTOMER_ADD,'' CUSTOMER_EMAIL,'' SALECARDTYPE,NULL DISCOUNT,NULL TAX,NULL NET_PAYABLE,'' PAY_METHORD,NULL SALE_DATE,'' SALE_REP_ID,'' CREDITCARDNO,'' CARDTRANID,NULL EXP_DATE,'' SALESREP_NAME FROM AGENTASSIGNMENT AA LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AA.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN  PAYER_POLICY PP ON  AA.POLICYID =PP.POLICYID LEFT OUTER JOIN  PAYER_AGENT PA ON  AA.AGENTID=PA.AGENTID WHERE SOLD='U' AND  AA.AGENTID=? UNION SELECT AC.POLICYCARDNO,AC.SOLD,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,AC.CARDPREMIUM,AC.TRANSACTIONID,AC.CUSTOMER_NAME,(CASE WHEN AC.CUSTOMER_MOB =0 THEN NULL  ELSE AC.CUSTOMER_MOB END)CUSTOMER_MOB,AC.CUSTOMER_ADD,AC.CUSTOMER_EMAIL,AC.SALECARDTYPE,AC.DISCOUNT,AC.TAX,AC.NET_PAYABLE,AC.PAY_METHORD,TO_CHAR(AC.SALE_DATE,'DD/MM/YYYY')SALE_DATE,AC.SALE_REP_ID,AC.CREDITCARDNO,AC.CARDTRANID,AC.EXP_DATE,SR.SALESREP_NAME FROM AGENT_CARDSALETRANSACTION AC LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AC.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN  PAYER_POLICY PP ON  AC.POLICYID =PP.POLICYID LEFT OUTER JOIN  PAYER_AGENT PA ON  AC.AGENTID=PA.AGENTID LEFT OUTER JOIN  SALESREP_MASTER SR ON  AC.SALE_REP_ID=SR.SALEREPID WHERE AC.AGENTID=?) WHERE SOLD!='U' AND SOLD='S'";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vAGENTID", AgentId);
            cmd.Parameters.AddWithValue("@vAGENTID", AgentId);
            adpt = new OleDbDataAdapter(cmd);
            Saledt = new DataTable();
            adpt.Fill(Saledt);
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
            if (adpt != null) adpt.Dispose();
        }
        return Saledt;

    }
    public void UpdatePolicyCardNoDetails(CardSalesBO CSBO, string Transid)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "UPDATE AGENT_CARDSALETRANSACTION SET CUSTOMER_NAME=?,CUSTOMER_MOB=?, CUSTOMER_ADD=?,CUSTOMER_EMAIL=?,ENTITYCODE=?,AGENTID=?,INSCOMP_CODE=?,POLICYID=?,CARDPREMIUM=?,POLICYCARDNO=?,SALECARDTYPE=?,DISCOUNT=?,TAX=?,NET_PAYABLE=?,NETPAYABLEAMT=?,PAY_METHORD=?,SALE_DATE=?,SALE_REP_ID=?,CREDITCARDNO=?,CARDTRANID=?,EXP_DATE=?,BANKIFSC=? WHERE TRANSACTIONID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vCUSTOMER_NAME", CSBO._CUSTOMER_NAME);
            cmd.Parameters.AddWithValue("@vCUSTOMER_MOB", CSBO._CUSTOMER_MOB);
            cmd.Parameters.AddWithValue("@vCUSTOMER_ADD", CSBO._CUSTOMER_ADD);
            cmd.Parameters.AddWithValue("@vCUSTOMER_EMAIL", CSBO._CUSTOMER_EMAIL);
            cmd.Parameters.AddWithValue("@vENTITYCODE", CSBO._ENTITYCODE);
            cmd.Parameters.AddWithValue("@vAGENTID", CSBO._AGENTID);
            cmd.Parameters.AddWithValue("@vINSCOMP_CODE", CSBO._INSCOMP_CODE);
            cmd.Parameters.AddWithValue("@vPOLICYID", CSBO._POLICYID);
            cmd.Parameters.AddWithValue("@vCARDPREMIUM", CSBO._CARDPREMIUM);
            cmd.Parameters.AddWithValue("@vPOLICYCARDNO", CSBO._POLICYCARDNO);
            cmd.Parameters.AddWithValue("@vSALECARDTYPE", CSBO._SALECARDTYPE);
            cmd.Parameters.AddWithValue("@vDISCOUNT", CSBO._DISCOUNT);
            cmd.Parameters.AddWithValue("@vTAX", CSBO._TAX);
            cmd.Parameters.AddWithValue("@vNET_PAYABLE", CSBO._NET_PAYABLE);
            cmd.Parameters.AddWithValue("@vNETPAYABLEAMT", CSBO._NET_PAYABLEAMT);
            cmd.Parameters.AddWithValue("@vPAY_METHORD", CSBO._PAY_METHORD);
            cmd.Parameters.AddWithValue("@vSALE_DATE", Convert.ToDateTime(CSBO._SALE_DATE, culture));
            cmd.Parameters.AddWithValue("@vSALE_REP_ID", CSBO._SALE_REP_ID);
            cmd.Parameters.AddWithValue("@vCREDITCARDNO", CSBO._CREDITCARDNO);
            cmd.Parameters.AddWithValue("@vCARDTRANID", CSBO._CARDTRANID);
            if (CSBO._EXP_DATE != "")
            {
                cmd.Parameters.AddWithValue("@vEXP_DATE", Convert.ToDateTime(CSBO._EXP_DATE, culture));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vEXP_DATE", CSBO._EXP_DATE);
            }
            cmd.Parameters.AddWithValue("@vBANKIFSC", CSBO._BANKIFSC);
            cmd.Parameters.AddWithValue("@vTRANSACTIONID", Transid);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }

    }
    public DataTable FillPolicyCardMIS(CardSalesBO CSBO, string CardType)
    {
        OleDbDataAdapter adpt = null;
        DataTable CardDt = null;
        OleDbCommand cmd = null;
        string sql = "";
        string condition = "";
        string condition1 = "";
        try
        {
            if (CSBO._INSCOMP_CODE.Length > 1)
            {
                condition += " AND  AA.INSCOMP_CODE =? ";
            }

            if (CSBO._POLICYID.Length > 1)
            {
                condition += " AND  AA.POLICYID =? ";
            }
            if (CSBO._INSCOMP_CODE.Length > 1)
            {
                condition1 += " AND  AC.INSCOMP_CODE =? ";
            }

            if (CSBO._POLICYID.Length > 1)
            {
                condition1 += " AND  AC.POLICYID =? ";
            }

            if (CSBO._FROM_DATE.Length > 1 && CSBO._TO_DATE.Length > 1)
            {
                condition1 += " AND  AC.SALE_DATE BETWEEN (TO_DATE(?,'dd/MM/yyyy'))  AND (TO_DATE(?,'dd/MM/yyyy')+1)";
            }
            else
            {
                condition1 += " AND AC.SALE_DATE >SYSDATE -" + DateInterval;
            }

            if (CardType == "PolicyCardMIS")
            {                
                sql = "SELECT * FROM  (SELECT AA.POLICYCARDNO,(CASE WHEN AA.SOLD='U' THEN 'UnSold' END)SOLD,PA.STATUS,PB.BRANCHNAME,PB.BRANCH_ZONE,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,AA.CARDPREMIUM,'' SALECARDTYPE,NULL SALE_DATE,'' SALESREP_NAME FROM AGENTASSIGNMENT AA LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AA.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN  PAYER_POLICY PP ON  AA.POLICYID =PP.POLICYID LEFT OUTER JOIN  PAYER_AGENT PA ON  AA.AGENTID=PA.AGENTID LEFT OUTER JOIN PAYER_BRANCH PB ON AA.BRANCH_CODE=PB.BRANCHCODE WHERE SOLD='U' AND  AA.AGENTID=? " + condition + " UNION SELECT AC.POLICYCARDNO,(CASE WHEN AC.SOLD='S' THEN 'Sold' WHEN AC.SOLD='R' THEN 'Renew' WHEN AC.SOLD='T' THEN 'Top-Up' ELSE AC.SOLD END)SOLD,PA.STATUS,PB.BRANCHNAME,PB.BRANCH_ZONE,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,AC.CARDPREMIUM,AC.SALECARDTYPE,TO_CHAR(AC.SALE_DATE,'DD/MM/YYYY')SALE_DATE,SR.SALESREP_NAME  FROM AGENT_CARDSALETRANSACTION AC LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AC.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN  PAYER_POLICY PP ON  AC.POLICYID =PP.POLICYID LEFT OUTER JOIN  PAYER_AGENT PA ON  AC.AGENTID=PA.AGENTID LEFT OUTER JOIN PAYER_BRANCH PB ON PA.BRANCH_CODE=PB.BRANCHCODE  LEFT OUTER JOIN SALESREP_MASTER SR ON AC.SALE_REP_ID=SR.SALEREPID WHERE  AC.AGENTID=?  " + condition1 + ")";
            }
           
            if (CardType == "SoldCardMIS")
            {               
                sql = "SELECT * FROM  (SELECT AA.POLICYCARDNO,(CASE WHEN AA.SOLD='U' THEN 'UnSold' END)SOLD,PA.STATUS,PB.BRANCHNAME,PB.BRANCH_ZONE,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,AA.CARDPREMIUM,'' SALECARDTYPE,NULL SALE_DATE,'' SALESREP_NAME FROM AGENTASSIGNMENT AA LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AA.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN  PAYER_POLICY PP ON  AA.POLICYID =PP.POLICYID LEFT OUTER JOIN  PAYER_AGENT PA ON  AA.AGENTID=PA.AGENTID LEFT OUTER JOIN PAYER_BRANCH PB ON AA.BRANCH_CODE=PB.BRANCHCODE WHERE SOLD='U' AND  AA.AGENTID=? " + condition + " UNION SELECT AC.POLICYCARDNO,(CASE WHEN AC.SOLD='S' THEN 'Sold' WHEN AC.SOLD='R' THEN 'Renew' WHEN AC.SOLD='T' THEN 'Top-Up' ELSE AC.SOLD END)SOLD,PA.STATUS,PB.BRANCHNAME,PB.BRANCH_ZONE,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,AC.CARDPREMIUM,AC.SALECARDTYPE,TO_CHAR(AC.SALE_DATE,'DD/MM/YYYY')SALE_DATE,SR.SALESREP_NAME  FROM AGENT_CARDSALETRANSACTION AC LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AC.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN  PAYER_POLICY PP ON  AC.POLICYID =PP.POLICYID LEFT OUTER JOIN  PAYER_AGENT PA ON  AC.AGENTID=PA.AGENTID LEFT OUTER JOIN PAYER_BRANCH PB ON PA.BRANCH_CODE=PB.BRANCHCODE  LEFT OUTER JOIN SALESREP_MASTER SR ON AC.SALE_REP_ID=SR.SALEREPID WHERE  AC.AGENTID=?  " + condition1 + ") WHERE SOLD!='UnSold' AND SOLD='Sold' ";
            }
            if (CardType == "RenewCardMIS")
            {
                 sql = "SELECT * FROM  (SELECT AA.POLICYCARDNO,(CASE WHEN AA.SOLD='U' THEN 'UnSold' END)SOLD,PA.STATUS,PB.BRANCHNAME,PB.BRANCH_ZONE,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,AA.CARDPREMIUM,'' SALECARDTYPE,NULL SALE_DATE,'' SALESREP_NAME FROM AGENTASSIGNMENT AA LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AA.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN  PAYER_POLICY PP ON  AA.POLICYID =PP.POLICYID LEFT OUTER JOIN  PAYER_AGENT PA ON  AA.AGENTID=PA.AGENTID LEFT OUTER JOIN PAYER_BRANCH PB ON AA.BRANCH_CODE=PB.BRANCHCODE WHERE SOLD='U' AND  AA.AGENTID=? " + condition + " UNION SELECT AC.POLICYCARDNO,(CASE WHEN AC.SOLD='S' THEN 'Sold' WHEN AC.SOLD='R' THEN 'Renew' WHEN AC.SOLD='T' THEN 'Top-Up' ELSE AC.SOLD END)SOLD,PA.STATUS,PB.BRANCHNAME,PB.BRANCH_ZONE,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,AC.CARDPREMIUM,AC.SALECARDTYPE,TO_CHAR(AC.SALE_DATE,'DD/MM/YYYY')SALE_DATE,SR.SALESREP_NAME  FROM AGENT_CARDSALETRANSACTION AC LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AC.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN  PAYER_POLICY PP ON  AC.POLICYID =PP.POLICYID LEFT OUTER JOIN  PAYER_AGENT PA ON  AC.AGENTID=PA.AGENTID LEFT OUTER JOIN PAYER_BRANCH PB ON PA.BRANCH_CODE=PB.BRANCHCODE  LEFT OUTER JOIN SALESREP_MASTER SR ON AC.SALE_REP_ID=SR.SALEREPID WHERE  AC.AGENTID=?  " + condition1 + ") WHERE SOLD!='UnSold' AND SOLD='Renew' ";
            }
            if (CardType == "TopupCardMIS")
            {               
                sql = "SELECT * FROM  (SELECT AA.POLICYCARDNO,(CASE WHEN AA.SOLD='U' THEN 'UnSold' END)SOLD,PA.STATUS,PB.BRANCHNAME,PB.BRANCH_ZONE,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,AA.CARDPREMIUM,'' SALECARDTYPE,NULL SALE_DATE,'' SALESREP_NAME FROM AGENTASSIGNMENT AA LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AA.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN  PAYER_POLICY PP ON  AA.POLICYID =PP.POLICYID LEFT OUTER JOIN  PAYER_AGENT PA ON  AA.AGENTID=PA.AGENTID LEFT OUTER JOIN PAYER_BRANCH PB ON AA.BRANCH_CODE=PB.BRANCHCODE WHERE SOLD='U' AND  AA.AGENTID=? " + condition + " UNION SELECT AC.POLICYCARDNO,(CASE WHEN AC.SOLD='S' THEN 'Sold' WHEN AC.SOLD='R' THEN 'Renew' WHEN AC.SOLD='T' THEN 'Top-Up' ELSE AC.SOLD END)SOLD,PA.STATUS,PB.BRANCHNAME,PB.BRANCH_ZONE,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,AC.CARDPREMIUM,AC.SALECARDTYPE,TO_CHAR(AC.SALE_DATE,'DD/MM/YYYY')SALE_DATE,SR.SALESREP_NAME  FROM AGENT_CARDSALETRANSACTION AC LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AC.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN  PAYER_POLICY PP ON  AC.POLICYID =PP.POLICYID LEFT OUTER JOIN  PAYER_AGENT PA ON  AC.AGENTID=PA.AGENTID LEFT OUTER JOIN PAYER_BRANCH PB ON PA.BRANCH_CODE=PB.BRANCHCODE  LEFT OUTER JOIN SALESREP_MASTER SR ON AC.SALE_REP_ID=SR.SALEREPID WHERE  AC.AGENTID=?  " + condition1 + ") WHERE SOLD!='UnSold' AND SOLD='Top-Up' ";
            }

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vAGENTID", CSBO._AGENTID);
               
            if (CSBO._INSCOMP_CODE.Length > 1)
            {
                cmd.Parameters.AddWithValue("@vInsComp", CSBO._INSCOMP_CODE);
            }
            if (CSBO._POLICYID.Length > 1)
            {
                cmd.Parameters.AddWithValue("@POLICYID", CSBO._POLICYID);
            }
            
            cmd.Parameters.AddWithValue("@vAGENTID", CSBO._AGENTID);
            if (CSBO._INSCOMP_CODE.Length > 1)
            {
                cmd.Parameters.AddWithValue("@vInsComp", CSBO._INSCOMP_CODE);
            }
            if (CSBO._POLICYID.Length > 1)
            {
                cmd.Parameters.AddWithValue("@POLICYID", CSBO._POLICYID);
            }
            if (CSBO._FROM_DATE.Length > 1 && CSBO._TO_DATE.Length > 1)
            {
                cmd.Parameters.AddWithValue("@FROM_DATE", CSBO._FROM_DATE);
                cmd.Parameters.AddWithValue("@TO_DATE", CSBO._TO_DATE);
            }

            adpt = new OleDbDataAdapter(cmd);
            CardDt = new DataTable();
            adpt.Fill(CardDt);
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
            if (adpt != null) adpt.Dispose();
        }
        return CardDt;

    }
    public DataTable FillUnsoldPolicyCardMIS(CardSalesBO CSBO)
    {
        OleDbDataAdapter adpt = null;
        DataTable CardDt = null;
        OleDbCommand cmd = null;
        string sql = "";
        string condition = "";
        string condition1 = "";
        try
        {
            if (CSBO._INSCOMP_CODE.Length > 1)
            {
                condition += " AND  AA.INSCOMP_CODE =? ";
            }
            if (CSBO._POLICYID.Length > 1)
            {
                condition += " AND  AA.POLICYID =? ";
            }
            if (CSBO._FROM_DATE.Length > 1 && CSBO._TO_DATE.Length > 1)
            {
                condition += " AND  AA.ASSIGNMENTDATE BETWEEN (TO_DATE(?,'dd/MM/yyyy'))  AND (TO_DATE(?,'dd/MM/yyyy')+1)";
            }
            sql = "SELECT * FROM  (SELECT AA.POLICYCARDNO,(CASE WHEN AA.SOLD='U' THEN 'UnSold' END)SOLD,PA.STATUS,PB.BRANCHNAME,PB.BRANCH_ZONE,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,AA.CARDPREMIUM,'' SALECARDTYPE,NULL SALE_DATE,'' SALESREP_NAME FROM AGENTASSIGNMENT AA LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AA.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN  PAYER_POLICY PP ON  AA.POLICYID =PP.POLICYID LEFT OUTER JOIN  PAYER_AGENT PA ON  AA.AGENTID=PA.AGENTID	LEFT OUTER JOIN PAYER_BRANCH PB ON AA.BRANCH_CODE=PB.BRANCHCODE WHERE SOLD='U' AND  AA.AGENTID=? " + condition + " UNION SELECT AC.POLICYCARDNO,(CASE WHEN AC.SOLD='S' THEN 'Sold' WHEN AC.SOLD='R' THEN 'Renew' WHEN AC.SOLD='T' THEN 'Top-Up' ELSE AC.SOLD END)SOLD,PA.STATUS,'' BRANCHNAME,'' BRANCH_ZONE,IC.INSCOMPNAME,PP.POLICYNAME,PA.AGENT_NAME,AC.CARDPREMIUM,AC.SALECARDTYPE,TO_CHAR(AC.SALE_DATE,'DD/MM/YYYY')SALE_DATE,SR.SALESREP_NAME FROM AGENT_CARDSALETRANSACTION AC LEFT OUTER JOIN MASTERINSURANCECOMPANY IC ON  AC.INSCOMP_CODE=IC.INSCOMPCODE LEFT OUTER JOIN PAYER_POLICY PP ON  AC.POLICYID =PP.POLICYID LEFT OUTER JOIN PAYER_AGENT PA ON  AC.AGENTID=PA.AGENTID LEFT OUTER JOIN  SALESREP_MASTER SR ON  AC.SALE_REP_ID=SR.SALEREPID WHERE AC.AGENTID=?  AND AC.SOLD='U' )";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vAGENTID", CSBO._AGENTID);
             if (CSBO._INSCOMP_CODE.Length > 1)
            {
                cmd.Parameters.AddWithValue("@vInsComp", CSBO._INSCOMP_CODE);
            }
            if (CSBO._POLICYID.Length > 1)
            {
                cmd.Parameters.AddWithValue("@POLICYID", CSBO._POLICYID);
            }
            if (CSBO._FROM_DATE.Length > 1 && CSBO._TO_DATE.Length > 1)
            {
                cmd.Parameters.AddWithValue("@FROM_DATE", CSBO._FROM_DATE);
                cmd.Parameters.AddWithValue("@TO_DATE", CSBO._TO_DATE);
            }

            cmd.Parameters.AddWithValue("@vAGENTID", CSBO._AGENTID);
           
             adpt = new OleDbDataAdapter(cmd);
             CardDt = new DataTable();
             adpt.Fill(CardDt);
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
            if (adpt != null) adpt.Dispose();
        }
        return CardDt;

    }
    public DataTable FillSumPolicyCardMIS(CardSalesBO CSBO)
    {
        OleDbDataAdapter adpt = null;
        DataTable CardDt = null;
        OleDbCommand cmd = null;
        string sql = "";
        string condition = "";
        try
        {
            if (CSBO._INSCOMP_CODE.Length > 1)
            {
                condition += " AND  AA.INSCOMP_CODE =? ";
            }

            if (CSBO._POLICYID.Length > 1)
            {
                condition += " AND  AA.POLICYID =? ";
            }

            if (CSBO._FROM_DATE.Length > 1 && CSBO._TO_DATE.Length > 1)
           {
               condition += " AND  AA.ASSIGNMENTDATE BETWEEN (TO_DATE(?,'dd/MM/yyyy'))  AND (TO_DATE(?,'dd/MM/yyyy')+1)";
           }
           else
           {
               condition += " AND  AA.ASSIGNMENTDATE >SYSDATE -" + DateInterval;
           }

           sql = "SELECT  IC.INSCOMPNAME,PP.POLICYNAME,COUNT(AA.POLICYCARDNO) AS CARDNO,SUM(AA.CARDSUMASSURE) AS SUMASSURE,SUM(AA.CARDPREMIUM) AS CARDPREMIUM  FROM AGENTASSIGNMENT AA LEFT OUTER JOIN  PAYER_POLICY PP ON  AA.POLICYID =PP.POLICYID LEFT OUTER JOIN  MASTERINSURANCECOMPANY IC ON  AA.INSCOMP_CODE=IC.INSCOMPCODE WHERE AA.AGENTID=? " + condition + " GROUP BY PP.POLICYNAME,IC.INSCOMPNAME";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vAGENTID", CSBO._AGENTID);
           
            if (CSBO._INSCOMP_CODE.Length > 1)
            {
                cmd.Parameters.AddWithValue("@vInsComp", CSBO._INSCOMP_CODE);
            }

            if (CSBO._POLICYID.Length > 1)
            {
                cmd.Parameters.AddWithValue("@POLICYID", CSBO._POLICYID);
            }
            if (CSBO._FROM_DATE.Length > 1 && CSBO._TO_DATE.Length > 1)
            {
                cmd.Parameters.AddWithValue("@FROM_DATE", CSBO._FROM_DATE);
                cmd.Parameters.AddWithValue("@TO_DATE", CSBO._TO_DATE);
            }

            adpt = new OleDbDataAdapter(cmd);
            CardDt = new DataTable();
            adpt.Fill(CardDt);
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
            if (adpt != null) adpt.Dispose();
        }
        return CardDt;
    }
    public string  RenewDateValidation(string PolicyCardNo, string InsComp,string Policyid,string AgentId)
    { 
         OleDbCommand cmd = null;
         string RenewDate = "";
         string sql = "";
         try
         {           
             sql = "SELECT MAX(SALE_DATE) FROM AGENT_CARDSALETRANSACTION WHERE POLICYCARDNO=? AND INSCOMP_CODE=? AND POLICYID=? AND AGENTID=? ";                   
             cmd = new OleDbCommand(sql, conn);
             cmd.Parameters.AddWithValue("@vPOLICYCARDNO", PolicyCardNo);
             cmd.Parameters.AddWithValue("@INSCOMP_CODE", InsComp);
             cmd.Parameters.AddWithValue("@vPOLICYID", Policyid);
             cmd.Parameters.AddWithValue("@vAGENTID", AgentId);
             conn.Open();
             RenewDate=(string)cmd.ExecuteScalar().ToString();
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
         return RenewDate;
    }

    public string SoldCardExist(string policyCardNo)
    { 
         OleDbCommand cmd = null;
         string sold = "";
         string sql = "";
         try
         {
             sql = "SELECT SOLD FROM AGENTASSIGNMENT WHERE POLICYCARDNO=?";
             cmd = new OleDbCommand(sql, conn);
             cmd.Parameters.AddWithValue("@vPOLICYCARDNO", policyCardNo);
             conn.Open();
             sold = (string)cmd.ExecuteScalar();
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
         return sold;
    
    }
    #endregion
}
