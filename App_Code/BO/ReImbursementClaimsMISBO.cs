/*'**************************************************************************************************
'   File Name			: ClaimsMISBO.cs
'   Author Name		    :   
'   Date of creation	: 19/03/2011
'   Summary				: Business Object For Claims (Re-Imbursement) MIS
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 
' **************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;


/// <summary>
/// Summary description for ReImbursementClaimsMISBO
/// </summary>
public class ReImbursementClaimsMISBO
{
    public ReImbursementClaimsMISBO()
	{
		
    }

    #region PRIVATE DATA MEMBERS

    string vCLAIMTYPE = string.Empty;
    string vedc_status = string.Empty;
    string vCLAIMSTATUS = string.Empty;
    string vHOSPCODE = string.Empty;
    string vTPAZONE = string.Empty;
    string vPR_TPACODE = string.Empty;
    string vpr_inscomp = string.Empty;
    string vVILLAGE = string.Empty;
    string vFAMILYTYPE = string.Empty;
    string vVISITTYPE = string.Empty;
    string vSP_CLAIMTYPE = string.Empty;
    string vFromDate = string.Empty;
    string vToDate = string.Empty;
    string vBtnType = string.Empty;
    string vFilterType = string.Empty;

    #endregion

    #region PROPERTIES

    public string CLAIMTYPE
    {
        get { return vCLAIMTYPE; }
        set { vCLAIMTYPE = value; }
    }
    public string edc_status
    {
        get { return vedc_status; }
        set { vedc_status = value; }
    }
    public string CLAIMSTATUS
    {
        get { return vCLAIMSTATUS; }
        set { vCLAIMSTATUS = value; }
    }
    public string HOSPCODE
    {
        get { return vHOSPCODE; }
        set { vHOSPCODE = value; }
    }
    public string TPAZONE
    {
        get { return vTPAZONE; }
        set { vTPAZONE = value; }
    }
    public string PR_TPACODE
    {
        get { return vPR_TPACODE; }
        set { vPR_TPACODE = value; }
    }
    public string pr_inscomp
    {
        get { return vpr_inscomp; }
        set { vpr_inscomp = value; }
    }
    public string VILLAGE
    {
        get { return vVILLAGE; }
        set { vVILLAGE = value; }
    }
    public string FAMILYTYPE
    {
        get { return vFAMILYTYPE; }
        set { vFAMILYTYPE = value; }
    }
    public string VISITTYPE
    {
        get { return vVISITTYPE; }
        set { vVISITTYPE = value; }
    }
    public string SP_CLAIMTYPE
    {
        get { return vSP_CLAIMTYPE; }
        set { vSP_CLAIMTYPE = value; }
    }
    public string FromDate
    {
        get { return vFromDate; }
        set { vFromDate = value; }
    }
    public string ToDate
    {
        get { return vToDate; }
        set { vToDate = value; }
    }
    public string BtnType
    {
        get { return vBtnType; }
        set { vBtnType = value; }
    }
    public string FilterType
    {
        get { return vFilterType; }
        set { vFilterType = value; }
    }
   
    #endregion
}
