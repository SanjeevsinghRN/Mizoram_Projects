using System;

/// <summary>
/// Summary description for EmployeeGradeMaster
/// </summary>
public class EmployeeGradeMasterBO
{
    #region CONSTRUCTOR
    public EmployeeGradeMasterBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    String m_GradeID = String.Empty;
    String m_Corp = String.Empty;
    String m_Grade = String.Empty;
    String m_UpdatedBy = String.Empty;
    #endregion

    #region PROPERTY
    public string GradeID
    {
        get { return m_GradeID; }
        set { m_GradeID = value; }
    }

    public string Corp
    {
        get { return m_Corp; }
        set { m_Corp = value; }
    }

    public string Grade
    {
        get { return m_Grade; }
        set { m_Grade = value; }
    }

    public string UpdatedBy
    {
        get { return m_UpdatedBy; }
        set { m_UpdatedBy = value; }
    }
    #endregion
}
