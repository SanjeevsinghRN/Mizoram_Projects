/*'**************************************************************************************************
'   File Name			: Payer_MemebrPolicyDAL.cs
'   Author Name		    :   
'   Date of creation	: 09/04/2011
'   Summary				: Data Acess Layer For Updating Member Policy
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 *  09/04/2011          Bipin                   Created
' **************************************************************************************************/

using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;

public class Payer_MemebrPolicyDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);

    public Payer_MemebrPolicyDAL()
    {

    }

    public void InsertUpdateMemberPolicy(Payer_MemebrPolicy_Info objMemebrPolicy_Info)
    {
        OleDbCommand cmd = null;
        
        try
        {
            cmd = new OleDbCommand("PPN_MEMPOL_INSUPDATE", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@vENTITYCODE", objMemebrPolicy_Info.EntityCode);
            cmd.Parameters.AddWithValue("@vPOLICYNO", objMemebrPolicy_Info.PolicyNo);
            cmd.Parameters.AddWithValue("@vSUMASSURED", objMemebrPolicy_Info.SumAssured);
            cmd.Parameters.AddWithValue("@vFAMILYTYPE", objMemebrPolicy_Info.FamilyType);
            cmd.Parameters.AddWithValue("@vCARDTYPE", objMemebrPolicy_Info.CardType);
            cmd.Parameters.AddWithValue("@vINSURANCE", objMemebrPolicy_Info.Insurance);
            cmd.Parameters.AddWithValue("@vINSURANCE_NAME", objMemebrPolicy_Info.InsuranceName);
            cmd.Parameters.AddWithValue("@vTPA", objMemebrPolicy_Info.TPA);
            cmd.Parameters.AddWithValue("@vCARDNO", objMemebrPolicy_Info.CardNo);
            cmd.Parameters.AddWithValue("@vGROUPID", objMemebrPolicy_Info.GroupID);
            cmd.Parameters.AddWithValue("@vGROUPNAME", objMemebrPolicy_Info.GroupName);
            cmd.Parameters.AddWithValue("@vPREMIUM_AMT", objMemebrPolicy_Info.Premium_Amt);
            cmd.Parameters.AddWithValue("@vZONENAME", objMemebrPolicy_Info.ZoneName);
            cmd.Parameters.AddWithValue("@vBRANCHOFFICE", objMemebrPolicy_Info.BranchOffice);
            cmd.Parameters.AddWithValue("@vPOLAGENT", objMemebrPolicy_Info.PolAgent);
            cmd.Parameters.AddWithValue("@vPOLNOMINEE", objMemebrPolicy_Info.PolNominee);
            cmd.Parameters.AddWithValue("@vNOMINEERELATION", objMemebrPolicy_Info.NomineeRelation);
            cmd.Parameters.AddWithValue("@vVILLAGE", objMemebrPolicy_Info.Village);
            cmd.Parameters.AddWithValue("@vPOLICYPRODUCT", objMemebrPolicy_Info.PolicyProduct);
            cmd.Parameters.AddWithValue("@vPOLICY_SDATE", objMemebrPolicy_Info.Policy_SDate);
            cmd.Parameters.AddWithValue("@POLICY_CLOSEDATE", objMemebrPolicy_Info.Policy_CloseDate);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if(cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public Payer_MemebrPolicy_Info GetMemberPolicyInfo(String PolicyNo, String EntityCode)
    {
        OleDbCommand Cmd = null;
        OleDbDataReader Odr = null;
        Payer_MemebrPolicy_Info objBO = null;

        try
        {
            string query = "SELECT * FROM PAYER_MEMEBRPOLICY_INFO WHERE POLICYNO = ? AND ENTITYCODE = ? ";
            Cmd = new OleDbCommand(query, conn);
            Cmd.Parameters.AddWithValue("@vPOLICYNO", PolicyNo);
            Cmd.Parameters.AddWithValue("@vENTITYCODE", EntityCode);
            conn.Open();
            Odr = Cmd.ExecuteReader();

            if (Odr.Read())
            {
                objBO = new Payer_MemebrPolicy_Info();
                objBO.EntityCode = (Odr["ENTITYCODE"] == DBNull.Value ? "" : Odr["ENTITYCODE"].ToString());
                objBO.PolicyNo = (Odr["POLICYNO"] == DBNull.Value ? "" : Odr["POLICYNO"].ToString());
                objBO.SumAssured = (Odr["SUMASSURED"] == DBNull.Value ? 0 : Convert.ToDouble(Odr["SUMASSURED"]));
                objBO.FamilyType = (Odr["FAMILYTYPE"] == DBNull.Value ? "" : Odr["FAMILYTYPE"].ToString());
                objBO.CardType = (Odr["CARDTYPE"] == DBNull.Value ? "" : Odr["CARDTYPE"].ToString());
                objBO.Insurance = (Odr["INSURANCE"] == DBNull.Value ? "" : Odr["INSURANCE"].ToString());
                objBO.TPA = (Odr["TPA"] == DBNull.Value ? "" : Odr["TPA"].ToString());
                objBO.CardNo = (Odr["CARDNO"] == DBNull.Value ? "" : Odr["CARDNO"].ToString());
                objBO.GroupID = (Odr["GROUPID"] == DBNull.Value ? "" : Odr["GROUPID"].ToString());
                objBO.GroupName = (Odr["GROUPNAME"] == DBNull.Value ? "" : Odr["GROUPNAME"].ToString());
                objBO.Premium_Amt = (Odr["PREMIUM_AMT"] == DBNull.Value ? 0 : Convert.ToDouble(Odr["PREMIUM_AMT"]));
                objBO.ZoneName = (Odr["ZONENAME"] == DBNull.Value ? "" : Odr["ZONENAME"].ToString());
                objBO.BranchOffice = (Odr["BRANCHOFFICE"] == DBNull.Value ? "" : Odr["BRANCHOFFICE"].ToString());
                objBO.PolAgent = (Odr["POLAGENT"] == DBNull.Value ? "" : Odr["POLAGENT"].ToString());
                objBO.PolNominee = (Odr["POLNOMINEE"] == DBNull.Value ? "" : Odr["POLNOMINEE"].ToString());
                objBO.NomineeRelation = (Odr["NOMINEERELATION"] == DBNull.Value ? "" : Odr["NOMINEERELATION"].ToString());
                objBO.Village = (Odr["VILLAGE"] == DBNull.Value ? "" : Odr["VILLAGE"].ToString());
                objBO.PolicyProduct = (Odr["POLICYPRODUCT"] == DBNull.Value ? "" : Odr["POLICYPRODUCT"].ToString());
                objBO.Policy_SDate = (Odr["POLICY_SDATE"] == DBNull.Value ? new DateTime() : Convert.ToDateTime(Odr["POLICY_SDATE"]));
                objBO.Policy_CloseDate = (Odr["POLICY_CLOSEDATE"] == DBNull.Value ? new DateTime() : Convert.ToDateTime(Odr["POLICY_CLOSEDATE"]));
            }
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (Odr != null) Odr.Dispose();

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            } 
        }
        return objBO;
    }
}