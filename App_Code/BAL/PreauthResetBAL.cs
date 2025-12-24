using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for PreauthReset
/// </summary>
public class PreauthResetBAL
{
    #region PRIVATE FIELDS
    PreauthResetDAL ObjPreauthResetDAL = null;

    #endregion
    public PreauthResetBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable getPreauth(string refno, string tpacode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            ObjPreauthResetDAL = new PreauthResetDAL();
            dt = ObjPreauthResetDAL.getPreauth(refno,tpacode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;

    }

    public int ResetPreauthData(string refno, string tpacode, string preauthStatus, string hid, string remarks, string userid)
    {
        int count = 0;
        try
        {
            
            ObjPreauthResetDAL = new PreauthResetDAL();
            count= ObjPreauthResetDAL.ResetPreauthData(refno, tpacode, preauthStatus, hid,remarks,userid);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return count;
    }

    public DataTable getAuditrail(string refno, string tpacode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            ObjPreauthResetDAL = new PreauthResetDAL();
            dt = ObjPreauthResetDAL.getAuditrail(refno, tpacode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;

    }

}
