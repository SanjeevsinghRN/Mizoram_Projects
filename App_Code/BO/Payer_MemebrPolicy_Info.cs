using System;


/// <summary>
/// Summary description for Payer_MemebrPolicy_Info
/// </summary>
public class Payer_MemebrPolicy_Info
{
    #region CONSTRUCTOR
    public Payer_MemebrPolicy_Info()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    String m_EntityCode = String.Empty;
    String m_PolicyNo = String.Empty;
    double m_SumAssured;
    String m_FamilyType = String.Empty;
    String m_CardType = String.Empty;
    String m_Insurance = String.Empty;
    String m_InsuranceName = String.Empty;
    String m_TPA = String.Empty;
    String m_CardNo = String.Empty;
    String m_GroupID = String.Empty;
    String m_GroupName = String.Empty;
    double m_Premium_Amt;
    String m_ZoneName = String.Empty;
    String m_BranchOffice = String.Empty;
    String m_PolAgent = String.Empty;
    String m_PolNominee = String.Empty;
    String m_NomineeRelation = String.Empty;
    String m_Village = String.Empty;
    String m_PolicyProduct = String.Empty;
    DateTime m_Policy_SDate;
    DateTime m_Policy_CloseDate;
    #endregion

    #region PROPERTY
    public string EntityCode
    {
        get { return m_EntityCode; }
        set { m_EntityCode = value; }
    }

    public string PolicyNo
    {
        get { return m_PolicyNo; }
        set { m_PolicyNo = value; }
    }

    public double SumAssured
    {
        get { return m_SumAssured; }
        set { m_SumAssured = value; }
    }

    public string FamilyType
    {
        get { return m_FamilyType; }
        set { m_FamilyType = value; }
    }

    public string CardType
    {
        get { return m_CardType; }
        set { m_CardType = value; }
    }

    public string Insurance
    {
        get { return m_Insurance; }
        set { m_Insurance = value; }
    }

    public string InsuranceName
    {
        get { return m_InsuranceName; }
        set { m_InsuranceName = value; }
    }

    public string TPA
    {
        get { return m_TPA; }
        set { m_TPA = value; }
    }

    public string CardNo
    {
        get { return m_CardNo; }
        set { m_CardNo = value; }
    }

    public string GroupID 
    {
        get { return m_GroupID; }
        set { m_GroupID = value; }
    }

    public string GroupName
    {
        get { return m_GroupName; }
        set { m_GroupName = value; }
    }

    public double Premium_Amt
    {
        get { return m_Premium_Amt; }
        set { m_Premium_Amt = value; }
    }

    public string ZoneName
    {
        get { return m_ZoneName; }
        set { m_ZoneName = value; }
    }

    public string BranchOffice
    {
        get { return m_BranchOffice; }
        set { m_BranchOffice = value; }
    }

    public string PolAgent
    {
        get { return m_PolAgent; }
        set { m_PolAgent = value; }
    }

    public string PolNominee
    {
        get { return m_PolNominee; }
        set { m_PolNominee = value; }
    }

    public string NomineeRelation
    {
        get { return m_NomineeRelation; }
        set { m_NomineeRelation = value; }
    }

    public string Village
    {
        get { return m_Village; }
        set { m_Village = value; }
    }

    public string PolicyProduct
    {
        get { return m_PolicyProduct; }
        set { m_PolicyProduct = value; }
    }

    public DateTime Policy_SDate
    {
        get { return m_Policy_SDate; }
        set { m_Policy_SDate = value; }
    }

    public DateTime Policy_CloseDate
    {
        get { return m_Policy_CloseDate; }
        set { m_Policy_CloseDate = value; }
    }
    #endregion
}
