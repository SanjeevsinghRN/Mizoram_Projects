using System;
using System.Data;

public class MemberClaimBAL
{
    #region PRIVATE FIELDS
    MemberClaimDAL objClaimDAL = new MemberClaimDAL();
    #endregion

    #region CONSTRUCTOR
    public MemberClaimBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillClaims(string status, string memberid)
    {
        DataTable dtTable = new DataTable();
        try
        {
            dtTable = objClaimDAL.FillClaims(status, memberid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
             
    }

    public DataTable GenerateSearchReport(string entitycode, string entitytype, string Age1, string Age2, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string InsCode, string AgentCode, string FromDate, string ToDate)
    {
        DataTable dtTable = new DataTable();
        try
        {
            dtTable = objClaimDAL.GenerateSearchReport(entitycode,entitytype,Age1,Age2, FamilyType, CardType, GroupID,BranchZone,BranchCode,PolicyType,Corporate,MembType, status,Village,District,Gender,TpaCode,InsCode,AgentCode,FromDate,ToDate);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;

    }

    public DataTable FillMemberClaimsRatio(string entitycode)
    {
        DataTable dtTable = new DataTable();
        try
        {
            dtTable = objClaimDAL.FillMemberClaimsRatio(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }
    #endregion
}
