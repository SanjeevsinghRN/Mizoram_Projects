using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for PushIPNo
/// </summary>
public class PushIPNo
{
	public PushIPNo()
	{
        
		//
		// TODO: Add constructor logic here
		//
	}
    private string _adm_cas_code;
    private string _cmchis_ref_no;
    public string adm_cas_code
    {
        get { return _adm_cas_code; }
        set { _adm_cas_code = value; }
    }
    public string cmchis_ref_no
    {
        get { return _cmchis_ref_no; }
        set { _cmchis_ref_no = value; }
    }


}
public class Pushstatus
{
    public string ref_no { get; set; }
    public int history_id { get; set; }
    public string app_amt { get; set; }
    public string app_amt_in_words { get; set; }
    public string remarks { get; set; }
    public string validation_severity { get; set; }
    public string cancelletion_type { get; set; }
    public string validation_Remarks { get; set; }
    public string status { get; set; }
}

public class pushstatusoys
{
    public string adm_cas_code { get; set; }
    public string cmchis_ref_no { get; set; }
    public string cmchis_status { get; set; }
}
public class IPNODATA
{
    public string ref_no { get; set; }
    public List<Submission> submission { get; set; }
    public string comments { get; set; }
    public string upload_file { get; set; }
    public string submission_date { get; set; }
    public string doctor_name { get; set; }
    public string department { get; set; }
    public string institution_name { get; set; }
}
public class Submission
{
    public List<string> lab_result { get; set; }
    public List<string> radiology_result { get; set; }
    public List<string> investigation_result { get; set; }
    public string other_uploads { get; set; }
}