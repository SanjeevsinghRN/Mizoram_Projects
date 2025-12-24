using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

public class HCMISDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public HCMISDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    #region HCMIS

    public DataSet BillMIS(string entitycode, string entitytype, string ToDate, string FromDate, string hospcode, string TpaCode)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter dataAdapter = null;
        OleDbDataAdapter dataAdapter1 = null;
        DataTable dt = null;
        DataTable dt1 = null;
        DataSet ds = null;
        int totalsize = 15;
        string condition = "";
        string sql = "";
        string sql1 = "";

        try
        {
            switch (entitytype)
            {
               
                case "H":

                    if (TpaCode.Length > 0)
                    {
                        condition += " AND T1.PAYER_CODE =? ";
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        condition += " AND convert(varchar(10),T2.SUBMIT_TIME,103) between  ? and ? ";
                    }
                    sql = "select r1.TOTAL_BILL_AMOUNT,r1.APPROVED_AMOUNT,r2.TPANAME from(SELECT t1.PAYER_CODE ,t1.REFNO,T1.HOSPITAL_CODE,t1.HOSPITAL_ZONE,t1.HC_DISTRICT,t1.HC_VILLAGE,CONVERT(VARCHAR(10),t2.SUBMIT_TIME,103) +' '+ RIGHT(Convert(VARCHAR,t2.SUBMIT_TIME,100),7)SUBMIT_TIME1,CONVERT(VARCHAR(10),t2.APPROVE_TIME,103) +' '+ RIGHT(Convert(VARCHAR,t2.APPROVE_TIME,100),7)APPROVE_TIME1,t2.SUBMIT_STATUS,t2.APPROVED_AMOUNT,t2.TOTAL_BILL_AMOUNT FROM HC_SCHEDULE t1 left outer join HC_BILL T2 on(T1.REFNO=T2.REFNO)  WHERE (T1.REFNO + CONVERT(VARCHAR,T1.HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO) and t1.HOSPITAL_CODE=? " + condition + ")r1 left outer join MASTERTPA r2 on(r1.PAYER_CODE=r2.TPACODE) group by TPANAME ";

                    break;
                
                case "T":
                    if (hospcode.Length > 0)
                    {
                        condition += " AND T1.HOSPITAL_CODE =? ";
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        condition += " AND convert(varchar(10),T2.SUBMIT_TIME,103) between  ? and ? ";
                    }
                    sql = "select sum(r1.TOTAL_BILL_AMOUNT)TOTAL_BILL_AMOUNT,sum(r1.APPROVED_AMOUNT)APPROVED_AMOUNT,r2.HOSPNAME from(SELECT t1.PAYER_CODE ,t1.REFNO,T1.HOSPITAL_CODE,t1.HOSPITAL_ZONE,t1.HC_DISTRICT,t1.HC_VILLAGE,CONVERT(VARCHAR(10),t2.SUBMIT_TIME,103) +' '+ RIGHT(Convert(VARCHAR,t2.SUBMIT_TIME,100),7)SUBMIT_TIME1,CONVERT(VARCHAR(10),t2.APPROVE_TIME,103) +' '+ RIGHT(Convert(VARCHAR,t2.APPROVE_TIME,100),7)APPROVE_TIME1,t2.SUBMIT_STATUS,t2.APPROVED_AMOUNT,t2.TOTAL_BILL_AMOUNT FROM HC_SCHEDULE t1 left outer join HC_BILL T2 on(T1.REFNO=T2.REFNO)  WHERE (T1.REFNO + CONVERT(VARCHAR,T1.HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO) and t1.PAYER_CODE=? " + condition + ")r1 left outer join MASTERHOSPITAL r2 on(r1.HOSPITAL_CODE=r2.HOSPCODE) group by HOSPNAME ";
           
                    break;
   
            }

            cmd = new OleDbCommand(sql, conn);
            cmd1=new OleDbCommand(sql1,conn);
            switch (entitytype)
            {

                case "H":

                    cmd.Parameters.AddWithValue("@entitycode", entitycode);

                    if (TpaCode.Length > 0)
                    {
                        cmd.Parameters.AddWithValue("@tpacode", TpaCode);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam", ToDate);
                    }
                  
                    break;

                case "T":

                    cmd.Parameters.AddWithValue("@entitycode", entitycode);
                    if (hospcode.Length > 0)
                    {
                        cmd.Parameters.AddWithValue("@hospcodeparm", hospcode);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam", ToDate);
                    }
                    break;
            }
            dataAdapter = new OleDbDataAdapter(cmd);
            dataAdapter1 = new OleDbDataAdapter(cmd1);
            dt = new DataTable("dt");
            dt1 = new DataTable("dt1");
            ds = new DataSet();
            if (sql.Length > 3)
            {
                dataAdapter.Fill(dt);
            }
            if (sql1.Length>3)
            {
               dataAdapter1.Fill(dt1);
            }
            ds.Tables.Add(dt);
            ds.Tables.Add(dt1);
        }
        
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dt != null)
                dt.Dispose();
            if (dt1 != null)
                dt1.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return ds;
    }

    public DataTable GenerateDefaultTPAReport(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        DataTable dt = null;
        int totalsize = 15;
        string query = "";
        try
        {
            query = "select r1.*,r2.HOSPNAME from(SELECT t1.PAYER_CODE ,t1.REFNO,T1.HOSPITAL_CODE,t1.HOSPITAL_ZONE,t1.HC_DISTRICT,t1.HC_VILLAGE,t2.SUBMIT_TIME,CONVERT(VARCHAR(10),t2.SUBMIT_TIME,103) +' '+ RIGHT(Convert(VARCHAR,t2.SUBMIT_TIME,100),7)SUBMIT_TIME1,CONVERT(VARCHAR(10),t2.APPROVE_TIME,103) +' '+ RIGHT(Convert(VARCHAR,t2.APPROVE_TIME,100),7)APPROVE_TIME1,t2.SUBMIT_STATUS,t2.APPROVED_AMOUNT,t2.TOTAL_BILL_AMOUNT FROM HC_SCHEDULE t1 left outer join HC_BILL T2 on(T1.REFNO=T2.REFNO)  WHERE (T1.REFNO + CONVERT(VARCHAR,T1.HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO) and t1.PAYER_CODE=?)r1 left outer join MASTERHOSPITAL r2 on(r1.HOSPITAL_CODE=r2.HOSPCODE) where SUBMIT_TIME>GETDATE()-" + totalsize + " order BY REFNO";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            dataAdapter = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            dataAdapter.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GenerateDefaultHospReport(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        DataTable dt = null;
        int totalsize = 15;
        string query = "";
        try
        {
            query = "select r1.*,r2.TPANAME from(SELECT t1.PAYER_CODE ,t1.REFNO,T1.HOSPITAL_CODE,t1.HOSPITAL_ZONE,t1.HC_DISTRICT,t1.HC_VILLAGE,CONVERT(VARCHAR(10),t2.SUBMIT_TIME,103) +' '+ RIGHT(Convert(VARCHAR,t2.SUBMIT_TIME,100),7)SUBMIT_TIME1,CONVERT(VARCHAR(10),t2.APPROVE_TIME,103) +' '+ RIGHT(Convert(VARCHAR,t2.APPROVE_TIME,100),7)APPROVE_TIME1,t2.SUBMIT_STATUS,t2.APPROVED_AMOUNT,t2.TOTAL_BILL_AMOUNT FROM HC_SCHEDULE t1 left outer join HC_BILL T2 on(T1.REFNO=T2.REFNO)  WHERE (T1.REFNO + CONVERT(VARCHAR,T1.HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO) and t1.HOSPITAL_CODE=?)r1 left outer join MASTERTPA r2 on(r1.PAYER_CODE=r2.TPACODE) order BY REFNO";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            dataAdapter = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            dataAdapter.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GenerateDefaultNCDTPAReport(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        DataTable dt = null;
        int totalsize = 15;
        string query = "";
        try
        {
            query = "select H.HOSPNAME,A.*,convert(varchar(10), A.HC_DATE_FROM,103) HC_FROM_DATE,convert(varchar(10), A.HC_DATE_TO,103) HC_TO_DATE from NCD_SCHEDULE A inner join POWER_ENTITYVIEW e on e.ENTITYCODE=A.PAYER_CODE left outer join MASTERHOSPITAL H on H.HOSPCODE=A.HOSPITAL_CODE where a.HID=(Select max(HID) from NCD_SCHEDULE B where B.refno=A.REFNO) And A.PAYER_CODE=? and SUBMIT_TIME > GETDATE()-" + totalsize + " order BY REFNO";                               
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            dataAdapter = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            dataAdapter.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GenerateDefaultNCDHospReport(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        DataTable dt = null;
        int totalsize = 15;
        string query = "";
        try
        {
            query = "select e.ENTITYNAME,A.*,convert(varchar(10), A.HC_DATE_FROM,103) HC_FROM_DATE,convert(varchar(10), A.HC_DATE_TO,103) HC_TO_DATE from NCD_SCHEDULE A inner join POWER_ENTITYVIEW e on e.ENTITYCODE=A.PAYER_CODE left outer join MASTERHOSPITAL H on H.HOSPCODE=A.HOSPITAL_CODE where a.HID=(Select max(HID) from NCD_SCHEDULE B where B.refno=A.REFNO) And A.HOSPITAL_CODE=? and SUBMIT_TIME > GETDATE()-" + totalsize + " order BY REFNO";            
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            dataAdapter = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            dataAdapter.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetFinalDiagnosis()
    {
        OleDbDataAdapter dataAdapter = null;
        DataTable dt = null;
        string query = "";
        try
        {   
            query = "select * from MICD order by DESCRIPTION asc";
            dataAdapter = new OleDbDataAdapter(query, conn);
            dt = new DataTable();
            dataAdapter.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable SearchMISReport(string entitycode, string entitytype, string hospzone, string CardType, string hospcode, string status, string Village, string Taluk, string TpaCode, string FromDate, string ToDate, string scheme, string Camptype, string campid)
    {

        DataTable globalDataTable = null;
        string condition = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        int totalsize = 15;

        try
        {
            string commonquery = "";
            
            //if (TpaCode.Length > 0)
            //{
            //    condition += " AND T1.PAYER_CODE =? ";
            //}
            if (hospcode.Length > 0)
            {
                condition += " AND  HC.HOSPITAL_CODE=?";
            }
            if (status.Length > 0)
            {
                condition += " and  HC.SUBMIT_STATUS =? ";
            }
            if (hospzone.Length > 0)
            {
                condition += " AND HC.HOSPITAL_ZONE =? ";
            }
            if (Village.Length > 0)
            {
                condition += " AND HC.HC_VILLAGE =? ";
            }

            if (Taluk.Length > 0)
            {
                condition += " AND HC.HC_TALUK =?";
            }
            //if (scheme.Length > 0)
            //{
            //    condition += " AND T1.Payer_scheme_Code =? ";
            //}
            if (Camptype.Length > 0)
            {
                condition += " AND HC.HEALTH_CAMP_TYPE =? ";
            }
            //if (campid.Length > 0)
            //{
            //    condition += " AND T1.refno =? ";
            //}
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                //condition += " AND convert(datetime,convert(varchar(10),SUBMIT_TIME,103),103) between  convert(datetime,?,103) and convert(datetime,?,103) ";
                condition += " AND (convert(datetime,convert(varchar(10),HC.HC_DATE_FROM,103),103) between  convert(datetime,?,103) and convert(datetime,?,103) OR convert(datetime,convert(varchar(10),HC.HC_DATE_TO,103),103) between  convert(datetime,?,103) and convert(datetime,?,103))";
            }
            else
            {
                //condition +=" AND SUBMIT_TIME>GETDATE()-" + totalsize ;
                condition += " AND (convert(datetime,convert(varchar(10),HC.HC_DATE_FROM,103),103) between  GETDATE()-" + totalsize + " and GETDATE() OR convert(datetime,convert(varchar(10),HC.HC_DATE_TO,103),103) between GETDATE()-" + totalsize + " and GETDATE())";
            }
            switch (entitytype)
            {
                case "T":
                    //commonquery = "select r1.REFNO,r2.HOSPNAME,R1.HOSPITAL_ZONE,R1.HC_DISTRICT,R1.HC_VILLAGE,R1.SUBMIT_TIME1,R1.APPROVE_TIME1,R1.SUBMIT_STATUS,R1.TOTAL_BILL_AMOUNT,R1.APPROVED_AMOUNT from(SELECT t1.PAYER_CODE ,t1.REFNO,T1.HOSPITAL_CODE,t1.HOSPITAL_ZONE,t1.HC_DISTRICT,t1.HC_VILLAGE,t2.SUBMIT_TIME,CONVERT(VARCHAR(10),t2.SUBMIT_TIME,103) +' '+ RIGHT(Convert(VARCHAR,t2.SUBMIT_TIME,100),7)SUBMIT_TIME1,CONVERT(VARCHAR(10),t2.APPROVE_TIME,103) +' '+ RIGHT(Convert(VARCHAR,t2.APPROVE_TIME,100),7)APPROVE_TIME1,t2.SUBMIT_STATUS,t2.APPROVED_AMOUNT,t2.TOTAL_BILL_AMOUNT FROM HC_SCHEDULE t1 left outer join HC_BILL T2 on(T1.REFNO=T2.REFNO)  WHERE (T1.REFNO + CONVERT(VARCHAR,T1.HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO) and t1.PAYER_CODE=? " + condition + "  )r1 left outer join MASTERHOSPITAL r2 on(r1.HOSPITAL_CODE=r2.HOSPCODE) where  ";
                    
		    //Included "and HC.HID = (Select MAX(hid) from HC_SCHEDULE where REFNO=hc.REFNO)" in below query as per request by Muthu Ganesh, 15-Oct-2013		    
		    //commonquery = "select REFNO,HEALTH_CAMP_TYPE,HOSPITAL_ZONE,HC_TALUK,HC_VILLAGE,SUBMIT_STATUS,mh.HOSPNAME,CONVERT(VARCHAR(10),HC.HC_DATE_FROM,103)HC_DATE_FROM1,CONVERT(VARCHAR(10),HC.HC_DATE_TO,103)HC_DATE_TO1,SUBMIT_BY,ATTENDEEUPLOADBY,ATTENDEEUPLOADEXCEL,TOTOALATTENDESSREF,TOTOALATTENDESSNONREF,TOTOALATTENDESS from HC_SCHEDULE HC left outer join MASTERHOSPITAL MH on HC.HOSPITAL_CODE=mh.HOSPCODE WHERE HC.SUBMIT_STATUS IN('APPROVED','CANCEL') and PAYER_CODE=? " + condition + " order BY REFNO";

                    commonquery = "select REFNO,HEALTH_CAMP_TYPE,HOSPITAL_ZONE,HC_TALUK,HC_VILLAGE,SUBMIT_STATUS,mh.HOSPNAME,CONVERT(VARCHAR(10),HC.HC_DATE_FROM,103)HC_DATE_FROM1,CONVERT(VARCHAR(10),HC.HC_DATE_TO,103)HC_DATE_TO1,SUBMIT_BY,ATTENDEEUPLOADBY,ATTENDEEUPLOADEXCEL,TOTOALATTENDESSREF,TOTOALATTENDESSNONREF,TOTOALATTENDESS,DM_MALE_SCREENED,DM_MALE_POSITIVE,DM_FEMALE_SCREENED,DM_FEMALE_POSITIVE,HT_MALE_SCREENED,HT_MALE_POSITIVE,HT_FEMALE_SCREENED,HT_FEMALE_POSITIVE from HC_SCHEDULE HC left outer join MASTERHOSPITAL MH on HC.HOSPITAL_CODE=mh.HOSPCODE WHERE HC.SUBMIT_STATUS IN('APPROVED','CANCEL') and HC.HID = (Select MAX(hid) from HC_SCHEDULE where REFNO=hc.REFNO) and PAYER_CODE=? " + condition + " order BY REFNO";
		    break;
                case "H":
                    commonquery = "select r1.REFNO,r2.TPANAME,r1.HOSPITAL_ZONE,R1.HC_DISTRICT,R1.HC_VILLAGE,R1.SUBMIT_TIME1,R1.APPROVE_TIME1,R1.SUBMIT_STATUS,R1.TOTAL_BILL_AMOUNT,R1.APPROVED_AMOUNT from(SELECT t1.PAYER_CODE ,t1.REFNO,T1.HOSPITAL_CODE,t1.HOSPITAL_ZONE,t1.HC_DISTRICT,t1.HC_VILLAGE,t2.SUBMIT_TIME,CONVERT(VARCHAR(10),t2.SUBMIT_TIME,103) +' '+ RIGHT(Convert(VARCHAR,t2.SUBMIT_TIME,100),7)SUBMIT_TIME1,CONVERT(VARCHAR(10),t2.APPROVE_TIME,103) +' '+ RIGHT(Convert(VARCHAR,t2.APPROVE_TIME,100),7)APPROVE_TIME1,t2.SUBMIT_STATUS,t2.APPROVED_AMOUNT,t2.TOTAL_BILL_AMOUNT,DM_MALE_SCREENED,DM_MALE_POSITIVE,DM_FEMALE_SCREENED,DM_FEMALE_POSITIVE,HT_MALE_SCREENED,HT_MALE_POSITIVE,HT_FEMALE_SCREENED,HT_FEMALE_POSITIVE FROM HC_SCHEDULE t1 left outer join HC_BILL T2 on(T1.REFNO=T2.REFNO)  AND (T1.REFNO + CONVERT(VARCHAR,T1.HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO) WHERE t1.HOSPITAL_CODE=? " + condition + " )r1 left outer join MASTERTPA r2 on(r1.PAYER_CODE=r2.TPACODE) order BY REFNO ";
                    break;
            }
            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            //if (TpaCode.Length > 0)
            //{
              //  cmd.Parameters.AddWithValue("@tpacode", TpaCode);
           // }
            if (hospcode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospcode", hospcode);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            if (hospzone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospzone", hospzone);
            }
            if (Village.Length > 0)
            {
                cmd.Parameters.AddWithValue("@village", Village);
            }
            if (Taluk.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Taluk", Taluk);
            }
            //if (scheme.Length > 0)
            //{
            //    cmd.Parameters.AddWithValue("@scheme", scheme);
            //}
            if (Camptype.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Camptype", Camptype);
            }
            //if (campid.Length > 0)
            //{
            //    cmd.Parameters.AddWithValue("@campid", campid);
            //}
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
            }
            dataAdapter = new OleDbDataAdapter(cmd);
            globalDataTable = new DataTable();
            dataAdapter.Fill(globalDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;
    }


    public DataTable SearchNCDMISReport(string entitycode, string entitytype, string hospzone, string CardType, string hospcode, string status, string Village, string Taluk, string TpaCode, string FromDate, string ToDate, string scheme, string Camptype, string campid)
    {
        DataTable globalDataTable = null;
        string condition = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        int totalsize = 15;

        try
        {
            string commonquery = "";
            if (hospcode.Length > 0)
            {
                condition += " AND  HC.HOSPITAL_CODE=?";
            }
            if (status.Length > 0)
            {
                condition += " and  HC.APPROVE_STATUS =? ";
            }
            if (hospzone.Length > 0)
            {
                condition += " AND HC.HOSPITAL_ZONE =? ";
            }
            if (Village.Length > 0)
            {
                condition += " AND HC.HC_VILLAGE =? ";
            }
            if (Taluk.Length > 0)
            {
                condition += " AND HC.HC_TALUK =?";
            }
            if (Camptype.Length > 0)
            {
                condition += " AND HC.HEALTH_CAMP_TYPE =? ";
            }            
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {             
                condition += " AND (convert(datetime,convert(varchar(10),HC.HC_DATE_FROM,103),103) between  convert(datetime,?,103) and convert(datetime,?,103) OR convert(datetime,convert(varchar(10),HC.HC_DATE_TO,103),103) between  convert(datetime,?,103) and convert(datetime,?,103))";
            }
            else
            {             
                condition += " AND (convert(datetime,convert(varchar(10),HC.HC_DATE_FROM,103),103) between  GETDATE()-" + totalsize + " and GETDATE() OR convert(datetime,convert(varchar(10),HC.HC_DATE_TO,103),103) between GETDATE()-" + totalsize + " and GETDATE())";
            }
            switch (entitytype)
            {
                case "T":
                    commonquery = "select H.HOSPNAME,HC.*,convert(varchar(10), HC.HC_DATE_FROM,103) HC_FROM_DATE,convert(varchar(10), HC.HC_DATE_TO,103) HC_TO_DATE from NCD_SCHEDULE HC inner join POWER_ENTITYVIEW e on e.ENTITYCODE=HC.PAYER_CODE left outer join MASTERHOSPITAL H on H.HOSPCODE=HC.HOSPITAL_CODE where HC.HID=(Select max(HID) from NCD_SCHEDULE B where B.refno=HC.REFNO) And HC.PAYER_CODE=? " + condition + " order by HC.REFNO";
                    break;
                case "H":
                    commonquery = "select e.ENTITYNAME,HC.*,convert(varchar(10), HC.HC_DATE_FROM,103) HC_FROM_DATE,convert(varchar(10), HC.HC_DATE_TO,103) HC_TO_DATE from NCD_SCHEDULE HC inner join POWER_ENTITYVIEW e on e.ENTITYCODE=HC.PAYER_CODE left outer join MASTERHOSPITAL H on H.HOSPCODE=HC.HOSPITAL_CODE where HC.HID=(Select max(HID) from NCD_SCHEDULE B where B.refno=HC.REFNO) And HC.HOSPITAL_CODE=? " + condition + " order by HC.REFNO";
                    break;
            }
            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);            
            if (hospcode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospcode", hospcode);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            if (hospzone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospzone", hospzone);
            }
            if (Village.Length > 0)
            {
                cmd.Parameters.AddWithValue("@village", Village);
            }
            if (Taluk.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Taluk", Taluk);
            }            
            if (Camptype.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Camptype", Camptype);
            }           
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
            }
            dataAdapter = new OleDbDataAdapter(cmd);
            globalDataTable = new DataTable();
            dataAdapter.Fill(globalDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;
    }

    public DataTable ExpandMIS(string entitycode, string entitytype,string TpaCode, string hospzone, string CardType, string hospcode, string Village, string District, string FromDate, string ToDate, string scheme, string Camptype, string campid, string PatientType, string FinalDiag, string ProvDiag, string SpecialityId, string Gender, string Age1, string Age2)
    {
        DataTable globalDataTable = null;
        string condition = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        int totalsize = 15;

        try
        {
            string commonquery = "";
            if (TpaCode.Length > 0)
            {
                condition += " AND A.payer_code =? ";
            }
            if (hospzone.Length > 0)
            {
                condition += " AND A.HOSPITAL_ZONE =? ";
            }
            if (scheme.Length > 0)
            {
                condition += " AND A.schemeId =? ";
            }
            if (Camptype.Length > 0)
            {
                condition += " AND A.HEALTH_CAMP_TYPE =? ";
            }
            if (campid.Length > 0)
            {
                condition += " AND A.CAMPID =? ";
            }
            if (PatientType.Length > 0)
            {
                condition += " and  A.PATIENT_TYPE =? ";
            }
            if (hospcode.Length > 0)
            {
                condition += " AND  a.REFERED_HOSP_CODE=?";
            }

            if (Village.Length > 0)
            {
                condition += " AND a.HC_VILLAGE =? ";
            }

            if (District.Length > 0)
            {
                condition += " AND a.HC_DISTRICT =?";
            }

            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                condition += " AND convert(varchar(10),a.REPORTING_DATE,103) between  ? and ? ";
            }
            if (CardType.Length > 0)
            {
                condition += " AND a.CARD_TYPE =? ";
            }
            if (Gender.Length > 0)
            {
                condition += " AND a.sex =? ";
            }

            if (Age1.Length > 0 && Age2.Length > 0)
            {
                condition += " AND a.age between ? and ? ";
            }
            if (FinalDiag.Length > 0)
            {
                condition += " AND a.FINAL_DIAG_ICD_CODE  =? ";
            }
            if (ProvDiag.Length > 0)
            {
                condition += " AND A.PRODIAGNOSIS  =? ";
            }
            if (scheme.Length > 0)
            {
                condition += " AND A.SCHEMEID  =? ";
            }
            if (SpecialityId.Length > 0)
            {
                condition += " AND A.SPECIALITY_ID  =? ";
            }
        
            switch (entitytype)
            {
                case "H":
                    commonquery = "select DISTINCT a.ATTENDEE_ID,A.ATTENDEE,DATEDIFF(YEAR,A.DATE_OF_BIRTH,A.PATIENT_VISIT_DATE)AGE,(a.CARD_TYPE +' '+A.CARD_NO)CARDNO,CONVERT(VARCHAR(10),A.PATIENT_VISIT_DATE,103) +' '+ RIGHT(Convert(VARCHAR,A.PATIENT_VISIT_DATE,100),7)PATIENT_VISIT_DATE,A.PATIENT_TYPE,A.FINALDIAGNOSIS,A.PRODIAGNOSIS,A.NAME_OF_OP_PROCEDURE,A.SPECIALIST_NAME,(A.GENERIC_NAME +' '+A.BRAND_NAME +' '+A.CLASS) DRUGPRESCRIBED,A.HEALTHSCHEME,A.HEALTH_CAMP_TYPE HCPURPOSE,A.CAMPID,CONVERT(VARCHAR(10),A.HC_DATE_FROM,103) +' '+ RIGHT(Convert(VARCHAR,A.HC_DATE_FROM,100),7)HC_DATE_FROM,CONVERT(VARCHAR(10),A.HC_DATE_TO,103) +' '+ RIGHT(Convert(VARCHAR,A.HC_DATE_TO,100),7)HC_DATE_TO,A.HC_DISTRICT,A.HC_VILLAGE,A.tpaname HCTPANAME,A.REFEREDHOSP,CONVERT(VARCHAR(10),A.REPORTING_DATE,103) +' '+ RIGHT(Convert(VARCHAR,A.HC_DATE_TO,100),7)REPORTING_DATE  FROM  hc_attendee_view A WHERE (A.CAMPID + CONVERT(VARCHAR,A.HID)) IN (SELECT CAMPID + CONVERT(VARCHAR,MAX(HID))FROM hc_attendee_view GROUP BY CAMPID ) " + condition + " and a.HC_DATE_FROM > GETDATE()- " + totalsize + " ORDER BY A.ATTENDEE_ID";
                    break;
                case "T":
                    commonquery = "select DISTINCT a.ATTENDEE_ID,A.ATTENDEE,DATEDIFF(YEAR,A.DATE_OF_BIRTH,A.PATIENT_VISIT_DATE)AGE,(a.CARD_TYPE +' '+A.CARD_NO)CARDNO,CONVERT(VARCHAR(10),A.PATIENT_VISIT_DATE,103) +' '+ RIGHT(Convert(VARCHAR,A.PATIENT_VISIT_DATE,100),7)PATIENT_VISIT_DATE,A.PATIENT_TYPE,A.FINALDIAGNOSIS,A.PRODIAGNOSIS,A.NAME_OF_OP_PROCEDURE,A.SPECIALIST_NAME,(A.GENERIC_NAME +' '+A.BRAND_NAME +' '+A.CLASS) DRUGPRESCRIBED,A.HEALTHSCHEME,A.HEALTH_CAMP_TYPE HCPURPOSE,A.CAMPID,CONVERT(VARCHAR(10),A.HC_DATE_FROM,103) +' '+ RIGHT(Convert(VARCHAR,A.HC_DATE_FROM,100),7)HC_DATE_FROM,CONVERT(VARCHAR(10),A.HC_DATE_TO,103) +' '+ RIGHT(Convert(VARCHAR,A.HC_DATE_TO,100),7)HC_DATE_TO,A.HC_DISTRICT,A.HC_VILLAGE,A.HOSPNAME HCHOSP,A.REFEREDHOSP,CONVERT(VARCHAR(10),A.REPORTING_DATE,103) +' '+ RIGHT(Convert(VARCHAR,A.HC_DATE_TO,100),7)REPORTING_DATE  FROM  hc_attendee_view A WHERE (A.CAMPID + CONVERT(VARCHAR,A.HID)) IN (SELECT CAMPID + CONVERT(VARCHAR,MAX(HID))FROM hc_attendee_view GROUP BY CAMPID ) " + condition + " and a.HC_DATE_FROM > GETDATE()- " + totalsize + " ORDER BY A.ATTENDEE_ID";
                    break;
            }
            cmd = new OleDbCommand(commonquery, conn);

            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@tpacode", TpaCode);
            }
            if (hospzone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospzone", hospzone);
            }
            if (scheme.Length > 0)
            {
                cmd.Parameters.AddWithValue("@scheme", scheme);
            }
            if (Camptype.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Camptype", Camptype);
            }
            if (campid.Length > 0)
            {
                cmd.Parameters.AddWithValue("@campid", campid);
            }
            if (PatientType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@PatientType", PatientType);
            }
            if (hospcode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospcode", hospcode);
            }
            if (Village.Length > 0)
            {
                cmd.Parameters.AddWithValue("@village", Village);
            }
            if (District.Length > 0)
            {
                cmd.Parameters.AddWithValue("@district", District);
            }

            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {

                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
            }
            if (CardType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@CardType", CardType);
            }
            if (Gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@sex", Gender);
            }
            if (Age1.Length > 0 && Age2.Length > 0)
            {
                cmd.Parameters.AddWithValue("@age1", Age1);
                cmd.Parameters.AddWithValue("@age2", Age2);
            }
            if (FinalDiag.Length > 0)
            {
                cmd.Parameters.AddWithValue("@FinalDiag", FinalDiag);

            }
            if (ProvDiag.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ProvDiag", ProvDiag);

            }
            if (scheme.Length > 0)
            {
                cmd.Parameters.AddWithValue("@scheme", scheme);
            }
            if (SpecialityId.Length > 0)
            {
                cmd.Parameters.AddWithValue("@SpecialityId", SpecialityId);
            }
            

            dataAdapter = new OleDbDataAdapter(cmd);
            globalDataTable = new DataTable();
            dataAdapter.Fill(globalDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;

     }

    public DataTable GetHCTaluk(string Entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT TALUKID,TALUKNAME FROM ENTITY_TALUK where ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", Entitycode);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }


    #region ATTENDEE MIS
    public DataTable AttendeeMISReport(string entitycode, string entitytype,string TpaCode, string hospzone, string CardType, string hospcode, string Village, string Taluk, string FromDate, string ToDate, string scheme, string Camptype, string campid, string PatientType, string FinalDiag, string ProvDiag, string SpecialityId,string Gender,string Age1,string Age2)
    { 
        DataTable globalDataTable = null;
        string condition = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        int totalsize = 15;

        try
        {
            string commonquery = "";
            if (TpaCode.Length > 0)
            {
                condition += " AND A.payer_code =? ";
            }
            if (hospzone.Length > 0)
            {
                condition += " AND HOSPITAL_ZONE =? ";
            }
            //if (scheme.Length > 0)
            //{
            //    condition += " AND A.schemeId =? ";
            //}
            if (Camptype.Length > 0)
            {
                condition += " AND HEALTH_CAMP_TYPE =? ";
            }
            //if (campid.Length > 0)
            //{
            //    condition += " AND A.CAMPID =? ";
            //}
            //if (PatientType.Length > 0)
            //{
            //    condition += " and  A.PATIENT_TYPE =? ";
            //}
            if (hospcode.Length > 0)
            {
                condition += " AND  HOSPITAL_CODE =?";
            }

            if (Village.Length > 0)
            {
                condition += " AND HC_VILLAGE =? ";
            }

            if (Taluk.Length > 0)
            {
                condition += " AND HC_TALUK =?";
            }

            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                condition += " AND convert(varchar(10),a.REPORTING_DATE,103) between  ? and ? ";
            }
            if (CardType.Length > 0)
            {
                condition += " AND a.CARD_TYPE =? ";
            }
            if (Gender.Length > 0)
            {
                condition += " AND a.sex =? ";
            }

            if (Age1.Length > 0 && Age2.Length > 0)
            {
                condition += " AND CAST(a.Age as int) between CAST(? AS int) and CAST(? AS int)";
            }
            if (FinalDiag.Length > 0)
            {
                condition += " AND a.FINALDIAGNOSIS  =? ";
            }
            if (ProvDiag.Length > 0)
            {
                condition += " AND A.PRODIAGNOSIS  =? ";
            }
            if (scheme.Length > 0)
            {
                condition += " AND A.SCHEMEID  =? ";
            }
            if (SpecialityId.Length > 0)
            {
                condition += " AND A.SPECIALITY_ID  =? ";
            }
        
            switch (entitytype)
            {
                case "H":
                    commonquery = "select DISTINCT a.ATTENDEE_ID,A.ATTENDEE,A.AGE,(a.CARD_TYPE +' '+A.CARD_NO)CARDNO,CONVERT(VARCHAR(10),A.PATIENT_VISIT_DATE,103) +' '+ RIGHT(Convert(VARCHAR,A.PATIENT_VISIT_DATE,100),7)PATIENT_VISIT_DATE,A.PATIENT_TYPE,A.FINALDIAGNOSIS,A.PRODIAGNOSIS,A.NAME_OF_OP_PROCEDURE,A.SPECIALIST_NAME,(A.GENERIC_NAME +' '+A.BRAND_NAME +' '+A.CLASS) DRUGPRESCRIBED,A.HEALTHSCHEME,A.HEALTH_CAMP_TYPE HCPURPOSE,A.CAMPID,CONVERT(VARCHAR(10),A.HC_DATE_FROM,103) +' '+ RIGHT(Convert(VARCHAR,A.HC_DATE_FROM,100),7)HC_DATE_FROM,CONVERT(VARCHAR(10),A.HC_DATE_TO,103) +' '+ RIGHT(Convert(VARCHAR,A.HC_DATE_TO,100),7)HC_DATE_TO,A.HC_DISTRICT,A.HC_VILLAGE,A.tpaname HCTPANAME,A.REFEREDHOSP,CONVERT(VARCHAR(10),A.REPORTING_DATE,103) +' '+ RIGHT(Convert(VARCHAR,A.HC_DATE_TO,100),7)REPORTING_DATE  FROM  hc_attendee_view A WHERE (A.CAMPID + CONVERT(VARCHAR,A.HID)) IN (SELECT CAMPID + CONVERT(VARCHAR,MAX(HID))FROM hc_attendee_view GROUP BY CAMPID ) " + condition + " and a.HC_DATE_FROM > GETDATE()- " + totalsize + " ORDER BY A.ATTENDEE_ID";
                    break;
                case "T":
                    //commonquery = "select DISTINCT a.ATTENDEE_ID,A.ATTENDEE,A.AGE,(a.CARD_TYPE +' '+A.CARD_NO)CARDNO,CONVERT(VARCHAR(10),A.PATIENT_VISIT_DATE,103) +' '+ RIGHT(Convert(VARCHAR,A.PATIENT_VISIT_DATE,100),7)PATIENT_VISIT_DATE,A.PATIENT_TYPE,A.FINALDIAGNOSIS,A.PRODIAGNOSIS,A.NAME_OF_OP_PROCEDURE,A.SPECIALIST_NAME,(A.GENERIC_NAME +' '+A.BRAND_NAME +' '+A.CLASS) DRUGPRESCRIBED,A.HEALTHSCHEME,A.HEALTH_CAMP_TYPE HCPURPOSE,A.CAMPID,CONVERT(VARCHAR(10),A.HC_DATE_FROM,103) +' '+ RIGHT(Convert(VARCHAR,A.HC_DATE_FROM,100),7)HC_DATE_FROM,CONVERT(VARCHAR(10),A.HC_DATE_TO,103) +' '+ RIGHT(Convert(VARCHAR,A.HC_DATE_TO,100),7)HC_DATE_TO,A.HC_DISTRICT,A.HC_VILLAGE,A.HOSPNAME HCHOSP,A.REFEREDHOSP,CONVERT(VARCHAR(10),A.REPORTING_DATE,103) +' '+ RIGHT(Convert(VARCHAR,A.HC_DATE_TO,100),7)REPORTING_DATE  FROM  hc_attendee_view A WHERE (A.CAMPID + CONVERT(VARCHAR,A.HID)) IN (SELECT CAMPID + CONVERT(VARCHAR,MAX(HID))FROM hc_attendee_view GROUP BY CAMPID ) " + condition + " and a.HC_DATE_FROM > GETDATE()- " + totalsize + " ORDER BY A.ATTENDEE_ID";
                    commonquery = "SELECT REFNO,ATTENDEEUPLOADBY,ATTENDEEUPLOADEXCEL,TOTOALATTENDESSREF,TOTOALATTENDESSNONREF,TOTOALATTENDESS FROM HC_SCHEDULE where  SUBMIT_STATUS='APPROVED' AND PAYER_CODE=? " + condition + " and HC_DATE_FROM > GETDATE()- " + totalsize + " ORDER BY REFNO";
                    break;
            }
            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@tpacode", TpaCode);
            }
            if (hospzone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospzone", hospzone);
            }
            if (scheme.Length > 0)
            {
                cmd.Parameters.AddWithValue("@scheme", scheme);
            }
            if (Camptype.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Camptype", Camptype);
            }
            if (campid.Length > 0)
            {
                cmd.Parameters.AddWithValue("@campid", campid);
            }
            if (PatientType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@PatientType", PatientType);
            }
            if (hospcode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospcode", hospcode);
            }
            if (Village.Length > 0)
            {
                cmd.Parameters.AddWithValue("@village", Village);
            }
            if (Taluk.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Taluk", Taluk);
            }

            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {

                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
            }
            if (CardType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@CardType", CardType);
            }
            if (Gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@sex", Gender);
            }
            if (Age1.Length > 0 && Age2.Length > 0)
            {
                cmd.Parameters.AddWithValue("@age1", Age1);
                cmd.Parameters.AddWithValue("@age2", Age2);
            }
            if (FinalDiag.Length > 0)
            {
                cmd.Parameters.AddWithValue("@FinalDiag", FinalDiag);

            }
            if (ProvDiag.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ProvDiag", ProvDiag);

            }
            if (scheme.Length > 0)
            {
                cmd.Parameters.AddWithValue("@scheme", scheme);
            }
            if (SpecialityId.Length > 0)
            {
                cmd.Parameters.AddWithValue("@SpecialityId", SpecialityId);
            }
            

            dataAdapter = new OleDbDataAdapter(cmd);
            globalDataTable = new DataTable();
            dataAdapter.Fill(globalDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;
    }

    public DataTable ReferredAttendeeMISReport(string entitycode, string entitytype, string hospzone, string CardType, string hospcode, string status, string Village, string Taluk, string TpaCode, string FromDate, string ToDate, string scheme, string Camptype, string campid)
    {

        DataTable globalDataTable = null;
        string condition = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        int totalsize = 15;

        try
        {
            string commonquery = "";
            if (hospcode.Length > 0)
            {
                condition += " AND  HCS.HOSPITAL_CODE=?";
            }
            if (status.Length > 0)
            {
                condition += " and  HCS.SUBMIT_STATUS =? ";
            }
            if (hospzone.Length > 0)
            {
                condition += " AND HCS.HOSPITAL_ZONE =? ";
            }
            if (Village.Length > 0)
            {
                condition += " AND HCS.HC_VILLAGE =? ";
            }

            if (Taluk.Length > 0)
            {
                condition += " AND HCS.HC_TALUK =?";
            }
            if (Camptype.Length > 0)
            {
                condition += " AND HCS.HEALTH_CAMP_TYPE =? ";
            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                condition += " AND (convert(datetime,convert(varchar(10),HCS.HC_DATE_FROM,103),103) between  convert(datetime,?,103) and convert(datetime,?,103) OR convert(datetime,convert(varchar(10),HCS.HC_DATE_TO,103),103) between  convert(datetime,?,103) and convert(datetime,?,103))";
            }
            else
            {
                condition += " AND (convert(datetime,convert(varchar(10),HCS.HC_DATE_FROM,103),103) between  GETDATE()-" + totalsize + " and GETDATE() OR convert(datetime,convert(varchar(10),HCS.HC_DATE_TO,103),103) between GETDATE()-" + totalsize + " and GETDATE())";
            }
            switch (entitytype)
            {
                case "T":
                    //commonquery = "select HCRA.*,MH.HOSPNAME,HCS.HC_ADDRESS,HCS.HC_VILLAGE,HCS.HC_TALUK,HCS.HC_DISTRICT,HCS.HC_DATE_FROM,HCS.HC_DATE_TO,HCS.HC_TIME,hcs.HC_ENDTIME,PD.refno preauthrefno from HEALTHCAMP_REFFERDATTENDI HCRA left outer join HC_SCHEDULE HCS on HCRA.HEALTHCAMPID=HCS.REFNO inner join PREAUTH_DRAFT PD on pd.REFERAL_ID=HCS.REFNO left outer join MASTERHOSPITAL  MH on MH.HOSPCODE= HCS.HOSPITAL_CODE  where HCRA.PREAUTH_REFNO is not null and HCRA.ATTENDENAME=PD.PATIENT_NAME and HCRA.TPA_ID = pd.PR_TPAID and HCRA.CARD_NO = PD.FAMILY_CARD_NO and HCRA.PREAUTH_REFNO=PD.REFNO " + condition + " order BY HEALTHCAMPID";   //changed on 09/04/2013 santhosh
                    //commonquery = "select HCRA.*,MH.HOSPNAME,HCS.HC_ADDRESS,HCS.HC_VILLAGE,HCS.HC_TALUK,HCS.HC_DISTRICT, CONVERT(VARCHAR(10),HCS.HC_DATE_FROM,103) +' '+ RIGHT(Convert(VARCHAR,HCS.HC_DATE_FROM,100),7)HC_DATE_FROM1, CONVERT(VARCHAR(10),HCS.HC_DATE_TO,103) +' '+ RIGHT(Convert(VARCHAR,HCS.HC_DATE_TO,100),7)HC_DATE_TO1, CONVERT(VARCHAR(10),HCRA.UPLOADTIME,103) +' '+ RIGHT(Convert(VARCHAR,HCRA.UPLOADTIME,100),7)UPLOADTIME1, CONVERT(VARCHAR(10),HCRA.HEALTHCAMPREFERRALDATE,103) +' '+ RIGHT(Convert(VARCHAR,HCRA.HEALTHCAMPREFERRALDATE,100),7)HEALTHCAMPREFERRALDATE1, HCS.HC_TIME, hcs.HC_ENDTIME,PD.refno preauthrefno from HEALTHCAMP_REFFERDATTENDI HCRA left outer join HC_SCHEDULE HCS on HCRA.HEALTHCAMPID=HCS.REFNO inner join PREAUTH_DRAFT PD on pd.REFERAL_ID=HCS.REFNO left outer join MASTERHOSPITAL  MH on MH.HOSPCODE= HCS.HOSPITAL_CODE  where HCRA.PREAUTH_REFNO is not null and HCRA.ATTENDENAME=PD.PATIENT_NAME and HCRA.TPA_ID = pd.PR_TPAID and HCRA.CARD_NO = PD.FAMILY_CARD_NO and HCRA.PREAUTH_REFNO=PD.REFNO " + condition + " order BY HEALTHCAMPID"; // changed on 15/04/2013 
                    commonquery = "select HCRA.*,MH.HOSPNAME,HCS.HC_ADDRESS,HCS.HC_VILLAGE,HCS.HC_TALUK,HCS.HC_DISTRICT, CONVERT(VARCHAR(10),HCS.HC_DATE_FROM,103) HC_DATE_FROM1, CONVERT(VARCHAR(10),HCS.HC_DATE_TO,103) HC_DATE_TO1, CONVERT(VARCHAR(10),HCRA.UPLOADTIME,103) UPLOADTIME1, CONVERT(VARCHAR(10),HCRA.HEALTHCAMPREFERRALDATE,103) HEALTHCAMPREFERRALDATE1, PD.refno preauthrefno from HEALTHCAMP_REFFERDATTENDI HCRA left outer join HC_SCHEDULE HCS on HCRA.HEALTHCAMPID=HCS.REFNO inner join PREAUTH_DRAFT PD on pd.REFERAL_ID=HCS.REFNO left outer join MASTERHOSPITAL  MH on MH.HOSPCODE= HCS.HOSPITAL_CODE  where HCRA.PREAUTH_REFNO is not null and HCRA.ATTENDENAME=PD.PATIENT_NAME and HCRA.TPA_ID = pd.PR_TPAID and HCRA.CARD_NO = PD.FAMILY_CARD_NO and HCRA.PREAUTH_REFNO=PD.REFNO " + condition + " order BY HEALTHCAMPID";
                    break;
                case "H":
                    commonquery = "select r1.REFNO,r2.TPANAME,r1.HOSPITAL_ZONE,R1.HC_DISTRICT,R1.HC_VILLAGE,R1.SUBMIT_TIME1,R1.APPROVE_TIME1,R1.SUBMIT_STATUS,R1.TOTAL_BILL_AMOUNT,R1.APPROVED_AMOUNT from(SELECT t1.PAYER_CODE ,t1.REFNO,T1.HOSPITAL_CODE,t1.HOSPITAL_ZONE,t1.HC_DISTRICT,t1.HC_VILLAGE,t2.SUBMIT_TIME,CONVERT(VARCHAR(10),t2.SUBMIT_TIME,103) +' '+ RIGHT(Convert(VARCHAR,t2.SUBMIT_TIME,100),7)SUBMIT_TIME1,CONVERT(VARCHAR(10),t2.APPROVE_TIME,103) +' '+ RIGHT(Convert(VARCHAR,t2.APPROVE_TIME,100),7)APPROVE_TIME1,t2.SUBMIT_STATUS,t2.APPROVED_AMOUNT,t2.TOTAL_BILL_AMOUNT FROM HC_SCHEDULE t1 left outer join HC_BILL T2 on(T1.REFNO=T2.REFNO)  AND (T1.REFNO + CONVERT(VARCHAR,T1.HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO) WHERE t1.HOSPITAL_CODE=? " + condition + " )r1 left outer join MASTERTPA r2 on(r1.PAYER_CODE=r2.TPACODE) order BY REFNO ";
                    break;
            }
            cmd = new OleDbCommand(commonquery, conn);
            //cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (hospcode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospcode", hospcode);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            if (hospzone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospzone", hospzone);
            }
            if (Village.Length > 0)
            {
                cmd.Parameters.AddWithValue("@village", Village);
            }
            if (Taluk.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Taluk", Taluk);
            }
            if (Camptype.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Camptype", Camptype);
            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
            }
            dataAdapter = new OleDbDataAdapter(cmd);
            globalDataTable = new DataTable();
            dataAdapter.Fill(globalDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;
    }
    #endregion

    #endregion

    public DataTable GetHcNotSubmittes(string fromdate, string todate, string tpacode)
    {
        OleDbDataAdapter dataAdapter = null;
        OleDbCommand OledbCmd = null;
        DataTable dt = null;
        string query = "";
        try
        {
            OledbCmd = new OleDbCommand("USP_HC_NOTCONDUCTED", conn);
            OledbCmd.CommandType = CommandType.StoredProcedure;
            OledbCmd.Parameters.AddWithValue("@FROMDATE", fromdate);
            OledbCmd.Parameters.AddWithValue("@TODATE", todate);
            OledbCmd.Parameters.AddWithValue("@TPACODE", tpacode);
            dataAdapter = new OleDbDataAdapter(OledbCmd);
            dt = new DataTable();
            dataAdapter.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (OledbCmd != null)
                OledbCmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion
}
