using System;

public class MASTER_LABELTEXT
{
    public MASTER_LABELTEXT()
    {

    }

    string vENTITYCODE = string.Empty;
    string vFORMID = string.Empty;
    string vCONTROLID = string.Empty;
    string vCONTROLIDTEXT = string.Empty;
    string vENTRYBY = string.Empty;
    string vBtnType = string.Empty;

    #region PROPERTIES
    public string ENTITYCODE
    {
        get { return vENTITYCODE; }
        set { vENTITYCODE = value; }
    }
    public string FORMID
    {
        get { return vFORMID; }
        set { vFORMID = value; }
    }
    public string CONTROLID
    {
        get { return vCONTROLID; }
        set { vCONTROLID = value; }
    }
    public string CONTROLIDTEXT
    {
        get { return vCONTROLIDTEXT; }
        set { vCONTROLIDTEXT = value; }
    }
    public string ENTRYBY
    {
        get { return vENTRYBY; }
        set { vENTRYBY = value; }
    }
    public string BtnType
    {
        get { return vBtnType; }
        set { vBtnType = value; }
    }
    #endregion
}
