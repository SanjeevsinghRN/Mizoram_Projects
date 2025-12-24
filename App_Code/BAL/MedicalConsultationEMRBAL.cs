using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


/// <summary>
/// Summary description for MedicalConsultationEMRBAL
/// </summary>
public class MedicalConsultationEMRBAL
{
    
    #region CONSTRUCTOR
    public MedicalConsultationEMRBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region Public Methods

    public DataTable FillARUnit(H_MEDICALREPORT_UNIT1 report)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = pDAL.FillARUnit(report);
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            pDAL = null;
        }
        return dt;
    }

    public void ChangeStatus(H_MEDICALREPORT_UNIT1 report)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        try
        {
            pDAL.ChangeStatus(report);
        }
        finally
        {
            pDAL = null;
        }
    }

    public DataTable FillOpthal(H_MEDICALREPORT_UNIT1 report)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = pDAL.FillOpthal(report);
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            pDAL = null;
        }
        return dt;
    }

    public DataTable FillOpthalRR(OPTHAL_RRSPEC rr)
    {
        DataTable dt = new DataTable();
        MedicalConsultationEMRDAL mDAL = new MedicalConsultationEMRDAL();
        try
        {
            dt = mDAL.FillOpthalRR(rr);
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            mDAL = null;
        }
        return dt;
    }

    public DataTable OpthalVisibility(H_MEDICALREPORT_UNIT1 report)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = pDAL.OpthalVisibility(report);
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            pDAL = null;
        }
        return dt;
    }

    public DataTable FillConsUnit(H_MEDICALREPORT_Unit3 report3)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = pDAL.FillConsUnit(report3);
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            pDAL = null;
        }
        return dt;
    }

    public DataTable FillRemarks(H_LABREPORT_UNIT1 report)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = pDAL.FillRemarks(report);
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            pDAL = null;
        }
        return dt;
    }

    public DataTable FillRUnit(H_LABREPORT_UNIT1 refr)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = pDAL.FillRUnit(refr);
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            pDAL = null;
        }
        return dt;
    }

    public DataTable FillAR2Unit(H_LABREPORT_UNIT1 report2)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = pDAL.FillAR2Unit(report2);
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            pDAL = null;
        }
        return dt;
    }

    public void InsertOpthal(OpthalEyeSpec opthal)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        try
        {
            pDAL.InsertOpthal(opthal);
        }
        finally
        {
            pDAL = null;
        }
    }

    public void InsertAR1(H_MEDICALREPORT_UNIT1 report)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        try
        {
            pDAL.InsertAR1(report);
        }
        finally
        {
            pDAL = null;
        }
    }

    public void InsertAR2(H_LABREPORT_UNIT1 report2)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        try
        {
            pDAL.InsertAR2(report2);
        }
        finally
        {
            pDAL = null;
        }
    }

    public void InsertC(H_MEDICALREPORT_Unit3 report3)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        try
        {
            pDAL.InsertC(report3);
        }
        finally
        {
            pDAL = null;
        }
    }

    public void InsertRef(H_LABREPORT_UNIT1 refr)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        try
        {
            pDAL.InsertRef(refr);
        }
        finally
        {
            pDAL = null;
        }
    }

    public void DeleteAR1(H_MEDICALREPORT_UNIT1 report)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        try
        {
            pDAL.DeleteAR1(report);
        }
        finally
        {
            pDAL = null;
        }
    }

    public void DeleteAR2(H_LABREPORT_UNIT1 report2)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        try
        {
            pDAL.DeleteAR2(report2);
        }
        finally
        {
            pDAL = null;
        }
    }

    public void DeleteC(H_MEDICALREPORT_Unit3 report3)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        try
        {
            pDAL.DeleteC(report3);
        }
        finally
        {
            pDAL = null;
        }
    }

    public void DeleteRef(H_LABREPORT_UNIT1 refr)
    {
        MedicalConsultationEMRDAL pDAL = new MedicalConsultationEMRDAL();
        try
        {
            pDAL.DeleteRef(refr);
        }
        finally
        {
            pDAL = null;
        }
    }

    public void InsertOpthalRR(OPTHAL_RRSPEC rr)
    {
        MedicalConsultationEMRDAL mDAL = new MedicalConsultationEMRDAL();
        try
        {
            mDAL.InsertOpthalRR(rr);
        }
        finally
        {
            mDAL = null;
        }
    }
    
    #endregion

}