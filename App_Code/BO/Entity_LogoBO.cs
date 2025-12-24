using System;

/// <summary>
/// Summary description for Entity_LogoBO
/// </summary>
public class Entity_LogoBO
{
    #region CONSTRUCTOR
    public Entity_LogoBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _EntityCode = string.Empty;
    string _Logo = string.Empty;
    string _EntityType = string.Empty;
    string _StylesSheet = string.Empty;
    string _Innerban = string.Empty;
    #endregion

    #region PROPERTIES
    public string EntityCode
    {
        get { return _EntityCode; }
        set { _EntityCode = value; }
    }

    public string Logo
    {
        get { return _Logo; }
        set { _Logo = value; }
    }

    public string EntityType
    {
        get { return _EntityType; }
        set { _EntityType = value; }
    }

    public string StylesSheet
    {
        get { return _StylesSheet; }
        set { _StylesSheet = value; }
    }
    public string Innerban
    {
        get { return _Innerban; }
        set { _Innerban = value; }
    }

    #endregion
}
