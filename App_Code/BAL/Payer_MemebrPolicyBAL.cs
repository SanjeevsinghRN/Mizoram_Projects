/*'**************************************************************************************************
'   File Name			: Payer_MemebrPolicyBAL.cs
'   Author Name		    :   
'   Date of creation	: 09/04/2011
'   Summary				: Business Acess Layer For Updating Member Policy
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 *  09/04/2011          Bipin                   Created
' **************************************************************************************************/

using System;

/// <summary>
/// Summary description for Payer_MemebrPolicyBAL
/// </summary>
public class Payer_MemebrPolicyBAL
{
    #region PUBLIC METHODS
    public Payer_MemebrPolicyBAL()
	{
	}

    public void InsertUpdateMemberPolicy(Payer_MemebrPolicy_Info objBO)
    {
        Payer_MemebrPolicyDAL objDAL = null;

        string msg = "";
        try
        {
            objDAL = new Payer_MemebrPolicyDAL();
            objDAL.InsertUpdateMemberPolicy(objBO);
        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
        }
    }

    public Payer_MemebrPolicy_Info GetMemberPolicyInfo(String PolicyNo, String EntityCode)
    {
        Payer_MemebrPolicyDAL objDAL = null;
        Payer_MemebrPolicy_Info objBO = null;

        string msg = "";
        try
        {
            objDAL = new Payer_MemebrPolicyDAL();
            objBO = objDAL.GetMemberPolicyInfo(PolicyNo, EntityCode);
        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
        }

        return objBO;
    }
    #endregion
}
