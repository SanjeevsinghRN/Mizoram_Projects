using System;
using System.Data;
using System.Collections;

/// <summary>
/// Summary description for PolocySectionsBal
/// </summary>
public class PolocySectionsBal
{
    #region CONSTRUCTOR
    public PolocySectionsBal()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC MOTHODS
    public void InsPolicySectionBal(PpnPolicySectionBo objpolicyBo,string btnText)
    {
        PolocySectionsDal objpolicydal = new PolocySectionsDal();
        try
        {
            objpolicydal.InsPolicySectionDal(objpolicyBo, btnText);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable FillpolicysectionBal(string Entitycode,string Userrole)
    {
        DataTable dt = new DataTable();
        PolocySectionsDal objpolicydal = new PolocySectionsDal();
        try
        {
           dt= objpolicydal.FillpolicysectionDal(Entitycode, Userrole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion
}
