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
/// Summary description for ClaimsBrowserBO
/// </summary>
public class OP_ClaimsBrowserBO
{

    public OP_ClaimsBrowserBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    private string _REFNO = string.Empty;
    
    private string _FILE1= string.Empty;
    private string _FILE2= string.Empty;
    private string _FILE3= string.Empty;
    private string _FILE4= string.Empty;
    private string _FILE5= string.Empty;
    private string _FILE6= string.Empty;
    private string _FILE7= string.Empty;
    private string _FILE8= string.Empty;
    private string _FILE9= string.Empty;
    private string _FILE10= string.Empty;

    private string _REMARKS1 = string.Empty;
    private string _REMARKS2 = string.Empty;
    private string _REMARKS3 = string.Empty;
    private string _REMARKS4 = string.Empty;
    private string _REMARKS5 = string.Empty;
    private string _REMARKS6 = string.Empty;
    private string _REMARKS7 = string.Empty;
    private string _REMARKS8 = string.Empty;
    private string _REMARKS9 = string.Empty;
    private string _REMARKS10 = string.Empty;
    
    private string _PROCEDURECODE = string.Empty;
    private string _PROCEDUREDESC = string.Empty;


    public string PROCEDURECODE
    {
        get { return _PROCEDURECODE; }
        set { _PROCEDURECODE = value; }
    }
    public string PROCEDUREDESC
    {
        get { return _PROCEDUREDESC; }
        set { _PROCEDUREDESC = value; }
    }

    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string FILE1
    {
        get { return _FILE1; }
        set { _FILE1 = value; }
    }
    public string FILE2
    {
        get { return _FILE2; }
        set { _FILE2 = value; }
    }
    public string FILE3
    {
        get { return _FILE3; }
        set { _FILE3 = value; }
    }
    public string FILE4
    {
        get { return _FILE4; }
        set { _FILE4 = value; }
    }
    public string FILE5
    {
        get { return _FILE5; }
        set { _FILE5 = value; }
    }
    public string FILE6
    {
        get { return _FILE6; }
        set { _FILE6 = value; }
    }
    public string FILE7
    {
        get { return _FILE7; }
        set { _FILE7 = value; }
    }
    public string FILE8
    {
        get { return _FILE8; }
        set { _FILE8 = value; }
    }
    public string FILE9
    {
        get { return _FILE9; }
        set { _FILE9 = value; }
    }
    public string FILE10
    {
        get { return _FILE10; }
        set { _FILE10 = value; }
    }
    
    public string REMARKS1
    {
        get { return _REMARKS1; }
        set { _REMARKS1 = value; }
    }
    public string REMARKS2
    {
        get { return _REMARKS2; }
        set { _REMARKS2 = value; }
    }
    public string REMARKS3
    {
        get { return _REMARKS3; }
        set { _REMARKS3 = value; }
    }
    public string REMARKS4
    {
        get { return _REMARKS4; }
        set { _REMARKS4 = value; }
    }
    public string REMARKS5
    {
        get { return _REMARKS5; }
        set { _REMARKS5 = value; }
    }
    public string REMARKS6
    {
        get { return _REMARKS6; }
        set { _REMARKS6 = value; }
    }
    public string REMARKS7
    {
        get { return _REMARKS7; }
        set { _REMARKS7 = value; }
    }
    public string REMARKS8
    {
        get { return _REMARKS8; }
        set { _REMARKS8 = value; }
    }
    public string REMARKS9
    {
        get { return _REMARKS9; }
        set { _REMARKS9 = value; }
    }
    public string REMARKS10
    {
        get { return _REMARKS10; }
        set { _REMARKS10 = value; }
    }
    
}
