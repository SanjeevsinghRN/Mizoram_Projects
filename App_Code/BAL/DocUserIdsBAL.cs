using System;
using System.Data;

/// <summary>
/// Summary description for DocUserIdsBAL
/// </summary>
public class DocUserIdsBAL
{
    #region PRIVATE FIELDS
    readonly DocUserIdsDAL ObjDocDAL = new DocUserIdsDAL();
    #endregion

    #region CONSTRUCTOR
    public DocUserIdsBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void CreateDocUserId(logindetails ObjLoginBO)
    {
        try
        {
            ObjDocDAL.CreateDocUserId(ObjLoginBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable FillConsultanData(string userRole,string searchkey,string entitycode)
    {
        DataTable dt;
        try
        {
            dt = new DataTable();
            dt = ObjDocDAL.FillConsultanData(userRole, searchkey, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;

    }

    public bool IsUserAvailable(string userid)
    {
        bool flag;
        try
        {
            flag = ObjDocDAL.IsUserAvailable(userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    public void EnableDisableDocID(char status, string userid)
    {
        try
        {
            ObjDocDAL.EnableDisableDocID(status, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
#endregion
}
