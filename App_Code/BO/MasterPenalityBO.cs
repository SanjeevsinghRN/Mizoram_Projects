using System;

/// <summary>
/// Summary description for MasterPenalityBo
/// </summary>
public class MasterPenalityBO
{
    #region CONSTRUCTOR
    public MasterPenalityBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    string Entitycode = string.Empty;
    string PolicyID = string.Empty;
    string DelaySRang = string.Empty;
    string DelayERang = string.Empty;
    string Penalty = string.Empty;
    string UpdateBy = string.Empty;
    #endregion

    #region PROPERTY
    public string ENTITYCODE
    {
        get { return Entitycode; }
        set { Entitycode = value; }
    }
    public string POLICYID
    {
        get { return PolicyID; }
        set { PolicyID = value; }
    }
    public string DELAYSTARTRANGE
    {
        get { return DelaySRang; }
        set { DelaySRang = value; }
    }
    public string DELAYENDRANGE
    {
        get { return DelayERang; }
        set { DelayERang = value; }
    }
    public string PENALTY
    {
        get { return Penalty; }
        set { Penalty = value; }
    }
    public string UPDATEDBY
    {
        get { return UpdateBy; }
        set { UpdateBy = value; }
    }
    #endregion
}
