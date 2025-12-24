using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for H_MEDICALREPORT_Unit3
/// </summary>
public class H_MEDICALREPORT_Unit3
{
    #region CONSTRUCTOR

    public H_MEDICALREPORT_Unit3()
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
    int vReportId;
    string vUserid = string.Empty;
    string vEntityCode = string.Empty;
    string vSPECIALITY = string.Empty;
    string vBODYPART = string.Empty;
    string vBODYSubPART = string.Empty;
    string vSegments = string.Empty;
    string vOBJ_DIAGNOSIS = string.Empty;
    string vResult = string.Empty;
    string vRemarks3 = string.Empty;
    string vBtnType = string.Empty;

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
    public int ReportId
    {
        get { return vReportId; }
        set { vReportId = value; }
    }
    public string Speciality
    {
        get { return vSPECIALITY; }
        set { vSPECIALITY = value; }
    }
    public string BodyPart
    {
        get { return vBODYPART; }
        set { vBODYPART = value; }
    }
    public string BODYSubPART
    {
        get { return vBODYSubPART; }
        set { vBODYSubPART = value; }
    }
    public string Segments
    {
        get { return vSegments; }
        set { vSegments = value; }
    }
    public string OBJ_DIAGNOSIS
    {
        get { return vOBJ_DIAGNOSIS; }
        set { vOBJ_DIAGNOSIS = value; }
    }
    public string Result
    {
        get { return vResult; }
        set { vResult = value; }
    }
    public string Remarks3
    {
        get { return vRemarks3; }
        set { vRemarks3 = value; }
    }
    public string BtnType
    {
        get { return vBtnType; }
        set { vBtnType = value; }
    }
   
    #endregion
}
