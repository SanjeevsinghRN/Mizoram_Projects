using System;

/// <summary>
/// Summary description for Aff_Zone
/// </summary>
public class Aff_ZoneBO
{
    #region CONSTRUCTOR
    public Aff_ZoneBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string vPayerCode = string.Empty;
    string vZoneName = string.Empty;
    bool vType;
    #endregion

    #region PROPERTIES
    public string PayerCode
    {
        get { return vPayerCode; }
        set { vPayerCode = value; }
    }
    public string ZoneName
    {
        get { return vZoneName; }
        set { vZoneName = value; }
    }
    public bool Type
    {
        get { return vType; }
        set { vType = value; }
    }
    #endregion
}
