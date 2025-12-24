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
/// Summary description for MemberDetailsBo
/// </summary>
public class MemberDetailsBo
{
    public MemberDetailsBo()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    string vMEMBERNAME = string.Empty;
    string vAPPLICANTNAME_V = string.Empty;
    string vFATHER = string.Empty;
    string vMEMB_MOB = string.Empty;
    string vAGE = string.Empty;
    string vGENDER = string.Empty;
    string vPINCODE = string.Empty;
    string vADDRESS = string.Empty;
    string vADDRESS1_V = string.Empty;
    string vBOARDNAME = string.Empty;
    string vIDCARD_TYPE = string.Empty;
    string vIDCARD_NO = string.Empty;
    string vIDCARD_NO_Clean = string.Empty;
    string vMEMB_DISTRICT = string.Empty;
    string vMEMB_VILLAGE = string.Empty;
    int vNo_Dependat = 0;
    string vAADHARNO = string.Empty;
    string vEID = string.Empty;
    string vOTHERS = string.Empty;
    int vIS_SPECIAL = 0;
    int vIS_VALIDATED_AADHAR = 0;
    string vTALUK = string.Empty;
    string vDistrict_Code = string.Empty;
    string vTALUK_Code = string.Empty;
    string vVillage_Code = string.Empty;
    int vIS_CARD_EXIST = 0;
    string vBOARD_CODE = string.Empty;

    public string MEMBERNAME
    {
        get { return vMEMBERNAME; }
        set { vMEMBERNAME = value; }
    }
    public string APPLICANTNAME_V
    {
        get { return vAPPLICANTNAME_V; }
        set { vAPPLICANTNAME_V = value; }
    }
    public string FATHER
    {
        get { return vFATHER; }
        set { vFATHER = value; }
    }
    public string MEMB_MOB
    {
        get { return vMEMB_MOB; }
        set { vMEMB_MOB = value; }
    }
    public string AGE
    {
        get { return vAGE; }
        set { vAGE = value; }
    }
    public string GENDER
    {
        get { return vGENDER; }
        set { vGENDER = value; }
    }
    public string PINCODE
    {
        get { return vPINCODE; }
        set { vPINCODE = value; }
    }
    public string ADDRESS
    {
        get { return vADDRESS; }
        set { vADDRESS = value; }
    }
    public string ADDRESS1_V
    {
        get { return vADDRESS1_V; }
        set { vADDRESS1_V = value; }
    }
    public string BOARDNAME
    {
        get { return vBOARDNAME; }
        set { vBOARDNAME = value; }
    }
    public string IDCARD_TYPE
    {
        get { return vIDCARD_TYPE; }
        set { vIDCARD_TYPE = value; }
    }
    public string IDCARD_NO
    {
        get { return vIDCARD_NO; }
        set { vIDCARD_NO = value; }
    }
    public string IDCARD_NO_Clean
    {
        get { return vIDCARD_NO_Clean; }
        set { vIDCARD_NO_Clean = value; }
    }
    public string MEMB_DISTRICT
    {
        get { return vMEMB_DISTRICT; }
        set { vMEMB_DISTRICT = value; }
    }
    public string MEMB_VILLAGE
    {
        get { return vMEMB_VILLAGE; }
        set { vMEMB_VILLAGE = value; }
    }
    public int No_Dependat
    {
        get { return vNo_Dependat; }
        set { vNo_Dependat = value; }
    }
    public string AADHARNO
    {
        get { return vAADHARNO; }
        set { vAADHARNO = value; }
    }
    public string EID
    {
        get { return vEID; }
        set { vEID = value; }
    }
    public string OTHERS
    {
        get { return vOTHERS; }
        set { vOTHERS = value; }
    }
    public int IS_SPECIAL
    {
        get { return vIS_SPECIAL; }
        set { vIS_SPECIAL = value; }
    }
    public int IS_VALIDATED_AADHAR
    {
        get { return vIS_VALIDATED_AADHAR; }
        set { vIS_VALIDATED_AADHAR = value; }
    }
    public string TALUK
    {
        get { return vTALUK; }
        set { vTALUK = value; }
    }
    public string District_Code
    {
        get { return vDistrict_Code; }
        set { vDistrict_Code = value; }
    }
    public string TALUK_Code
    {
        get { return vTALUK_Code; }
        set { vTALUK_Code = value; }
    }
    public string Village_Code
    {
        get { return vVillage_Code; }
        set { vVillage_Code = value; }
    }
    public int IS_CARD_EXIST
    {
        get { return vIS_CARD_EXIST; }
        set { vIS_CARD_EXIST = value; }
    }

    public string BOARD_CODE
    {
        get { return vBOARD_CODE; }
        set { vBOARD_CODE = value; }
    }
}
