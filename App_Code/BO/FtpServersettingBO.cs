using System;

/// <summary>
/// Summary description for FtpServersettingBO
/// </summary>
public class FtpServersettingBO
{
    #region CONSTRUCTOR
    public FtpServersettingBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string Entitycode = string.Empty;
    string Bankcode = string.Empty;
    string BankAccount = string.Empty;
    string ftpserver = string.Empty;
    string ftploginid = string.Empty;
    string ftppassword = string.Empty;
    string ftpfoldername = string.Empty;
    #endregion

    #region Propertiers
    public string _ENTITYCODE
    {
        get { return Entitycode; }
        set { Entitycode = value; }
    }
    public string _BANKCODE
    {
        get { return Bankcode; }
        set { Bankcode = value; }
    }
    public string _BANKACCOUNT
    {
        get { return BankAccount; }
        set { BankAccount = value; }
    }
    public string _FTPSERVER
    {
        get { return ftpserver; }
        set { ftpserver = value; }
    }
    public string _FTPLOGINID
    {
        get { return ftploginid; }
        set { ftploginid = value; }
    }
    public string _FTPPASSWORD
    {
        get { return ftppassword; }
        set { ftppassword = value; }
    }
    public string _FTPFOLDERNAME
    {
        get { return ftpfoldername; }
        set { ftpfoldername = value; }
    }
    #endregion
}
