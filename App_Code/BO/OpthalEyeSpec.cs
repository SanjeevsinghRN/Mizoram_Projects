using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;


/// <summary>
/// Summary description for OpthalEyeSpec
/// </summary>
public class OpthalEyeSpec
{
    #region CONSTRUTOR
    public OpthalEyeSpec()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    #endregion

    #region PRIVATE METHODS

    string vR_DV_SPH = string.Empty;
    string vR_DV_CYL = string.Empty;
    string vR_DV_AXIS = string.Empty;
    string vR_NV_SPH = string.Empty;
    string vR_NV_CYL = string.Empty;
    string vR_NV_AXIS = string.Empty;
    string vL_DV_SPH = string.Empty;
    string vL_DV_CYL = string.Empty;
    string vL_DV_AXIS = string.Empty;
    string vL_NV_SPH = string.Empty;
    string vL_NV_CYL = string.Empty;
    string vL_NV_AXIS = string.Empty;
    string vUserid = string.Empty;
    string vPid = string.Empty;
    string vAppId = string.Empty;
    string vHid = string.Empty;
    string vBtnType = string.Empty;
    string vMsg = string.Empty;

    #endregion

    #region PROPERTIES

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
    public string R_DV_SPH
    {
        get { return vR_DV_SPH; }
        set { vR_DV_SPH = value; }
    }
    public string R_DV_CYL
    {
        get { return vR_DV_CYL; }
        set { vR_DV_CYL = value; }
    }
    public string R_DV_AXIS
    {
        get { return vR_DV_AXIS; }
        set { vR_DV_AXIS = value; }
    }
    public string R_NV_SPH
    {
        get { return vR_NV_SPH; }
        set { vR_NV_SPH = value; }
    }
    public string R_NV_CYL
    {
        get { return vR_NV_CYL; }
        set { vR_NV_CYL = value; }
    }
    public string R_NV_AXIS
    {
        get { return vR_NV_AXIS; }
        set { vR_NV_AXIS = value; }
    }
    public string L_DV_SPH
    {
        get { return vL_DV_SPH; }
        set { vL_DV_SPH = value; }
    }
    public string L_DV_CYL
    {
        get { return vL_DV_CYL; }
        set { vL_DV_CYL = value; }
    }
    public string L_DV_AXIS
    {
        get { return vL_DV_AXIS; }
        set { vL_DV_AXIS = value; }
    }
    public string L_NV_SPH
    {
        get { return vL_NV_SPH; }
        set { vL_NV_SPH = value; }
    }
    public string L_NV_CYL
    {
        get { return vL_NV_CYL; }
        set { vL_NV_CYL = value; }
    }
    public string L_NV_AXIS
    {
        get { return vL_NV_AXIS; }
        set { vL_NV_AXIS = value; }
    }
    public string BtnType
    {
        get { return vBtnType; }
        set { vBtnType = value; }
    }
    public string Msg
    {
        get { return vMsg; }
        set { vMsg = value; }
    }

    #endregion
}
