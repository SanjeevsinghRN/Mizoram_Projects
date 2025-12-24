using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;
using System.Data.SqlClient;

/// <summary>
/// Summary description for HCAttendeeDAL
/// </summary>
public class HCAttendeeDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLconn2"].ConnectionString);
    #endregion

    #region CONSTRUCTORS
    public HCAttendeeDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable GetHealthCampDetails(string entitytype, string entitycode,string refno)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        try
        {
            if (entitytype.Contains("T"))
            {
                sql = @" select G.REFNO REFNO,G.HID HID,CONVERT(VARCHAR(10),G.HC_DATE_FROM,103) DATEFROM,CONVERT(VARCHAR(10),G.HC_DATE_TO,103) DATETO,G.HEALTH_CAMP_TYPE CAMPTYPE,G.HC_ADDRESS HCADDRESS,G.DOCNAME HCDOCNAME,G.HOSPCODE HOSPCODE,G.HOSPNAME HOSPNAME,G.PHONE1 HOSPCONTACT,G.HNO HOSPADDRESS,G.SUBMIT_BY HCCOORDINATOR,J.SPECIALITYNAME SPECIALITIES from 
                            ((select E.*,F.DOCNAME from ((select C.*,D.HOSPCODE,D.HOSPNAME,D.PHONE1,D.HNO  from ((select A.REFNO,A.HID,A.HC_DATE_FROM,A.HC_DATE_TO,A.HEALTH_CAMP_TYPE,A.CAMP_DR_ID,A.HC_ADDRESS,A.HOSPITAL_CODE,A.SUBMIT_BY,a.PAYER_CODE from HC_SCHEDULE A
                            inner join (select A.REFNO,MAX(A.HId)HID from HC_SCHEDULE A group by A.REFNO)B
                            on A.REFNO =B.REFNO and A.HID=B.HID where PAYER_CODE=? and A.REFNO=?)C
                            left outer join (select HOSPCODE,HOSPNAME,PHONE1,HNO from MASTERHOSPITAL) D on
                            C.HOSPITAL_CODE=D.HOSPCODE)) E left outer join (select FIELDDOCID,DOCNAME from MASTER_FIELDDOCTOR)F
                            on E.CAMP_DR_ID = F.FIELDDOCID)) G left outer join (select H.CategoryName SPECIALITYNAME,I.REFNO,I.HID,I.SPECIALITY_ID from PaclageCategoryMaster H  INNER join (select I.REFNO,I.HID,I.SPECIALITY_ID from HC_SCHEDULE_SPECIALITY_AFF I) I
                            on H.CategoryId = I.SPECIALITY_ID) J on G.REFNO=J.REFNO and G.HID=J.HID)";
            }
            else if (entitytype.Contains("H"))
            {
                sql = @" select G.REFNO REFNO,G.HID HID,CONVERT(VARCHAR(10),G.HC_DATE_FROM,103) DATEFROM,CONVERT(VARCHAR(10),G.HC_DATE_TO,103) DATETO,G.HEALTH_CAMP_TYPE CAMPTYPE,G.HC_ADDRESS HCADDRESS,G.DOCNAME HCDOCNAME,G.HOSPCODE HOSPCODE,G.HOSPNAME HOSPNAME,G.PHONE1 HOSPCONTACT,G.HNO HOSPADDRESS,G.SUBMIT_BY HCCOORDINATOR,J.SPECIALITYNAME SPECIALITIES from 
                            ((select E.*,F.DOCNAME from ((select C.*,D.HOSPCODE,D.HOSPNAME,D.PHONE1,D.HNO  from ((select A.REFNO,A.HID,A.HC_DATE_FROM,A.HC_DATE_TO,A.HEALTH_CAMP_TYPE,A.CAMP_DR_ID,A.HC_ADDRESS,A.HOSPITAL_CODE,A.SUBMIT_BY,a.PAYER_CODE from HC_SCHEDULE A
                            inner join (select A.REFNO,MAX(A.HId)HID from HC_SCHEDULE A group by A.REFNO)B
                            on A.REFNO =B.REFNO and A.HID=B.HID where HOSPITAL_CODE=? and A.REFNO=?)C
                            left outer join (select HOSPCODE,HOSPNAME,PHONE1,HNO from MASTERHOSPITAL) D on
                            C.HOSPITAL_CODE=D.HOSPCODE)) E left outer join (select FIELDDOCID,DOCNAME from MASTER_FIELDDOCTOR)F
                            on E.CAMP_DR_ID = F.FIELDDOCID)) G left outer join (select H.CategoryName  SPECIALITYNAME,I.REFNO,I.HID,I.SPECIALITY_ID from PaclageCategoryMaster H INNER join (select I.REFNO,I.HID,I.SPECIALITY_ID from HC_SCHEDULE_SPECIALITY_AFF I) I
                            on H.CategoryId = I.SPECIALITY_ID) J on G.REFNO=J.REFNO and G.HID=J.HID)";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            cmd.Parameters.AddWithValue("@vRefNo", refno);            
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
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
        return dt;
    }

    public void InsertUpdateAttendeeDetails(HCAttendeeBO objHCAttendeeBO, DataTable DrugPresDt,DataTable TestInvestigationTable ,DataTable ProvDiagTable, string RefNo, string userid)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("HC_ATTENDEE_INSERT_DETAILS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ATTENDEE_ID", objHCAttendeeBO.ATTENDEE_ID);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", objHCAttendeeBO.ENTITY_CODE);
            cmd.Parameters.AddWithValue("@ATTENDEE", objHCAttendeeBO.ATTENDEE);
            cmd.Parameters.AddWithValue("@CARD_TYPE", objHCAttendeeBO.CARD_TYPE);
            cmd.Parameters.AddWithValue("@CARD_NO", objHCAttendeeBO.CARD_NO);
            cmd.Parameters.AddWithValue("@FAMILY_HEAD_NAME", objHCAttendeeBO.FAMILY_HEAD_NAME);
            cmd.Parameters.AddWithValue("@CASTE", objHCAttendeeBO.CASTE);
            cmd.Parameters.AddWithValue("@RELATIONSHIP_WITH_MAIN_MEMB", objHCAttendeeBO.RELATIONSHIP_WITH_MAIN_MEMB);
            cmd.Parameters.AddWithValue("@OCCUPATION", objHCAttendeeBO.OCCUPATION);
            cmd.Parameters.AddWithValue("@PATIENT_VISIT_DATE", objHCAttendeeBO.PATIENT_VISIT_DATE);
            cmd.Parameters.AddWithValue("@ADDRESS", objHCAttendeeBO.ADDRESS);
            cmd.Parameters.AddWithValue("@SMART_CARD_NO", objHCAttendeeBO.SMART_CARD_NO);
            cmd.Parameters.AddWithValue("@VILLAGE", objHCAttendeeBO.VILLAGE);
            cmd.Parameters.AddWithValue("@CONTACT_NO", objHCAttendeeBO.CONTACT_NO);
            cmd.Parameters.AddWithValue("@DATE_OF_BIRTH", objHCAttendeeBO.DATE_OF_BIRTH);
            cmd.Parameters.AddWithValue("@SEX", objHCAttendeeBO.SEX);
            cmd.Parameters.AddWithValue("@TALUK", objHCAttendeeBO.TALUK);
            cmd.Parameters.AddWithValue("@DISTRICT", objHCAttendeeBO.DISTRICT);
            cmd.Parameters.AddWithValue("@CHIEF_COMPLAINT_ID", objHCAttendeeBO.CHIEF_COMPLAINT_ID == 0 ? (object)DBNull.Value : objHCAttendeeBO.CHIEF_COMPLAINT_ID);
            cmd.Parameters.AddWithValue("@SIGNS_AND_SYMPTOMS_ID", objHCAttendeeBO.SIGNS_AND_SYMPTOMS_ID == 0 ? (object)DBNull.Value : objHCAttendeeBO.SIGNS_AND_SYMPTOMS_ID);
            cmd.Parameters.AddWithValue("@PATIENT_TYPE", objHCAttendeeBO.PATIENT_TYPE);
            cmd.Parameters.AddWithValue("@NAME_OF_OP_PROCEDURE", objHCAttendeeBO.NAME_OF_OP_PROCEDURE);
            cmd.Parameters.AddWithValue("@FINAL_DIAG_ICD_CODE", objHCAttendeeBO.FINAL_DIAG_ICD_CODE);
            cmd.Parameters.AddWithValue("@SCREENING_DOCTOR_ID", objHCAttendeeBO.SCREENING_DOCTOR_ID == 0 ? (object)DBNull.Value : objHCAttendeeBO.SCREENING_DOCTOR_ID);
            cmd.Parameters.AddWithValue("@REFERED_HOSP_CODE", objHCAttendeeBO.REFERED_HOSP_CODE);
            cmd.Parameters.AddWithValue("@REPORTING_DATE", objHCAttendeeBO.REPORTING_DATE);

            cmd.Parameters.AddWithValue("@HOSP_REF_ADDRESS", objHCAttendeeBO.HOSP_REF_ADDRESS);
            cmd.Parameters.AddWithValue("@SPECIALITY_ID", objHCAttendeeBO.SPECIALITY_ID == 0 ? (object)DBNull.Value : objHCAttendeeBO.SPECIALITY_ID);
            cmd.Parameters.AddWithValue("@HOSP_REF_CONTACT_NO", objHCAttendeeBO.HOSP_REF_CONTACT_NO);
            cmd.Parameters.AddWithValue("@SPECIALIST_ID", objHCAttendeeBO.SPECIALIST_ID == 0 ? (object)DBNull.Value : objHCAttendeeBO.SPECIALIST_ID);
            cmd.Parameters.AddWithValue("@UPDATED_BY", userid);
            cmd.Parameters.AddWithValue("@REFNO", RefNo);
            SqlParameter param = cmd.Parameters.AddWithValue("@DRUG_PRESCRIBED_TABLE", SqlDbType.Structured);
            param.Value = DrugPresDt;
            param = cmd.Parameters.AddWithValue("@PROV_DIAG_TABLE", SqlDbType.Structured);
            param.Value = ProvDiagTable;
            param = cmd.Parameters.AddWithValue("@TESTS_TABLE", SqlDbType.Structured);
            param.Value = TestInvestigationTable;
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (SqlException sqlex)
        {
            throw sqlex;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }

    public DataTable FillAttendeeDetails(string attendeeid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string sql = @"SELECT I.*,J.HOSPNAME REFERED_HOSP_NAME FROM (
                            SELECT H.*,K.SPECIALIST_NAME SCREENING_DOCTOR_NAME FROM (select g.*,h.SPECIALIST_NAME from(select e.*,f.CategoryName SPECIALITYNAME from (select c.*,d.SIGNS_AND_SYMPTOMS from (select a.ATTENDEE_ID,a.ATTENDEE,a.ADDRESS,a.CARD_NO,a.CARD_TYPE,a.CASTE,a.CHIEF_COMPLAINT_ID,b.CHIEF_COMPLAINT,a.CONTACT_NO,a.DATE_OF_BIRTH,a.DISTRICT,
                            a.FAMILY_HEAD_NAME,a.FINAL_DIAG_ICD_CODE,a.HOSP_REF_ADDRESS,a.HOSP_REF_CONTACT_NO,a.NAME_OF_OP_PROCEDURE,a.OCCUPATION,
                            a.PATIENT_TYPE,a.PATIENT_VISIT_DATE,a.REFERED_HOSP_CODE,a.RELATIONSHIP_WITH_MAIN_MEMB,a.REPORTING_DATE,a.SCREENING_DOCTOR_ID,
                            a.SEX,a.SIGNS_AND_SYMPTOMS_ID,a.SMART_CARD_NO,a.SPECIALIST_ID,a.SPECIALITY_ID,a.TALUK,a.VILLAGE from HC_ATTENDEE a 
                            left outer join HC_CHIEF_COMPLAINT_MASTER b ON a.CHIEF_COMPLAINT_ID =b.CHIEF_COMPLAINT_MASTER_ID)c left outer join HC_SIGNS_AND_SYMPTOMS_MASTER d
                            on c.SIGNS_AND_SYMPTOMS_ID=d.SIGNS_AND_SYMPTOMS_ID )e left outer join PaclageCategoryMaster f on e.SPECIALITY_ID=f.CategoryId)g 
                            left outer join HOSP_EMPANEL_SPECIALISTS_DETAIL h on g.SPECIALIST_ID=h.SPECIALIST_ID)H LEFT OUTER JOIN
                            (select HS.SPECIALIST_ID,HS.SPECIALIST_NAME from HOSP_EMPANEL_SPECIALISTS_DETAIL HS inner join HOSP_EMPANEL_MASTER_DATA_REF HR 
                            on HS.REFNO=HR.REFNO and HS.HID=HR.HID ) K ON H.SCREENING_DOCTOR_ID=K.SPECIALIST_ID )I
                            LEFT OUTER JOIN (SELECT HOSPNAME,HOSPCODE FROM MASTERHOSPITAL) J ON I.REFERED_HOSP_CODE=J.HOSPCODE
                            where I.ATTENDEE_ID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vattendeeId", attendeeid);            
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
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
        return dt;
    }

    public DataTable FillDrugDetails(string attendeeid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string sql = @"select a.DRUG_LIST_ID,a.GENERIC_NAME,a.BRAND_NAME,a.CLASS,b.STRENGTH STRENGTH,b.QUANTITY QTY from HC_DRUG_LIST_MASTER a inner join HC_ATTENDEE_DRUGS_AFF b
                           on a.DRUG_LIST_ID=b.DRUG_LIST_ID where b.ATTENDEE_ID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vattendeeId", attendeeid);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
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
        return dt;
    }

    public DataTable FillProvDiagDetails(string attendeeid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string sql = @"select a.DIAGNOSIS_CODE ICD_CODE,a.DESCRIPTION from MICD a inner join
                            HC_ATTENDEE_PROV_DIAG_AFF b on
                            a.DIAGNOSIS_CODE=b.ICD_CODE where b.ATTENDEE_ID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vattendeeId", attendeeid);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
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
        return dt;
    }

    public DataTable FillTestsInvestDetails(string attendeeid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string sql = @"select a.DCTESTID TEST_ID,a.DCTESTNAME TEST_NAME  from HC_DIAG_TEST_MASTER a inner join HC_ATTENDEE_TESTS_AFF b
                            on a.DCTESTID = b.TEST_ID where b.ATTENDEE_ID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vattendeeId", attendeeid);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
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
        return dt;
    }

    public void DeleteDrugPres(string attendeeid,string druglistid)
    {
        OleDbCommand cmd= null;
        try
        {
            string sql = "DELETE FROM HC_ATTENDEE_DRUGS_AFF WHERE ATTENDEE_ID=? AND DRUG_LIST_ID=?";
        cmd= new OleDbCommand(sql,conn);
            cmd.Parameters.AddWithValue("@attendeeid",attendeeid);
            cmd.Parameters.AddWithValue("@druglistid",druglistid);
        conn.Open();
        cmd.ExecuteNonQuery();
        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally
        {
            if(conn.State== ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }

    public void DeleteTest(string attendeeid,string testid)
    {
        OleDbCommand cmd= null;
        try
        {
            string sql = "DELETE FROM HC_ATTENDEE_TESTS_AFF WHERE ATTENDEE_ID=? AND TEST_ID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@attendeeid", attendeeid);
            cmd.Parameters.AddWithValue("@TESTID", testid);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if(conn.State== ConnectionState.Open)
            {
                conn.Close();
                conn.Dispose();
            }
        }
    }

    public void DeleteProvDiag(string attendeeid, string icdCode)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "DELETE FROM HC_ATTENDEE_PROV_DIAG_AFF WHERE ATTENDEE_ID=? AND ICD_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@attendeeid", attendeeid);
            cmd.Parameters.AddWithValue("@ICD_CODE", icdCode);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
                conn.Dispose();
            }
        }
    }

    public DataTable FillAttendees(string refno,string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        try
        {
            if (refno.Length > 3)
            {
                sql = @"SELECT C.*,D.HOSPNAME REFFERED_HOSP_NAME FROM (
                         select A.ATTENDEE_ID,a.ENTITY_CODE,a.ATTENDEE,a.PATIENT_TYPE,a.CARD_NO,a.CONTACT_NO,a.REFERED_HOSP_CODE,A.SMART_CARD_NO,b.REFNO refno from HC_ATTENDEE A
                         inner join HC_ATTENDEE_CAMP_AFFILIATE b on a.ATTENDEE_ID =b.ATTENDEE_ID)C LEFT OUTER JOIN(SELECT  HOSPNAME,HOSPCODE FROM MASTERHOSPITAL ) D ON C.REFERED_HOSP_CODE=D.HOSPCODE
                         where C.REFNO=? and C.ENTITY_CODE=?";
            }
            else
            {
               sql= @"SELECT C.*,D.HOSPNAME REFFERED_HOSP_NAME FROM (
                         select A.ATTENDEE_ID,a.ENTITY_CODE,a.ATTENDEE,a.PATIENT_TYPE,a.CARD_NO,a.CONTACT_NO,a.REFERED_HOSP_CODE,A.SMART_CARD_NO,b.REFNO refno from HC_ATTENDEE A
                         inner join HC_ATTENDEE_CAMP_AFFILIATE b on a.ATTENDEE_ID =b.ATTENDEE_ID)C LEFT OUTER JOIN(SELECT  HOSPNAME,HOSPCODE FROM MASTERHOSPITAL ) D ON C.REFERED_HOSP_CODE=D.HOSPCODE
                         where C.ENTITY_CODE=?";
            }
            cmd = new OleDbCommand(sql, conn);
            if (refno.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vREFNO", refno);
                cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            }
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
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
        return dt;
    }

    public DataTable SearchAttendees(string refno, string searchstr,string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string type = "string";
        string condquery = "";
        try
        {            
            if (searchstr.Length > 2 && refno.Length>3)
            {
                long Id;
                if (Int64.TryParse(searchstr, out Id))
                {
                    if (searchstr.Length < 13)
                    {
                        condquery += " AND(C.ATTENDEE_ID =? OR C.CONTACT_NO=? OR C.CARD_NO=? OR C.SMART_CARD_NO=? )";
                    }
                    else
                    {
                        condquery += " AND(C.CONTACT_NO=? OR C.CARD_NO=? OR C.SMART_CARD_NO=? )";
                    }
                    type = "number";
                }
                else
                {
                    condquery += " AND(C.CONTACT_NO=? OR C.CARD_NO=? OR C.SMART_CARD_NO=? )";
                }
            }
            else if (searchstr.Length > 2)
            {
                long Id;
                if (Int64.TryParse(searchstr, out Id))
                {
                    if (searchstr.Length < 13)
                    {
                        condquery += " OR (C.ATTENDEE_ID =? OR C.CONTACT_NO=? OR C.CARD_NO=? OR C.SMART_CARD_NO=?) ";
                    }
                    else
                    {
                        condquery += " OR ( C.CONTACT_NO=? OR C.CARD_NO=? OR C.SMART_CARD_NO=?) ";
                    }
                    type = "number";
                }
                else
                {
                    condquery += " OR ( C.CONTACT_NO=? OR C.CARD_NO=? OR C.SMART_CARD_NO=?) ";
                }
            }

            string sql = "";
            if (refno.Length > 3)
            {
                sql = @"SELECT C.*,D.HOSPNAME REFFERED_HOSP_NAME FROM (
                        select A.ATTENDEE_ID,A.ENTITY_CODE,A.ATTENDEE,A.PATIENT_TYPE,A.CARD_NO,A.CONTACT_NO,A.REFERED_HOSP_CODE,A.SMART_CARD_NO,B.REFNO refno from HC_ATTENDEE A
                        inner join HC_ATTENDEE_CAMP_AFFILIATE b on a.ATTENDEE_ID =b.ATTENDEE_ID)C LEFT OUTER JOIN(SELECT  HOSPNAME,HOSPCODE FROM MASTERHOSPITAL ) D ON C.REFERED_HOSP_CODE=D.HOSPCODE
                        where C.refno=? " + condquery+ "and C.ENTITY_CODE=? ";
            }
            else
            {
                sql = @"select * from(select G.ATTENDEE_ID,G.ENTITY_CODE,G.ATTENDEE,G.PATIENT_TYPE,G.CARD_NO,G.CONTACT_NO,G.REFERED_HOSP_CODE,G.SMART_CARD_NO,G.REFNO refno,G.AFFILIATE_ID from(
                        select A.ATTENDEE_ID,A.ENTITY_CODE,A.ATTENDEE,A.PATIENT_TYPE,A.CARD_NO,A.CONTACT_NO,A.REFERED_HOSP_CODE,A.SMART_CARD_NO,B.REFNO refno,B.AFFILIATE_ID  from HC_ATTENDEE A
                        inner join HC_ATTENDEE_CAMP_AFFILIATE B on a.ATTENDEE_ID =b.ATTENDEE_ID) G
                        inner join (select MAX(AFFILIATE_ID)AFFILIATE_ID from HC_ATTENDEE_CAMP_AFFILIATE group by ATTENDEE_ID)D on G.AFFILIATE_ID=D.AFFILIATE_ID)C
                        left outer join (SELECT  HOSPNAME REFFERED_HOSP_NAME,HOSPCODE FROM MASTERHOSPITAL )F ON C.REFERED_HOSP_CODE=F.HOSPCODE
                        where C.refno=? " + condquery + " and C.ENTITY_CODE=? ";
            }
            cmd = new OleDbCommand(sql, conn);
            if (refno.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vREFNO", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vREFNO", searchstr);
            }            
            if (searchstr.Length > 2)            
            {
                if (type == "number")
                {
                    if (searchstr.Length < 13)
                    {
                        cmd.Parameters.AddWithValue("@searchkey", searchstr);
                        cmd.Parameters.AddWithValue("@searchkey", searchstr);
                        cmd.Parameters.AddWithValue("@searchkey", searchstr);
                        cmd.Parameters.AddWithValue("@searchkey", searchstr);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@searchkey", searchstr);
                        cmd.Parameters.AddWithValue("@searchkey", searchstr);
                        cmd.Parameters.AddWithValue("@searchkey", searchstr);
                    }
                }
                else
                {
                    cmd.Parameters.AddWithValue("@searchkey", searchstr);
                    cmd.Parameters.AddWithValue("@searchkey", searchstr);
                    cmd.Parameters.AddWithValue("@searchkey", searchstr);
                }
            }
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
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
        return dt;
    }

    public bool IsCampIdValid(string refno,string entitytype,string entitycode)
    {
        bool flag = false;
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        string selectString = "";
        string payercode = "";
        try
        {
            if (entitytype.Contains("T"))
            {
                selectString = "SELECT * FROM HC_SCHEDULE WHERE REFNO=? AND PAYER_CODE=? AND HID=1";
                
            }
            else if (entitytype.Contains("H"))
            {
                selectString = "SELECT * FROM HC_SCHEDULE WHERE REFNO=? AND HOSPITAL_CODE=? AND HID=1";

            }
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@vRefNo", refno);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                flag = true;
                // payercode=;
            }            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }           

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return flag;
    }

    public string GetPayerCode(string refno)
    {
        string payercode = "";
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string sql = @"SELECT PAYER_CODE FROM HC_SCHEDULE WHERE REFNO=? AND HID=(SELECT MAX(HID) 
                           FROM HC_SCHEDULE WHERE REFNO=?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vREFNO", refno);
            cmd.Parameters.AddWithValue("@vREFNO", refno);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                payercode = Convert.ToString(odr[0]);
            }           
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return payercode;
    }
    #endregion

    #region AttendeeBulkUpload

    public void InsertAttendeeBulkUploadInfo(DataTable table, string entitycode, string UserID, int UploadID)
    {
        SqlCommand cmd1 = null;
        try
        {
            cmd1 = new SqlCommand("HC_ATTENDEE_BULK_UPLOAD", conn1);
            cmd1.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd1.Parameters.AddWithValue("@AttendeeBulkTable", SqlDbType.Structured);
            param.Value = table;
            cmd1.Parameters.AddWithValue("@entitycode", entitycode);
            cmd1.Parameters.AddWithValue("@UPLOAD_ID", UploadID);
            cmd1.Parameters.AddWithValue("@userid", UserID);

            conn1.Open();
            cmd1.ExecuteNonQuery();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd1 != null) cmd1.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public void InsertHCExecelUploadInfo(string entitycode, string filename, string uplodedby, int ExlRowCount)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "insert into HC_UPLOAD_EXCEL(ENTITYCODE,FILENAME,UPLOADTIME,uploadedby,MEMBERSIZE,FILETYPE) values(?,?,GETDATE(),?,?,'HCA')";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@FILENAME", filename);
            cmd.Parameters.AddWithValue("@uploadedby", uplodedby);
            cmd.Parameters.AddWithValue("@MEMBERSIZE", ExlRowCount);
            conn.Open();
            cmd.ExecuteNonQuery();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public string GetAttendeeBulkUploadMaxID(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataReader dr = null;
        string uploadmaxID = "";
        try
        {
            string sql = "SELECT ISNULL(MAX(UPLOAD_ID),0) UploadID FROM HC_ATTENDEE_BULK_UPLOAD_AUD WHERE ENTITYCODE =?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            conn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                uploadmaxID = dr["UploadID"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return uploadmaxID;

    }

    public DataTable GetFailureInfo(string entitycode, long UploadID)
    {
        DataTable dt = null;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;

        try
        {
            dt = new DataTable();
            string selectQry = "select * from HC_ATTENDEE_BULK_UPLOAD_AUD a inner join (select UPLOAD_ID,ISNULL(MAX(UPLOAD_FAIL),0)FailureCount from HC_ATTENDEE_BULK_UPLOAD_AUD group by UPLOAD_ID) b on a.UPLOAD_ID=b.UPLOAD_ID  WHERE a.UPLOAD_ID =? AND ENTITYCODE =? ORDER BY EXCELROW ASC";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@UploadID", UploadID);
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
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

    public DataTable FillUploadedFiles(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;

        try
        {
            string query = "select *,CONVERT(varchar(10),UPLOADTIME,103) +' '+ RIGHT(CONVERT(varchar,UPLOADTIME,100),7)UploadTime1  from HC_UPLOAD_EXCEL  where entitycode=? AND (FILETYPE='HCA' or FILETYPE is null) order by uploadtime desc";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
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
        return dt;
    }

    public DateTime GetScheduledDate(string refno)
    {
        DateTime sdate ;
        OleDbCommand cmd = null;
        try
        {
            string sql = "select HC_DATE_FROM from HC_SCHEDULE where REFNO=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            conn.Open();
            sdate=(DateTime) cmd.ExecuteScalar();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return sdate;
    }


    #endregion
}
