using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for H_MEDICALREPORT_UNIT1
/// </summary>
public class H_MEDICALREPORT_UNIT1
{
    #region CONSTRUCTOR

    public H_MEDICALREPORT_UNIT1()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #endregion

    #region PRIVATE METHODS

    string vPid = string.Empty;
    string vHid = string.Empty;
    string vAppId = string.Empty;
    string vReportId  = string.Empty;
    string vMDId = string.Empty;
    string vDIAG_SUBJECTIVE = string.Empty;
    string vSPECIALITY = string.Empty;
    string vBODYPART = string.Empty;
    string vDURATION = string.Empty;
    string vUserid = string.Empty;
    string vEntityCode = string.Empty;

    #endregion

    #region PROPERTIES

    public string EntityCode
    {
        get { return vEntityCode; }
        set { vEntityCode = value; }
    }
    public string Userid
    {
        get { return vUserid; }
        set { vUserid = value; }
    }
    public string Pid
    {
        get { return vPid; }
        set { vPid = value; }
    }
    public string Hid
    {
        get { return vHid; }
        set { vHid = value; }
    }
    public string AppId
    {
        get { return vAppId; }
        set { vAppId = value; }
    }
    public string ReportId
    {
        get { return vReportId; }
        set { vReportId = value; }
    }
    public string Speciality
    {
        get { return vSPECIALITY; }
        set { vSPECIALITY = value; }
    }
    public string Diag_Subjective
    {
        get { return vDIAG_SUBJECTIVE; }
        set { vDIAG_SUBJECTIVE = value; }
    }
    public string Duration
    {
        get { return vDURATION; }
        set { vDURATION = value; }
    }
    public string BodyPart
    {
        get { return vBODYPART; }
        set { vBODYPART = value; }
    }
    public string MDID
    {
        get { return vMDId; }
        set { vMDId = value; }
    }

    #endregion
}
