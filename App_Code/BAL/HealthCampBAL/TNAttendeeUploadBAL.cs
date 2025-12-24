using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for TNAttendeeUploadBAL
/// </summary>
public class TNAttendeeUploadBAL
{
    #region PRIVATE FIELDS
    TNAttendeeUploadDAL objTNAttendeeUploadDAL = null;
    #endregion

    #region CONSTRUCTOR
    public TNAttendeeUploadBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertAttendeeBulkInfo(int totalAttendees, int totalAttendeesRef, int totalAttendeesNonRef, string ExcelFilename,string refno,string userid)
    {
        objTNAttendeeUploadDAL = new TNAttendeeUploadDAL();
        try
        {
            objTNAttendeeUploadDAL.InsertAttendeeBulkInfo(totalAttendees, totalAttendeesRef, totalAttendeesNonRef, ExcelFilename, refno,userid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objTNAttendeeUploadDAL = null;
        }
    }

    public DataTable LoadAttendeeDetails( string refno)
    {
        objTNAttendeeUploadDAL = new TNAttendeeUploadDAL();
        DataTable dt=new DataTable();
        try
        {
            dt=objTNAttendeeUploadDAL.LoadAttendeeDetails(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objTNAttendeeUploadDAL = null;
        }
        return dt;
    }
    #endregion
}
