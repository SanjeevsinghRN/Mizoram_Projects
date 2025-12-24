/*'**************************************************************************************************
'   File Name			: ClaimsMISDAL.cs
'   Author Name		    :   
'   Date of creation	: 19/03/2011
'   Summary				: Data Acess Layer For Claims (Re-Imbursement) MIS
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 
' **************************************************************************************************/

using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Data.OleDb;


/// <summary>
/// Summary description for ReImbursementClaimsMISDAL
/// </summary>
public class ReImbursementClaimsMISDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    string sql = "";
    int CacheExp = 5;
    #endregion

    #region PUBLIC METHODS

    public ReImbursementClaimsMISDAL()
	{

	}
    
    public string GenerateMIS(ReImbursementClaimsMISBO claimsbo)
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string dateQuery = GetDateQuery(claimsbo.FromDate, claimsbo.ToDate, claimsbo.FilterType);
        string condition = "";
        string query = "";
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string msg = "";

        try
        {
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                condition += " AND CLAIMTYPE=? ";
            }
            if (claimsbo.edc_status != string.Empty)
            {
                condition += " AND edc_status=? ";
             
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                condition += " AND CLAIMSTATUS=? ";
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                condition += " AND HOSPCODE=? ";
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                condition += " AND TPAZONE=? ";
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                condition += " AND PR_TPACODE=? ";
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                condition += " AND pr_inscomp=? ";
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                condition += " AND VILLAGE=?";
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                condition += " AND FAMILYTYPE=? ";
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    condition += " AND VISITTYPE=? ";
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    condition += " AND SP_CLAIMTYPE LIKE '%'||?||'%'";
                }
            }
            if (claimsbo.BtnType.Equals("ED-CLAIMS"))
            {
                condition += " AND edc_status is not null ";
            }

            string entitytype = HttpContext.Current.Session["entitytype"].ToString();
            switch (entitytype)
            {
                case "T":
                    query = "SELECT REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,CLAIMTYPE,TREATMENTCOST,TOTALAPPAMOUNT,CLAIMSTATUS,TO_CHAR(DATETIME,'dd/MM/yyyy HH12:MIAM') REQTIME,TO_CHAR(AUTHORIZEDTIME,'dd/MM/yyyy HH12:MIAM') AUTHORIZEDTIME,TIMEDIFF,APPROVEDBY,DATETIME DATEORDER1,AUTHORIZEDTIME DATEORDER2,NOMINEE FROM CLAIM_REIMBURSE a,PAYER_MEMBNOMINEE c  WHERE  c.MEMBERID(+)=A.PR_TPAID  AND PR_TPACODE=? " + condition + " " + dateQuery + " ORDER BY dateorder1 DESC";
                    break;
                case "I":
                    query = "SELECT REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,CLAIMTYPE,TREATMENTCOST,TOTALAPPAMOUNT,CLAIMSTATUS,TO_CHAR(DATETIME,'dd/MM/yyyy HH12:MIAM') REQTIME,TO_CHAR(AUTHORIZEDTIME,'dd/MM/yyyy HH12:MIAM') AUTHORIZEDTIME,TIMEDIFF,APPROVEDBY,DATETIME DATEORDER1,AUTHORIZEDTIME DATEORDER2,'' NOMINEE FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + " ORDER BY dateorder1 DESC";
                    break;
            }

            cmd = new OleDbCommand(query, conn);
            adpt = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE);
            }

            if (claimsbo.edc_status != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.edc_status.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }


            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate != string.Empty) && (claimsbo.ToDate != string.Empty))
            {
                if (Payer.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    msg = "This is the report between " + claimsbo.FromDate.Trim() + " and " + claimsbo.ToDate.Trim() + "";
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
            }
            else
            {
                msg = "This is the default 30 days report!!";
            }
            dt = new DataTable();
            adpt.Fill(dt);
            string cachkey = "ClaimMISReImb_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (dt.Rows.Count < 1)
            {
                msg = "There is no data to display!!!"; ;
            }
            
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return msg;
    }

    public DataTable GenerateExpandedMIS(ReImbursementClaimsMISBO claimsbo)
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string dateQuery = GetDateQuery(claimsbo.FromDate, claimsbo.ToDate, claimsbo.FilterType);
        string condition = "";
        string query = "";
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;

        try
        {
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                condition += " AND CLAIMTYPE=? ";
            }

            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                condition += " AND CLAIMSTATUS=? ";
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                condition += " AND HOSPCODE=? ";
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                condition += " AND TPAZONE=? ";
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                condition += " AND PR_TPACODE=? ";
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                condition += " AND pr_inscomp=? ";
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                condition += " AND VILLAGE=?";
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                condition += " AND FAMILYTYPE=? ";
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    condition += " AND VISITTYPE=? ";
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    condition += " AND SP_CLAIMTYPE LIKE '%'||?||'%'";
                }
            }

            string entitytype = HttpContext.Current.Session["entitytype"].ToString();
            switch (entitytype)
            {
                case "T":
                    query = "SELECT  REFNO,PR_NAME,PR_SEX,PR_AGE,TPAZONE,PR_TPA,HOSPNAME,HOSP_ADDRESS,HOSP_LOC,HOSPREGNO, TREATDOCTOR, PR_IPOPNO ,INSCOMPNAME, PR_CORP,PR_CORPID , PR_POLNO ,PR_TPAID, PR_POLTYPE ,PR_ADD, a.VILLAGE ,PR_LOC  ,a.FAMILYTYPE ,FAMILYCARDTYPE, EMPLOYEENAME,POLNOMINEE , SUBSTR(A.RELATION,INSTR(A.RELATION,'|')+1) RELATION ,GROUPNAME , AGENTNAME  ,CLAIMTYPE , DECODE(CLAIMTYPE ,'OP',DECODE(VISITTYPE,1,'Post-Hospitalization',0,'Pre-Hospitalization'),'SP',SP_CLAIMTYPE,'') CLAIMFILTER , ADATE, DDATE, ROOMTYPE, TO_CHAR(DATETIME,'dd/MM/yyyy HH12:MIAM') REQTIME,TO_CHAR(AUTHORIZEDTIME,'dd/MM/yyyy HH12:MIAM') AUTHORIZEDTIME,TIMEDIFF,CLAIMSTATUS , trim(BOTH '0' FROM TRIM(LEADING '-' FROM TRIM(LEADING '+' FROM(TO_TIMESTAMP(TO_CHAR(DATETIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM') - TO_TIMESTAMP(TO_CHAR(TO_DATE(trim(CASE WHEN LENGTH(a.DDATE) - LENGTH(REPLACE(a.DDATE, '/', ''))=2 THEN CASE WHEN LENGTH(trim(REPLACE(a.DDATE,'.','')))='10' THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(a.DDATE),0,2)) BETWEEN 1 AND 31) AND (TO_NUMBER(SUBSTR(trim(a.DDATE),4,2)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(a.DDATE),7,4)) BETWEEN 1900 AND 9999) THEN a.DDATE||' '||12||':00:00 PM'ELSE NULL END WHEN LENGTH(trim(a.DDATE)) BETWEEN 17 AND 22 THEN CASE WHEN LENGTH(trim(a.DDATE))- LENGTH(TRANSLATE(trim(UPPER(a.DDATE)),'1234567890BCDEFGHIJKLNOQRSTUVWXYZ~!@#$%^&*()_+|}{?><`-=][''''.,','1234567890/:AMP'))=0  THEN CASE WHEN LENGTH(trim(a.DDATE)) - LENGTH(REPLACE(trim(a.DDATE), ':', ''))=1 THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(a.DDATE),0,INSTR(trim(a.DDATE),'/')-1)) BETWEEN 1 AND 31) AND(TO_NUMBER(SUBSTR(trim(a.DDATE),INSTR(trim(a.DDATE),'/',1,1)+1,INSTR(trim(a.DDATE),'/',1,2)-INSTR(trim(a.DDATE),'/',1,1)-1)) BETWEEN 1 AND 12)AND (TO_NUMBER(SUBSTR(a.DDATE, " +
                            " INSTR(trim(a.DDATE),'/',1,2)+1,INSTR(trim(a.DDATE),'/',1,2)-INSTR(trim(a.DDATE),'/',1,3)-1)) BETWEEN 1900 AND 9999) AND (TO_NUMBER(SUBSTR(trim(a.DDATE),INSTR(trim(a.DDATE),' ',1,1)+1,INSTR(trim(a.DDATE),':',1,1)-INSTR(trim(a.DDATE),' ',1,1)-1)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(a.DDATE),INSTR(trim(a.DDATE),':',1,1)+1,INSTR(trim(a.DDATE),' ',1,2)-INSTR(trim(a.DDATE),':',1,1)-1)) BETWEEN 0 AND 59) AND ((SUBSTR(trim(a.DDATE),-2)) = 'AM' OR (SUBSTR(trim(a.DDATE),-2)) = 'PM') THEN SUBSTR(a.DDATE,0,INSTR(a.DDATE,':'))||CASE WHEN LENGTH(TRIM(SUBSTR(a.DDATE,INSTR(a.DDATE,':')+1,2)))=1 THEN '0'||TRIM(SUBSTR(a.DDATE,INSTR(a.DDATE,':')+1,2)) ELSE TRIM(SUBSTR(a.DDATE,INSTR(a.DDATE,':')+1,2)) END ||':00'||SUBSTR(a.DDATE,LENGTH(TRIM(a.DDATE))-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END),'dd/MM/yyyy HH12:MI:SSAM'),'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))))) TATI , ADAILMENT , PDIAGNOSIS1 , (DECODE(a.INVESTIGATION,NULL,'' ,'Investigations: ' || a.INVESTIGATION || '; ' )  ||  DECODE(a.INTENSIVECARE,NULL,'' ,'Intensive Care: ' || a.INTENSIVECARE || '; ' )   ||   DECODE(a.MEDICALMANGEMENT,NULL,'' ,'Medical Management: ' || a.MEDICALMANGEMENT || '; ' )   ||  DECODE(a.SURGICALMANAGEMENT,NULL,'' ,'Surgical Management: ' || a.SURGICALMANAGEMENT || '; ' )   ||  DECODE(a.OTHERTREATMENT ,NULL,'' ,'Other Treatments: ' || a.OTHERTREATMENT  || ';' ) ) ProposedLineTreatment , PACKAGE_PRO, PACKAGE_RATE  ,TREATMENTCOST,APVR_AMT , EDC_AMT, TOTALAPPAMOUNT,'' CLAIMEDALLOWANCE,'' APPROVEDALLOWANCE,SUMASSURED,'' FAMILYMEMBERS ,REMAMT ,REMARKS,DATETIME DATEORDER " +
                            " FROM CLAIM_REIMBURSE a,PAYER_MEMEBRPOLICY_INFO b,PAYER_MEMBDEMOGRAPHIC c, PAYER_MEMBPOLICY d  WHERE A.PR_TPACODE=b.ENTITYCODE(+)  AND a.PR_POLNO = b.POLICYNO(+) AND a.PR_TPAID=c.MEMBERID(+) AND a.PR_TPAID=d.MEMBERID(+) AND PR_TPACODE=? " + condition + " " + dateQuery + " ORDER BY dateorder DESC";
                    break;
                case "I":
                    query = "SELECT  REFNO,PR_NAME,PR_SEX,PR_AGE,TPAZONE,PR_TPA,HOSPNAME,HOSP_ADDRESS,HOSP_LOC,HOSPREGNO, TREATDOCTOR, PR_IPOPNO ,INSCOMPNAME, PR_CORP,PR_CORPID , PR_POLNO ,PR_TPAID, PR_POLTYPE ,PR_ADD, a.VILLAGE ,PR_LOC  ,a.FAMILYTYPE ,FAMILYCARDTYPE, EMPLOYEENAME,POLNOMINEE , SUBSTR(A.RELATION,INSTR(A.RELATION,'|')+1) RELATION ,GROUPNAME , AGENTNAME  ,CLAIMTYPE , DECODE(CLAIMTYPE ,'OP',DECODE(VISITTYPE,1,'Post-Hospitalization',0,'Pre-Hospitalization'),'SP',SP_CLAIMTYPE,'') CLAIMFILTER , ADATE, DDATE, ROOMTYPE, TO_CHAR(DATETIME,'dd/MM/yyyy HH12:MIAM') REQTIME,TO_CHAR(AUTHORIZEDTIME,'dd/MM/yyyy HH12:MIAM') AUTHORIZEDTIME,TIMEDIFF,CLAIMSTATUS , trim(BOTH '0' FROM TRIM(LEADING '-' FROM TRIM(LEADING '+' FROM(TO_TIMESTAMP(TO_CHAR(DATETIME,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM') - TO_TIMESTAMP(TO_CHAR(TO_DATE(trim(CASE WHEN LENGTH(a.DDATE) - LENGTH(REPLACE(a.DDATE, '/', ''))=2 THEN CASE WHEN LENGTH(trim(REPLACE(a.DDATE,'.','')))='10' THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(a.DDATE),0,2)) BETWEEN 1 AND 31) AND (TO_NUMBER(SUBSTR(trim(a.DDATE),4,2)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(a.DDATE),7,4)) BETWEEN 1900 AND 9999) THEN a.DDATE||' '||12||':00:00 PM'ELSE NULL END WHEN LENGTH(trim(a.DDATE)) BETWEEN 17 AND 22 THEN CASE WHEN LENGTH(trim(a.DDATE))- LENGTH(TRANSLATE(trim(UPPER(a.DDATE)),'1234567890BCDEFGHIJKLNOQRSTUVWXYZ~!@#$%^&*()_+|}{?><`-=][''''.,','1234567890/:AMP'))=0  THEN CASE WHEN LENGTH(trim(a.DDATE)) - LENGTH(REPLACE(trim(a.DDATE), ':', ''))=1 THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(a.DDATE),0,INSTR(trim(a.DDATE),'/')-1)) BETWEEN 1 AND 31) AND(TO_NUMBER(SUBSTR(trim(a.DDATE),INSTR(trim(a.DDATE),'/',1,1)+1,INSTR(trim(a.DDATE),'/',1,2)-INSTR(trim(a.DDATE),'/',1,1)-1)) BETWEEN 1 AND 12)AND (TO_NUMBER(SUBSTR(a.DDATE, " +
                          " INSTR(trim(a.DDATE),'/',1,2)+1,INSTR(trim(a.DDATE),'/',1,2)-INSTR(trim(a.DDATE),'/',1,3)-1)) BETWEEN 1900 AND 9999) AND (TO_NUMBER(SUBSTR(trim(a.DDATE),INSTR(trim(a.DDATE),' ',1,1)+1,INSTR(trim(a.DDATE),':',1,1)-INSTR(trim(a.DDATE),' ',1,1)-1)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(a.DDATE),INSTR(trim(a.DDATE),':',1,1)+1,INSTR(trim(a.DDATE),' ',1,2)-INSTR(trim(a.DDATE),':',1,1)-1)) BETWEEN 0 AND 59) AND ((SUBSTR(trim(a.DDATE),-2)) = 'AM' OR (SUBSTR(trim(a.DDATE),-2)) = 'PM') THEN SUBSTR(a.DDATE,0,INSTR(a.DDATE,':'))||CASE WHEN LENGTH(TRIM(SUBSTR(a.DDATE,INSTR(a.DDATE,':')+1,2)))=1 THEN '0'||TRIM(SUBSTR(a.DDATE,INSTR(a.DDATE,':')+1,2)) ELSE TRIM(SUBSTR(a.DDATE,INSTR(a.DDATE,':')+1,2)) END ||':00'||SUBSTR(a.DDATE,LENGTH(TRIM(a.DDATE))-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END),'dd/MM/yyyy HH12:MI:SSAM'),'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))))) TATI , ADAILMENT , PDIAGNOSIS1 , (DECODE(a.INVESTIGATION,NULL,'' ,'Investigations: ' || a.INVESTIGATION || '; ' )  ||  DECODE(a.INTENSIVECARE,NULL,'' ,'Intensive Care: ' || a.INTENSIVECARE || '; ' )   ||   DECODE(a.MEDICALMANGEMENT,NULL,'' ,'Medical Management: ' || a.MEDICALMANGEMENT || '; ' )   ||  DECODE(a.SURGICALMANAGEMENT,NULL,'' ,'Surgical Management: ' || a.SURGICALMANAGEMENT || '; ' )   ||  DECODE(a.OTHERTREATMENT ,NULL,'' ,'Other Treatments: ' || a.OTHERTREATMENT  || ';' ) ) ProposedLineTreatment , PACKAGE_PRO, PACKAGE_RATE  ,TREATMENTCOST,APVR_AMT , EDC_AMT, TOTALAPPAMOUNT,'' CLAIMEDALLOWANCE,'' APPROVEDALLOWANCE,SUMASSURED,'' FAMILYMEMBERS ,REMAMT ,REMARKS,DATETIME DATEORDER " +
                          " FROM CLAIM_REIMBURSE a,PAYER_MEMEBRPOLICY_INFO b,PAYER_MEMBDEMOGRAPHIC c, PAYER_MEMBPOLICY d  WHERE A.PR_TPACODE=b.ENTITYCODE(+)  AND a.PR_POLNO = b.POLICYNO(+) AND a.PR_TPAID=c.MEMBERID(+) AND a.PR_TPAID=d.MEMBERID(+) AND PR_INSCOMP=? " + condition + " " + dateQuery + " ORDER BY dateorder DESC";
                    break;
            }

            cmd = new OleDbCommand(query, conn);
            adpt = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE);
            }

            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }


            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate != string.Empty) && (claimsbo.ToDate != string.Empty))
            {
                if (Payer.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
            }
            dt = new DataTable();
            adpt.Fill(dt);
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GenerateSPClaims(ReImbursementClaimsMISBO claimsbo)
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string dateQuery = GetDateQuery(claimsbo.FromDate, claimsbo.ToDate, claimsbo.FilterType);
        string condition = "";
        string query = "";
        string inscompcode = "Select Insurance";
        string village = "Select Village";
        string familytype = "Select Family Type";
        string specialclaimtype = "Select Special Claim Type";
        string status = "Select Status";
        string zone = "Select TPA Zone";
        string hospcode = "Select Hospital/Lab";
        string tpacode = "0";
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;

        try
        {
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                condition += " AND CLAIMSTATUS=? ";
                status = claimsbo.CLAIMSTATUS;
            }
            if (claimsbo.HOSPCODE != string.Empty)
            {
                condition += " AND HOSPCODE=? ";
                hospcode = claimsbo.HOSPCODE;
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                condition += " AND TPAZONE=? ";
                zone = claimsbo.TPAZONE;
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                condition += " AND PR_TPACODE=? ";
                tpacode = claimsbo.PR_TPACODE;
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                condition += " AND pr_inscomp=? ";
                inscompcode = claimsbo.pr_inscomp;
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                condition += " AND VILLAGE=?";
                village = claimsbo.VILLAGE;
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                condition += " AND FAMILYTYPE=? ";
                familytype = claimsbo.FAMILYTYPE;
            }
            if (claimsbo.SP_CLAIMTYPE != string.Empty)
            {
                condition += " AND SP_CLAIMTYPE LIKE '%'||?||'%'";
                specialclaimtype = claimsbo.SP_CLAIMTYPE;
            }
            string entitytype = Convert.ToString(HttpContext.Current.Session["entitytype"]);
            switch (entitytype)
            {
                case "T":
                    query = "SELECT SPCLAIMTYPE,COUNT(refno) total,SUM(reqamt) reqamt,SUM(appamt) appamt,'" + claimsbo.FromDate + "' as fromdate,'" + claimsbo.ToDate + "' as todate,'" + status + "' as status,'" + zone + "' as zone,'" + hospcode + "' as hospcode,'" + inscompcode + "' as inscompcode,'0' as tpacode,'" + village + "' as village,'" + familytype + "' as familytype,'" + specialclaimtype + "' as specialclaimtype FROM(SELECT  DISTINCT TRIM(SUBSTR(txt,INSTR(txt, '|', 1,LEVEL) + 1,INSTR (txt, '|', 1, LEVEL+1)- INSTR (txt, '|', 1, LEVEL) -1 )) AS SPCLAIMTYPE,refno,reqamt,appamt FROM (SELECT '|'||SP_CLAIMTYPE||'|' AS txt,refno,SP_CLAIMTYPE,NVL((TRANSLATE(UPPER(trim(TREATMENTCOST)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')),0) reqamt,NVL((TRANSLATE(UPPER(trim(APPAMOUNT )),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')),0) appamt,DATETIME FROM CLAIM_REIMBURSE WHERE claimtype='SP' AND PR_TPACODE=? " + condition + " " + dateQuery + ")a CONNECT BY LEVEL <=LENGTH(txt)-LENGTH(REPLACE(txt,'|',''))-1 ) GROUP BY SPCLAIMTYPE ORDER BY SPCLAIMTYPE";
                    break;
                case "I":
                    query = "SELECT SPCLAIMTYPE,COUNT(refno) total,SUM(reqamt) reqamt,SUM(appamt) appamt,'" + claimsbo.FromDate + "' as fromdate,'" + claimsbo.ToDate + "' as todate,'" + status + "' as status,'" + zone + "' as zone,'" + hospcode + "' as hospcode,'" + inscompcode + "' as inscompcode,'" + tpacode + "' as tpacode,'" + village + "' as village,'" + familytype + "' as familytype,'" + specialclaimtype + "' as specialclaimtype FROM(SELECT  DISTINCT TRIM(SUBSTR(txt,INSTR(txt, '|', 1,LEVEL) + 1,INSTR (txt, '|', 1, LEVEL+1)- INSTR (txt, '|', 1, LEVEL) -1 )) AS SPCLAIMTYPE,refno,reqamt,appamt FROM (SELECT '|'||SP_CLAIMTYPE||'|' AS txt,refno,SP_CLAIMTYPE,NVL((TRANSLATE(UPPER(trim(TREATMENTCOST)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')),0) reqamt,NVL((TRANSLATE(UPPER(trim(APPAMOUNT )),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')),0) appamt,DATETIME FROM CLAIM_REIMBURSE WHERE claimtype='SP' AND PR_INSCOMP=? " + condition + " " + dateQuery + ")a CONNECT BY LEVEL <=LENGTH(txt)-LENGTH(REPLACE(txt,'|',''))-1 ) GROUP BY SPCLAIMTYPE ORDER BY SPCLAIMTYPE";
                    break;
            }
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }


            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }

            if (claimsbo.SP_CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
            }
            if ((claimsbo.FromDate != string.Empty) && (claimsbo.ToDate != string.Empty))
            {
                if (Payer.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
            }

            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);

        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
  
    public string Generate_PieChart(ReImbursementClaimsMISBO claimsbo)
    {
        string msg = "";
        string condition = "";
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;

        try
        {
            string dateQuery = GetDateQuery(claimsbo.FromDate, claimsbo.ToDate, claimsbo.FilterType);
            string entitycode = HttpContext.Current.Session["entitycode"].ToString();
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                condition += " AND CLAIMTYPE=? ";
                msg = " CLAIMTYPE : " + claimsbo.CLAIMTYPE;
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                condition += " AND CLAIMSTATUS=? ";
                msg += " , Status : " + claimsbo.CLAIMSTATUS;
            }
            if (claimsbo.HOSPCODE != string.Empty)
            {
                condition += " AND HOSPCODE=? ";
                msg += " , Hospital : " + claimsbo.HOSPCODE.Replace("'", "").Replace("&", "and");
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                condition += " AND TPAZONE=? ";
                msg += " , ZONE : " + claimsbo.TPAZONE;
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                condition += " AND PR_TPACODE=? ";
                msg += " , TPA : " + claimsbo.PR_TPACODE;
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                condition += " AND pr_inscomp=? ";
                msg += " , Insurance : " + claimsbo.pr_inscomp;
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                condition += " AND VILLAGE=?";
                msg += " , Village : " + claimsbo.VILLAGE;
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                condition += " AND FAMILYTYPE=? ";
                msg += " , Family Type : " + claimsbo.FAMILYTYPE;
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    condition += " AND VISITTYPE=? ";
                    msg += " , Visit Type : " + claimsbo.VISITTYPE;
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    condition += " AND SP_CLAIMTYPE LIKE '%'||?||'%'";
                    msg += " , Special Claim Type : " + claimsbo.SP_CLAIMTYPE;
                }
            }
            if (claimsbo.FromDate.Length == 10 && claimsbo.ToDate.Length == 10)
            {
                msg = " wise Number of Cases for " + msg + " between " + claimsbo.FromDate + " and " + claimsbo.ToDate;
            }
            else
            {
                msg = " wise Number of Cases for last 30 days " + msg;
            }

            string entitytype = HttpContext.Current.Session["entitytype"].ToString();
            switch (entitytype)
            {
                case "T":
                    if (claimsbo.HOSPCODE != string.Empty)
                    {
                        if ((claimsbo.CLAIMSTATUS != string.Empty) && (claimsbo.HOSPCODE != string.Empty))
                        {
                            sql = "SELECT TO_CHAR(DATETIME,'MONTH')MONTH,COUNT(refno)count,MAX(TO_CHAR(DATETIME,'MM')) orderdata FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? " + condition + " " + dateQuery + " GROUP BY TO_CHAR(DATETIME,'MONTH'),TO_CHAR(DATETIME,'MM')";
                            msg = " Month " + msg;
                        }
                        else
                        {
                            sql = "SELECT claimstatus,COUNT(refno)count FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? " + condition + " " + dateQuery + " GROUP BY claimstatus";
                            msg = " Status " + msg;
                        }
                    }
                    else
                    {
                        sql = "SELECT (case(hospcode) when 'OTHERS' THEN 'Other Hospitals' else MAX(HOSPNAME) END) HOSPNAME,COUNT(refno)count,hospcode FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? " + condition + " " + dateQuery + " GROUP BY hospcode";
                        msg = " Hospital " + msg;
                    }
                    break;
                case "I":
                    if (claimsbo.HOSPCODE != string.Empty)
                    {
                        if ((claimsbo.CLAIMSTATUS != string.Empty) && (claimsbo.HOSPCODE != string.Empty))
                        {
                            sql = "SELECT TO_CHAR(DATETIME,'MONTH')MONTH,COUNT(refno)count,MAX(TO_CHAR(DATETIME,'MM')) orderdata FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + " GROUP BY TO_CHAR(DATETIME,'MONTH'),TO_CHAR(DATETIME,'MM')";
                            msg = " Month " + msg;
                        }
                        else
                        {
                            sql = "SELECT claimstatus,COUNT(refno)count FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + " GROUP BY claimstatus";
                            msg = " Status " + msg;
                        }
                    }
                    else
                    {
                        sql = "SELECT (case(hospcode) when 'OTHERS' THEN 'Other Hospitals' else MAX(HOSPNAME) END) HOSPNAME,COUNT(refno)count,hospcode FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + " GROUP BY hospcode";
                        msg = " Hospital " + msg;
                    }
                    break;
            }

            cmd = new OleDbCommand(sql, conn);
            adpt = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate.Length == 10) && (claimsbo.ToDate.Length == 10))
            {
                if (Payer.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
            }
            dt = new DataTable();
            adpt.Fill(dt);

            string cachkey = "ClaimMISReImbPChart_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return msg;
    }

    public string Generate_BarChart(ReImbursementClaimsMISBO claimsbo)
    {
        string msg = "";
        string condition = "";
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;

        try
        {
            string dateQuery = GetDateQuery(claimsbo.FromDate, claimsbo.ToDate, claimsbo.FilterType);
            string entitycode = HttpContext.Current.Session["entitycode"].ToString();
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                condition += " AND CLAIMTYPE=? ";
                msg = " CLAIMTYPE : " + claimsbo.CLAIMTYPE;
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                condition += " AND CLAIMSTATUS=? ";
                msg += " , Status : " + claimsbo.CLAIMSTATUS;
            }
            if (claimsbo.HOSPCODE != string.Empty)
            {
                condition += " AND HOSPCODE=? ";
                msg += " , Hospital : " + claimsbo.HOSPCODE.Replace("'", "").Replace("&", "and");
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                condition += " AND TPAZONE=? ";
                msg += " , ZONE : " + claimsbo.TPAZONE;
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                condition += " AND PR_TPACODE=? ";
                msg += " , TPA : " + claimsbo.PR_TPACODE;
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                condition += " AND pr_inscomp=? ";
                msg += " , Insurance : " + claimsbo.pr_inscomp;
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                condition += " AND VILLAGE=?";
                msg += " , Village : " + claimsbo.VILLAGE;
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                condition += " AND FAMILYTYPE=? ";
                msg += " , Family Type : " + claimsbo.FAMILYTYPE;
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    condition += " AND VISITTYPE=? ";
                    msg += " , Visit Type : " + claimsbo.VISITTYPE;
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    condition += " AND SP_CLAIMTYPE LIKE '%'||?||'%'";
                    msg += " , Special Claim Type : " + claimsbo.SP_CLAIMTYPE;
                }
            }
            if (claimsbo.FromDate.Length == 10 && claimsbo.ToDate.Length == 10)
            {
                msg = " wise Number of Cases for " + msg + " between " + claimsbo.FromDate + " and " + claimsbo.ToDate;
            }
            else
            {
                msg = " wise Number of Cases for last 30 days " + msg;
            }

            string entitytype = HttpContext.Current.Session["entitytype"].ToString();
            switch (entitytype)
            {
                case "T":
                    sql = "SELECT TO_CHAR(DATETIME,'MONTH')MONTH,MAX(TO_CHAR(DATETIME,'yyyy')) YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(DATETIME,'yyyy/MM')) orderdata  FROM CLAIM_REIMBURSE  WHERE PR_TPACODE=? " + condition + " " + dateQuery + " GROUP BY TO_CHAR(DATETIME,'MONTH'),TO_CHAR(DATETIME,'yyyy/MM') ORDER BY orderdata ASC";
                    break;
                case "I":
                    sql = "SELECT TO_CHAR(DATETIME,'MONTH')MONTH,MAX(TO_CHAR(DATETIME,'yyyy')) YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(DATETIME,'yyyy/MM')) orderdata  FROM CLAIM_REIMBURSE  WHERE PR_INSCOMP=? " + condition + " " + dateQuery + " GROUP BY TO_CHAR(DATETIME,'MONTH'),TO_CHAR(DATETIME,'yyyy/MM') ORDER BY orderdata ASC";
                    break;
            }
            cmd = new OleDbCommand(sql, conn);
            adpt = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate.Length == 10) && (claimsbo.ToDate.Length == 10))
            {
                if (Payer.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
            }
            dt = new DataTable();
            adpt.Fill(dt);

            string cachkey = "ClaimMISReImbBGraph_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return msg;
    }

    public string Generate_TATChart(ReImbursementClaimsMISBO claimsbo)
    {
        string msg = "";
        string condition = "";
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;

        try
        {
            string dateQuery = GetDateQuery(claimsbo.FromDate, claimsbo.ToDate, claimsbo.FilterType);
            string entitycode = HttpContext.Current.Session["entitycode"].ToString();
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                condition += " AND CLAIMTYPE=? ";
                msg = " CLAIMTYPE : " + claimsbo.CLAIMTYPE;
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                condition += " AND CLAIMSTATUS=? ";
                msg += " , Status : " + claimsbo.CLAIMSTATUS;
            }
            if (claimsbo.HOSPCODE != string.Empty)
            {
                condition += " AND HOSPCODE=? ";
                msg += " , Hospital : " + claimsbo.HOSPCODE.Replace("'", "").Replace("&", "and");
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                condition += " AND TPAZONE=? ";
                msg += " , ZONE : " + claimsbo.TPAZONE;
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                condition += " AND PR_TPACODE=? ";
                msg += " , TPA : " + claimsbo.PR_TPACODE;
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                condition += " AND pr_inscomp=? ";
                msg += " , Insurance : " + claimsbo.pr_inscomp;
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                condition += " AND VILLAGE=?";
                msg += " , Village : " + claimsbo.VILLAGE;
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                condition += " AND FAMILYTYPE=? ";
                msg += " , Family Type : " + claimsbo.FAMILYTYPE;
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    condition += " AND VISITTYPE=? ";
                    msg += " , Visit Type : " + claimsbo.VISITTYPE;
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    condition += " AND SP_CLAIMTYPE LIKE '%'||?||'%'";
                    msg += " , Special Claim Type : " + claimsbo.SP_CLAIMTYPE;
                }
            }
            if (claimsbo.FromDate.Length == 10 && claimsbo.ToDate.Length == 10)
            {
                msg = " wise Number of Cases for " + msg + " between " + claimsbo.FromDate + " and " + claimsbo.ToDate;
            }
            else
            {
                msg = " wise Number of Cases for last 30 days " + msg;
            }

            string entitytype = HttpContext.Current.Session["entitytype"].ToString();
            switch (entitytype)
            {
                case "T":
                    sql = "SELECT MAX(TO_CHAR(DATETIME,'MON'))MONTH,MAX(TO_CHAR(DATETIME,'yyyy')) YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(DATETIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440)) timediff,('TAT 0 to 4 hour')TAT FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? " + condition + " " + dateQuery + "  AND ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440) BETWEEN 0 AND 240 GROUP BY (TO_CHAR(DATETIME,'yyyy/MM'))" +
                "UNION SELECT MAX(TO_CHAR(DATETIME,'MON'))MONTH,MAX(TO_CHAR(DATETIME,'yyyy')) YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(DATETIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440)) timediff,('TAT 4 to 10 hour')TAT FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? " + condition + " " + dateQuery + " AND ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440) BETWEEN 240 AND 600 GROUP BY (TO_CHAR(DATETIME,'yyyy/MM')) " +
                "UNION SELECT MAX(TO_CHAR(DATETIME,'MON'))MONTH,MAX(TO_CHAR(DATETIME,'yyyy')) YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(DATETIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440)) timediff,('TAT 10 to 24 hour')TAT FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? " + condition + " " + dateQuery + " AND ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440) BETWEEN 600 AND 1440 GROUP BY (TO_CHAR(DATETIME,'yyyy/MM'))" +
                "UNION SELECT MAX(TO_CHAR(DATETIME,'MON'))MONTH,MAX(TO_CHAR(DATETIME,'yyyy')) YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(DATETIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440)) timediff,('TAT 1 to 10 day')TAT FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? " + condition + " " + dateQuery + "  AND ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440) BETWEEN 1440 AND 14400 GROUP BY (TO_CHAR(DATETIME,'yyyy/MM'))" +
                "UNION SELECT MAX(TO_CHAR(DATETIME,'MON'))MONTH,MAX(TO_CHAR(DATETIME,'yyyy')) YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(DATETIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440)) timediff,('TAT > 10 day')TAT FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? " + condition + " " + dateQuery + "  AND ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440) >14400 GROUP BY (TO_CHAR(DATETIME,'yyyy/MM')) ORDER BY orderdata ASC";

                    break;
                case "I":
                    sql = "SELECT MAX(TO_CHAR(DATETIME,'MON'))MONTH,MAX(TO_CHAR(DATETIME,'yyyy')) YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(DATETIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440)) timediff,('TAT 0 to 4 hour')TAT FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + "  AND ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440) BETWEEN 0 AND 240 GROUP BY (TO_CHAR(DATETIME,'yyyy/MM'))" +
                 "UNION SELECT MAX(TO_CHAR(DATETIME,'MON'))MONTH,MAX(TO_CHAR(DATETIME,'yyyy')) YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(DATETIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440)) timediff,('TAT 4 to 10 hour')TAT FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + " AND ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440) BETWEEN 240 AND 600 GROUP BY (TO_CHAR(DATETIME,'yyyy/MM')) " +
                 "UNION SELECT MAX(TO_CHAR(DATETIME,'MON'))MONTH,MAX(TO_CHAR(DATETIME,'yyyy')) YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(DATETIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440)) timediff,('TAT 10 to 24 hour')TAT FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + " AND ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440) BETWEEN 600 AND 1440 GROUP BY (TO_CHAR(DATETIME,'yyyy/MM'))" +
                 "UNION SELECT MAX(TO_CHAR(DATETIME,'MON'))MONTH,MAX(TO_CHAR(DATETIME,'yyyy')) YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(DATETIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440)) timediff,('TAT 1 to 10 day')TAT FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + "  AND ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440) BETWEEN 1440 AND 14400 GROUP BY (TO_CHAR(DATETIME,'yyyy/MM'))" +
                 "UNION SELECT MAX(TO_CHAR(DATETIME,'MON'))MONTH,MAX(TO_CHAR(DATETIME,'yyyy')) YEAR,COUNT(refno)COUNT,MAX(TO_CHAR(DATETIME,'yyyy/MM')) orderdata,MAX(ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440)) timediff,('TAT > 10 day')TAT FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + "  AND ROUND(TO_NUMBER((AUTHORIZEDTIME)-((DATETIME)))*1440) >14400 GROUP BY (TO_CHAR(DATETIME,'yyyy/MM')) ORDER BY orderdata ASC";

                    break;
            }
            cmd = new OleDbCommand(sql, conn);
            adpt = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate.Length == 10) && (claimsbo.ToDate.Length == 10))
            {
                if (Payer.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
            }

            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate.Length == 10) && (claimsbo.ToDate.Length == 10))
            {
                if (Payer.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
            }

            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate.Length == 10) && (claimsbo.ToDate.Length == 10))
            {
                if (Payer.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
            }

            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate.Length == 10) && (claimsbo.ToDate.Length == 10))
            {
                if (Payer.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
            }

            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate.Length == 10) && (claimsbo.ToDate.Length == 10))
            {
                if (Payer.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
            }
            dt = new DataTable();
            adpt.Fill(dt);

            string cachkey = "claimTATGraph_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));

        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return msg;
    }

    #endregion

    #region PRIVATE METHODS

    private string GetDateQuery(string FromDate, string txtToDate,string DateFilter)
    {
        string dateQuery = "";
        string calender1 = FromDate.Trim();
        string calender2 = txtToDate.Trim();
        if (Payer.IsDate(calender1, calender2))
        {
            if (DateFilter == "ST")
            {
                dateQuery = @" and DATETIME BETWEEN TO_DATE(?,'dd/mm/yyyy') AND TO_DATE(?,'dd/mm/yyyy')+1 ";
            }
            else if (DateFilter == "AT")
            {
                dateQuery = @" and AUTHORIZEDTIME BETWEEN TO_DATE(?,'dd/mm/yyyy') AND TO_DATE(?,'dd/mm/yyyy')+1 ";
            }
            else
            {
                dateQuery = @" AND ( (DATETIME BETWEEN TO_DATE(?,'dd/mm/yyyy') AND TO_DATE(?,'dd/mm/yyyy')+1) OR (AUTHORIZEDTIME BETWEEN TO_DATE(?,'dd/mm/yyyy') AND TO_DATE(?,'dd/mm/yyyy')+1) ) ";
            }
        }
        else
        {
            if (DateFilter == "ST")
            {
                dateQuery = " AND DATETIME >=sysdate-30 ";
            }
            else if (DateFilter == "AT")
            {
                dateQuery = " AND AUTHORIZEDTIME >=sysdate-30 ";
            }
            else
            {
                dateQuery = " AND ( ( DATETIME >=sysdate-30) OR (AUTHORIZEDTIME >=sysdate-30) )";
            }
        }
        return dateQuery;
    }
 
    #endregion
}
