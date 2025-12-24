using System;

public class OPHospitalDetailsBO
{
    #region CONSTRUCTOR
    public OPHospitalDetailsBO()
	{

    }
    #endregion

    #region PRIVATE VARIABLE
    String _REFNO = String.Empty; 
	String _PATIENTID = String.Empty; 
	String _TREATDOCTOR = String.Empty;
    String _TREATDOCTORREGNO = String.Empty; 
	String _TREATMENTCOST = String.Empty; 
	String _TCINWORDS = String.Empty; 
	String _REF_HOSPNAME = String.Empty; 
	String _DCNAME = String.Empty; 
	String _CLAIMSUBTIME = String.Empty; 
	String _HOSPCLAIMREQ = String.Empty; 
	String _HIST_TABLE_SIZE = String.Empty; 
	String _CLAIM_HIST_TABLE_SZ = String.Empty; 
	String _PACKAGE_PRO = String.Empty;
    String _PACKAGE_RATE = String.Empty;
    String _PROVIDER_REMARKS = String.Empty;
    String _HOSPREQUEST = String.Empty;
    String _ADATE = String.Empty;

    #endregion

    #region PROPERTY
    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string PATIENTID
    {
        get { return _PATIENTID; }
        set { _PATIENTID = value; }
    }
    public string TREATDOCTOR
    {
        get { return _TREATDOCTOR; }
        set { _TREATDOCTOR = value; }
    }
    public string TREATDOCTORREGNO
    {
        get { return _TREATDOCTORREGNO; }
        set { _TREATDOCTORREGNO = value; }
    }
    public string TREATMENTCOST
    {
        get { return _TREATMENTCOST; }
        set { _TREATMENTCOST = value; }
    }
    public string TCINWORDS
    {
        get { return _TCINWORDS; }
        set { _TCINWORDS = value; }
    }
    public string REF_HOSPNAME
    {
        get { return _REF_HOSPNAME; }
        set { _REF_HOSPNAME = value; }
    }
    public string DCNAME
    {
        get { return _DCNAME; }
        set { _DCNAME = value; }
    }
    public string CLAIMSUBTIME
    {
        get { return _CLAIMSUBTIME; }
        set { _CLAIMSUBTIME = value; }
    }
    public string HOSPCLAIMREQ
    {
        get { return _HOSPCLAIMREQ; }
        set { _HOSPCLAIMREQ = value; }
    }
    public string HIST_TABLE_SIZE
    {
        get { return _HIST_TABLE_SIZE; }
        set { _HIST_TABLE_SIZE = value; }
    }
    public string CLAIM_HIST_TABLE_SZ
    {
        get { return _CLAIM_HIST_TABLE_SZ; }
        set { _CLAIM_HIST_TABLE_SZ = value; }
    }
    public string PACKAGE_PRO
    {
        get { return _PACKAGE_PRO; }
        set { _PACKAGE_PRO = value; }
    }
    public string PACKAGE_RATE
    {
        get { return _PACKAGE_RATE; }
        set { _PACKAGE_RATE = value; }
    }
    public string PROVIDER_REMARKS
    {
        get { return _PROVIDER_REMARKS; }
        set { _PROVIDER_REMARKS = value; }
    }
    public string HOSPREQUEST
    {
        get { return _HOSPREQUEST; }
        set { _HOSPREQUEST = value; }
    }
    public string ADATE
    {
        get { return _ADATE; }
        set { _ADATE = value; }
    }
    #endregion
}
