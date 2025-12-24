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
/// Summary description for IdCardTemplateBO
/// </summary>
public class IdCardTemplateBO
{

    #region Constructor
    public IdCardTemplateBO()
    {
    }
    #endregion

    #region Private Varibales

    private string _strIdCardEndityCode = String.Empty;
    private string _strIdCardBOTempId = String.Empty;
    private string _strIdCardBOTempName = String.Empty;
    private double _dblIdCardBOTempWidth;
    private double _dblIdCardBOTempHeight;
    private string _strIdCardBOInsurance = String.Empty;
    private string _strIdCardBOPolicy = String.Empty;
    private string _strIdCardBOFrColor = String.Empty;
    private string _strIdCardBOFrContColor = String.Empty;
    private string _strIdCardBOBkColor = String.Empty;
    private string _strIdCardBOBkContColor = String.Empty;
    private string _strIdCardBOFrFont = String.Empty;
    private int _intIdCardBOFrFontSize;
    private string _strIdCardBOBkFont = String.Empty;
    private int _intIdCardBOBkFontSize;
    private string _strIdCardBOFrImage = String.Empty;
    private string _strIdCardBOBkImage = String.Empty;
    private string _strIdCardBOHdFont = String.Empty;
    private int _intIdCardBOHdFontSize;
    private string _strIdCardBOFtFont = String.Empty;
    private int _intIdCardBOFtFontSize;
    private string _strIdCardBOFrHeader1 = String.Empty;
    private string _strIdCardBOFrHeader2 = String.Empty;
    private string _strIdCardBOFrHeader3 = String.Empty;
    private string _strIdCardBOFrFooter1 = String.Empty;
    private string _strIdCardBOFrFooter2 = String.Empty;
    private string _strIdCardBOFrFooter3 = String.Empty;
    private int _intIdCardBOFrCellWidth1;
    private int _intIdCardBOFrCellWidth2;
    private string _strIdCardBOFrMerge1 = String.Empty;
    private string _strIdCardBOFrMerge2 = String.Empty;
    private int _intIdCardBOFrCellHeight1;
    private int _intIdCardBOFrCellHeight4;
    private string _strIdCardBOFrMerge3 = String.Empty;
    private string _strIdCardBOFrMerge4 = String.Empty;
    private string _strIdCardBOFrMerge5 = String.Empty;
    private string _strIdCardBOFrMerge6 = String.Empty;
    private string _strIdCardBOFrLogo1 = String.Empty;
    private int _intIdCardBOFrLogoLoc1;
    private double  _dblIdCardBOFrLogoHgt1;
    private string _strIdCardBOFrLogo2 = String.Empty;
    private int _intIdCardBOFrLogoLoc2;
    private double  _dblIdCardBOFrLogoHgt2;
    private string _strIdCardBOFrLogo3 = String.Empty;
    private int _intIdCardBOFrLogoLoc3;
    private double  _dblIdCardBOFrLogoHgt3;
    private int _intIdCardBOFrMembLoc;
    private double  _dblIdCardBOFrMembHgt;
    private int _intIdCardBOFrSignLoc;
    private double  _dblIdCardBOFrSignHgt;
    private string _strIdCardBOBkHeader1 = String.Empty;
    private string _strIdCardBOBkHeader2 = String.Empty;
    private string _strIdCardBOBkHeader3 = String.Empty;
    private string _strIdCardBOBkFooter1 = String.Empty;
    private string _strIdCardBOBkFooter2 = String.Empty;
    private string _strIdCardBOBkFooter3 = String.Empty;
    private int _intIdCardBOBkCellWidth1;
    private int _intIdCardBOBkCellWidth2;
    private int _intIdCardBOBkCellHeight1;
    private int _intIdCardBOBkCellHeight4;
    private string _strIdCardBOBkContent1 = String.Empty;
    private string _strIdCardBOBkContent2 = String.Empty;
    private string _strIdCardBOBkContent3 = String.Empty;
    private string _strIdCardBOBkContent4 = String.Empty;

    private string _strIdCardBOTpaName = String.Empty;
    private string _strIdCardBOHospName = String.Empty;
    private string _strIdCardBOMemberName = String.Empty;
    private string _strIdCardBOMemberDob = String.Empty;
    private string _strIdCardBOMemberId = String.Empty;
    private string _strIdCardBOMemberBg = String.Empty;
    private string _strIdCardBOInsuranceCo = String.Empty;
    private string _strIdCardBOFather = String.Empty;
    private string _strIdCardBOMemberAge = String.Empty;
    private string _strIdCardBOPolicyno = String.Empty;
    private string _strIdCardBOMemberAdds = String.Empty;
    private string _strIdCardBOMemberMob = String.Empty;
    private string _strIdCardBOMemberEmail = String.Empty;
    private string _strIdCardBOMemberContNo = String.Empty;

    private string _strIdCardBOEmployeeId = String.Empty;
    private string _strIdCardBOMainMembName = String.Empty;
    private string _strIdCardBOPolicyVal = String.Empty;
    private string _strIdCardBOMainMembReltn = String.Empty;
    private string _strIdCardBONpsNumber = String.Empty;
    private string _strIdCardBOEmpGrade = String.Empty;

    private string _strIdCardBOBkMerge1 = String.Empty;
    private string _strIdCardBOBkMerge2 = String.Empty;

    private string _strIdCardBOFtContWt = String.Empty;
    private string _strIdCardBOBkContWt = String.Empty;
    private string _strIdCardBOHeaderWt = String.Empty;
    private string _strIdCardBOFooterWt = String.Empty;

    private string _strIdCardBOInsuranceCode = String.Empty;
    private string _strIdCardBOEntityCode = String.Empty;

    private string _strIdCardBOStatus = String.Empty;

    #endregion

    #region Public Properties

    public string strIdCardEndityCode
    {
        get { return _strIdCardEndityCode; }
        set { _strIdCardEndityCode = value; }
    }

    public string strIdCardBOTempId
    {
        get { return _strIdCardBOTempId; }
        set { _strIdCardBOTempId = value; }
    }

    public string strIdCardBOTempName
    {
        get { return _strIdCardBOTempName; }
        set { _strIdCardBOTempName = value; }
    }

    public double dblIdCardBOTempWidth
    {
        get { return _dblIdCardBOTempWidth; }
        set { _dblIdCardBOTempWidth = value; }
    }

    public double dblIdCardBOTempHeight
    {
        get { return _dblIdCardBOTempHeight; }
        set { _dblIdCardBOTempHeight = value; }
    }

    public string strIdCardBOInsurance
    {
        get { return _strIdCardBOInsurance; }
        set { _strIdCardBOInsurance = value; }
    }

    public string strIdCardBOPolicy
    {
        get { return _strIdCardBOPolicy; }
        set { _strIdCardBOPolicy = value; }
    }

    public string strIdCardBOFrColor
    {
        get { return _strIdCardBOFrColor; }
        set { _strIdCardBOFrColor = value; }
    }

    public string strIdCardBOFrContColor
    {
        get { return _strIdCardBOFrContColor; }
        set { _strIdCardBOFrContColor = value; }
    }

    public string strIdCardBOBkColor
    {
        get { return _strIdCardBOBkColor; }
        set { _strIdCardBOBkColor = value; }
    }

    public string strIdCardBOBkContColor
    {
        get { return _strIdCardBOBkContColor; }
        set { _strIdCardBOBkContColor = value; }
    }

    public string strIdCardBOFrFont
    {
        get { return _strIdCardBOFrFont; }
        set { _strIdCardBOFrFont = value; }
    }

    public int intIdCardBOFrFontSize
    {
        get { return _intIdCardBOFrFontSize; }
        set { _intIdCardBOFrFontSize = value; }
    }

    public string strIdCardBOBkFont
    {
        get { return _strIdCardBOBkFont; }
        set { _strIdCardBOBkFont = value; }
    }

    public int intIdCardBOBkFontSize
    {
        get { return _intIdCardBOBkFontSize; }
        set { _intIdCardBOBkFontSize = value; }
    }

    public string strIdCardBOFrImage
    {
        get { return _strIdCardBOFrImage; }
        set { _strIdCardBOFrImage = value; }
    }

    public string strIdCardBOBkImage
    {
        get { return _strIdCardBOBkImage; }
        set { _strIdCardBOBkImage = value; }
    }

    public string strIdCardBOHdFont
    {
        get { return _strIdCardBOHdFont; }
        set { _strIdCardBOHdFont = value; }
    }

    public int intIdCardBOHdFontSize
    {
        get { return _intIdCardBOHdFontSize; }
        set { _intIdCardBOHdFontSize = value; }
    }

    public string strIdCardBOFtFont
    {
        get { return _strIdCardBOFtFont; }
        set { _strIdCardBOFtFont = value; }
    }

    public int intIdCardBOFtFontSize
    {
        get { return _intIdCardBOFtFontSize; }
        set { _intIdCardBOFtFontSize = value; }
    }

    public string strIdCardBOFrHeader1
    {
        get { return _strIdCardBOFrHeader1; }
        set { _strIdCardBOFrHeader1 = value; }
    }

    public string strIdCardBOFrHeader2
    {
        get { return _strIdCardBOFrHeader2; }
        set { _strIdCardBOFrHeader2 = value; }
    }

    public string strIdCardBOFrHeader3
    {
        get { return _strIdCardBOFrHeader3; }
        set { _strIdCardBOFrHeader3 = value; }
    }

    public string strIdCardBOFrFooter1
    {
        get { return _strIdCardBOFrFooter1; }
        set { _strIdCardBOFrFooter1 = value; }
    }

    public string strIdCardBOFrFooter2
    {
        get { return _strIdCardBOFrFooter2; }
        set { _strIdCardBOFrFooter2 = value; }
    }

    public string strIdCardBOFrFooter3
    {
        get { return _strIdCardBOFrFooter3; }
        set { _strIdCardBOFrFooter3 = value; }
    }

    public int intIdCardBOFrCellWidth1
    {
        get { return _intIdCardBOFrCellWidth1; }
        set { _intIdCardBOFrCellWidth1 = value; }
    }

    public int intIdCardBOFrCellWidth2
    {
        get { return _intIdCardBOFrCellWidth2; }
        set { _intIdCardBOFrCellWidth2 = value; }
    }

    public string strIdCardBOFrMerge1
    {
        get { return _strIdCardBOFrMerge1; }
        set { _strIdCardBOFrMerge1 = value; }
    }

    public string strIdCardBOFrMerge2
    {
        get { return _strIdCardBOFrMerge2; }
        set { _strIdCardBOFrMerge2 = value; }
    }

    public int intIdCardBOFrCellHeight1
    {
        get { return _intIdCardBOFrCellHeight1; }
        set { _intIdCardBOFrCellHeight1 = value; }
    }

    public int intIdCardBOFrCellHeight4
    {
        get { return _intIdCardBOFrCellHeight4; }
        set { _intIdCardBOFrCellHeight4 = value; }
    }

    public string strIdCardBOFrMerge3
    {
        get { return _strIdCardBOFrMerge3; }
        set { _strIdCardBOFrMerge3 = value; }
    }

    public string strIdCardBOFrMerge4
    {
        get { return _strIdCardBOFrMerge4; }
        set { _strIdCardBOFrMerge4 = value; }
    }

    public string strIdCardBOFrMerge5
    {
        get { return _strIdCardBOFrMerge5; }
        set { _strIdCardBOFrMerge5 = value; }
    }

    public string strIdCardBOFrMerge6
    {
        get { return _strIdCardBOFrMerge6; }
        set { _strIdCardBOFrMerge6 = value; }
    }

    public string strIdCardBOFrLogo1
    {
        get { return _strIdCardBOFrLogo1; }
        set { _strIdCardBOFrLogo1 = value; }
    }

    public int intIdCardBOFrLogoLoc1
    {
        get { return _intIdCardBOFrLogoLoc1; }
        set { _intIdCardBOFrLogoLoc1 = value; }
    }

    public double dblIdCardBOFrLogoHgt1
    {
        get { return _dblIdCardBOFrLogoHgt1; }
        set { _dblIdCardBOFrLogoHgt1 = value; }
    }

    public string strIdCardBOFrLogo2
    {
        get { return _strIdCardBOFrLogo2; }
        set { _strIdCardBOFrLogo2 = value; }
    }

    public int intIdCardBOFrLogoLoc2
    {
        get { return _intIdCardBOFrLogoLoc2; }
        set { _intIdCardBOFrLogoLoc2 = value; }
    }

    public double dblIdCardBOFrLogoHgt2
    {
        get { return _dblIdCardBOFrLogoHgt2; }
        set { _dblIdCardBOFrLogoHgt2 = value; }
    }

    public string strIdCardBOFrLogo3
    {
        get { return _strIdCardBOFrLogo3; }
        set { _strIdCardBOFrLogo3 = value; }
    }

    public int intIdCardBOFrLogoLoc3
    {
        get { return _intIdCardBOFrLogoLoc3; }
        set { _intIdCardBOFrLogoLoc3 = value; }
    }

    public double dblIdCardBOFrLogoHgt3
    {
        get { return _dblIdCardBOFrLogoHgt3; }
        set { _dblIdCardBOFrLogoHgt3 = value; }
    }

    public int intIdCardBOFrMembLoc
    {
        get { return _intIdCardBOFrMembLoc; }
        set { _intIdCardBOFrMembLoc = value; }
    }

    public double  dblIdCardBOFrMembHgt
    {
        get { return _dblIdCardBOFrMembHgt; }
        set { _dblIdCardBOFrMembHgt = value; }
    }

    public int intIdCardBOFrSignLoc
    {
        get { return _intIdCardBOFrSignLoc; }
        set { _intIdCardBOFrSignLoc = value; }
    }

    public double  dblIdCardBOFrSignHgt
    {
        get { return _dblIdCardBOFrSignHgt; }
        set { _dblIdCardBOFrSignHgt = value; }
    }

    public string strIdCardBOBkHeader1
    {
        get { return _strIdCardBOBkHeader1; }
        set { _strIdCardBOBkHeader1 = value; }
    }

    public string strIdCardBOBkHeader2
    {
        get { return _strIdCardBOBkHeader2; }
        set { _strIdCardBOBkHeader2 = value; }
    }

    public string strIdCardBOBkHeader3
    {
        get { return _strIdCardBOBkHeader3; }
        set { _strIdCardBOBkHeader3 = value; }
    }

    public string strIdCardBOBkFooter1
    {
        get { return _strIdCardBOBkFooter1; }
        set { _strIdCardBOBkFooter1 = value; }
    }

    public string strIdCardBOBkFooter2
    {
        get { return _strIdCardBOBkFooter2; }
        set { _strIdCardBOBkFooter2 = value; }
    }

    public string strIdCardBOBkFooter3
    {
        get { return _strIdCardBOBkFooter3; }
        set { _strIdCardBOBkFooter3 = value; }
    }

    public int intIdCardBOBkCellWidth1
    {
        get { return _intIdCardBOBkCellWidth1; }
        set { _intIdCardBOBkCellWidth1 = value; }
    }

    public int intIdCardBOBkCellWidth2
    {
        get { return _intIdCardBOBkCellWidth2; }
        set { _intIdCardBOBkCellWidth2 = value; }
    }

    public int intIdCardBOBkCellHeight1
    {
        get { return _intIdCardBOBkCellHeight1; }
        set { _intIdCardBOBkCellHeight1 = value; }
    }

    public int intIdCardBOBkCellHeight4
    {
        get { return _intIdCardBOBkCellHeight4; }
        set { _intIdCardBOBkCellHeight4 = value; }
    }

    public string strIdCardBOBkContent1
    {
        get { return _strIdCardBOBkContent1; }
        set { _strIdCardBOBkContent1 = value; }
    }

    public string strIdCardBOBkContent2
    {
        get { return _strIdCardBOBkContent2; }
        set { _strIdCardBOBkContent2 = value; }
    }

    public string strIdCardBOBkContent3
    {
        get { return _strIdCardBOBkContent3; }
        set { _strIdCardBOBkContent3 = value; }
    }

    public string strIdCardBOBkContent4
    {
        get { return _strIdCardBOBkContent4; }
        set { _strIdCardBOBkContent4 = value; }
    }

    public string strIdCardBOTpaName
    {
        get { return _strIdCardBOTpaName; }
        set { _strIdCardBOTpaName = value; }
    }

    public string strIdCardBOHospName
    {
        get { return _strIdCardBOHospName; }
        set { _strIdCardBOHospName = value; }
    }

    public string strIdCardBOMemberName
    {
        get { return _strIdCardBOMemberName; }
        set { _strIdCardBOMemberName = value; }
    }

    public string strIdCardBOMemberDob
    {
        get { return _strIdCardBOMemberDob; }
        set { _strIdCardBOMemberDob = value; }
    }

    public string strIdCardBOMemberId
    {
        get { return _strIdCardBOMemberId; }
        set { _strIdCardBOMemberId = value; }
    }

    public string strIdCardBOMemberBg
    {
        get { return _strIdCardBOMemberBg; }
        set { _strIdCardBOMemberBg = value; }
    }

    public string strIdCardBOInsuranceCo
    {
        get { return _strIdCardBOInsuranceCo; }
        set { _strIdCardBOInsuranceCo = value; }
    }

    public string strIdCardBOFather
    {
        get { return _strIdCardBOFather; }
        set { _strIdCardBOFather = value; }
    }

    public string strIdCardBOMemberAge
    {
        get { return _strIdCardBOMemberAge; }
        set { _strIdCardBOMemberAge = value; }
    }

    public string strIdCardBOPolicyno
    {
        get { return _strIdCardBOPolicyno; }
        set { _strIdCardBOPolicyno = value; }
    }

    public string strIdCardBOMemberAdds
    {
        get { return _strIdCardBOMemberAdds; }
        set { _strIdCardBOMemberAdds = value; }
    }

    public string strIdCardBOMemberMob
    {
        get { return _strIdCardBOMemberMob; }
        set { _strIdCardBOMemberMob = value; }
    }

    public string strIdCardBOMemberEmail
    {
        get { return _strIdCardBOMemberEmail; }
        set { _strIdCardBOMemberEmail = value; }
    }

    public string strIdCardBOMemberContNo
    {
        get { return _strIdCardBOMemberContNo; }
        set { _strIdCardBOMemberContNo = value; }
    }
    
    public string strIdCardBOInsuranceCode
    {
        get { return _strIdCardBOInsuranceCode; }
        set { _strIdCardBOInsuranceCode = value; }
    }

    public string strIdCardBOBkMerge1
    {
        get { return _strIdCardBOBkMerge1; }
        set { _strIdCardBOBkMerge1 = value; }
    }

    public string strIdCardBOBkMerge2
    {
        get { return _strIdCardBOBkMerge2; }
        set { _strIdCardBOBkMerge2 = value; }
    }

    public string strIdCardBOEntityCode
    {
        get { return _strIdCardBOEntityCode; }
        set { _strIdCardBOEntityCode = value; }
    }

    public string strIdCardBOStatus
    {
        get { return _strIdCardBOStatus; }
        set { _strIdCardBOStatus = value; }
    }

    public string strIdCardBOEmployeeId 
    {
        get { return _strIdCardBOEmployeeId; }
        set { _strIdCardBOEmployeeId = value; }
    }

    public string strIdCardBOMainMembName 
    {
        get { return _strIdCardBOMainMembName; }
        set { _strIdCardBOMainMembName = value; }
    }

    public string strIdCardBOPolicyVal 
    {
        get { return _strIdCardBOPolicyVal; }
        set { _strIdCardBOPolicyVal = value; }
    }

    public string strIdCardBOMainMembReltn 
    {
        get { return _strIdCardBOMainMembReltn; }
        set { _strIdCardBOMainMembReltn = value; }
    }

    public string strIdCardBONpsNumber 
    {
        get { return _strIdCardBONpsNumber; }
        set { _strIdCardBONpsNumber = value; }
    }

    public string strIdCardBOEmpGrade 
    {
        get { return _strIdCardBOEmpGrade; }
        set { _strIdCardBOEmpGrade = value; }
    }

    public string strIdCardBOFtContWt
    {
        get { return _strIdCardBOFtContWt; }
        set { _strIdCardBOFtContWt = value; }
    }

    public string strIdCardBOBkContWt
    {
        get { return _strIdCardBOBkContWt; }
        set { _strIdCardBOBkContWt = value; }
    }

    public string strIdCardBOHeaderWt
    {
        get { return _strIdCardBOHeaderWt; }
        set { _strIdCardBOHeaderWt = value; }
    }

    public string strIdCardBOFooterWt 
    {
        get { return _strIdCardBOFooterWt; }
        set { _strIdCardBOFooterWt = value; }
    }

    #endregion
}
