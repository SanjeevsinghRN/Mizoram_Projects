/*'**************************************************************************************************
'   File Name			: ClaimsMISBAL.cs
'   Author Name		    :   
'   Date of creation	: 19/03/2011
'   Summary				: Business Acess Layer For Claims (Re-Imbursement) MIS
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
/// Summary description for ReImbursementClaimsMISBAL
/// </summary>
public class ReImbursementClaimsMISBAL
{
    #region PRIVATE FIELDS
    ReImbursementClaimsMISDAL DALObj = null;
    #endregion

    #region PUBLIC METHODS
    public ReImbursementClaimsMISBAL()
	{
        DALObj = new ReImbursementClaimsMISDAL();
	}

    public string GenerateMIS(ReImbursementClaimsMISBO claimsbo)
    {
        string msg = "";
        try
        {
            msg = DALObj.GenerateMIS(claimsbo);
        }
        catch(Exception ex)
        {
            msg = "";
        }
        finally
        {
            DALObj = null;
        }
        return msg;
    }

    public DataTable GenerateExpandedMIS(ReImbursementClaimsMISBO claimsbo)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = DALObj.GenerateExpandedMIS(claimsbo);
        }
        catch (Exception ex)
        {
            dt = null;
        }
        finally
        {
            DALObj = null;
        }
        return dt;
    }

    public DataTable GenerateSPClaims(ReImbursementClaimsMISBO claimsbo)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = DALObj.GenerateSPClaims(claimsbo);
        }
        catch (Exception ex)
        {
            dt = null;
        }
        finally
        {
            DALObj = null;
        }
        return dt;
    }

    public string Generate_PieChart(ReImbursementClaimsMISBO claimsbo)
    {
        string msg = "";
        try
        {
            msg = DALObj.Generate_PieChart(claimsbo);
        }
        catch (Exception ex)
        {
            msg = "";
        }
        finally
        {
            DALObj = null;
        }
        return msg;
    }

    public string Generate_BarChart(ReImbursementClaimsMISBO claimsbo)
    {
        string msg = "";
        try
        {
            msg = DALObj.Generate_BarChart(claimsbo);
        }
        catch (Exception ex)
        {
            msg = "";
        }
        finally
        {
            DALObj = null;
        }
        return msg;
    }

    public string Generate_TATChart(ReImbursementClaimsMISBO claimsbo)
    {
        string msg = "";
        try
        {
            msg = DALObj.Generate_TATChart(claimsbo);
        }
        catch (Exception ex)
        {
            msg = "";
        }
        finally
        {
            DALObj = null;
        }
        return msg;
    }
    #endregion

}
