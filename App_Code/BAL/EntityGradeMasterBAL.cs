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
/// Summary description for EntityGradeMasterBAL
/// </summary>
public class EntityGradeMasterBAL
{
    #region CONSTRUCTOR
    public EntityGradeMasterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    #endregion

    #region PUBLIC METHODS
    public void SaveGradeMaster(string btnType, string entitycode, double ENTITYGRADEMASTERID, string ENTITYTYPE, string GRADE, string Userid)
    {
        EntityGradeMasterDAL objEntityGradeMasterDAL = new EntityGradeMasterDAL();
        try
        {
            objEntityGradeMasterDAL.SaveGradeMaster(btnType, entitycode,ENTITYGRADEMASTERID,ENTITYTYPE, GRADE, Userid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objEntityGradeMasterDAL = null;
        }
    }

    public DataTable FillGrademasterGrid(String entitycode)
    {
        DataTable dt = new DataTable();
        EntityGradeMasterDAL objEntityGradeMasterDAL = new EntityGradeMasterDAL();
        try
        {
            dt=objEntityGradeMasterDAL.FillGrademasterGrid(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objEntityGradeMasterDAL = null;
        }
        return dt;
    }

    public bool GrademasterExists(string entitytype, string grade, string entitycode)
    {
        bool  flag =false;
        EntityGradeMasterDAL objEntityGradeMasterDAL = new EntityGradeMasterDAL();
        try
        {
            flag = objEntityGradeMasterDAL.GrademasterExists(entitytype, grade, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objEntityGradeMasterDAL = null;
        }
        return flag;
    }

    public string[] GetEntityGrade(double ENTITYGRADEMASTERID)
    {
        string[] str = new string[2];
        EntityGradeMasterDAL objEntityGradeMasterDAL = new EntityGradeMasterDAL();
        try
        {

            str = objEntityGradeMasterDAL.GetEntityGrade(ENTITYGRADEMASTERID);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objEntityGradeMasterDAL = null;
        }
        return str;
    }

    public DataTable FillGrademaster(string entitycode)
    {
        DataTable dt = new DataTable();
        EntityGradeMasterDAL objEntityGradeMasterDAL = new EntityGradeMasterDAL();
        try
        {
            dt = objEntityGradeMasterDAL.FillGrademaster(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objEntityGradeMasterDAL = null;
        }
        return dt;
    }

    public DataTable FillDiagnosticCenterGrademaster(string entitycode)
    {
        DataTable dt = new DataTable();
        EntityGradeMasterDAL objEntityGradeMasterDAL = new EntityGradeMasterDAL();
        try
        {
            dt = objEntityGradeMasterDAL.FillDiagnosticCenterGrademaster(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objEntityGradeMasterDAL = null;
        }
        return dt;
    }

    #region Packagemaster

    public DataTable FillPayerPackageGrade(string entitycode)
    {
        DataTable dt = new DataTable();
        EntityGradeMasterDAL objEntityGradeMasterDAL = new EntityGradeMasterDAL();
        try
        {
            dt = objEntityGradeMasterDAL.FillPayerPackageGrade(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objEntityGradeMasterDAL = null;
        }
        return dt;
    }
    
    #endregion
    #endregion
}
