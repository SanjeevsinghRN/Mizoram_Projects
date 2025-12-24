using System;

/// <summary>
/// Summary description for HconImageBO
/// </summary>
public class HconImageBO
{
    #region CONSTRUCTOR
	public HconImageBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
#endregion

    #region PRIVATE VARIABLE
       string vLOGO = string.Empty;
      string vSTYLESHEET = string.Empty;
      string vINNERBAN = string.Empty;
      string vENTITYCODE = string.Empty;
      string vENTITYTYPE = string.Empty;
    #endregion

    #region Propertiers
    public string LOGO
    {
        get { return vLOGO; }
        set { vLOGO = value; }
    }
    public string STYLESHEET
    {
        get { return vSTYLESHEET; }
        set { vSTYLESHEET = value; }
    }
    public string INNERBAN
    {
        get { return vINNERBAN; }
        set { vINNERBAN = value; }
    }
    public string ENTITYCODE
    {
        get { return vENTITYCODE; }
        set { vENTITYCODE = value; }
    }
    public string ENTITYTYPE
    {
        get { return vENTITYTYPE; }
        set { vENTITYTYPE = value; }
    }
    #endregion
}
