using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Configuration;
using System.Globalization;

/// <summary>
/// Summary description for ExpenditureDAL
/// </summary>
public class ExpenditureDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
	public ExpenditureDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public string Expenditure_Insert(ExpenditureInsertBO objExpenBO)
    {
        string refNo = "";
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_GHEXPENSES_INSERT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vREFNO", objExpenBO.REFNO);
            cmd.Parameters.AddWithValue("@vUSERID", objExpenBO.USERID);
            cmd.Parameters.AddWithValue("@vENTITYCODE", objExpenBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@vGH_SERVICE", objExpenBO.SERVICE);
            cmd.Parameters.AddWithValue("@vHOSPITAL_ZONE", objExpenBO.DISTRICT);
            cmd.Parameters.AddWithValue("@vHOSPCODE", objExpenBO.HOSPCODE);
            cmd.Parameters.AddWithValue("@vHOSPITAL_DEPARTMENT", objExpenBO.DEPARTMENT);
            cmd.Parameters.AddWithValue("@vEXPENSECATEGORY", objExpenBO.CATEGORY);
            cmd.Parameters.AddWithValue("@vSUBCATEGORY", objExpenBO.SUBCATEGORY);
            //cmd.Parameters.AddWithValue("@vBEDPREVIOUSENTRTY", objExpenBO.BEDSPREV);
            cmd.Parameters.AddWithValue("@vNOOFBED", objExpenBO.BEDSCOUNT);
            //cmd.Parameters.AddWithValue("@vBEDCURRENTENTRTY", objExpenBO.BEDSAFTER);
            //CultureInfo cul = new CultureInfo("ru-RU");
            //DateTime dt = Convert.ToDateTime(objExpenBO.CHEQUEDATE, cul);
            if (objExpenBO.CHEQUEDATE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vCHEQUEISSUEDATE", objExpenBO.CHEQUEDATE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vCHEQUEISSUEDATE", DBNull.Value);
            }
            if (objExpenBO.PROPOSALON != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vPRO_SUBMITTEDON", objExpenBO.PROPOSALON);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vPRO_SUBMITTEDON", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vCHEQUENO", objExpenBO.CHEQUENO);
            cmd.Parameters.AddWithValue("@vEXPENSEAMOUNT", objExpenBO.AMOUNT);
            cmd.Parameters.AddWithValue("@vISSUEDTOWHOM", objExpenBO.ISSUED);
            cmd.Parameters.AddWithValue("@vPRO_ITEM", objExpenBO.ITEM);
            cmd.Parameters.AddWithValue("@vPRO_STATUS", objExpenBO.STATUS);
            cmd.Parameters.AddWithValue("@vPRO_APP_FUNDSTRANSFER", objExpenBO.FUNDSTRANSFER);
            if (objExpenBO.FTDATE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vPRO_APP_FTDATE", objExpenBO.FTDATE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vPRO_APP_FTDATE", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vPURPOSE", objExpenBO.PURPOSE);
            cmd.Parameters.AddWithValue("@vPRO_APP_TRANSFERBACK", objExpenBO.AMOUNTTRANSFER);
            if (objExpenBO.ATDATE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vPRO_APP_TBDATE", objExpenBO.ATDATE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vPRO_APP_TBDATE", DBNull.Value);
            }
            if (objExpenBO.DENIEDDATE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vPRO_DEN_DATE", objExpenBO.DENIEDDATE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vPRO_DEN_DATE", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vPRO_DEN_REMARKS", objExpenBO.REMARKS);            
            cmd.Parameters.AddWithValue("@vCREATEDDATE", objExpenBO.CREATEDDATE);
            cmd.Parameters.AddWithValue("@vCHEQUETYPE", objExpenBO.CHEQUETYPE);
            cmd.Parameters.AddWithValue("@vEXPENSES_FILE", DBNull.Value);
            if (objExpenBO.FUNDTRANSFERDISTRICT != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vFUNDSTRANSFER_HOSPITAL_ZONE", objExpenBO.FUNDTRANSFERDISTRICT);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vFUNDSTRANSFER_HOSPITAL_ZONE", DBNull.Value);
            }
            if (objExpenBO.FUNDTRANSFERHOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vFUNDSTRANSFER_HOSPCODE", objExpenBO.FUNDTRANSFERHOSPCODE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vFUNDSTRANSFER_HOSPCODE", DBNull.Value);
            }
            if (objExpenBO.FUNDTRANSFERDEPARTMENT != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vFUNDSTRANSFER_DEPARTMENT", objExpenBO.FUNDTRANSFERDEPARTMENT);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vFUNDSTRANSFER_DEPARTMENT", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vREFNOPREFIX", objExpenBO.REFNO_PREFIX);

            SqlParameter Reffno = null;
            Reffno = new SqlParameter("@REFF_NO", SqlDbType.VarChar);
            Reffno.Direction = ParameterDirection.Output;
            Reffno.Size = 30;
            cmd.Parameters.Add(Reffno);
            conn1.Open();
            cmd.ExecuteNonQuery();
            refNo = Reffno.Value.ToString();

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return refNo;
    }

    public DataTable GetExpensesInbox(string userid, string entitycode, string hospcode, string category, string subcategory, string FromDate, string ToDate, string servicetype)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            //string mode = btnType.Length > 3 ? btnType.ToLower() : "unprocessed";
            cmd = new SqlCommand("USP_GHEXPENSES_EXPENSESINBOX", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            if (userid.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vUSERID", userid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vUSERID", DBNull.Value);
            }

            if (!entitycode.Equals("All"))
            {
                cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vENTITYCODE", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vHOSPCODE", hospcode);
            if (category.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vEXPENSECATEGORY", category);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vEXPENSECATEGORY", DBNull.Value);
            }
            if (subcategory.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vSUBCATEGORY", subcategory);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vSUBCATEGORY", DBNull.Value);
            }            
            if (FromDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDATE_FROM", FromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_FROM", DBNull.Value);
            }
            if (ToDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDATE_TO", ToDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_TO", DBNull.Value);
            }
            if (!servicetype.Equals("All") && servicetype.Length >0)
            {
                cmd.Parameters.AddWithValue("@vSERVICETYPE", servicetype);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vSERVICETYPE", DBNull.Value);
            }            
            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
    public DataTable GetReportInbox(string userid, string entitycode, string hospCode, string reportType, string FromDate, string ToDate, string department, string service, string district, string groupid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            //string mode = btnType.Length > 3 ? btnType.ToLower() : "unprocessed";
            cmd = new SqlCommand("USP_EXPENDITURE_REPORT_2021", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            if (userid.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vUSERID", userid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vUSERID", DBNull.Value);
            }        
            if (!entitycode.Equals("All"))
            {
                cmd.Parameters.AddWithValue("@entityCode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entityCode", DBNull.Value);
            }
            if (!hospCode.Equals("All"))
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }
            if (reportType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vREPORTTYPE", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vREPORTTYPE", DBNull.Value);
            }            
            if (FromDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@fromDate", FromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }
            if (ToDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@toDate", ToDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }
            if (!department.Equals("All"))
            {
                cmd.Parameters.AddWithValue("@department", department);
            }
            else
            {
                cmd.Parameters.AddWithValue("@department", DBNull.Value);
            }
            if (!service.Equals("Select"))
            {
                cmd.Parameters.AddWithValue("@service", service);
            }
            else
            {
                cmd.Parameters.AddWithValue("@service", DBNull.Value);
            }
            if (!district.Equals("All"))
            {
                cmd.Parameters.AddWithValue("@district", district);
            }
            else
            {
                cmd.Parameters.AddWithValue("@district", DBNull.Value);
            }
            if (!groupid.Equals("All"))
            {
                cmd.Parameters.AddWithValue("@hospGroupId", groupid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospGroupId", DBNull.Value);
            }
            cmd.CommandTimeout = 3000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
    public DataTable GetAffDepartment(string entitycode, string location, string service, string groupid, string hospcode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string selectQry = "";
        try
        {
            if (service.Length > 0)
            {
                selectQry = " and  mh.SERVICETYPE =? ";
            }
            if (!location.Trim().Equals("All"))
            {
                selectQry = selectQry + " and mh.loc=? ";
            }
            if (!groupid.Trim().Equals("All"))
            {
                selectQry = selectQry + " and mh.GROUPID=? ";
            }
            if (!hospcode.Trim().Equals("All"))
            {
                selectQry = selectQry + " and mh.HOSPCODE=? ";
            }
            //selectQry = "select MASTER_TYPE_DATA from MASTER_TYPE_DATABASE where MASTER_TYPE_ID ='HDP' and ENTITY_TYPE ='H' and ENTITY_CODE=? ";
            selectQry = "select distinct MASTER_TYPE_DATA from (select HOSPCODE,DEPARTMENT,LOC,SERVICETYPE,OWNERTYPE,GROUPID FROM MASTERHOSPITAL  with (nolock) UNION SELECT DEANCODE,DEPARTMENT,LOC,SERVICETYPE,OWNERTYPE,GROUPID FROM MASTERHOSPITALDEAN with (nolock))  mh  left outer join MASTER_TYPE_DATABASE md  on mh.DEPARTMENT = md.MASTER_TYPE_DATA  and md.MASTER_TYPE_ID ='HDP'  and md.ENTITY_TYPE ='H' "
            + " where mh.OWNERTYPE = 'Government' and md.ENTITY_CODE=?   " + selectQry;
            dt = new DataTable();
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (service.Length > 0)
            {
                cmd.Parameters.AddWithValue("@SERVICETYPE", service);
            }
            if (!location.Trim().Equals("All"))
            {
                cmd.Parameters.AddWithValue("@location", location);
            }
            if (!groupid.Trim().Equals("All"))
            {
                cmd.Parameters.AddWithValue("@GROUPID", groupid);
            }
            if (!hospcode.Trim().Equals("All"))
            {
                cmd.Parameters.AddWithValue("@HOSPCODE", hospcode);
            }
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        { }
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

    public DataTable GetAffHospitals(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string selectQry = "";
        try
        {
            //if (service.Length > 0)
            //{
            //    selectQry = " and  SERVICETYPE =@SERVICETYPE ";
            //}
            selectQry = "select hospcode,hospname from masterhospital where OWNERTYPE = 'Government'  and hospcode in(select hospcode from affiliation where tpacode=? )";
            dt = new DataTable();
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            //cmd.Parameters.AddWithValue("@SERVICETYPE", service);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        { }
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
    public void DeleteExpenses(String refno, string userid)
    {
        SqlCommand cmd = null;
        string sql = "";
        try
        {
            sql = "Update  TBL_GHEXPENSES set active = 0,deletiondate=GETDATE(),DELETEDBY=@vUserid WHERE REFNO=@vrefno ";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vUserid", userid);
            cmd.Parameters.AddWithValue("@vrefno", refno);

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
    }
    public DataSet GetExpensesDisplay(string refno, string userid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataSet preauthData = null;
        try
        {
            cmd = new SqlCommand("select  *,CONVERT(varchar(10), CHEQUEISSUEDATE, 103) CHEQUEISSUEDATE1,CONVERT(varchar(10), PRO_SUBMITTEDON, 103) PRO_SUBMITTEDON1, "
            + "CONVERT(varchar(10), PRO_APP_FTDATE, 103) PRO_APP_FTDATE1,CONVERT(varchar(10), PRO_APP_TBDATE, 103) PRO_APP_TBDATE1, "
            + "CONVERT(varchar(10), PRO_DEN_DATE, 103) PRO_DEN_DATE1, MH.HOSPNAME from  TBL_GHEXPENSES GH WITH (NOLOCK) inner join ( select HOSPCODE,HOSPNAME FROM MASTERHOSPITAL WITH (NOLOCK) UNION SELECT DEANCODE,DEANNAME FROM MASTERHOSPITALDEAN WITH (NOLOCK)) MH on GH.HOSPCODE = MH.HOSPCODE "
            + " where GH.REFNO=@REFNO and GH.USERID =@USERID  ", conn1);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            cmd.Parameters.AddWithValue("@USERID", userid);
            //cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            da = new SqlDataAdapter(cmd);
            preauthData = new DataSet();
            da.Fill(preauthData);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
        }
        return preauthData;

    }

    public DataTable GetCurrentBedCount(string entitycode, string hospcode, string subcategory)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            cmd = new SqlCommand("select sum(NOOFBED) BEDCOUNT from TBL_GHEXPENSES where ENTITYCODE= @vENTITYCODE and active =1 and HOSPCODE=@vHOSPCODE and SUBCATEGORY=@vSUBCATEGORY  ", conn1);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@vHOSPCODE", hospcode);
            cmd.Parameters.AddWithValue("@vSUBCATEGORY", subcategory);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
        }
        return dt;        
    }

    public DataTable getHospital(string hospcode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            string sql = "select HOSPCODE,HOSPNAME,HNO,STREET,LOC,AREACODE,PHONE1,PHONE2,FAX,EMAIL,WEBADDRESS,USERID,ENTRYDT,HOSPID,ISSMS,OWNERTYPE,SERVICETYPE,DEPARTMENT,ninID,GROUPID,Latitude,Longitude from MASTERHOSPITAL where hospcode=@hospcode";
            sql = sql + " union select DEANCODE,DEANNAME,HNO,STREET,LOC,AREACODE,PHONE1,PHONE2,FAX,EMAIL,WEBADDRESS,USERID,ENTRYDT,HOSPID,ISSMS,OWNERTYPE,SERVICETYPE,DEPARTMENT,ninID,GROUPID,Latitude,Longitude from MASTERHOSPITALDEAN where DEANCODE = @deancode";
            //cmd = new SqlCommand("select * from masterhospital where hospcode=@hospcode", conn1);
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@hospcode", hospcode);
            cmd.Parameters.AddWithValue("@deancode", hospcode);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
        }
        return dt;
    }

    public DataTable getHospitalByLoc(string location, string service, string entitycode, string groupid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = new DataTable();
        string selectQry = "";
        try
        {
            if (service.Length > 0)
            {
                selectQry = " and  SERVICETYPE =@SERVICETYPE ";
            }
            if (!location.Trim().Equals("All"))
            {
                selectQry = selectQry + " and loc=@location ";
            }
            if (!groupid.Trim().Equals("All"))
            {
                selectQry = selectQry + " and GROUPID=@GROUPID ";
            }
            cmd = new SqlCommand("select * from masterhospital where OWNERTYPE = 'Government' and hospcode in(select hospcode from affiliation where tpacode=@entitycode ) " + selectQry, conn1);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (service.Length > 0)
            {
                cmd.Parameters.AddWithValue("@SERVICETYPE", service);
            }
            if (!location.Trim().Equals("All"))
            {
                cmd.Parameters.AddWithValue("@location", location);
            }
            if (!groupid.Trim().Equals("All"))
            {
                cmd.Parameters.AddWithValue("@GROUPID", groupid);
            }
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
        }
        return dt;
    }

    public void SaveExpenditureFiles(string filenames, string refno)
    {
        SqlCommand Cmd = null;
        string SaveFilequery = "";
        try
        {
            SaveFilequery = "UPDATE TBL_GHEXPENSES SET EXPENSES_FILE=@VUPLOAD_FILE  WHERE REFNO=@VREFNO ";
            Cmd = new SqlCommand(SaveFilequery, conn1);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE", filenames);
            Cmd.Parameters.AddWithValue("@VREFNO", refno);
            conn1.Open();
            Cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (Cmd != null) Cmd.Dispose();
        }
    }

    public DataTable GetHospitalZone(string userid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string selectQry = "";
        try
        {
            if (userid.Length > 0)
            {
                selectQry = "select DIST_NAME name from tbl_ghexpenses_affilation  where User_id =? ";
            }
            else
            {
                selectQry = "select name from tbl_ghexpenses_zone ";
            }
            dt = new DataTable();
            cmd = new OleDbCommand(selectQry, conn);
            if (userid.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Vuserid", userid);
            }
            //cmd.Parameters.AddWithValue("@entitycode", entitycode);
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

    public DataTable GetAffMainHospitals(string entitycode, string service, string location, string entityType)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string selectQry = "";
        string selectEntityQry = "";
        try
        {
            if (service.Length > 0)
            {
                selectQry = " and  m.SERVICETYPE =? ";
            }
            if (!location.Trim().Equals("All"))
            {
                selectQry = selectQry + " and m.loc=? ";
            }
            if (entityType.Equals("H"))
            {
                selectEntityQry = "select hospcode from affiliation where HOSPCODE=? ";
            }
            else if (entityType.Equals("HD"))
            {
                selectEntityQry = "select deancode from affiliation_dean where deanCODE=? ";
            }
            else
            {
                selectEntityQry = "select hospcode from affiliation where tpacode=? ";
            }
            //selectQry = "select hospcode,hospname from masterhospital where OWNERTYPE = 'Government'  " + selectQry + " and hospcode in(select hospcode from affiliation where tpacode='" + entitycode + "')";
            selectQry = "select distinct g.GROUPID,g.GROUPNAME from GROUPNAME g " +
                        " inner join (select HOSPCODE,DEPARTMENT,LOC,SERVICETYPE,OWNERTYPE,GROUPID FROM MASTERHOSPITAL with (nolock) UNION SELECT DEANCODE,DEPARTMENT,LOC,SERVICETYPE,OWNERTYPE,GROUPID FROM MASTERHOSPITALDEAN with (nolock)) m on g.GROUPID= m.GROUPID where m.OWNERTYPE = 'Government'    and m.hospcode " +
                        " in(" + selectEntityQry + ") " + selectQry;
            dt = new DataTable();
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (service.Length > 0)
            {
                cmd.Parameters.AddWithValue("@SERVICETYPE", service);
            }
            if (!location.Trim().Equals("All"))
            {
                cmd.Parameters.AddWithValue("@location", location);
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

    public void Expenditure_Delete(string entitycode,  string userid, DataTable dt)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_GHEXPENSES_DELETE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            cmd.Parameters.AddWithValue("@vUSERID", userid);
            SqlParameter param3 = cmd.Parameters.AddWithValue("@ARR_EXPENDITURE_REFNO", SqlDbType.Structured);
            param3.Value = dt;

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }
    public string[] InsertExpenditureClosingBalance(ExpenditureClosingBalanceBO BO, string userrole)
    {
        string[] strValue = new string[3];
        SqlCommand InsCmd = null;
        try
        {
            InsCmd = new SqlCommand("USP_EXPENDITURE_CLOSINGBALANCE_SAVE", conn1);
            InsCmd.CommandType = CommandType.StoredProcedure;

            InsCmd.Parameters.AddWithValue("@vREFNO", BO.REFNO);

            InsCmd.Parameters.AddWithValue("@CREATED_BY", BO.CREATED_BY);
            InsCmd.Parameters.AddWithValue("@CREATED_ON", BO.CREATED_ON);

            InsCmd.Parameters.AddWithValue("@ENTITYCODE", BO.ENTITYCODE);
            InsCmd.Parameters.AddWithValue("@HOSPCODE", BO.HOSPCODE);
            InsCmd.Parameters.AddWithValue("@GH_SERVICE", BO.SERVICE);
            InsCmd.Parameters.AddWithValue("@HOSPITAL_ZONE", BO.DISTRICT);
            InsCmd.Parameters.AddWithValue("@HOSPITAL_DEPARTMENT", BO.DEPARTMENT);

            InsCmd.Parameters.AddWithValue("@CLOSINGBALANCE_DATE", BO.CLOSINGBALANCE_DATE);
            

            if (!String.IsNullOrEmpty(BO.CLOSINGBALANCE_AMOUNT))
            {
                InsCmd.Parameters.AddWithValue("@CLOSINGBALANCE_AMOUNT", BO.CLOSINGBALANCE_AMOUNT);
            }
            else
            {
                InsCmd.Parameters.AddWithValue("@CLOSINGBALANCE_AMOUNT", DBNull.Value);
            }

            InsCmd.Parameters.AddWithValue("@CLOSINGBALANCE_NO_OF_ACCOUNT", BO.CLOSINGBALANCE_NO_OF_ACCOUNT);

            if (!String.IsNullOrEmpty(BO.CLOSINGBALANCE_REMARKS))
            {
                InsCmd.Parameters.AddWithValue("@CLOSINGBALANCE_REMARKS", BO.CLOSINGBALANCE_REMARKS);
            }
            else
            {
                InsCmd.Parameters.AddWithValue("@CLOSINGBALANCE_REMARKS", DBNull.Value);
            }


            SqlParameter parmRefno = new SqlParameter("@REFF_NO", SqlDbType.VarChar);
            parmRefno.Direction = ParameterDirection.Output;
            parmRefno.Size = 50;
            InsCmd.Parameters.Add(parmRefno);

            SqlParameter parmHid = new SqlParameter("@HID", SqlDbType.Int);
            parmHid.Direction = ParameterDirection.Output;
            parmHid.Size = 10;
            InsCmd.Parameters.Add(parmHid);

            SqlParameter parmClosingDate = new SqlParameter("@REFF_CLOSINGBALANCE_DATE", SqlDbType.VarChar);
            parmClosingDate.Direction = ParameterDirection.Output;
            parmClosingDate.Size = 50;
            InsCmd.Parameters.Add(parmClosingDate);

            conn1.Open();
            InsCmd.ExecuteNonQuery();

            strValue[0] = parmRefno.Value.ToString();
            strValue[1] = parmHid.Value.ToString();
            strValue[2] = parmClosingDate.Value.ToString();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (InsCmd != null) InsCmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }

        return strValue;
    }

    public string[] InsertExpenditureClosingBalanceAccount(DataTable dtAccount, string refno, string hid)
    {
        string[] strValue = new string[1];
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_EXPENDITURE_CLOSINGBALANCE_SAVE_ACCOUNT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_ACCOUNT", SqlDbType.Structured);
            param1.Value = dtAccount;

            cmd.Parameters.AddWithValue("@REFNO", refno);
            cmd.Parameters.AddWithValue("@HID", hid);

            SqlParameter parmRefno = new SqlParameter("@REFF_NO", SqlDbType.VarChar);
            parmRefno.Direction = ParameterDirection.Output;
            parmRefno.Size = 50;
            cmd.Parameters.Add(parmRefno);

            conn1.Open();
            cmd.ExecuteNonQuery();

            strValue[0] = parmRefno.Value.ToString();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }

        return strValue;
    }

    public DataSet FillExpenditureClosingBalance(string refno, string hid)
    {
        DataSet ds = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            ds = new DataSet();
            cmd = new SqlCommand("USP_EXPENDITURE_CLOSINGBALANCE_GET", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", refno);
            cmd.Parameters.AddWithValue("@HID", hid);
            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(ds);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return ds;
    }

    public DataTable FillExpenditureClosingBalanceGrid(string entitycode, string hospcode)
    {
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            dt = new DataTable();
            cmd = new SqlCommand("USP_EXPENDITURE_CLOSINGBALANCE_HISTORY", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@HOSPCODE", hospcode);
            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

}