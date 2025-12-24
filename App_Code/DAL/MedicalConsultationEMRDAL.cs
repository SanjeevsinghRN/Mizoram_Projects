using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

/// <summary>
/// Summary description for MedicalConsultationEMRDAL
/// </summary>
public class MedicalConsultationEMRDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);

    #region Constructor
    public MedicalConsultationEMRDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region Public Methods

    public DataTable FillARUnit(H_MEDICALREPORT_UNIT1 report)
    {
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        try
        {
            sql = "SELECT REPORTID, a.SPECIALITY,SPECIALITYNAME,a.BODYPART,b.BODYPART BODYPARTNAME,a.DIAG_SUBJECTIVE,d.DIAG_SUBJECTIVE DIAGSUBNAME,a.DURATION,f.USERNAME as ENTRYBY ,TO_CHAR(a.ENTRYDT,'dd/MM/yyyy HH:MI:SS AM') ENTRYDT FROM H_MEDICALREPORT_UNIT1 a,H_MEDICAL_BODYPART b,MEDICALSPECIALITY c,H_MEDICALDIAG_SUB d,LOGINDETAILS f WHERE a.BODYPART=b.BODYPARTID AND a.SPECIALITY=c.SPECIALITYID and a.DIAG_SUBJECTIVE=d.DIAGID and pid=? and hid=? and a.ENTRYBY=f.USERID ORDER BY a.ENTRYDT DESC ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPID", report.Pid);
            cmd.Parameters.AddWithValue("@vHID", report.Hid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (dt != null) { dt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void ChangeStatus(H_MEDICALREPORT_UNIT1 report)
    {
        string sql = "";
        OleDbCommand cmd = null;
        
        try
        {
            sql = "UPDATE APPOINTMENT_DETAILS SET STATUS='Reported' WHERE APPID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vAPPID", report.AppId);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public DataTable FillOpthal(H_MEDICALREPORT_UNIT1 report)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        string sql = "";
        try
        {
            sql = "Select R_DV_SPH,R_DV_CYL,R_DV_AXIS,R_NV_SPH,R_NV_CYL,R_NV_AXIS,L_DV_SPH,L_DV_CYL,L_DV_AXIS,L_NV_SPH,L_NV_CYL,L_NV_AXIS FROM OPTHAL_EYESPEC WHERE PID=? AND HID=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("PID", report.Pid);
            cmd.Parameters.AddWithValue("hid", report.Hid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (dt != null) { dt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillOpthalRR(OPTHAL_RRSPEC rr)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        string sql = "";
        try
        {
            sql = "SELECT RDV_VA,RDVP_SPH ,RDVP_CYL,RDVP_AXIS,RDVP_VA ,RDVC_SPH,RDVC_CYL,RDVC_AXIS ,RDVC_VA ,LDV_VA,LDVP_SPH,LDVP_CYL ,LDVP_AXIS,LDVP_VA ,LDVC_SPH ,LDVC_CYL,LDVC_AXIS,LDVC_VA ,RNV_VA ,RNV_PG ,RNV_V ,RNV_WC,RNV_CV ,LNV_VA ,LNV_PG,LNV_V,LNV_WC,LNV_CV FROM OPTHAL_RRSPEC WHERE PID=? AND HID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("PID", rr.Pid);
            cmd.Parameters.AddWithValue("HID", rr.Hid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (dt != null) { dt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable OpthalVisibility(H_MEDICALREPORT_UNIT1 report)
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            sql = "SELECT MDID,HID FROM PATIENTSCHEDULE WHERE APPID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("APPID", report.AppId);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (dt != null) { dt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillConsUnit(H_MEDICALREPORT_Unit3 report3)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            string sql = "SELECT a.*,b.BODYSUBPART BODYSUBPARTNAME FROM(SELECT a.*,b.BODYPART BODYPARTNAME FROM(SELECT a.*,DIAG_OBJECTIVE FROM(SELECT a.REPORTID,a.SPECIALITY,c.SPECIALITYNAME,a.SEGMENTS SEGMENTSID,b.SEGMENTS,DECODE(a.OBJ_DIAGNOSIS,'0','',a.OBJ_DIAGNOSIS)OBJ_DIAGNOSIS,DECODE(a.BODYPART,'0','',a.BODYPART) BODYPART,DECODE(a.BODYSUBPART,'0','',a.BODYSUBPART) BODYSUBPART,RESULT,f.USERNAME as ENTRYBY ,a.ENTRYDT,TO_CHAR(a.ENTRYDT,'dd/MM/yyyy HH:MI:SS AM') ENTRYDT1 FROM H_MEDICALREPORT_UNIT3 a,H_SPECIALITYSEGMENTS b,MEDICALSPECIALITY c,LOGINDETAILS f WHERE f.USERID=a.ENTRYBY and a.SEGMENTS=b.SEGMENTID AND a.SPECIALITY=c.SPECIALITYID and a.pid=? and a.hid=? ) a LEFT OUTER JOIN H_MEDICALDIAG_OBJ b ON(a.OBJ_DIAGNOSIS=b.DIAGID ))a LEFT OUTER JOIN H_MEDICAL_BODYPART b ON(a.BODYPART=b.BODYPARTID )) a LEFT OUTER JOIN H_MEDICAL_BODYSUBPART b ON(a.BODYSUBPART=b.BODYSUBPARTID ) ORDER BY a.ENTRYDT DESC";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPID", report3.Pid);
            cmd.Parameters.AddWithValue("@vHID", report3.Hid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (dt != null) { dt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillRemarks(H_LABREPORT_UNIT1 report)
    {
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        try
        {
            sql = "select * from H_MEDICALREPORT_REMARKS where pid=? and hid=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPID", report.Pid);
            cmd.Parameters.AddWithValue("@vHID", report.Hid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (dt != null) { dt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillRUnit(H_LABREPORT_UNIT1 refr)
    {
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        try
        {
            sql = "SELECT a.TESTID,a.LABTEST labtestid,b.LABTEST LABTESTNAME,a.BODYPART,c.BODYPART BODYPARTNAME,RESULT,NORMALRANGE,f.USERNAME as ENTRYBY ,TO_CHAR(a.ENTRYDT,'dd/MM/yyyy HH:MI:SS AM') ENTRYDT FROM H_LABREPORT_UNIT2 a,H_SPECIALITY_LABTEST b, H_MEDICAL_BODYPART c,MEDICALSPECIALITY d,LOGINDETAILS f WHERE a.LABTEST=b.TESTID AND a.ENTRYBY=f.USERID and a.BODYPART=c.BODYPARTID AND a.SPECIALITY=d.SPECIALITYID and a.pid=? and a.hid=? order by a.ENTRYDT DESC";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPID", refr.Pid);
            cmd.Parameters.AddWithValue("@vHID", refr.Hid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (dt != null) { dt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillAR2Unit(H_LABREPORT_UNIT1 report2)
    {
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        try
        {
            sql = "SELECT a.*,b.SUBTESTID,b.SUBCATEGORY SUBCATEGORYNAME,coalesce(b.NORMALRANGE,a.NORMALRANGE) NORMALRANGE FROM(SELECT a.TESTID,a.LABTEST labtestid,b.LABTEST LABTESTNAME,a.BODYPART,c.BODYPART BODYPARTNAME,RESULT,NORMALRANGE,DECODE(a.SUBCATEGORY,'0','',a.SUBCATEGORY) SUBCATEGORYID,f.USERNAME AS ENTRYBY,TO_CHAR(a.ENTRYDT,'dd/MM/yyyy HH:MI:SS AM') ENTRYDT1,a.ENTRYDT FROM H_LABREPORT_UNIT1 a,H_SPECIALITY_LABTEST b, H_MEDICAL_BODYPART c,MEDICALSPECIALITY d,LOGINDETAILS f WHERE a.ENTRYBY=f.USERID and a.LABTEST=b.TESTID AND a.BODYPART=c.BODYPARTID AND a.SPECIALITY=d.SPECIALITYID and a.pid=? and a.hid=?)a LEFT OUTER JOIN H_SPECIALITY_LABSUBCATEGORY b ON(a.SUBCATEGORYID=b.SUBTESTID) ORDER BY a.ENTRYDT DESC";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPID", report2.Pid);
            cmd.Parameters.AddWithValue("@vHID", report2.Hid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (dt != null) { dt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void InsertOpthal(OpthalEyeSpec opthal)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (opthal.BtnType.Equals("Save"))
            {
                sql = "INSERT INTO OPTHAL_EYESPEC(R_DV_SPH,R_DV_CYL,R_DV_AXIS,R_NV_SPH,R_NV_CYL,R_NV_AXIS,L_DV_SPH,L_DV_CYL,L_DV_AXIS,L_NV_SPH,L_NV_CYL,L_NV_AXIS,UPDATEDBY,UPDATEDTIME,APPID,PID,HID) VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
            }
            else
            {
                sql = "UPDATE OPTHAL_EYESPEC SET R_DV_SPH=?,R_DV_CYL=?,R_DV_AXIS=?,R_NV_SPH=?,R_NV_CYL=?,R_NV_AXIS=?,L_DV_SPH=?,L_DV_CYL=?,L_DV_AXIS=?,L_NV_SPH=?,L_NV_CYL=?,L_NV_AXIS=?,UPDATEDBY=?,UPDATEDTIME=?,APPID=? WHERE PID=? AND HID=?";
            }
            cmd = new OleDbCommand(sql, conn);

            cmd.Parameters.AddWithValue("R_DV_SPH", opthal.R_DV_SPH);
            cmd.Parameters.AddWithValue("R_DV_CYL", opthal.R_DV_CYL);
            cmd.Parameters.AddWithValue("R_DV_AXIS", opthal.R_DV_AXIS);
            cmd.Parameters.AddWithValue("R_NV_SPH", opthal.R_NV_SPH);
            cmd.Parameters.AddWithValue("R_NV_CYL", opthal.R_NV_CYL);
            cmd.Parameters.AddWithValue("R_NV_AXIS", opthal.R_NV_AXIS);
            cmd.Parameters.AddWithValue("L_DV_SPH", opthal.L_DV_SPH);
            cmd.Parameters.AddWithValue("L_DV_CYL", opthal.L_DV_CYL);
            cmd.Parameters.AddWithValue("L_DV_AXIS", opthal.L_DV_AXIS);
            cmd.Parameters.AddWithValue("L_NV_SPH", opthal.L_NV_SPH);
            cmd.Parameters.AddWithValue("L_NV_CYL", opthal.L_NV_CYL);
            cmd.Parameters.AddWithValue("L_NV_AXIS", opthal.L_NV_AXIS);
            cmd.Parameters.AddWithValue("UPDATEDBY", opthal.Userid);
            cmd.Parameters.AddWithValue("UPDATEDTIME", DateTime.Now);
            cmd.Parameters.AddWithValue("appid", opthal.AppId);
            cmd.Parameters.AddWithValue("pid", opthal.Pid);
            cmd.Parameters.AddWithValue("hid", opthal.Hid);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public void InsertOpthalRR(OPTHAL_RRSPEC rr)
    {
        OleDbCommand cmd = new OleDbCommand();
        string sql = "";
        try
        {
            if (rr.BtnType.Equals("Save"))
            {
                sql = "INSERT INTO OPTHAL_RRSPEC (RDV_VA,RDVP_SPH,RDVP_CYL,RDVP_AXIS,RDVP_VA,RDVC_SPH,RDVC_CYL,RDVC_AXIS,RDVC_VA,LDV_VA,LDVP_SPH,LDVP_CYL,LDVP_AXIS,LDVP_VA,LDVC_SPH,LDVC_CYL,LDVC_AXIS,LDVC_VA,RNV_VA,RNV_PG,RNV_V,RNV_WC,RNV_CV,LNV_VA,LNV_PG,LNV_V,LNV_WC,LNV_CV,UPDATEDBY,UPDATEDTIME,APPID,PID,HID) VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
            }
            else
            {
                sql = "UPDATE OPTHAL_RRSPEC SET RDV_VA=?,RDVP_SPH=?,RDVP_CYL=?,RDVP_AXIS=?,RDVP_VA=?,RDVC_SPH=?,RDVC_CYL=?,RDVC_AXIS=?,RDVC_VA=?,LDV_VA=?,LDVP_SPH=?,LDVP_CYL=?,LDVP_AXIS=?,LDVP_VA=?,LDVC_SPH=?,LDVC_CYL=?,LDVC_AXIS=?,LDVC_VA=?,RNV_VA=?,RNV_PG=?,RNV_V=?,RNV_WC=?,RNV_CV=?,LNV_VA=?,LNV_PG=?,LNV_V=?,LNV_WC=?,LNV_CV=?,UPDATEDBY=?,UPDATEDTIME=?,APPID=? WHERE PID=? AND HID=?";
            }
            cmd = new OleDbCommand(sql, conn);

            cmd.Parameters.AddWithValue("RDV_VA", rr.RDV_VA);
            cmd.Parameters.AddWithValue("RDVP_SPH", rr.RDVP_SPH);
            cmd.Parameters.AddWithValue("RDVP_CYL", rr.RDVP_CYL);
            cmd.Parameters.AddWithValue("RDVP_AXIS", rr.RDVP_AXIS);
            cmd.Parameters.AddWithValue("RDVP_VA", rr.RDVP_VA);
            cmd.Parameters.AddWithValue("RDVC_SPH", rr.RDVC_SPH);
            cmd.Parameters.AddWithValue("RDVC_CYL", rr.RDVC_CYL);
            cmd.Parameters.AddWithValue("RDVC_AXIS", rr.RDVC_AXIS);
            cmd.Parameters.AddWithValue("RDVC_VA", rr.RDVC_VA);
            cmd.Parameters.AddWithValue("LDV_VA", rr.LDV_VA);
            cmd.Parameters.AddWithValue("LDVP_SPH", rr.LDVP_SPH);
            cmd.Parameters.AddWithValue("LDVP_CYL", rr.LDVP_CYL);
            cmd.Parameters.AddWithValue("LDVP_AXIS", rr.LDVP_AXIS);
            cmd.Parameters.AddWithValue("LDVP_VA", rr.LDVP_VA);
            cmd.Parameters.AddWithValue("LDVC_SPH", rr.LDVC_SPH);
            cmd.Parameters.AddWithValue("LDVC_CYL", rr.LDVC_CYL);
            cmd.Parameters.AddWithValue("LDVC_AXIS", rr.LDVC_AXIS);
            cmd.Parameters.AddWithValue("LDVC_VA", rr.LDVC_VA);
            cmd.Parameters.AddWithValue("RNV_VA", rr.RNV_VA);
            cmd.Parameters.AddWithValue("RNV_PG", rr.RNV_PG);
            cmd.Parameters.AddWithValue("RNV_V", rr.RNV_V);
            cmd.Parameters.AddWithValue("RNV_WC", rr.RNV_WC);
            cmd.Parameters.AddWithValue("RNV_CV", rr.RNV_CV);
            cmd.Parameters.AddWithValue("LNV_VA", rr.LNV_VA);
            cmd.Parameters.AddWithValue("LNV_PG", rr.LNV_PG);
            cmd.Parameters.AddWithValue("LNV_V", rr.LNV_V);
            cmd.Parameters.AddWithValue("LNV_WC", rr.LNV_WC);
            cmd.Parameters.AddWithValue("LNV_CV", rr.LNV_CV);
            cmd.Parameters.AddWithValue("UPDATEDBY", rr.Userid);
            cmd.Parameters.AddWithValue("UPDATEDTIME", DateTime.Now);
            cmd.Parameters.AddWithValue("APPID", rr.AppId);
            cmd.Parameters.AddWithValue("PID", rr.Pid);
            cmd.Parameters.AddWithValue("HID", rr.Hid);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public void InsertAR1(H_MEDICALREPORT_UNIT1 report)
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        try
        {
            if (report.MDID.Equals("Save"))
            {
                sql = " INSERT INTO H_MEDICALREPORT_UNIT1(SPECIALITY,DIAG_SUBJECTIVE,BODYPART,DURATION,ENTITYCODE,ENTRYBY,ENTRYDT,APPID,PID,HID,REPORTID) VALUES(?,?,?,?,?,?,SYSDATE,?,?,?,SEQ_SCHDULE_APPOINTMENT.NEXTVAL)";
            }
            else
            {
                sql = " UPDATE H_MEDICALREPORT_UNIT1 SET SPECIALITY=?,DIAG_SUBJECTIVE=?,BODYPART=?,DURATION=?,ENTRYDT=SYSDATE where REPORTID=? ";
            }
            cmd = new OleDbCommand(sql, conn);

            cmd.Parameters.AddWithValue("@vSPECIALITY", report.Speciality);
            cmd.Parameters.AddWithValue("@vDIAG_SUBJECTIVE", report.Diag_Subjective);
            cmd.Parameters.AddWithValue("@vBODYPART", report.BodyPart);
            cmd.Parameters.AddWithValue("@vDURATION", report.Duration);

            if (report.MDID.Equals("Save"))
            {
                cmd.Parameters.AddWithValue("@vENTITYCODE", report.EntityCode);
                cmd.Parameters.AddWithValue("@vENTRYBY", report.Userid);
                cmd.Parameters.AddWithValue("@vAPPID", report.AppId);
                cmd.Parameters.AddWithValue("@vPID", report.Pid);
                cmd.Parameters.AddWithValue("@vHID", report.Hid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vREPORTID", report.ReportId);
            }
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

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

    public void InsertAR2(H_LABREPORT_UNIT1 report2)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        string sql = "";
        string sql1 = "";
        try
        {
            if (report2.BtnType.Equals("Save"))
            {

                sql = " INSERT INTO H_LABREPORT_UNIT1(LABTEST,BODYPART,SUBCATEGORY,RESULT,ENTITYCODE,ENTRYBY,ENTRYDT,APPID,PID,HID,TESTID,SPECIALITY) VALUES(?,?,?,?,?,?,SYSDATE,?,?,?,SEQ_SCHDULE_APPOINTMENT.NEXTVAL,?)";
            }
            else
            {
                sql = " UPDATE H_LABREPORT_UNIT1 SET LABTEST=?,BODYPART=?,SUBCATEGORY=?,RESULT=?,ENTRYDT=SYSDATE where TESTID=? ";
            }
            cmd = new OleDbCommand(sql, conn);

            cmd.Parameters.AddWithValue("@vLABTEST", report2.LabTest);
            cmd.Parameters.AddWithValue("@vBODYPART", report2.BodyPart);
            cmd.Parameters.AddWithValue("@vSUBCATEGORY", report2.SubCategory);
            cmd.Parameters.AddWithValue("@vRESULT", report2.Result);

            if (report2.BtnType.Equals("Save"))
            {
                cmd.Parameters.AddWithValue("@vENTITYCODE", report2.EntityCode);
                cmd.Parameters.AddWithValue("@vENTRYBY", report2.Userid);
                cmd.Parameters.AddWithValue("@vAPPID", report2.AppId);
                cmd.Parameters.AddWithValue("@vPID", report2.Pid);
                cmd.Parameters.AddWithValue("@vHID", report2.Hid);
                cmd.Parameters.AddWithValue("@vSPECIALITY", report2.Speciality);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vTESTID", report2.TestId);
            }

            sql1 = "MERGE INTO H_MEDICALREPORT_REMARKS a USING (SELECT pid,HISTORYID FROM PATIENTADMISSION WHERE pid=? AND HISTORYID=? ) b ON(a.PID=b.PID AND a.HID=b.HISTORYID) " +
                    "WHEN MATCHED THEN UPDATE  SET REMARKS1=?,ENTITYCODE=?,ENTRYBY=?,ENTRYDT=SYSDATE WHERE pid=? AND HID=? " +
                    "WHEN NOT MATCHED THEN INSERT (REMARKS1,ENTITYCODE,ENTRYBY,ENTRYDT,PID,HID)  VALUES (?,?,?,SYSDATE,?,?)";
            cmd1 = new OleDbCommand(sql1, conn);
            cmd1.Parameters.AddWithValue("@vPID", report2.Pid);
            cmd1.Parameters.AddWithValue("@vHID", report2.Hid);
            cmd1.Parameters.AddWithValue("@vREMARKS1", report2.Remarks1);
            cmd1.Parameters.AddWithValue("@vENTITYCODE", report2.EntityCode);
            cmd1.Parameters.AddWithValue("@vENTRYBY", report2.Userid);
            cmd1.Parameters.AddWithValue("@vPID", report2.Pid);
            cmd1.Parameters.AddWithValue("@vHID", report2.Hid);

            cmd1.Parameters.AddWithValue("@vREMARKS1", report2.Remarks1);
            cmd1.Parameters.AddWithValue("@vENTITYCODE", report2.EntityCode);
            cmd1.Parameters.AddWithValue("@vENTRYBY", report2.Userid);
            cmd1.Parameters.AddWithValue("@vPID", report2.Pid);
            cmd1.Parameters.AddWithValue("@vHID", report2.Hid);

            conn.Open();
            cmd.ExecuteNonQuery();

            cmd1.ExecuteNonQuery();
            conn.Close();
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
            if (cmd1 != null) { cmd1.Dispose(); }
        }
    }

    public void InsertC(H_MEDICALREPORT_Unit3 report3)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        string sql = "";
        string sql1 = "";
        try
        {
            if (report3.BtnType.Equals("Save"))
            {
                sql = " INSERT INTO H_MEDICALREPORT_UNIT3(SPECIALITY,SEGMENTS,OBJ_DIAGNOSIS,BODYPART,BODYSUBPART,RESULT,ENTITYCODE,ENTRYBY,ENTRYDT,APPID,PID,HID,REPORTID) VALUES(?,?,?,?,?,?,?,?,SYSDATE,?,?,?,SEQ_SCHDULE_APPOINTMENT.NEXTVAL)";
            }
            else
            {
                sql = " UPDATE H_MEDICALREPORT_UNIT3 SET SPECIALITY=?,SEGMENTS=?,OBJ_DIAGNOSIS=?,BODYPART=?,BODYSUBPART=?,RESULT=?,ENTRYDT=SYSDATE where REPORTID=? ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vSPECIALITY", report3.Speciality);
            cmd.Parameters.AddWithValue("@vSEGMENTS", report3.Segments);
            cmd.Parameters.AddWithValue("@vOBJ_DIAGNOSIS", report3.OBJ_DIAGNOSIS);
            cmd.Parameters.AddWithValue("@vBODYPART", report3.BodyPart);
            cmd.Parameters.AddWithValue("@vBODYSUBPART", report3.BODYSubPART);
            cmd.Parameters.AddWithValue("@vRESULT", report3.Result);

            if (report3.BtnType.Equals("Save"))
            {
                cmd.Parameters.AddWithValue("@vENTITYCODE", report3.EntityCode);
                cmd.Parameters.AddWithValue("@vENTRYBY", report3.Userid);
                cmd.Parameters.AddWithValue("@vAPPID", report3.AppId);
                cmd.Parameters.AddWithValue("@vPID", report3.Pid);
                cmd.Parameters.AddWithValue("@vHID", report3.Hid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vREPORTID", report3.ReportId);
            }
            sql1 = "MERGE INTO H_MEDICALREPORT_REMARKS a USING (SELECT pid,HISTORYID FROM PATIENTADMISSION WHERE pid=? AND HISTORYID=? ) b ON(a.PID=b.PID AND a.HID=b.HISTORYID) " +
                    "WHEN MATCHED THEN UPDATE  SET REMARKS3=?,ENTITYCODE=?,ENTRYBY=?,ENTRYDT=SYSDATE WHERE pid=? AND HID=? " +
                    "WHEN NOT MATCHED THEN INSERT (REMARKS3,ENTITYCODE,ENTRYBY,ENTRYDT,PID,HID)  VALUES (?,?,?,SYSDATE,?,?)";
            cmd1 = new OleDbCommand(sql1, conn);
            cmd1.Parameters.AddWithValue("@vPID", report3.Pid);
            cmd1.Parameters.AddWithValue("@vHID", report3.Hid);
            cmd1.Parameters.AddWithValue("@vREMARKS3", report3.Remarks3);
            cmd1.Parameters.AddWithValue("@vENTITYCODE", report3.EntityCode);
            cmd1.Parameters.AddWithValue("@vENTRYBY", report3.Userid);
            cmd1.Parameters.AddWithValue("@vPID", report3.Pid);
            cmd1.Parameters.AddWithValue("@vHID", report3.Hid);

            cmd1.Parameters.AddWithValue("@vREMARKS3", report3.Remarks3);
            cmd1.Parameters.AddWithValue("@vENTITYCODE", report3.EntityCode);
            cmd1.Parameters.AddWithValue("@vENTRYBY", report3.Userid);
            cmd1.Parameters.AddWithValue("@vPID", report3.Pid);
            cmd1.Parameters.AddWithValue("@vHID", report3.Hid);

            conn.Open();
            cmd.ExecuteNonQuery();

            cmd1.ExecuteNonQuery();
            conn.Close();
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
            if (cmd1 != null) { cmd1.Dispose(); }
        }
    }

    public void InsertRef(H_LABREPORT_UNIT1 refr)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        string sql = "";
        string sql1 = "";
        try
        {
            if (refr.BtnType.Equals("Save"))
            {
                sql = " INSERT INTO H_LABREPORT_UNIT2(LABTEST,BODYPART,RESULT,ENTITYCODE,ENTRYBY,ENTRYDT,APPID,PID,HID,TESTID,SPECIALITY) VALUES(?,?,?,?,?,SYSDATE,?,?,?,SEQ_SCHDULE_APPOINTMENT.NEXTVAL,?)";
            }
            else
            {
                sql = " UPDATE H_LABREPORT_UNIT2 SET LABTEST=?,BODYPART=?,RESULT=?,ENTRYDT=SYSDATE where TESTID=? ";
            }
            cmd = new OleDbCommand(sql, conn);

            cmd.Parameters.AddWithValue("@vLABTEST", refr.LabTest);
            cmd.Parameters.AddWithValue("@vBODYPART", refr.BodyPart);
            cmd.Parameters.AddWithValue("@vRESULT", refr.Result);

            if (refr.BtnType.Equals("Save"))
            {
                cmd.Parameters.AddWithValue("@vENTITYCODE", refr.EntityCode);
                cmd.Parameters.AddWithValue("@vENTRYBY", refr.Userid);
                cmd.Parameters.AddWithValue("@vAPPID", refr.AppId);
                cmd.Parameters.AddWithValue("@vPID", refr.Pid);
                cmd.Parameters.AddWithValue("@vHID", refr.Hid);
                cmd.Parameters.AddWithValue("@vSPECIALITY", refr.Speciality);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vTESTID", refr.TestId);
            }
            sql1 = "MERGE INTO H_MEDICALREPORT_REMARKS a USING (SELECT pid,HISTORYID FROM PATIENTADMISSION WHERE pid=? AND HISTORYID=? ) b ON(a.PID=b.PID AND a.HID=b.HISTORYID) " +
                    "WHEN MATCHED THEN UPDATE  SET REMARKS2=?,ENTITYCODE=?,ENTRYBY=?,ENTRYDT=SYSDATE WHERE pid=? AND HID=? " +
                    "WHEN NOT MATCHED THEN INSERT (REMARKS2,ENTITYCODE,ENTRYBY,ENTRYDT,PID,HID)  VALUES (?,?,?,SYSDATE,?,?)";
            cmd1 = new OleDbCommand(sql1, conn);
            cmd1.Parameters.AddWithValue("@vPID", refr.Pid);
            cmd1.Parameters.AddWithValue("@vHID", refr.Hid);
            cmd1.Parameters.AddWithValue("@vREMARKS2", refr.Remarks1);
            cmd1.Parameters.AddWithValue("@vENTITYCODE", refr.EntityCode);
            cmd1.Parameters.AddWithValue("@vENTRYBY", refr.Userid);
            cmd1.Parameters.AddWithValue("@vPID", refr.Pid);
            cmd1.Parameters.AddWithValue("@vHID", refr.Hid);

            cmd1.Parameters.AddWithValue("@vREMARKS2", refr.Remarks1);
            cmd1.Parameters.AddWithValue("@vENTITYCODE", refr.EntityCode);
            cmd1.Parameters.AddWithValue("@vENTRYBY", refr.Userid);
            cmd1.Parameters.AddWithValue("@vPID", refr.Pid);
            cmd1.Parameters.AddWithValue("@vHID", refr.Hid);
            conn.Open();
            cmd.ExecuteNonQuery();

            cmd1.ExecuteNonQuery();
            conn.Close();
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
            if (cmd1 != null) { cmd1.Dispose(); }
        }
    }

    public void DeleteAR1(H_MEDICALREPORT_UNIT1 report)
    {
        string sql = "";
        OleDbCommand cmd = null;
        sql = "DELETE FROM H_MEDICALREPORT_UNIT1 WHERE REPORTID=?";
        cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@reportid", report.ReportId);
        try
        {
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public void DeleteAR2(H_LABREPORT_UNIT1 report2)
    {
        string sql = "";
        OleDbCommand cmd = null;
        try
        {
            sql = "DELETE FROM H_LABREPORT_UNIT1  WHERE testid=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@testid", report2.TestId);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public void DeleteC(H_MEDICALREPORT_Unit3 report3)
    {
        string sql = "";
        OleDbCommand cmd = null;
        try
        {
            sql = "DELETE FROM H_MEDICALREPORT_UNIT3 WHERE REPORTID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@REPORTID", report3.ReportId);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public void DeleteRef(H_LABREPORT_UNIT1 refr)
    {
        string sql = "";
        OleDbCommand cmd = null;
        try
        {
            sql = "DELETE FROM H_LABREPORT_UNIT2  WHERE testid=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@testid", refr.TestId);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    #endregion

}