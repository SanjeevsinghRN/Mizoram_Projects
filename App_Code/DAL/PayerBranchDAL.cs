using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for BranchDAL
/// </summary>

public class PayerBranchDAL
{
    #region PRIVATE FIELDS
    PAYER_BRANCHMANAGE BranchBO = null;
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public PayerBranchDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillBranchInbox(string SrchStr, string entitycode)
    {
        DataTable branchdt = new DataTable();
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string condquery = "";
        string type = "string";
        long mob;
       
        try
        {
            if (SrchStr.Length > 2)
            {
                if (Int64.TryParse(SrchStr, out mob))
                {
                    condquery += "and (MGR_MOB LIKE '%'+ ? +'%')";
                    type = "number";
                }
                else
                {
                    condquery += " and ( UPPER(BRANCHNAME) like '%'+ ? +'%' or UPPER(BRANCH_ZONE) like '%'+ ? +'%' or UPPER(BRANCH_MGR) like '%'+ ? +'%'  or UPPER(Status)=? ) ";
                }
            }

            string sql = "SELECT BRANCHNAME,BRANCHCODE,BRANCH_ZONE,BRANCH_MGR,MGR_MOB,PHONE,ADDRESS,CITY,EMP_SIZE,CONVERT(varchar(10),STARTDATE,103)AS STARTDATE,EMAIL,STATUS,(CASE WHEN DATALENGTH(REMARKS)>20 THEN  SUBSTRING(REMARKS,0,20) + '...' else REMARKS END) REMARKS FROM PAYER_BRANCH WHERE entitycode=? " + condquery + " ORDER BY branchname ASC ";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);

            if (SrchStr.Length > 2)
            {

                if (type.Equals("number"))
                {
                    cmd.Parameters.AddWithValue("@param1", SrchStr);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@param1", SrchStr);
                    cmd.Parameters.AddWithValue("@param1", SrchStr);
                    cmd.Parameters.AddWithValue("@param1", SrchStr);
                    cmd.Parameters.AddWithValue("@param1", SrchStr);
                    //cmd.Parameters.AddWithValue("@param1", branch.STATUS);
                }
            }
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(branchdt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (adpt != null) { adpt.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return branchdt;
    }

    public void SaveBranch(PAYER_BRANCHMANAGE branch)
    {
        OleDbCommand InsCmd = null;
        try
        {
            InsCmd = new OleDbCommand("PAYER_BRANCHMANAGE", conn);
            InsCmd.CommandType = CommandType.StoredProcedure;

            if (branch.BtnType.Equals("Save"))
            {
                InsCmd.Parameters.AddWithValue("@vflag", "INSERT");
                InsCmd.Parameters.AddWithValue("@vBRANCHCODE", "");
            }
            else
            {
                InsCmd.Parameters.AddWithValue("@vflag", "UPDATE");
                InsCmd.Parameters.AddWithValue("@vBRANCHCODE", branch.BRANCHCODE);
            }
            InsCmd.Parameters.AddWithValue("@vENTITYCODE", branch.ENTITYCODE);
            InsCmd.Parameters.AddWithValue("@vBRANCHNAME", branch.BRANCHNAME);
            InsCmd.Parameters.AddWithValue("@vBRANCH_MGR", branch.BRANCH_MGR);
            if (branch.MGR_MOB != "")
            {
                InsCmd.Parameters.AddWithValue("@vMGR_MOB", branch.MGR_MOB);
            }
            else
            {
                InsCmd.Parameters.AddWithValue("@vMGR_MOB", DBNull.Value);
            }
            InsCmd.Parameters.AddWithValue("@vBRANCH_ZONE", branch.BRANCH_ZONE);
            InsCmd.Parameters.AddWithValue("@vADDRESS", branch.ADDRESS);
            InsCmd.Parameters.AddWithValue("@vCITY", branch.CITY);
            if (branch.PINCODE != "")
            {
                InsCmd.Parameters.AddWithValue("@vPINCODE", branch.PINCODE);
            }
            else
            {
                InsCmd.Parameters.AddWithValue("@vPINCODE", DBNull.Value);
            }
            InsCmd.Parameters.AddWithValue("@vSTATE", branch.STATE);
            InsCmd.Parameters.AddWithValue("@vCOUNTRY", branch.COUNTRY);
            InsCmd.Parameters.AddWithValue("@vPHONE", branch.PHONE);
            InsCmd.Parameters.AddWithValue("@vFAX", branch.FAX);
            InsCmd.Parameters.AddWithValue("@vEMAIL", branch.EMAIL);
            InsCmd.Parameters.AddWithValue("@vWEBSITE", branch.Website);
            if (branch.AGENT_SIZE != "")
            {
                InsCmd.Parameters.AddWithValue("@vEMP_SIZE", branch.AGENT_SIZE);
            }
            else
            {
                InsCmd.Parameters.AddWithValue("@vAGENT_SIZE", DBNull.Value);
            }

            if (branch.EMP_SIZE != "")
            {
                InsCmd.Parameters.AddWithValue("@vAGENT_SIZE", branch.EMP_SIZE);
            }
            else
            {
                InsCmd.Parameters.AddWithValue("@vEMP_SIZE", DBNull.Value);
            }

            if (branch.Cus_size != "")
            {
                InsCmd.Parameters.AddWithValue("@vCUS_SIZE", branch.Cus_size);
            }
            else
            {
                InsCmd.Parameters.AddWithValue("@vCUS_SIZE", DBNull.Value);
            }
            if (branch.STARTDATE != "")
            {
                InsCmd.Parameters.AddWithValue("@vSTARTDATE", branch.STARTDATE);
            }
            else
            {
                InsCmd.Parameters.AddWithValue("@vSTARTDATE", DBNull.Value);
            }
            InsCmd.Parameters.AddWithValue("@vSTARTBY", branch.STARTBY);
            InsCmd.Parameters.AddWithValue("@vBRANCH_BANK", branch.BRANCH_BANK);
            InsCmd.Parameters.AddWithValue("@vBANK_CITY", branch.BANK_CITY);
            InsCmd.Parameters.AddWithValue("@vBANK_MICR", branch.BANK_MICR);
            InsCmd.Parameters.AddWithValue("@vBRANCH_ACCNO", branch.BRANCH_ACCNO);
            InsCmd.Parameters.AddWithValue("@vREMARKS", branch.REMARKS);
            InsCmd.Parameters.AddWithValue("@vSTATUS", "Active");
            InsCmd.Parameters.AddWithValue("@vCREATEBY", branch.CreateBy);
            conn.Open();
            InsCmd.ExecuteNonQuery();

        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (InsCmd != null) { InsCmd.Dispose(); }
        }
    }

    public PAYER_BRANCHMANAGE FillBranchDetails(string branchcode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;
        BranchBO = new PAYER_BRANCHMANAGE();
        
        try
        {
            branchdt = new DataTable();
            string sql = "SELECT a.*,convert(varchar(10),a.STARTDATE,103) AS STARTDATE1 FROM PAYER_BRANCH a WHERE branchcode=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vbranchcode", branchcode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(branchdt);
            if (branchdt.Rows.Count > 0)
            {
                BranchBO.BRANCHNAME = branchdt.Rows[0]["BRANCHNAME"].ToString();
                BranchBO.BRANCH_MGR = branchdt.Rows[0]["BRANCH_MGR"].ToString();
                BranchBO.MGR_MOB = branchdt.Rows[0]["MGR_MOB"].ToString();
                BranchBO.BRANCH_ZONE = branchdt.Rows[0]["BRANCH_ZONE"].ToString();
                BranchBO.ADDRESS = branchdt.Rows[0]["ADDRESS"].ToString();
                BranchBO.CITY = branchdt.Rows[0]["CITY"].ToString();
                BranchBO.PINCODE =branchdt.Rows[0]["PINCODE"].ToString();
                BranchBO.STATE = branchdt.Rows[0]["STATE"].ToString();
                BranchBO.COUNTRY = branchdt.Rows[0]["COUNTRY"].ToString();
                BranchBO.PHONE = branchdt.Rows[0]["PHONE"].ToString();
                BranchBO.FAX = branchdt.Rows[0]["FAX"].ToString();
                BranchBO.EMAIL = branchdt.Rows[0]["EMAIL"].ToString();
                BranchBO.Website = branchdt.Rows[0]["WEBSITE"].ToString();
                BranchBO.EMP_SIZE = branchdt.Rows[0]["EMP_SIZE"].ToString();
                BranchBO.AGENT_SIZE = branchdt.Rows[0]["AGENT_SIZE"].ToString();
                BranchBO.Cus_size = branchdt.Rows[0]["CUS_SIZE"].ToString();
                BranchBO.STARTDATE = branchdt.Rows[0]["STARTDATE1"].ToString();
                BranchBO.STARTBY = branchdt.Rows[0]["STARTBY"].ToString();
                BranchBO.REMARKS = branchdt.Rows[0]["REMARKS"].ToString();
                BranchBO.BRANCH_BANK = branchdt.Rows[0]["BRANCH_BANK"].ToString();
                BranchBO.BANK_CITY = branchdt.Rows[0]["BANK_CITY"].ToString();
                BranchBO.BANK_MICR = branchdt.Rows[0]["BANK_MICR"].ToString();
                BranchBO.BRANCH_ACCNO = branchdt.Rows[0]["BRANCH_ACCNO"].ToString();
                BranchBO.STATUS = branchdt.Rows[0]["STATUS"].ToString();
            }
          
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
          
        }
        return BranchBO;
    }

    public void BtnActivate(string status, string branchcode)
    {
        OleDbCommand cmd = null;      
        try
        {
            string sql = "UPDATE PAYER_BRANCH SET STATUS=?  WHERE BRANCHCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vSTATUS", status);
            cmd.Parameters.AddWithValue("@vbranchcode", branchcode);
            conn.Open();
            cmd.ExecuteNonQuery();
            
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public DataTable PayerBranches(string Entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;
       
        try
        {
            branchdt = new DataTable();
            string sql = "SELECT BRANCHCODE,BRANCHNAME,BRANCH_ZONE FROM PAYER_BRANCH WHERE entitycode=? and STATUS=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEntitycode", Entitycode);
            cmd.Parameters.AddWithValue("@vstatus","Active");
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(branchdt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return branchdt;
    }


    //public DataTable AffZone()
    //{
    //    OleDbCommand cmd = null;
    //    OleDbDataAdapter adpt = null;
    //    DataTable branchdt = null;
    //    string sql = "SELECT DISTINCT ZONE,PAYERCODE FROM  CGHS_ADDRESS";
    //    try
    //    {
    //        cmd = new OleDbCommand(sql, conn);
    //        adpt = new OleDbDataAdapter(cmd);
    //        branchdt = new DataTable();
    //        adpt.Fill(branchdt);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw (ex);
    //    }
    //    finally
    //    {
    //        if (cmd != null) { cmd.Dispose(); }
    //        if (adpt != null) { adpt.Dispose(); }
    //    }
    //    return branchdt;
    //}


    //public DataTable TPAZone()
    //{
    //    OleDbCommand cmd = null;
    //    OleDbDataAdapter adpt = null;
    //    DataTable branchdt = null;
    //    string sql = "select tpazone from tpazone";
    //    try
    //    {
    //        cmd = new OleDbCommand(sql, conn);
    //        adpt = new OleDbDataAdapter(cmd);
    //        branchdt = new DataTable();
    //        adpt.Fill(branchdt);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw (ex);
    //    }
    //    finally
    //    {
    //        if (cmd != null) { cmd.Dispose(); }
    //        if (adpt != null) { adpt.Dispose(); }
    //    }
    //    return branchdt;
    //}
    public DataTable GenerateBranchMIS(string entitycode, string entitytype, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string TpaCode, string InsCode)
    {
        DataTable globalDataTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string condition = "";
            string commonquery = "";
            int totalcnt = 15;

            if (BranchZone.Length > 0)
            {
                condition += " AND BRANCHZONE=?";
            }
            if (BranchCode.Length > 0)
            {
                condition += " AND BRANCHCODE=?";
            }
            if (PolicyType.Length > 0)
            {
                condition += " AND POLICYTYPE=?";
            }
            if (Corporate.Length > 0)
            {
                condition += " AND CORPORATE=?";
            }
            if (MembType.Length > 0)
            {
                condition += " AND MEMBTYPE=?";
            }
            if (status.Length > 0)
            {
                condition += " AND a.STATUS=?";
            }

            if (TpaCode.Length > 0)
            {
                condition += " AND a.ENTITYCODE =?";
            }
            if (InsCode.Length > 0)
            {
                condition += " AND INSCOMPCODE =?";
            }

            switch (entitytype)
            {
                case "T":
                    //commonquery = @" SELECT BRANCHZONE,MAX(BRANCHNAME)BRANCHNAME,md.BRANCHCODE,SUM(COUNT)COUNT,SUM(ActiveMembers)ActiveMembers,MAX(Agents)Agents,MAX(ActiveAgents)ActiveAgents,SUM(POLICYPREMIUM)POLICYPREMIUM,MAX(entitycode)entitycode,(CASE WHEN SUM(claimamount) IS NULL THEN 0 ELSE SUM(claimamount) END) claimamt FROM(SELECT BRANCHZONE,MAX(BRANCHNAME)BRANCHNAME,xy.BRANCHCODE,SUM(COUNT)COUNT,SUM(ActiveMembers)ActiveMembers,MAX(Agents)Agents,MAX(ActiveAgents)ActiveAgents,SUM(POLICYPREMIUM)POLICYPREMIUM,MAX(entitycode)entitycode FROM ( " +
                    //       " SELECT BRANCHZONE,MAX(BRANCHNAME)BRANCHNAME,BRANCHCODE,COUNT('')COUNT,COUNT(a.MEMBERID)ActiveMembers,SUM(POLICYPREMIUM)POLICYPREMIUM,MAX(a.entitycode)entitycode FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND a.status='Active' AND a.ENTITYCODE=? " + condition + "   GROUP BY BRANCHZONE,BRANCHCODE UNION SELECT BRANCHZONE,MAX(BRANCHNAME)BRANCHNAME,BRANCHCODE,COUNT(a.MEMBERID)COUNT,COUNT('')ActiveMembers,SUM(0)POLICYPREMIUM,MAX(a.entitycode)entitycode FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID  AND a.ENTITYCODE=?  " + condition + "  GROUP BY BRANCHZONE,BRANCHCODE) xy " +
                    //       " LEFT OUTER JOIN (SELECT BRANCHCODE,SUM(Agents)Agents,SUM(ActiveAgents)ActiveAgents FROM ((SELECT DISTINCT agentcode  agentcode,BRANCHCODE,COUNT('')Agents,COUNT(DISTINCT agentcode)ActiveAgents FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND agentcode='DIRECT' AND a.status='Active' AND a.ENTITYCODE=? " + condition + "  AND  BRANCHZONE IS NOT NULL  GROUP BY BRANCHCODE,agentcode UNION SELECT DISTINCT AGENTID  agentcode,BRANCHCODE,COUNT('')Agents,COUNT(DISTINCT AGENTID)ActiveAgents FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b,PAYER_AGENT c WHERE a.MEMBERID=b.MEMBERID AND a.AGENTCODE=c.AGENTID AND c.status='Active' AND a.ENTITYCODE=? " + condition + "   AND BRANCHZONE IS NOT NULL GROUP BY BRANCHCODE,AGENTID) " +
                    //       " UNION SELECT DISTINCT agentcode  agentcode,BRANCHCODE,COUNT(DISTINCT agentcode)Agents,COUNT('')ActiveAgents FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND agentcode='DIRECT'  AND a.ENTITYCODE=?  " + condition + " AND  BRANCHZONE IS NOT NULL  GROUP BY BRANCHCODE,agentcode UNION SELECT DISTINCT AGENTID  agentcode,BRANCHCODE,COUNT(DISTINCT AGENTID)Agents,COUNT('')ActiveAgents FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b,PAYER_AGENT c WHERE a.MEMBERID=b.MEMBERID AND a.AGENTCODE=c.AGENTID  AND a.ENTITYCODE=? " + condition + "   AND BRANCHZONE IS NOT NULL GROUP BY BRANCHCODE,AGENTID )GROUP BY BRANCHCODE ) yz ON(xy.BRANCHCODE=yz.BRANCHCODE) GROUP BY BRANCHZONE,xy.BRANCHCODE )md " +
                    //       " LEFT OUTER JOIN ( SELECT SUM(claimamount)claimamount,MAX(tpacode) tpacode,BRANCHCODE  FROM ( SELECT a.MEMBERID,ENTITYCODE,BRANCHCODE  FROM  PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND status='Active' AND ENTITYCODE=?  " + condition + " ) mv LEFT OUTER JOIN ((SELECT mn.* FROM (SELECT PR_TPAID,SUM(claimamount)claimamount,MAX(tpacode) tpacode FROM (SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE WHERE pr_tpacode=? GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno GROUP BY PR_TPAID)  GROUP BY PR_TPAID )mn))sv ON(sv.PR_TPAID=mv.MEMBERID) WHERE PR_TPAID IS NOT NULL GROUP BY BRANCHCODE ) sd ON (md.BRANCHCODE=sd.BRANCHCODE AND sd.tpacode=md.entitycode ) GROUP BY BRANCHZONE,md.BRANCHCODE  ORDER BY BRANCHZONE ASC ";
                     commonquery = @"SELECT BRANCHZONE,MAX(BRANCHNAME)BRANCHNAME,md.BRANCHCODE,SUM(COUNT)COUNT,SUM(ActiveMembers)ActiveMembers,MAX(Agents)Agents,MAX(ActiveAgents)ActiveAgents,SUM(POLICYPREMIUM)POLICYPREMIUM,MAX(entitycode)entitycode,(CASE WHEN SUM(claimamount) IS NULL THEN 0 ELSE SUM(claimamount) END) claimamt FROM( SELECT BRANCHZONE,MAX(BRANCHNAME)BRANCHNAME,xy.BRANCHCODE,SUM(COUNT)COUNT,SUM(ActiveMembers)ActiveMembers,MAX(Agents)Agents,MAX(ActiveAgents)ActiveAgents,SUM(POLICYPREMIUM)POLICYPREMIUM,MAX(entitycode)entitycode FROM (SELECT BRANCHZONE,MAX(BRANCHNAME)BRANCHNAME,BRANCHCODE,COUNT('')COUNT,COUNT(a.MEMBERID)ActiveMembers,SUM(POLICYPREMIUM)POLICYPREMIUM,MAX(a.entitycode)entitycode FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND a.status='Active' AND a.ENTITYCODE=?  " + condition + "  GROUP BY BRANCHZONE,BRANCHCODE UNION SELECT BRANCHZONE,MAX(BRANCHNAME)BRANCHNAME,BRANCHCODE,COUNT(a.MEMBERID)COUNT,COUNT('')ActiveMembers,SUM(0)POLICYPREMIUM,MAX(a.entitycode)entitycode FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID  AND a.ENTITYCODE=?  " + condition + "   GROUP BY BRANCHZONE,BRANCHCODE) xy LEFT OUTER JOIN(SELECT BRANCHCODE,SUM(Agents)Agents,SUM(ActiveAgents)ActiveAgents FROM ((SELECT DISTINCT agentcode  agentcode,BRANCHCODE,COUNT('')Agents,COUNT(DISTINCT agentcode)ActiveAgents FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND agentcode='DIRECT' AND a.status='Active' AND a.ENTITYCODE=? " + condition + " AND  BRANCHZONE IS NOT NULL  GROUP BY BRANCHCODE,agentcode UNION SELECT DISTINCT AGENTID  agentcode,BRANCHCODE,COUNT('')Agents,COUNT(DISTINCT AGENTID)ActiveAgents FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b,PAYER_AGENT c WHERE a.MEMBERID=b.MEMBERID AND a.AGENTCODE=c.AGENTID AND c.status='Active' AND a.ENTITYCODE=? " + condition + "  AND BRANCHZONE IS NOT NULL GROUP BY BRANCHCODE,AGENTID) UNION SELECT DISTINCT agentcode  agentcode,BRANCHCODE,COUNT(DISTINCT agentcode)Agents,COUNT('')ActiveAgents FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND agentcode='DIRECT'  AND a.ENTITYCODE=? " + condition + " AND BRANCHZONE IS NOT NULL  GROUP BY BRANCHCODE,agentcode UNION SELECT DISTINCT AGENTID  agentcode,BRANCHCODE,COUNT(DISTINCT AGENTID)Agents,COUNT('')ActiveAgents FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b,PAYER_AGENT c WHERE a.MEMBERID=b.MEMBERID AND a.AGENTCODE=c.AGENTID  AND a.ENTITYCODE=?  " + condition + "  AND BRANCHZONE IS NOT NULL GROUP BY BRANCHCODE,AGENTID )r2 GROUP BY BRANCHCODE ) yz ON(xy.BRANCHCODE=yz.BRANCHCODE) GROUP BY BRANCHZONE,xy.BRANCHCODE) md LEFT OUTER JOIN (SELECT SUM(claimamount)claimamount,MAX(tpacode) tpacode,BRANCHCODE  FROM ( SELECT a.MEMBERID,ENTITYCODE,BRANCHCODE  FROM  PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND status='Active' AND ENTITYCODE=?  " + condition + " ) mv LEFT OUTER JOIN (( SELECT mn.* FROM ( SELECT PR_TPAID,SUM(claimamount)claimamount,MAX(tpacode) tpacode FROM ( SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE WHERE pr_tpacode=? GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno GROUP BY PR_TPAID)r1 GROUP BY PR_TPAID )mn))sv ON(sv.PR_TPAID=mv.MEMBERID) WHERE PR_TPAID IS NOT NULL GROUP BY BRANCHCODE ) sd ON ( md.BRANCHCODE=sd.BRANCHCODE AND sd.tpacode=md.entitycode )GROUP BY BRANCHZONE,md.BRANCHCODE ORDER BY BRANCHZONE ASC";

                    break;
                case "I":
                    commonquery = @" SELECT BRANCHZONE,MAX(BRANCHNAME)BRANCHNAME,md.BRANCHCODE,SUM(COUNT)COUNT,SUM(ActiveMembers)ActiveMembers,MAX(Agents)Agents,MAX(ActiveAgents)ActiveAgents,SUM(POLICYPREMIUM)POLICYPREMIUM,MAX(entitycode)entitycode,(CASE WHEN SUM(claimamount) IS NULL THEN 0 ELSE SUM(claimamount) END) claimamt FROM(SELECT BRANCHZONE,MAX(BRANCHNAME)BRANCHNAME,xy.BRANCHCODE,SUM(COUNT)COUNT,SUM(ActiveMembers)ActiveMembers,MAX(Agents)Agents,MAX(ActiveAgents)ActiveAgents,SUM(POLICYPREMIUM)POLICYPREMIUM,MAX(entitycode)entitycode FROM ( SELECT BRANCHZONE,MAX(BRANCHNAME)BRANCHNAME,BRANCHCODE,COUNT('')COUNT,COUNT(a.MEMBERID)ActiveMembers,SUM(POLICYPREMIUM)POLICYPREMIUM,MAX(a.entitycode)entitycode FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND a.status='Active' AND a.ENTITYCODE=? " + condition + "   GROUP BY BRANCHZONE,BRANCHCODE UNION SELECT BRANCHZONE,MAX(BRANCHNAME)BRANCHNAME,BRANCHCODE,COUNT(a.MEMBERID)COUNT,COUNT('')ActiveMembers,SUM(0)POLICYPREMIUM,MAX(a.entitycode)entitycode FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID  AND a.ENTITYCODE=?  " + condition + "  GROUP BY BRANCHZONE,BRANCHCODE) xy  LEFT OUTER JOIN (SELECT BRANCHCODE,SUM(Agents)Agents,SUM(ActiveAgents)ActiveAgents FROM ((SELECT DISTINCT agentcode  agentcode,BRANCHCODE,COUNT('')Agents,COUNT(DISTINCT agentcode)ActiveAgents FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND agentcode='DIRECT' AND a.status='Active' AND a.ENTITYCODE=? " + condition + "  AND  BRANCHZONE IS NOT NULL  GROUP BY BRANCHCODE,agentcode UNION SELECT DISTINCT AGENTID  agentcode,BRANCHCODE,COUNT('')Agents,COUNT(DISTINCT AGENTID)ActiveAgents FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b,PAYER_AGENT c WHERE a.MEMBERID=b.MEMBERID AND a.AGENTCODE=c.AGENTID AND c.status='Active' AND a.ENTITYCODE=? " + condition + "   AND BRANCHZONE IS NOT NULL GROUP BY BRANCHCODE,AGENTID) UNION SELECT DISTINCT agentcode  agentcode,BRANCHCODE,COUNT(DISTINCT agentcode)Agents,COUNT('')ActiveAgents FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND agentcode='DIRECT'  AND a.ENTITYCODE=? " + condition + " AND  BRANCHZONE IS NOT NULL  GROUP BY BRANCHCODE,agentcode UNION SELECT DISTINCT AGENTID  agentcode,BRANCHCODE,COUNT(DISTINCT AGENTID)Agents,COUNT('')ActiveAgents FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b,PAYER_AGENT c WHERE a.MEMBERID=b.MEMBERID AND a.AGENTCODE=c.AGENTID  AND a.ENTITYCODE=? " + condition + "   AND BRANCHZONE IS NOT NULL GROUP BY BRANCHCODE,AGENTID )r2 GROUP BY BRANCHCODE ) yz ON(xy.BRANCHCODE=yz.BRANCHCODE) GROUP BY BRANCHZONE,xy.BRANCHCODE )md  LEFT OUTER JOIN ( SELECT SUM(claimamount)claimamount,MAX(tpacode) tpacode,BRANCHCODE  FROM ( SELECT a.MEMBERID,ENTITYCODE,BRANCHCODE  FROM  PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND status='Active' AND ENTITYCODE=?  " + condition + " ) mv LEFT OUTER JOIN ((SELECT mn.* FROM (SELECT PR_TPAID,SUM(claimamount)claimamount,MAX(tpacode) tpacode FROM (SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE WHERE pr_tpacode=? GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno GROUP BY PR_TPAID)r1  GROUP BY PR_TPAID )mn))sv ON(sv.PR_TPAID=mv.MEMBERID) WHERE PR_TPAID IS NOT NULL GROUP BY BRANCHCODE ) sd ON (md.BRANCHCODE=sd.BRANCHCODE AND sd.tpacode=md.entitycode ) GROUP BY BRANCHZONE,md.BRANCHCODE  ORDER BY BRANCHZONE ASC ";

                    break;
            }



            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);

            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE", PolicyType);
            }
            if (Corporate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vCORPORATE", Corporate);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE", MembType);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS", status);
            }

            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode", InsCode);
            }


            cmd.Parameters.AddWithValue("@ventitycode0", entitycode);

            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE0", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE0", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE0", PolicyType);
            }
            if (Corporate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vCORPORATE0", Corporate);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE0", MembType);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS0", status);
            }

            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode0", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode0", InsCode);
            }

            cmd.Parameters.AddWithValue("@ventitycode1", entitycode);

            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE1", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE1", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE1", PolicyType);
            }
            if (Corporate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vCORPORATE1", Corporate);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE1", MembType);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS1", status);
            }

            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode1", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode1", InsCode);
            }

            cmd.Parameters.AddWithValue("@ventitycode2", entitycode);

            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE2", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE2", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE2", PolicyType);
            }
            if (Corporate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vCORPORATE2", Corporate);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE2", MembType);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS2", status);
            }

            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode2", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode2", InsCode);
            }

            cmd.Parameters.AddWithValue("@ventitycode3", entitycode);

            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE3", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE3", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE3", PolicyType);
            }
            if (Corporate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vCORPORATE3", Corporate);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE3", MembType);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS3", status);
            }

            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode3", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode3", InsCode);
            }

            cmd.Parameters.AddWithValue("@ventitycode4", entitycode);

            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE4", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE4", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE4", PolicyType);
            }
            if (Corporate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vCORPORATE4", Corporate);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE4", MembType);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS4", status);
            }

            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode4", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode4", InsCode);
            }

            cmd.Parameters.AddWithValue("@ventitycode5", entitycode);

            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE5", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE5", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE5", PolicyType);
            }
            if (Corporate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vCORPORATE5", Corporate);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE5", MembType);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS5", status);
            }

            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode5", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode5", InsCode);
            }
            cmd.Parameters.AddWithValue("@ventitycode6", entitycode);
            globalDataTable = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(globalDataTable);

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
        return globalDataTable;
    }
    #endregion
}