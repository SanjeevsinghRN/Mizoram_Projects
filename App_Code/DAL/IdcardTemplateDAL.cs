using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;

/// <summary>
/// Summary description for IdcardTemplateDAL
/// </summary>
public class IdcardTemplateDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
	public IdcardTemplateDAL()
	{
	}

    public DataTable selectData(String strQuerry)
    {
            DataTable dTable =null; ;
            OleDbDataAdapter oledbAdpt = null;
            OleDbCommand oledbCmd =null;
            try
            {
                oledbCmd = new OleDbCommand(strQuerry, conn);
                dTable = new DataTable();
                oledbAdpt = new OleDbDataAdapter(oledbCmd);
                oledbAdpt.Fill(dTable); 
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (oledbCmd != null) oledbCmd.Dispose();
            if (oledbAdpt != null) oledbAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dTable;
    }

    public DataTable selectPolicy(IdCardTemplateBO objIdCardBO, string strQry)
    { 
        DataTable dTable = null; ;
        OleDbDataAdapter oledbAdpt = null;
        OleDbCommand oledbCmd = null;
        try
        {
            oledbCmd = new OleDbCommand(strQry, conn);
            dTable = new DataTable();
            oledbAdpt = new OleDbDataAdapter(oledbCmd);
            oledbCmd.Parameters.Add("ENDITY_CODE", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOEntityCode;
            oledbCmd.Parameters.Add("ENDITY_CODE", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOEntityCode;
            oledbCmd.Parameters.Add("ENDITY_CODE", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOEntityCode;
            oledbAdpt.Fill(dTable);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (oledbCmd != null) oledbCmd.Dispose();
            if (oledbAdpt != null) oledbAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dTable;
    }

    public DataTable selectData(IdCardTemplateBO objIdCardBO, string strQry)
    {
        DataTable dTable = null; ;
        OleDbDataAdapter oledbAdpt = null;
        OleDbCommand oledbCmd = null;
        try
        {
                oledbCmd = new OleDbCommand(strQry, conn);
                dTable = new DataTable();
                oledbAdpt = new OleDbDataAdapter(oledbCmd);
                oledbCmd.Parameters.Add("INSCOMPCODE", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOInsuranceCode;
                oledbCmd.Parameters.Add("ENDITY_CODE", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOEntityCode;
                oledbAdpt.Fill(dTable);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (oledbCmd != null) oledbCmd.Dispose();
            if (oledbAdpt != null) oledbAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dTable;
    }

    public DataTable selectIdCardData(IdCardTemplateBO objIdCardBO, string strQry)
    {
        DataTable dTable = new DataTable() ;
        OleDbDataAdapter oledbAdpt = null;
        OleDbCommand oledbCmd = null;
        try
        {
            oledbCmd = new OleDbCommand(strQry, conn);
            dTable = new DataTable();
            oledbAdpt = new OleDbDataAdapter(oledbCmd);
            oledbCmd.Parameters.Add("ENDITYCODE", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOEntityCode;
            oledbCmd.Parameters.Add("TEMPLATEID", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOTempId;
            oledbCmd.Parameters.Add("ENDITYCODE", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOEntityCode;
            oledbCmd.Parameters.Add("TEMPLATEID", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOTempId;
            oledbCmd.Parameters.Add("ENDITYCODE", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOEntityCode;
            oledbCmd.Parameters.Add("TEMPLATEID", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOTempId;
            oledbAdpt.Fill(dTable);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (oledbCmd != null) oledbCmd.Dispose();
            if (oledbAdpt != null) oledbAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dTable;
    }
   
 

    public IdCardTemplateBO insertData(IdCardTemplateBO objIdCardBO, string strSaveOrUpdate)
    {
        IdCardTemplateBAL objIdCardBAL = new IdCardTemplateBAL();
        OleDbCommand oledbCmd = new OleDbCommand();
        try
        {
            
            oledbCmd.Parameters.Add("@p_IdTempName", OleDbType.VarChar, 110).Value = objIdCardBO.strIdCardBOTempName.ToString();
            oledbCmd.Parameters.AddWithValue("@p_IdTempWidth", OleDbType.Double).Value = Convert.ToDouble(objIdCardBO.dblIdCardBOTempWidth);
            oledbCmd.Parameters.AddWithValue("@p_IdTempHeight", OleDbType.Double).Value = Convert.ToDouble(objIdCardBO.dblIdCardBOTempHeight);

            
            oledbCmd.Parameters.Add("@p_IdTempFrColor", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOFrColor.ToString();
            oledbCmd.Parameters.Add("@p_IdTempFrContColor", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOFrContColor.ToString();

            oledbCmd.Parameters.Add("@p_IdTempBkColor", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOBkColor.ToString();
            oledbCmd.Parameters.Add("@p_IdTempBkContColor", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOBkContColor.ToString();
            oledbCmd.Parameters.Add("@p_IdTempFrFont", OleDbType.VarChar, 35).Value = objIdCardBO.strIdCardBOFrFont.ToString();
            oledbCmd.Parameters.Add("@p_IdTempFontSize", OleDbType.Integer).Value = objIdCardBO.intIdCardBOFrFontSize.ToString();

            oledbCmd.Parameters.Add("@p_IdTempBkFont", OleDbType.VarChar, 35).Value = objIdCardBO.strIdCardBOBkFont.ToString();
            oledbCmd.Parameters.AddWithValue("@p_IdTempBkFontSize", OleDbType.Integer).Value = Convert.ToInt32(objIdCardBO.intIdCardBOBkFontSize.ToString());
            oledbCmd.Parameters.Add("@p_IdTempFrImage", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOFrImage.ToString();
            oledbCmd.Parameters.Add("@p_IdTempBkImage", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOBkImage.ToString();

            oledbCmd.Parameters.Add("@p_IdTempHdFont", OleDbType.VarChar, 35).Value = objIdCardBO.strIdCardBOHdFont.ToString();
            oledbCmd.Parameters.AddWithValue("@p_IdTempHdFontSize", OleDbType.Integer).Value = Convert.ToInt32(objIdCardBO.intIdCardBOHdFontSize.ToString());
            oledbCmd.Parameters.Add("@p_IdTempFtFont", OleDbType.VarChar, 35).Value = objIdCardBO.strIdCardBOFtFont.ToString();
            oledbCmd.Parameters.AddWithValue("@p_IdTempFtFontSize", OleDbType.Integer).Value = objIdCardBO.intIdCardBOFtFontSize.ToString();

            oledbCmd.Parameters.Add("@p_IdTempFrHeader1", OleDbType.VarChar, 210).Value = objIdCardBO.strIdCardBOFrHeader1.ToString();
            oledbCmd.Parameters.Add("@p_IdTempFrHeader2", OleDbType.VarChar, 210).Value = objIdCardBO.strIdCardBOFrHeader2.ToString();
            oledbCmd.Parameters.Add("@p_IdTempFrHeader3", OleDbType.VarChar, 210).Value = objIdCardBO.strIdCardBOFrHeader3.ToString();
            oledbCmd.Parameters.Add("@p_IdTempFrFooter1", OleDbType.VarChar, 210).Value = objIdCardBO.strIdCardBOFrFooter1.ToString();

            oledbCmd.Parameters.Add("@p_IdTempFrFooter2", OleDbType.VarChar, 210).Value = objIdCardBO.strIdCardBOFrFooter2.ToString();
            oledbCmd.Parameters.Add("@p_IdTempFrFooter3", OleDbType.VarChar, 210).Value = objIdCardBO.strIdCardBOFrFooter3.ToString();
            oledbCmd.Parameters.AddWithValue("@p_IdTempFrCellWidth1", OleDbType.Integer).Value = Convert.ToInt32(objIdCardBO.intIdCardBOFrCellWidth1.ToString());
            oledbCmd.Parameters.AddWithValue("@p_IdTempFrCellWidth2", OleDbType.Integer).Value = Convert.ToInt32(objIdCardBO.intIdCardBOFrCellWidth2.ToString());

            oledbCmd.Parameters.Add("@p_IdTempFrMerge1", OleDbType.VarChar, 25).Value = objIdCardBO.strIdCardBOFrMerge1.ToString();
            oledbCmd.Parameters.Add("@p_IdTempFrMerge2", OleDbType.VarChar, 25).Value = objIdCardBO.strIdCardBOFrMerge2.ToString();
            oledbCmd.Parameters.AddWithValue("@p_IdTempFrCellHeight1", OleDbType.Integer).Value = Convert.ToInt32(objIdCardBO.intIdCardBOFrCellHeight1.ToString());
            oledbCmd.Parameters.AddWithValue("@p_IdTempFrCellHeight4", OleDbType.Integer).Value = Convert.ToInt32(objIdCardBO.intIdCardBOFrCellHeight4.ToString());

            oledbCmd.Parameters.Add("@p_IdTempFrMerge3", OleDbType.VarChar, 25).Value = objIdCardBO.strIdCardBOFrMerge3.ToString();
            oledbCmd.Parameters.Add("@p_IdTempFrMerge4", OleDbType.VarChar, 25).Value = objIdCardBO.strIdCardBOFrMerge4.ToString();
            oledbCmd.Parameters.Add("@p_IdTempFrMerge5", OleDbType.VarChar, 25).Value = objIdCardBO.strIdCardBOFrMerge5.ToString();
            oledbCmd.Parameters.Add("@p_IdTempFrMerge6", OleDbType.VarChar, 25).Value = objIdCardBO.strIdCardBOFrMerge6.ToString();

            oledbCmd.Parameters.Add("@p_IdTempFrLogo1", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOFrLogo1.ToString();
            oledbCmd.Parameters.AddWithValue("@p_IdTempFrLogoLoc1", OleDbType.Integer).Value = Convert.ToInt32(objIdCardBO.intIdCardBOFrLogoLoc1);
            oledbCmd.Parameters.AddWithValue("@p_IdTempFrLogoHgt1", OleDbType.Decimal).Value = Convert.ToDecimal(objIdCardBO.dblIdCardBOFrLogoHgt1);
            oledbCmd.Parameters.Add("@p_IdTempFrLogo2", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOFrLogo2.ToString();

            oledbCmd.Parameters.AddWithValue("@p_IdTempFrLogoLoc2", OleDbType.Integer).Value = Convert.ToInt32(objIdCardBO.intIdCardBOFrLogoLoc2);
            oledbCmd.Parameters.AddWithValue("@p_IdTempFrLogoHgt2", OleDbType.Decimal).Value = Convert.ToDecimal(objIdCardBO.dblIdCardBOFrLogoHgt2);
            oledbCmd.Parameters.Add("@p_IdTempFrLogo3", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOFrLogo3.ToString();
            oledbCmd.Parameters.AddWithValue("@p_IdTempFrLogoLoc3", OleDbType.Integer).Value = Convert.ToInt32(objIdCardBO.intIdCardBOFrLogoLoc3);

            oledbCmd.Parameters.AddWithValue("@p_IdTempFrLogoHgt3", OleDbType.Decimal).Value = Convert.ToDecimal(objIdCardBO.dblIdCardBOFrLogoHgt3);
            oledbCmd.Parameters.AddWithValue("@p_IdTempFrMembLoc", OleDbType.Integer).Value = Convert.ToInt32(objIdCardBO.intIdCardBOFrMembLoc);
            oledbCmd.Parameters.AddWithValue("@p_IdTempFrMembHgt", OleDbType.Decimal).Value = Convert.ToDecimal(objIdCardBO.dblIdCardBOFrMembHgt);
            oledbCmd.Parameters.AddWithValue("@p_IdTempFrSignLoc", OleDbType.Integer).Value = Convert.ToInt32(objIdCardBO.intIdCardBOFrSignLoc);

            oledbCmd.Parameters.AddWithValue("@p_IdTempFrSignHgt", OleDbType.Decimal).Value = Convert.ToDecimal(objIdCardBO.dblIdCardBOFrSignHgt);
            oledbCmd.Parameters.Add("@p_IdTempBkHeader1", OleDbType.VarChar, 210).Value = objIdCardBO.strIdCardBOBkHeader1.ToString();
            oledbCmd.Parameters.Add("@p_IdTempBkHeader2", OleDbType.VarChar, 210).Value = objIdCardBO.strIdCardBOBkHeader2.ToString();
            oledbCmd.Parameters.Add("@p_IdTempBkHeader3", OleDbType.VarChar, 210).Value = objIdCardBO.strIdCardBOBkHeader3.ToString();

            oledbCmd.Parameters.Add("@p_IdTempBkFooter1", OleDbType.VarChar, 210).Value = objIdCardBO.strIdCardBOBkFooter1.ToString();
            oledbCmd.Parameters.Add("@p_IdTempBkFooter2", OleDbType.VarChar, 210).Value = objIdCardBO.strIdCardBOBkFooter2.ToString();
            oledbCmd.Parameters.Add("@p_IdTempBkFooter3", OleDbType.VarChar, 210).Value = objIdCardBO.strIdCardBOBkFooter3.ToString();
            oledbCmd.Parameters.AddWithValue("@p_IdTempBkCellWidth1", OleDbType.Integer).Value = Convert.ToInt32(objIdCardBO.intIdCardBOBkCellWidth1);

            oledbCmd.Parameters.AddWithValue("@p_IdTempBkCellWidth2", OleDbType.Integer).Value = Convert.ToInt32(objIdCardBO.intIdCardBOBkCellWidth2);
            oledbCmd.Parameters.AddWithValue("@p_IdTempBkCellHeight1", OleDbType.Integer).Value = Convert.ToInt32(objIdCardBO.intIdCardBOBkCellHeight1);
            oledbCmd.Parameters.AddWithValue("@p_IdTempBkCellHeight4", OleDbType.Integer).Value = Convert.ToInt32(objIdCardBO.intIdCardBOBkCellHeight4);
            oledbCmd.Parameters.Add("@p_IdTempBkContent1", OleDbType.VarChar, 210).Value = objIdCardBO.strIdCardBOBkContent1.ToString();

            oledbCmd.Parameters.Add("@p_IdTempBkContent2", OleDbType.VarChar, 210).Value = objIdCardBO.strIdCardBOBkContent2.ToString();
            oledbCmd.Parameters.Add("@p_IdTempBkContent3", OleDbType.VarChar, 210).Value = objIdCardBO.strIdCardBOBkContent3.ToString();
            

            oledbCmd.Parameters.Add("@p_IdTempTpaName", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOTpaName.ToString();
            oledbCmd.Parameters.Add("@p_IdTempHospName", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOHospName.ToString();
            oledbCmd.Parameters.Add("@p_IdTempMemberName", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOMemberName.ToString();
            oledbCmd.Parameters.Add("@p_IdTempMemberDob", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOMemberDob.ToString();

            oledbCmd.Parameters.Add("@p_IdTempMemberId", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOMemberId.ToString();
            oledbCmd.Parameters.Add("@p_IdTempMemberBg", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOMemberBg.ToString();
            oledbCmd.Parameters.Add("@p_IdTempInsuranceCo", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOInsuranceCo.ToString();
            oledbCmd.Parameters.Add("@p_IdTempFather", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOFather.ToString();

            oledbCmd.Parameters.Add("@p_IdTempMemberAge", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOMemberAge.ToString();
            oledbCmd.Parameters.Add("@p_IdTempPolicyno", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOPolicyno.ToString();
            oledbCmd.Parameters.Add("@p_IdTempMemberAdds", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOMemberAdds.ToString();
            oledbCmd.Parameters.Add("@p_IdTempMemberMob", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOMemberMob.ToString();

            oledbCmd.Parameters.Add("@p_IdTempMemberEmail", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOMemberEmail.ToString();
            oledbCmd.Parameters.Add("@p_IdTempMemberContNo", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOMemberContNo.ToString();
            oledbCmd.Parameters.Add("@p_IdTempBkMerge1", OleDbType.VarChar, 25).Value = objIdCardBO.strIdCardBOBkMerge1.ToString();
            oledbCmd.Parameters.Add("@p_IdTempBkMerge2", OleDbType.VarChar, 25).Value = objIdCardBO.strIdCardBOBkMerge2.ToString();

            oledbCmd.Parameters.Add("@p_IdTempEmployeeId", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOEmployeeId.ToString();
            oledbCmd.Parameters.Add("@p_IdTempMainMembName", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOMainMembName.ToString();
            oledbCmd.Parameters.Add("@p_IdTempBkPolicyVal", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOPolicyVal.ToString();
            oledbCmd.Parameters.Add("@p_IdTempBkMainMembReltn", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOMainMembReltn.ToString();

            oledbCmd.Parameters.Add("@p_IdTempNpsNumber", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBONpsNumber.ToString();
            oledbCmd.Parameters.Add("@p_IdTempEmpGrade", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOEmpGrade.ToString();
            oledbCmd.Parameters.Add("@p_IdTempBkBOFtContWt", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOFtContWt.ToString();
            oledbCmd.Parameters.Add("@p_IdTempBkContWt", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOBkContWt.ToString();

            oledbCmd.Parameters.Add("@p_IdTempHeaderWt", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOHeaderWt.ToString();
            oledbCmd.Parameters.Add("@p_IdTempFooterWt", OleDbType.VarChar, 10).Value = objIdCardBO.strIdCardBOFooterWt.ToString();


            oledbCmd.CommandType = CommandType.StoredProcedure;
            if (strSaveOrUpdate == "Save")
            {
                oledbCmd.Parameters.Add("@p_IdTempEndityCode", OleDbType.VarChar, 30).Value = objIdCardBO.strIdCardEndityCode.ToString();
                oledbCmd.Parameters.Add("@p_IdCardBOStatus", OleDbType.VarChar, 25).Direction = ParameterDirection.Output;
                oledbCmd.Parameters.Add("@p_IdTempIsurance", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOInsurance.ToString();
                oledbCmd.Parameters.Add("@p_IdTempPolicy", OleDbType.VarChar, 50).Value = objIdCardBO.strIdCardBOPolicy.ToString();
                oledbCmd.CommandText = "SP_INSERT_IDCARDTEMPLATEMASTER";
                conn.Open();
                oledbCmd.Connection = conn;
                oledbCmd.ExecuteNonQuery();
                objIdCardBO.strIdCardBOStatus=oledbCmd.Parameters["@p_IdCardBOStatus"].Value.ToString();
                if (objIdCardBO.strIdCardBOStatus == "1")
                {
                    objIdCardBO.strIdCardBOStatus = "Id Card Template has been created !!";
                }
                else if (objIdCardBO.strIdCardBOStatus == "0")
                {
                    objIdCardBO.strIdCardBOStatus = "Id Card Template has been existed !!";
                }
                conn.Close();
            }
            else
            {
                oledbCmd.Parameters.Add("@p_IdTempNo", OleDbType.VarChar, 30).Value = objIdCardBO.strIdCardBOTempId.ToString();
                oledbCmd.CommandText = "SP_UPDATE_IDCARDTEMPLATEMASTER";
                conn.Open();
                oledbCmd.Connection = conn;
                oledbCmd.ExecuteNonQuery();
                conn.Close();
                objIdCardBO.strIdCardBOStatus = "Id Card Template has been updated !!";
            } 
        }
        catch (Exception Ex)
        {
            objIdCardBO.strIdCardBOStatus = Ex.Message;
        }
        finally
        {
            if (oledbCmd != null) oledbCmd.Dispose();
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }

        return objIdCardBO;
    }

    public Boolean selectMasterTemplate(string strMemberId, string tpacode)
    {
        Boolean memberAvailability = false;
        string insCompCode = string.Empty;
        string policyType = string.Empty;
        string strParameter = string.Empty;
        DataTable dTable = new DataTable();
        OleDbDataAdapter oledbAdpt = null;
        OleDbCommand oledbCmd = null;
        DataTable dTable1 = new DataTable();
        OleDbDataAdapter oledbAdpt1 = null;
        OleDbCommand oledbCmd1 = null;
        DataTable dTable2 = new DataTable();
        OleDbDataAdapter oledbAdpt2 = null;
        OleDbCommand oledbCmd2 = null;

        try
        {

            
            string strQry = string.Empty;
            strQry = "SELECT  PM.POLICYTYPE, PM.INSCOMPCODE  FROM PAYER_MEMBPOLICY PM LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC PMD " +
                   " ON PM.MEMBERID =PMD.MEMBERID LEFT OUTER JOIN  PAYER_MEMEBRPOLICY_INFO PMI ON PMI.POLICYNO = PM.POLICYNO AND " +
                   " PMI.ENTITYCODE =?  LEFT JOIN  PAYER_GRADE_MST  PGM  ON  PGM.GRADEID= PMI.GRADE WHERE   PM.MEMBERID =?";

            oledbCmd = new OleDbCommand(strQry, conn);
            dTable = new DataTable();
            oledbAdpt = new OleDbDataAdapter(oledbCmd);
            oledbCmd.Parameters.AddWithValue("vEntityCode", tpacode);
            oledbCmd.Parameters.AddWithValue("vMemberId", strMemberId);
            oledbAdpt.Fill(dTable);
            if (dTable.Rows.Count > 0)
            {
                policyType = dTable.Rows[0]["POLICYTYPE"].ToString();
                insCompCode = dTable.Rows[0]["INSCOMPCODE"].ToString();
                strQry = "SELECT * FROM IDCARD_TEMPLATE_FORMAT WHERE ENTITYCODE=?";
                oledbCmd1 = new OleDbCommand(strQry, conn);
                dTable1 = new DataTable();
                oledbAdpt1 = new OleDbDataAdapter(oledbCmd1);
                oledbCmd1.Parameters.AddWithValue("entitycode", tpacode);
                oledbAdpt1.Fill(dTable1);
                if (dTable1.Rows.Count > 0)
                {
                    strParameter = "INSURANCE_ID='" + insCompCode + "' AND POLICYPRODUCT_ID='" + policyType + "'";
                    DataRow[] dtRow1 = dTable1.Select(strParameter);
                    strParameter = "INSURANCE_ID='" + insCompCode + "' AND POLICYPRODUCT_ID='0'";
                    DataRow[] dtRow2 = dTable1.Select(strParameter);
                    strParameter = "INSURANCE_ID='0' AND POLICYPRODUCT_ID='0'";
                    DataRow[] dtRow3 = dTable1.Select(strParameter);

                    if (dtRow1.Length != 0)
                    {
                        strQry = "SELECT I.*, PMD.MEMBERNAME MEMBERNAME_1,PMD.AGE AGE_1,PMD.GENDER GENDER_1,PMD.RELATION_EMP RELATION_EMP_1,PMD.MEMBERID MEMBERID_1, " +
                                " PMD.MEMBERID MEMBERID_1, PM.CORPORATE  CORPORATE , PM.POLICYNO POLICYNO_1,PM.MEMBERID, PMI.NPS_NO NPS_NO_1,PGM.GRADE GRADE_1,PM.INSCOMPNAME , PM.POLICY_CLOSEDATE ,PMD.DOB DOB, PM.EMP_NO  EMP_NO, PMD .*,PMI.TPA TPA ,PD.BLOODGROUP BLOODGROUP FROM IDCARD_TEMPLATE_FORMAT I, " +
                                " PAYER_MEMBPOLICY PM LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC PMD  " +
                                " ON PM.MEMBERID =PMD.MEMBERID LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO PMI ON PMI.POLICYNO= PM.POLICYNO AND PMI.ENTITYCODE =? " +
                                " LEFT JOIN  PAYER_GRADE_MST  PGM ON PGM.GRADEID= PMI.GRADE  LEFT JOIN  PAYER_MEMBMEDICAL PD ON PD.MEMBERID = PMD.MEMBERID   WHERE I.INSURANCE_ID= PM.INSCOMPCODE   " +
                                " AND I.POLICYPRODUCT_ID= PM.POLICYTYPE AND PM.MEMBERID =? ";
                    }
                    else if (dtRow2.Length != 0)
                    {
                        strQry = "SELECT I.*, PMD.MEMBERNAME MEMBERNAME_1,PMD.AGE AGE_1,PMD.GENDER GENDER_1,PMD.RELATION_EMP RELATION_EMP_1,PMD.MEMBERID MEMBERID_1, " +
                                " PMD.MEMBERID MEMBERID_1, PM.CORPORATE  CORPORATE , PM.POLICYNO POLICYNO_1,PM.MEMBERID, PMI.NPS_NO NPS_NO_1,PGM.GRADE GRADE_1,PM.INSCOMPNAME , " +
                                " PM.POLICY_CLOSEDATE ,PMD.DOB DOB, PM.EMP_NO  EMP_NO, PMD .*,PMI.TPA TPA,PD.BLOODGROUP BLOODGROUP  FROM IDCARD_TEMPLATE_FORMAT I,PAYER_MEMBPOLICY PM LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC PMD  " +
                                " ON PM.MEMBERID =PMD.MEMBERID LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO PMI ON PMI.POLICYNO= PM.POLICYNO AND PMI.ENTITYCODE =? " +
                                " LEFT JOIN  PAYER_GRADE_MST  PGM ON PGM.GRADEID= PMI.GRADE LEFT JOIN  PAYER_MEMBMEDICAL PD ON PD.MEMBERID = PMD.MEMBERID WHERE I.INSURANCE_ID != '0' AND I.POLICYPRODUCT_ID= '0' AND   PM.MEMBERID =? ";
                    }
                    else if (dtRow3.Length != 0)
                    {
                        strQry = "SELECT I.*, PMD.MEMBERNAME MEMBERNAME_1,PMD.AGE AGE_1,PMD.GENDER GENDER_1,PMD.RELATION_EMP RELATION_EMP_1,PMD.MEMBERID MEMBERID_1, " +
                                " PMD.MEMBERID MEMBERID_1, PM.CORPORATE  CORPORATE , PM.POLICYNO POLICYNO_1,PM.MEMBERID, PMI.NPS_NO NPS_NO_1,PGM.GRADE GRADE_1,PM.INSCOMPNAME , " +
                                " PM.POLICY_CLOSEDATE ,PMD.DOB DOB, PM.EMP_NO  EMP_NO, PMD .*,PMI.TPA TPA ,PD.BLOODGROUP BLOODGROUP FROM IDCARD_TEMPLATE_FORMAT I,PAYER_MEMBPOLICY PM LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC PMD  " +
                                " ON PM.MEMBERID =PMD.MEMBERID LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO PMI ON PMI.POLICYNO= PM.POLICYNO AND PMI.ENTITYCODE =? " +
                                " LEFT JOIN  PAYER_GRADE_MST  PGM ON PGM.GRADEID= PMI.GRADE  LEFT JOIN  PAYER_MEMBMEDICAL PD ON PD.MEMBERID = PMD.MEMBERID WHERE I.INSURANCE_ID = '0' AND I.POLICYPRODUCT_ID= '0' AND   PM.MEMBERID =? ";
                    }
                    oledbCmd2 = new OleDbCommand(strQry, conn);
                    dTable2 = new DataTable();
                    oledbAdpt2 = new OleDbDataAdapter(oledbCmd2);
                    oledbCmd2.Parameters.AddWithValue("@vEntityCode", tpacode);
                    oledbCmd2.Parameters.AddWithValue("@vMemberId", strMemberId);
                    oledbAdpt2.Fill(dTable2);
                    if (dTable2.Rows.Count > 0)
                    {
                        memberAvailability = true;
                    }
                }
            }

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (oledbAdpt != null) oledbAdpt.Dispose();
            if (oledbAdpt1 != null) oledbAdpt1.Dispose();
            if (oledbAdpt2 != null) oledbAdpt2.Dispose();

            if (oledbCmd != null) oledbCmd.Dispose();
            if (oledbCmd1 != null) oledbCmd1.Dispose();
            if (oledbCmd2 != null) oledbCmd2.Dispose();

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return memberAvailability;
    }

}
