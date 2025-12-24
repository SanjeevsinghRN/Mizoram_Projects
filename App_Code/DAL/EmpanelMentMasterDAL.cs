using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;

/// <summary>
/// Summary description for EmpanelMentMasterDAL
/// </summary>
public class EmpanelMentMasterDAL
{

    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public EmpanelMentMasterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    
    public DataTable GetHistSpeaciality(string HospName, string PAYERCODE,string refno,int Hid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "select EF.*,hf.SPECIALITYNAME SPECIALITYNAME1,hf.SPECIALITY_ID  from (SELECT HE.REFNO,HE.HID,SD.SPECIALITY_ID SPECIALITY_ID1,MS.SPECIALITYNAME  FROM HOSP_EMPANEL_MASTER_DATA_REF HE INNER JOIN HOSP_EMPANEL_SPEC_WISE_INF_DETAILS SD ON HE.REFNO=SD.REFNO AND HE.HID = SD.HID LEFT OUTER JOIN  MEDICALSPECIALITY MS ON SD.SPECIALITY_ID=MS.SPECIALITYID WHERE HE.PAYER_CODE=? AND HE.PROVIDER_CODE=?) EF LEFT OUTER JOIN (SELECT PM.SPECIALITYNAME,SPECIALITY_ID FROM  HC_SCHEDULE_SPECIALITY_AFF SA inner join MEDICALSPECIALITY PM  ON SA.SPECIALITY_ID=PM.SPECIALITYID WHERE REFNO=? AND HID=?)HF on EF.SPECIALITY_ID1=HF.SPECIALITY_ID";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PAYER_CODE", PAYERCODE);
            cmd.Parameters.AddWithValue("@PROVIDER_ENTITY_NAME", HospName);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            cmd.Parameters.AddWithValue("@HID", Hid);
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

    public DataTable GetHospSpeaciality(string HospName, string PAYERCODE)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT HE.REFNO,HE.HID,SD.SPECIALITY_ID,MS.SPECIALITYNAME FROM HOSP_EMPANEL_MASTER_DATA_REF HE INNER JOIN HOSP_EMPANEL_SPEC_WISE_INF_DETAILS SD ON HE.REFNO=SD.REFNO AND HE.HID = SD.HID LEFT OUTER JOIN  MEDICALSPECIALITY MS ON SD.SPECIALITY_ID=MS.SPECIALITYID WHERE HE.PROVIDER_CODE=? AND HE.PAYER_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PROVIDER_ENTITY_NAME", HospName);
            cmd.Parameters.AddWithValue("@PAYER_CODE", PAYERCODE);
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

    public DataTable GetHospFunctionaries(string HospName, string PAYERCODE)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT HE.REFNO,HE.HID,PF.FUNCTIONARY FROM HOSP_EMPANEL_MASTER_DATA_REF HE INNER JOIN HOSP_EMPANEL_PROVIDER_FUNCTIONARIES PF ON HE.REFNO=PF.REFNO AND HE.HID = PF.HID  WHERE HE.PROVIDER_CODE=? AND HE.PAYER_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PROVIDER_ENTITY_NAME", HospName);
            cmd.Parameters.AddWithValue("@PAYER_CODE", PAYERCODE);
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

    public DataTable GetHospSpecialist(string HospName, string PAYERCODE)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT a.* FROM HOSP_EMPANEL_SPECIALISTS_DETAIL a INNER JOIN HOSP_EMPANEL_MASTER_DATA_REF b on a.REFNO = b.REFNO AND a.HID = b.HID AND b.PROVIDER_CODE = ?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PROVIDER_ENTITY_NAME", HospName);
            cmd.Parameters.AddWithValue("@PAYER_CODE", PAYERCODE);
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
    #endregion

}
