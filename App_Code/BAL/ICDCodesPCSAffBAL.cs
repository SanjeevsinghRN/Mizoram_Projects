using System;
using System.Data;

/// <summary>
/// Summary description for ICDCodesPCSAffBAL
/// </summary>
public class ICDCodesPCSAffBAL
{
    #region Constructor
    public ICDCodesPCSAffBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PublicMethods
    public void GetIcdpcsaffiliation(string icdcode, string icdcodedesc, string pcscode, string pcscodedesc, string speciality)
    {
        ICDCodesPCSAffDAL ICDDAL = new ICDCodesPCSAffDAL();
        try
        {
            ICDDAL.Icdpcsaffiliation(icdcode, icdcodedesc, pcscode, pcscodedesc, speciality);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ICDDAL = null;
        }
    }

    public DataTable GetFillic10pcs(string icdcode)
    {
        DataTable Dt = null;
        ICDCodesPCSAffDAL ICDDAL = new ICDCodesPCSAffDAL();
        try
        {
            Dt = new DataTable();
            Dt = ICDDAL.Fillic10pcs(icdcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ICDDAL = null;
        }
        return Dt;
    }

    public void DeleteIcdpcsaffiliation(string icdcode, string pcscode)
    {
        ICDCodesPCSAffDAL ICDDAL = new ICDCodesPCSAffDAL();
        try
        {
            ICDDAL.DeleteIcdpcsaffiliation(icdcode,pcscode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ICDDAL = null;
        }
    }
    #endregion

}
