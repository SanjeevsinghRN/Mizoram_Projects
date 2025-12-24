using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for MandatoryFieldMasterBAL
/// </summary>
public class MandatoryFieldMasterBAL
{
    MandatoryFieldMasterDAL MandatoryFieldMasterDALobj = null;
    public MandatoryFieldMasterBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable FillGrid(string webformid, string entitycode)
    {
        MandatoryFieldMasterDALobj = new MandatoryFieldMasterDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = MandatoryFieldMasterDALobj.FillGrid(webformid, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (MandatoryFieldMasterDALobj != null) MandatoryFieldMasterDALobj = null;
        }
        return dt;
    }

    public bool isStatPresent(string controlid, string entitycode)
    {
        MandatoryFieldMasterDALobj = new MandatoryFieldMasterDAL();
        bool flag = false;
        try
        {
            flag = MandatoryFieldMasterDALobj.isStatPresent(controlid, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (MandatoryFieldMasterDALobj != null) MandatoryFieldMasterDALobj = null;
        }
        return flag;
    }

    public void InsertUpdateMandatoryField(string controlid, string entitycode, string stat,string errormsg, string userid, string flag)
    {
        MandatoryFieldMasterDALobj = new MandatoryFieldMasterDAL();
        try
        {
            MandatoryFieldMasterDALobj.InsertUpdateMandatoryField(controlid, entitycode, stat, errormsg, userid, flag);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (MandatoryFieldMasterDALobj != null) MandatoryFieldMasterDALobj = null;
        }
    }
}
