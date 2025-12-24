using System;

public class OPPatientMedicalDetailBO
{
    #region CONSTRUCTOR
    public OPPatientMedicalDetailBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    String _REFNO = String.Empty; 
    String _ADAILMENT = String.Empty; 
    String _DURADALIMENT = String.Empty; 
    String _EARHISOFAILMENT = String.Empty;
    String _RELAVENTCLINFIND = String.Empty;
    String _ICD1 = String.Empty;
    String _ICD2 = String.Empty;
    String _ICD3 = String.Empty;
    String _ICD4 = String.Empty; 
    #endregion

    #region PROPERTY
    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string ADAILMENT
    {
        get { return _ADAILMENT; }
        set { _ADAILMENT = value; }
    }
    public string DURADALIMENT
    {
        get { return _DURADALIMENT; }
        set { _DURADALIMENT = value; }
    }
    public string EARHISOFAILMENT
    {
        get { return _EARHISOFAILMENT; }
        set { _EARHISOFAILMENT = value; }
    }
    public string RELAVENTCLINFIND
    {
        get { return _RELAVENTCLINFIND; }
        set { _RELAVENTCLINFIND = value; }
    }

    public string ICD1
    {
        get { return _ICD1; }
        set { _ICD1 = value; }
    }

    public string ICD2
    {
        get { return _ICD2; }
        set { _ICD2 = value; }
    }

    public string ICD3
    {
        get { return _ICD3; }
        set { _ICD3 = value; }
    }

    public string ICD4
    {
        get { return _ICD4; }
        set { _ICD4 = value; }
    }
    #endregion
}
