using System;

/// <summary>
/// Summary description for PayerEFTFileBO
/// </summary>
public class PayerEFTFileBO
{
    #region CONSTRUCTOR
	public PayerEFTFileBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
        #endregion

    #region PRIVATE VARIABLE
    string _EFTFildId = string.Empty;
    string _PayerCode = string.Empty;
    string _EFTFile = string.Empty;
    string _EFTRefId = string.Empty;
    double _TotalCount =0;
    double _TotalAmt = 0;
    string _Status = string.Empty;
    string _CreationTime = string.Empty;
    string _CreatedBy = string.Empty;
    string _ConfirmBy = string.Empty;
    string _ConfirmTime = string.Empty;
    string _Confirmrem = string.Empty;
    string _CanclemBy = string.Empty;
    string _ECancleTime = string.Empty;
    string _Canclerem = string.Empty;
    string _PaymentType = string.Empty;
    string _Type = string.Empty;
    #endregion

    #region PROPERTIES
    public string PayerCode
    {
        get { return _PayerCode; }
        set { _PayerCode = value; }
    }
    public string EFTFildId
    {
        get { return _EFTFildId; }
        set { _EFTFildId = value; }
    }
    public string EFTFile
    {
        get { return _EFTFile; }
        set { _EFTFile = value; }
    }
    public string EFTRefId
    {
        get { return _EFTRefId; }
        set { _EFTRefId = value; }
    }
    public double TotalCount
    {
        get { return _TotalCount; }
        set { _TotalCount = value; }
    }
    public double TotalAmt
    {
        get { return _TotalAmt; }
        set { _TotalAmt = value; }
    }
    public string Status
    {
        get { return _Status; }
        set { _Status = value; }
    }
    public string CreationTime
    {
        get { return _CreationTime; }
        set { _CreationTime = value; }
    }
    public string CreatedBy
    {
        get { return _CreatedBy; }
        set { _CreatedBy = value; }
    }
    public string ConfirmTime
    {
        get { return _ConfirmTime; }
        set { _ConfirmTime = value; }
    }
    public string Confirmrem
    {
        get { return _Confirmrem; }
        set { _Confirmrem = value; }
    }
    public string CanclemBy
    {
        get { return _CanclemBy; }
        set { _CanclemBy = value; }
    }
    public string ECancleTime
    {
        get { return _ECancleTime; }
        set { _ECancleTime = value; }
    }
    public string Canclerem
    {
        get { return _Canclerem; }
        set { _Canclerem = value; }
    }
    public string PaymentType
    {
        get { return _PaymentType; }
        set { _PaymentType = value; }
    }
    public string ConfirmBy
    {
        get { return _ConfirmBy; }
        set { _ConfirmBy = value; }
    }
    public string Type
    {
        get { return _Type; }
        set { _Type = value; }
    }
    #endregion
}
