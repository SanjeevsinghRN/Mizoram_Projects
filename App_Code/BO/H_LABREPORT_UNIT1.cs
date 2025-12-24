using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for H_LABREPORT_UNIT2
/// </summary>
public class H_LABREPORT_UNIT1
{
    #region CONSTRUCTOR

    public H_LABREPORT_UNIT1()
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
    int vTestId;
    string vUserid = string.Empty;
    string vEntityCode = string.Empty;
    string vSPECIALITY = string.Empty;
    string vBODYPART = string.Empty;
    string vLabTest = string.Empty;
    string vSubCategory = string.Empty;
    string vResult = string.Empty;
    string vRemarks1 = string.Empty;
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
    public int TestId
    {
        get { return vTestId; }
        set { vTestId = value; }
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
    public string LabTest
    {
        get { return vLabTest; }
        set { vLabTest = value; }
    }
    public string SubCategory
    {
        get { return vSubCategory; }
        set { vSubCategory = value; }
    }
    public string Result
    {
        get { return vResult; }
        set { vResult = value; }
    }
    public string Remarks1
    {
        get { return vRemarks1; }
        set { vRemarks1 = value; }
    }
    public string BtnType
    {
        get { return vBtnType; }
        set { vBtnType = value; }
    }

    #endregion
}
