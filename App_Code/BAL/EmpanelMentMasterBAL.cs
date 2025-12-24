using System;
using System.Data;
using System.Web;


/// <summary>
/// Summary description for EmpanelMentMasterBAL
/// </summary>
public class EmpanelMentMasterBAL
{
    #region CONSTRUCTOR
    public EmpanelMentMasterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable GetHistSpeaciality(string HospName, string PAYERCODE, string refno, int Hid)
    {
        EmpanelMentMasterDAL objEmpanelMentMasterDAL = new EmpanelMentMasterDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objEmpanelMentMasterDAL.GetHistSpeaciality(HospName,PAYERCODE,refno,Hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmpanelMentMasterDAL = null;
        }
        return dt;
    }

    public DataTable GetHospSpeaciality(string HospName, string payercode)
    {
        EmpanelMentMasterDAL objEmpanelMentMasterDAL = new EmpanelMentMasterDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objEmpanelMentMasterDAL.GetHospSpeaciality(HospName, payercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmpanelMentMasterDAL = null;
        }
        return dt;
    }
    #endregion
}
