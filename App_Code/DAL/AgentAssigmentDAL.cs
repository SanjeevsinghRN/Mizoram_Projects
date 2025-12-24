using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Data.OleDb;
using System.Globalization;

/// <summary>
/// Summary description for AgentAssigmentDAL
/// </summary>
public class AgentAssigmentDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    int DateInterval = 30;
    #endregion

    #region CONSTRUCTOR
    public AgentAssigmentDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public string Save_AgentAssignInfoDal(AgentAssigmentBO AgentBo, string  validpolicycardnos,string Invalidpolicycardnos)
    {
        string msg = "";
        CultureInfo cul = new CultureInfo("ru-RU");
        OleDbCommand Cmd = null;                
       try
        {
            Cmd = new OleDbCommand("Agentcardassignmentproc", conn);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("vENTITYCODE", AgentBo.ENTITYCODE);
            Cmd.Parameters.AddWithValue("vBRANCH_CODE", AgentBo.BRANCH_CODE);
            Cmd.Parameters.AddWithValue("vAGNETID", AgentBo.AGENTID);
            Cmd.Parameters.AddWithValue("vINSCOMP_CODE", AgentBo.INSCOMP_CODE);
            Cmd.Parameters.AddWithValue("vPOLICYID", AgentBo.POLICYID);
            Cmd.Parameters.AddWithValue("vCARDPREMIUM", AgentBo.CARDPREMIUM);
            Cmd.Parameters.AddWithValue("vCARDSUMASSURE", AgentBo.CARDSUMASSURE);
            Cmd.Parameters.AddWithValue("vFROMDATE", Convert.ToDateTime(AgentBo.FROMDATE, cul));
            Cmd.Parameters.AddWithValue("vTODATE", Convert.ToDateTime(AgentBo.TODATE, cul));
            Cmd.Parameters.AddWithValue("vASSIGNBY", AgentBo.ASSIGNBY);
            Cmd.Parameters.AddWithValue("vVALIDCARDNO", validpolicycardnos.Trim(','));
            Cmd.Parameters.AddWithValue("vINVALIDCARDNO", Invalidpolicycardnos.Trim(','));

            OleDbParameter  Cid = new OleDbParameter("vSTATUS",OleDbType.Integer);
            Cid.Direction = ParameterDirection.Output;
            Cid.Size = 10;
            Cmd.Parameters.Add(Cid);
            OleDbParameter Cid1 = new OleDbParameter("vINVALIDSTATUS", OleDbType.Integer);
            Cid1.Direction = ParameterDirection.Output;
            Cid1.Size = 10;
            Cmd.Parameters.Add(Cid1);
            OleDbParameter Cid2 = new OleDbParameter("vTOTALSTATUS", OleDbType.Integer);
            Cid2.Direction = ParameterDirection.Output;
            Cid2.Size = 10;
            Cmd.Parameters.Add(Cid2);
            conn.Open();
            Cmd.ExecuteNonQuery();
            conn.Close();
            string validrowCount = Cid.Value.ToString();
            string InValidrowCount = Cid1.Value.ToString();
            string TotalrowCount = Cid2.Value.ToString();

            msg = "Total Policy Card No :" + TotalrowCount + " <br/>\n Assigned Policy Card :" + validrowCount + "<br/> \n Not Assigned Policy Card:" + InValidrowCount + " !!";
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
            if (Cmd != null) Cmd.Dispose();
        }
        return msg;
    }
    public DataTable SearchCardAssignmentGVDAL(AgentAssigmentBO AgentBo)
    {

        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        string condition = "";
        string commonquery = "";
        try
        {
            if (AgentBo.BRANCH_CODE.Length > 1)
            {
                condition += " AND  A.BRANCH_CODE =? ";
            }
            if (AgentBo.AGENTID.Length > 1)
            {
                condition += " AND A.AGENTID =? ";
            }
            if (AgentBo.INSCOMP_CODE.Length > 1)
            {
                condition += " AND A.INSCOMP_CODE =? ";
            }
            if (AgentBo.POLICYID.Length > 1)
            {
                condition += " AND A.POLICYID =? ";
            }
            if (AgentBo.CARDPREMIUM.Length > 1)
            {
                condition += " AND A.CARDPREMIUM =?";
            }
            if (AgentBo.CARDSUMASSURE.Length > 1)
            {
                condition += " AND A.CARDSUMASSURE =? ";
            }
            if (IsValidDate(AgentBo.FROMDATE))
            {
                condition += " AND (A.FROMDATE BETWEEN  TO_DATE(?,'dd/MM/yyyy HH12:MI:SS AM') AND TO_DATE(?,'dd/MM/yyyy HH12:MI:SS AM'))";
            }
            if (IsValidDate(AgentBo.TODATE ))
            {
                condition += " AND (A.TODATE BETWEEN  TO_DATE(? ,'dd/MM/yyyy HH12:MI:SS AM') AND TO_DATE(? ,'dd/MM/yyyy HH12:MI:SS AM')) ";
            }
            if (AgentBo.POLICYCARDNO.Length >1)
            {
                 condition += " AND POLICYCARDNO LIKE '%'||?||'%'";
            }
            if (condition.Length > 10)
            {
                commonquery = "SELECT A.ENTITYCODE,E.AGENT_NAME,A.INSCOMP_CODE,B.INSCOMPNAME,A.POLICYID,C.POLICYNAME,A.BRANCH_CODE,D.BRANCHNAME,A.AGENTID,A.CARDPREMIUM ,A.CARDSUMASSURE,TO_CHAR(A.FROMDATE,'dd/MM/yyyy HH12:MI:SS AM')FROMDATE,A.FROMDATE FROMDATE1,A.TODATE TODATE1,TO_CHAR(A.TODATE,'dd/MM/yyyy HH12:MI:SS AM')TODATE,A.POLICYCARDNO,A.ASSIGNBY,TO_CHAR(A.ASSIGNMENTDATE,'dd/MM/yyyy HH12:MI:SS AM')ASSIGNMENTDATE,A.ASSIGNMENTDATE ASSIGNMENTDATE1,(CASE WHEN A.SOLD='U' THEN 'Unsold' WHEN A.SOLD='S' THEN 'Sold' ELSE A.SOLD END)SOLD FROM AGENTASSIGNMENT A INNER JOIN MASTERINSURANCECOMPANY B ON A.INSCOMP_CODE=B.INSCOMPCODE LEFT OUTER JOIN PAYER_POLICY C ON A.POLICYID = C.POLICYID LEFT OUTER JOIN PAYER_BRANCH D ON A.BRANCH_CODE =D.BRANCHCODE LEFT OUTER JOIN PAYER_AGENT E ON A.AGENTID=E.AGENTID WHERE A.ENTITYCODE =? " + condition + " order by E.AGENT_NAME asc";
                cmd = new OleDbCommand(commonquery, conn);
                cmd.Parameters.AddWithValue("ventitycode", AgentBo.ENTITYCODE);
            if (AgentBo.BRANCH_CODE.Length > 1)
            {
                cmd.Parameters.AddWithValue("@BRANCHCODE", AgentBo.BRANCH_CODE);
            }
            if (AgentBo.AGENTID.Length > 1)
            {
                cmd.Parameters.AddWithValue("@AGENTID", AgentBo.AGENTID);
            }
            if (AgentBo.INSCOMP_CODE.Length > 1)
            {
                cmd.Parameters.AddWithValue("@INSCOMPCODE", AgentBo.INSCOMP_CODE);
            }
            if (AgentBo.POLICYID.Length > 1)
            {
                cmd.Parameters.AddWithValue("@POLICYID", AgentBo.POLICYID);
            }
            if (AgentBo.CARDPREMIUM.Length > 1)
            {
                cmd.Parameters.AddWithValue("@CARDPREMIUM", AgentBo.CARDPREMIUM);
            }
            if (AgentBo.CARDSUMASSURE.Length > 1)
            {
                cmd.Parameters.AddWithValue("@CARDSUMASSURE", AgentBo.CARDSUMASSURE);
            }
            if (IsValidDate(AgentBo.FROMDATE))
            {
                cmd.Parameters.AddWithValue("@FROMDATE", AgentBo.FROMDATE);
                cmd.Parameters.AddWithValue("@TODATE", AgentBo.TODATE);

            }
            if (IsValidDate(AgentBo.TODATE))
            {
                cmd.Parameters.AddWithValue("@FROMDATE", AgentBo.FROMDATE);
                cmd.Parameters.AddWithValue("@TODATE", AgentBo.TODATE);
            }
            if (AgentBo.POLICYCARDNO.Length > 1)
            {
                cmd.Parameters.AddWithValue("@POLICYCARDNO", AgentBo.POLICYCARDNO);
            }
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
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
        return dt;
    }
    public DataTable CardAssignmentAuditGVDAL(AgentAssigmentBO AgentBo)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        string condition = "";
        try
        {
            if (AgentBo.BRANCH_CODE.Length>1)
            {
                condition += " AND  A.BRANCH_CODE =? ";
            }
            if (AgentBo.AGENTID.Length>1)
            {
                condition += " AND A.AGENTID =? ";
            }
            if (AgentBo.INSCOMP_CODE.Length>1)
            {
                condition += " AND A.INSCOMP_CODE =? ";
            }
            if (AgentBo.POLICYID.Length>1)
            {
                condition += " AND A.POLICYID =? ";
            }
            if (AgentBo.CARDPREMIUM.Length>1)
            {
                condition += " AND A.CARDPREMIUM =? ";
            }
            if (AgentBo.CARDSUMASSURE.Length>1)
            {
                condition += " AND A.CARDSUMASSURE =? ";
            }
            if (IsValidDate(AgentBo.FROMDATE) && IsValidDate(AgentBo.TODATE))
            {
              condition += " AND  A.ASSIGNMENTDATE  BETWEEN  TO_DATE(?,'dd/MM/yyyy')  AND TO_DATE(?,'dd/MM/yyyy')+1";
            }
            else
            {
                condition += " AND A.ASSIGNMENTDATE >SYSDATE -" + DateInterval;
            }
            string commonquery = "SELECT A.TRNSID,E.AGENT_NAME,A.INSCOMP_CODE,B.INSCOMPNAME,A.POLICYID,C.POLICYNAME,A.BRANCH_CODE,D.BRANCHNAME,A.AGENTID,A.CARDPREMIUM ,A.CARDSUMASSURE,TO_CHAR(A.FROMDATE,'dd/MM/yyyy HH12:MI:SS AM')FROMDATE,A.FROMDATE FROMDATE1,TO_CHAR(A.TODATE,'dd/MM/yyyy HH12:MI:SS AM')TODATE,A.TODATE TODATE1,A.ASSIGNBY,TO_CHAR(A.ASSIGNMENTDATE,'dd/MM/yyyy HH12:MI:SS AM')ASSIGNMENTDATE,A.ASSIGNMENTDATE ASSIGNMENTDATE1,A.TOTALCARDNO,A.VALIDCARD,A.INVALIDCARD FROM CARDASSIGNMENTAUDITTRAIL A INNER JOIN MASTERINSURANCECOMPANY B ON A.INSCOMP_CODE=B.INSCOMPCODE LEFT OUTER JOIN PAYER_POLICY C ON A.POLICYID = C.POLICYID LEFT OUTER JOIN PAYER_BRANCH D ON A.BRANCH_CODE =D.BRANCHCODE LEFT OUTER JOIN PAYER_AGENT E ON A.AGENTID=E.AGENTID WHERE A.ENTITYCODE =?" + condition + " order by A.TRNSID desc";
            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("ventitycode", AgentBo.ENTITYCODE);
            if (AgentBo.BRANCH_CODE.Length >1)
            {
                cmd.Parameters.AddWithValue("@BRANCHCODE",AgentBo.BRANCH_CODE);
            }
            if (AgentBo.AGENTID.Length > 1)
            {
                cmd.Parameters.AddWithValue("@AGENTID", AgentBo.AGENTID);
            }
            if (AgentBo.INSCOMP_CODE.Length >1)
            {
                cmd.Parameters.AddWithValue("@INSCOMPCODE", AgentBo.INSCOMP_CODE);
            }
            if (AgentBo.POLICYID.Length>1)
            {
                cmd.Parameters.AddWithValue("@POLICYID", AgentBo.POLICYID);
            }
            if (AgentBo.CARDPREMIUM.Length>1)
            {
                cmd.Parameters.AddWithValue("@CARDPREMIUM", AgentBo.CARDPREMIUM);
            }
            if (AgentBo.CARDSUMASSURE.Length>1)
            {
                cmd.Parameters.AddWithValue("@CARDSUMASSURE", AgentBo.CARDSUMASSURE);
            }
            if (AgentBo.FROMDATE.Length > 1 && AgentBo.TODATE.Length > 1)
            {
                cmd.Parameters.AddWithValue("@FROM_DATE", AgentBo.FROMDATE);
                cmd.Parameters.AddWithValue("@TO_DATE", AgentBo.TODATE);
            }
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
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
        return dt;
    }
    public DataTable FillAgentInfoDal(string searchstr,string entitycode)
    {
        OleDbDataAdapter adpt = null;
        DataTable Agentdt = null;
        OleDbCommand cmd = null;
       // string type = "string";
        string condquery = "";
        try
        {
            if (searchstr.Length > 2)
            {
                long mob;
                CultureInfo cul = new CultureInfo("ru-RU");

                if (Int64.TryParse(searchstr, out mob))
                {
                    condquery += " AND ( a.AGENT_MOB LIKE '%'||?||'%' OR a.AGENTIDNO LIKE '%'||?||'%')";
                    //type = "number";
                }
                else
                {
                    condquery += " AND (UPPER(a.AGENT_NAME) LIKE  '%'||?||'%' OR UPPER(b.AGENTTYPE) LIKE  '%'||?||'%' )";
                }
            }
            string sql = "SELECT A.AGENT_NAME,A.AGENTID,A.AGENTIDNO,A.AGENTTYPEID,B.AGENTTYPE,A.AGENT_MOB,A.Status FROM PAYER_AGENT A LEFT OUTER JOIN AGENTTYPEMASTER B ON A.AGENTTYPEID=B.AGENTTYPEID WHERE A.ENTITYCODE=? " + condquery + " order by AGENT_NAME asc";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (searchstr.Length > 2)
            {
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
            }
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
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
        }
        return Agentdt;
    }
    private bool IsValidDate(string strDate)
    {
        DateTime date;

        if (DateTime.TryParseExact(strDate, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo, System.Globalization.DateTimeStyles.None, out date))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public DataTable FillPayoutRullDal(string Agentid, string entitycode)
    {
        OleDbDataAdapter adpt = null;
        DataTable Agentdt = null;
        OleDbCommand cmd = null;
        try
        {
           string sql = " SELECT A.AGENTID,A.INSURANCECOMP,B.INSCOMPNAME,A.POLICYID,C.POLICYNAME,(CASE WHEN A.SALECARDTYE ='3' THEN 'All' WHEN A.SALECARDTYE ='0' THEN 'New' WHEN A.SALECARDTYE ='1' THEN 'Renew' ELSE 'Top-Up' END)SALECARDTYE,A.CARDNEWSALE,A.SPACIALCOMMISION,to_char(A.FROMDATE,'DD/MM/YYYY')FROMDATE,to_char(A.TODATE,'DD/MM/YYYY')TODATE,(CASE WHEN A.COMMISIONTYPE='A' THEN 'Absolute' ELSE '%' end)COMMISIONTYPE ,A.CREATEDBY,to_char(A.CREATEEDDATE,'DD/MM/YYYY')CREATEEDDATE FROM CARDSALEPAYOUTRULES A INNER JOIN MASTERINSURANCECOMPANY B ON A.INSURANCECOMP=B.INSCOMPCODE LEFT OUTER JOIN PAYER_POLICY C ON A.POLICYID = C.POLICYID WHERE A.AGENTID =?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vAgentid", Agentid);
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
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
        }
        return Agentdt;
    }
    public string InsertUpdatesRulesDataDal(CardSalePayoutRules RuleBo,string btntxt)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter dr = null;
        DataTable dt = null;
        string cid = "";
        CultureInfo cul = new CultureInfo("ru-RU");
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "AGENTRULEDATAINFO";
            if (btntxt == "Save")
            {
                cmd.Parameters.AddWithValue("@vflag", "INSERT");
            }
            else
            {
                cmd.Parameters.AddWithValue("@vflag", "UPDATE");
            }
            cmd.Parameters.AddWithValue("@v_ENTITYCODE", RuleBo.ENTITYCODE);
            cmd.Parameters.AddWithValue("@v_AGENTID", RuleBo.AGENTID);
            cmd.Parameters.AddWithValue("@v_INSURANCECOMP", RuleBo.INSCOMPCODE);
            cmd.Parameters.AddWithValue("@v_POLICYID", RuleBo.POLICYID);
            cmd.Parameters.AddWithValue("@v_COMMISIONTYPE", RuleBo.COMMISIONTYPE);
            cmd.Parameters.AddWithValue("@v_SALECARDTYE", RuleBo.SALECARDTYPE);
            cmd.Parameters.AddWithValue("@v_CARDNEWSALE", Convert.ToDouble(RuleBo.CARDNEWSALE));
            cmd.Parameters.AddWithValue("@v_SPACIALCOMMISION", Convert.ToDouble(RuleBo.SPACIALCOMMISION));
            cmd.Parameters.AddWithValue("@v_FROMDATE", Convert.ToDateTime(RuleBo.FROMDATE, cul));
            cmd.Parameters.AddWithValue("@v_TODATE", Convert.ToDateTime(RuleBo.TODATE, cul));
            cmd.Parameters.AddWithValue("@v_CREATEDBY", RuleBo.CREATEBY);
            OleDbParameter conid = new OleDbParameter("@v_count", OleDbType.Integer);
            conid.Direction = ParameterDirection.Output;
            conid.Size = 10;
            cmd.Parameters.Add(conid);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            cid = conid.Value.ToString();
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
        return cid;
    }
    public DataTable FillPayoutDal(string searchstr, string entitycode)
    {
        OleDbDataAdapter adpt = null;
        DataTable Agentdt = null;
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
                    condquery += " AND ( CAP.AGENT_MOB LIKE '%'||?||'%' OR CAP.AGENTIDNO LIKE '%'||?||'%')";
                    type = "number";
                }
                else
                {
                    condquery += " AND (UPPER(CAP.AGENT_NAME) LIKE  '%'||?||'%' OR UPPER(CAP.AGENTTYPE) LIKE  '%'||?||'%' )";
                }
            }
            string sql = "SELECT CAP.*,LAP.LASTPAIDAMT,LAP.LASTTOTALAMOUNT,LAP.LASTCARDNO,LAP.LASTCOMMITAMT FROM (SELECT AG.*,CP.PAIDAMT,CP.CTOTALAMOUNT,CP.CARDSALENO,CP.CURRENTCOMMITAMT FROM (SELECT C.AGENTID,C.AGENT_NAME,C.AGENT_MOB,C.AGENTTYPEID,C.STATUS,C.ENTITYCODE,E.AGENTTYPE,C.AGENTIDNO FROM PAYER_AGENT C LEFT OUTER JOIN AGENTTYPEMASTER E ON C.AGENTTYPEID=E.AGENTTYPEID )AG "+
                         " LEFT OUTER JOIN (SELECT B.*,L.PAIDAMT AS PAIDAMT FROM (SELECT SUM(D.NETPAYABLEAMT) CTOTALAMOUNT,D.AGENTID,COUNT(D.TRANSACTIONID)AS CARDSALENO,SUM(DECODE(D.COMMISIONTYPE,'A',D.CARDNEWSALE,'P',(D.NETPAYABLEAMT*(d.CARDNEWSALE/100)))) AS CURRENTCOMMITAMT "+
                         "FROM (SELECT NVL(DECODE(M.CARDNEWSALE,NULL,N.CARDNEWSALE,M.CARDNEWSALE),0) CARDNEWSALE ,DECODE(M.SALECARDTYE,NULL,N.SALECARDTYE,M.SALECARDTYE) SALECARDTYE ,DECODE (M.COMMISIONTYPE,NULL,N.COMMISIONTYPE,M.COMMISIONTYPE) COMMISIONTYPE ,M.AGENTID,M.PREMIUM,M.NETPAYABLEAMT,M.TRANSACTIONID"+ 
                         " FROM (SELECT B.SALECARDTYE,B.CARDNEWSALE,B.COMMISIONTYPE,A.POLICYID,A.INSCOMP_CODE,A.AGENTID,A.AGENT_NAME,A.AGENT_MOB,A.AGENTTYPEID,A.STATUS,A.SALE_DATE,A.PREMIUM,A.NETPAYABLEAMT,A.TRANSACTIONID FROM ( SELECT B.SALECARDTYPE,B.POLICYID,B.INSCOMP_CODE,C.AGENTID,C.AGENT_NAME,C.AGENT_MOB,C.AGENTTYPEID,C.STATUS,B.CARDPREMIUM PREMIUM, "+
                         " B.NETPAYABLEAMT,B.TRANSACTIONID,B.SALE_DATE FROM AGENT_CARDSALETRANSACTION B,PAYER_AGENT C WHERE C.AGENTID=B.AGENTID AND (TO_CHAR(SALE_DATE,'MON/yyyy')) =(TO_CHAR(SYSDATE,'MON/yyyy'))) A LEFT OUTER JOIN (SELECT SALECARDTYE ,CARDNEWSALE,COMMISIONTYPE,POLICYID,AGENTID,INSURANCECOMP,FROMDATE,TODATE FROM CARDSALEPAYOUTRULES)B "+
                         " ON (B.AGENTID=A.AGENTID AND B.INSURANCECOMP=A.INSCOMP_CODE AND B.POLICYID=A.POLICYID AND B.SALECARDTYE=A.SALECARDTYPE AND A.SALE_DATE BETWEEN B.FROMDATE AND B.TODATE)) M LEFT OUTER JOIN (SELECT SALECARDTYE,CARDNEWSALE,COMMISIONTYPE,POLICYID,AGENTID,FROMDATE,TODATE,INSURANCECOMP FROM CARDSALEPAYOUTRULES WHERE SALECARDTYE='3') N "+
                         " ON (M.AGENTID=N.AGENTID AND N.INSURANCECOMP= M.INSCOMP_CODE AND M.POLICYID=N.POLICYID AND M.SALECARDTYE IS NULL AND M.SALE_DATE BETWEEN N.FROMDATE AND N.TODATE)) D GROUP BY D.AGENTID)B LEFT OUTER JOIN (SELECT AGENTID,SUM(PAIDAMT) PAIDAMT FROM AGENTPAYOUTINFO WHERE (TO_CHAR(ENTRYDATE,'MON/yyyy')) =(TO_CHAR(SYSDATE,'MON/yyyy')) GROUP BY AGENTID ) L ON (L.AGENTID=B.AGENTID ))CP ON (AG.AGENTID=CP.AGENTID))CAP"+
                         " LEFT OUTER JOIN (SELECT B.*,L.PAIDAMT AS LASTPAIDAMT FROM (SELECT SUM(D.NETPAYABLEAMT) LASTTOTALAMOUNT,D.AGENTID,COUNT(D.TRANSACTIONID)AS LASTCARDNO,SUM(DECODE(D.COMMISIONTYPE,'A',D.CARDNEWSALE,'P',(D.NETPAYABLEAMT*(d.CARDNEWSALE/100)))) AS LASTCOMMITAMT FROM (SELECT NVL(DECODE(M.CARDNEWSALE,NULL,N.CARDNEWSALE,M.CARDNEWSALE),0) CARDNEWSALE ,DECODE(M.SALECARDTYE,NULL,N.SALECARDTYE,M.SALECARDTYE) SALECARDTYE ,"+
                         " DECODE (M.COMMISIONTYPE,NULL,N.COMMISIONTYPE,M.COMMISIONTYPE) COMMISIONTYPE ,M.agentid,M.PREMIUM,M.NETPAYABLEAMT,M.TRANSACTIONID FROM (SELECT B.SALECARDTYE,B.CARDNEWSALE,B.COMMISIONTYPE,A.POLICYID,A.INSCOMP_CODE,A.AGENTID,A.AGENT_NAME,A.AGENT_MOB,A.AGENTTYPEID,A.STATUS,A.SALE_DATE,A.PREMIUM,A.NETPAYABLEAMT,A.TRANSACTIONID FROM ( SELECT B.SALECARDTYPE,B.POLICYID,B.INSCOMP_CODE,C.AGENTID,C.AGENT_NAME,C.AGENT_MOB,"+
                         " C.AGENTTYPEID,C.STATUS,B.CARDPREMIUM PREMIUM,B.NETPAYABLEAMT,B.TRANSACTIONID,B.SALE_DATE FROM AGENT_CARDSALETRANSACTION B,PAYER_AGENT C WHERE C.AGENTID=B.AGENTID AND (TO_CHAR(SALE_DATE,'MON/yyyy')) =(TO_CHAR (ADD_MONTHS (SYSDATE, -1),'MON/yyyy')))A LEFT OUTER JOIN (SELECT SALECARDTYE ,CARDNEWSALE,COMMISIONTYPE,POLICYID,AGENTID,INSURANCECOMP,FROMDATE,TODATE FROM CARDSALEPAYOUTRULES)B "+
                         " ON (A.AGENTID=B.AGENTID AND B.INSURANCECOMP=A.INSCOMP_CODE AND A.POLICYID=B.POLICYID AND A.SALECARDTYPE=B.SALECARDTYE AND A.SALE_DATE BETWEEN B.FROMDATE AND B.TODATE)) M LEFT OUTER JOIN (SELECT SALECARDTYE,CARDNEWSALE,COMMISIONTYPE,POLICYID,AGENTID,FROMDATE,TODATE,INSURANCECOMP FROM CARDSALEPAYOUTRULES WHERE SALECARDTYE='3') N ON (N.AGENTID=M.AGENTID AND N.INSURANCECOMP= M.INSCOMP_CODE AND N.POLICYID=M.POLICYID AND M.SALECARDTYE IS NULL AND M.SALE_DATE BETWEEN N.FROMDATE AND N.TODATE)) D GROUP BY D.AGENTID) B "+
                         " LEFT OUTER JOIN (SELECT AGENTID,SUM(PAIDAMT) PAIDAMT FROM AGENTPAYOUTINFO WHERE (TO_CHAR(ENTRYDATE,'MON/yyyy')) =(TO_CHAR (ADD_MONTHS (SYSDATE, -1),'MON/yyyy')) GROUP BY AGENTID ) L ON (L.AGENTID=B.AGENTID ))LAP ON CAP.AGENTID=LAP.AGENTID WHERE CAP.ENTITYCODE =?" + condquery + " ORDER BY CAP.AGENTID ";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (searchstr.Length > 2)
            {
                cmd.Parameters.AddWithValue("searchkey", searchstr);
                cmd.Parameters.AddWithValue("searchkey", searchstr);
            }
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
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
        }
        return Agentdt;
    }
    #endregion
}
