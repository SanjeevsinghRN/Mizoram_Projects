using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;

/// <summary>
/// Summary description for OPTHAL_RRSPEC
/// </summary>
public class OPTHAL_RRSPEC
{
    #region CONSTRUCTOR
    public OPTHAL_RRSPEC()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE METHODS

    string vPID = string.Empty;
    string vHID = string.Empty;
    string vAPPID = string.Empty;
    string vRDV_VA = string.Empty;
    string vRDVP_SPH = string.Empty;
    string vRDVP_CYL = string.Empty;
    string vRDVP_AXIS = string.Empty;
    string vRDVP_VA = string.Empty;
    string vRDVC_SPH = string.Empty;
    string vRDVC_CYL = string.Empty;
    string vRDVC_AXIS = string.Empty;
    string vRDVC_VA = string.Empty;
    string vLDV_VA = string.Empty;
    string vLDVP_SPH = string.Empty;
    string vLDVP_CYL = string.Empty;
    string vLDVP_AXIS = string.Empty;
    string vLDVP_VA = string.Empty;
    string vLDVC_SPH = string.Empty;
    string vLDVC_CYL = string.Empty;
    string vLDVC_AXIS = string.Empty;
    string vLDVC_VA = string.Empty;
    string vRNV_VA = string.Empty;
    string vRNV_PG = string.Empty;
    string vRNV_V = string.Empty;
    string vRNV_WC = string.Empty;
    string vRNV_CV = string.Empty;
    string vLNV_VA = string.Empty;
    string vLNV_PG = string.Empty;
    string vLNV_V = string.Empty;
    string vLNV_WC = string.Empty;
    string vLNV_CV = string.Empty;
    string vBtnType = string.Empty;
    string vUserid = string.Empty;

    #endregion

    #region PROPERTIES

    public string Userid
    {
        get { return vUserid; }
        set { vUserid = value; }
    }
    public string Pid
    {
        get { return vPID; }
        set { vPID = value; }
    }
    public string Hid
    {
        get { return vHID; }
        set { vHID = value; }
    }
    public string AppId
    {
        get { return vAPPID; }
        set { vAPPID = value; }
    }
    public string RDV_VA
    {
        get { return vRDV_VA; }
        set { vRDV_VA = value; }
    }
    public string RDVP_SPH
    {
        get { return vRDVP_SPH; }
        set { vRDVP_SPH = value; }
    }
    public string RDVP_CYL
    {
        get { return vRDVP_CYL; }
        set { vRDVP_CYL = value; }
    }
    public string RDVP_AXIS
    {
        get { return vRDVP_AXIS; }
        set { vRDVP_AXIS = value; }
    }
    public string RDVP_VA
    {
        get { return vRDVP_VA; }
        set { vRDVP_VA = value; }
    }
    public string RDVC_SPH
    {
        get { return vRDVC_SPH; }
        set { vRDVC_SPH = value; }
    }
    public string RDVC_CYL
    {
        get { return vRDVC_CYL; }
        set { vRDVC_CYL = value; }
    }
    public string RDVC_AXIS
    {
        get { return vRDVC_AXIS; }
        set { vRDVC_AXIS = value; }
    }
    public string RDVC_VA
    {
        get { return vRDVC_VA; }
        set { vRDVC_VA = value; }
    }
    public string LDV_VA
    {
        get { return vLDV_VA; }
        set { vLDV_VA = value; }
    }
    public string LDVP_SPH
    {
        get { return vLDVP_SPH; }
        set { vLDVP_SPH = value; }
    }
    public string LDVP_CYL
    {
        get { return vLDVP_CYL; }
        set { vLDVP_CYL = value; }
    }
    public string LDVP_AXIS
    {
        get { return vLDVP_AXIS; }
        set { vLDVP_AXIS = value; }
    }
    public string LDVP_VA
    {
        get { return vLDVP_VA; }
        set { vLDVP_VA = value; }
    }
    public string LDVC_SPH
    {
        get { return vLDVC_SPH; }
        set { vLDVC_SPH = value; }
    }
    public string LDVC_CYL
    {
        get { return vLDVC_CYL; }
        set { vLDVC_CYL = value; }
    }
    public string LDVC_AXIS
    {
        get { return vLDVC_AXIS; }
        set { vLDVC_AXIS = value; }
    }
    public string LDVC_VA
    {
        get { return vLDVC_VA; }
        set { vLDVC_VA = value; }
    }
    public string RNV_VA
    {
        get { return vRNV_VA; }
        set { vRNV_VA = value; }
    }
    public string RNV_PG
    {
        get { return vRNV_PG; }
        set { vRNV_PG = value; }
    }
    public string RNV_V
    {
        get { return vRNV_V; }
        set { vRNV_V = value; }
    }
    public string RNV_WC
    {
        get { return vRNV_WC; }
        set { vRNV_WC = value; }
    }
    public string RNV_CV
    {
        get { return vRNV_CV; }
        set { vRNV_CV = value; }
    }
    public string LNV_VA
    {
        get { return vLNV_VA; }
        set { vLNV_VA = value; }
    }
    public string LNV_PG
    {
        get { return vLNV_PG; }
        set { vLNV_PG = value; }
    }
    public string LNV_V
    {
        get { return vLNV_V; }
        set { vLNV_V = value; }
    }
    public string LNV_WC
    {
        get { return vLNV_WC; }
        set { vLNV_WC = value; }
    }
    public string LNV_CV
    {
        get { return vLNV_CV; }
        set { vLNV_CV = value; }
    }
    public string BtnType
    {
        get { return vBtnType; }
        set { vBtnType = value; }
    }

    #endregion
}
