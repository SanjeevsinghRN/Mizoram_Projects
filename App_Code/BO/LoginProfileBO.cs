using System;

/// <summary>
/// Summary description for LoginProfileBo
/// </summary>
public class LoginProfileBO
{
    #region CONSTRUCTOR
    public LoginProfileBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    string UserId = string.Empty;
    string Image = string.Empty;
    string Eduction = string.Empty;
    string Edu_College = string.Empty;
    string Higher_eduction = string.Empty;
    string HigherEdu_College = string.Empty;
    string Industry = string.Empty;
    string Profession = string.Empty;
    string Med_History = string.Empty;
    string family_medical = string.Empty;
    string Hypertention = string.Empty;
    string Diabetic = string.Empty;
    string Asthma = string.Empty;
    string Cardiac = string.Empty;
    string BloodGroup = string.Empty;
    string Allergies_med = string.Empty;
    string Allergies_env = string.Empty;
    string Allergies_Food = string.Empty;
    string Medical_conditions = string.Empty;
    string Medical_dosage = string.Empty;
    #endregion

    #region PROPERTIES
    public string USERID
    {
        get { return UserId; }
        set { UserId = value; }
    }
    public string IMAGE
    {
        get { return Image; }
        set { Image = value; }
    }
    public string EDUCATION
    {
        get { return Eduction; }
        set { Eduction = value; }
    }
    public string EDU_COLLEGE
    {
        get { return Edu_College; }
        set { Edu_College = value; }
    }
    public string HIGHER_EDUCATION
    {
        get { return Higher_eduction; }
        set { Higher_eduction = value; }
    }
    public string HIGHEREDU_COLLEGE
    {
        get { return HigherEdu_College; }
        set { HigherEdu_College = value; }
    }
    public string INDUSTRY
    {
        get { return Industry; }
        set { Industry = value; }
    }
    public string PROFESSION
    {
        get { return Profession; }
        set { Profession = value; }
    }
    public string MED_HISTORY
    {
        get { return Med_History; }
        set { Med_History = value; }
    }
    public string FAMILY_MEDICAL
    {
        get { return family_medical; }
        set { family_medical = value; }
    }
    public string HYPERTENSION
    {
        get { return Hypertention; }
        set { Hypertention = value; }
    }
    public string DIABETIC
    {
        get { return Diabetic; }
        set { Diabetic = value; }
    }
    public string ASTHMA
    {
        get { return Asthma; }
        set { Asthma = value; }

    }
    public string CARDIAC
    {
        get { return Cardiac; }
        set { Cardiac = value; }
    }
    public string BLOODGROUP
    {
        get { return BloodGroup; }
        set { BloodGroup = value; }
    }
    public string ALLERGIES_MED
    {
        get { return Allergies_med; }
        set { Allergies_med = value; }
    }
    public string ALLERGIES_ENV
    {
        get { return Allergies_env; }
        set { Allergies_env = value; }

    }
    public string ALLERGIES_FOOD
    {
        get { return Allergies_Food; }
        set { Allergies_Food = value; }
    }
    public string MEDICAL_CONDITIONS
    {
        get { return Medical_conditions; }
        set { Medical_conditions = value; }
    }
    public string MEDICAL_DOSAGE
    {
        get { return Medical_dosage; }
        set { Medical_dosage = value; }
    }

    #endregion
}
