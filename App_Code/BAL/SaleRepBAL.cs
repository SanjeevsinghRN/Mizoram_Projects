using System;
using System.Data;
using System.Collections;

/// <summary>
/// Summary description for SaleRepBal
/// </summary>
public class SaleRepBAL
{
 

    #region PRIVATE FIELDS
    SaleRepDAL SRepDAL = null;
    #endregion

    #region CONSTRUCTOR
    public SaleRepBAL()
	{
        SRepDAL = new SaleRepDAL();
    }
    #endregion

    #region PUBLIC METHODS

  
    public void InsertAgentLoginDetailBal(logindetails LoginBo, string creatorid, string entitycode, string entitytype, string creatorrole)
    {
        SRepDAL = new SaleRepDAL();
        try
        {
            SRepDAL.InsertAgentLoginDetailDal(LoginBo, creatorid, entitycode, entitytype, creatorrole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            SRepDAL = null;
        }
    }

    public void AgentActiveBal(string userid, string Astatus, char status)
    {
        SRepDAL = new SaleRepDAL();
        try
        {
            SRepDAL.AgentActiveDal(userid, Astatus, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            SRepDAL = null;
        }
    }

    public void SalesActiveBal(string userid, string Astatus, char status)
    {
        SRepDAL = new SaleRepDAL();
        try
        {
            SRepDAL.SalesActiveDal(userid, Astatus, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public DataTable FillSaleRepDetailsBal(string searchstr, string userid)
    {
        SRepDAL = new SaleRepDAL();
        
        try
        {
            return SRepDAL.FillSaleRepDetailDal(searchstr, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void GetInsertSalesRepType(string entitycode, string SalesRepType, string userid)
    {
        SRepDAL = new SaleRepDAL();
        try
        {
            SRepDAL.InsertSalesRepType(entitycode,SalesRepType, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            SRepDAL = null;

        }
    
    
    }


    public void GetDeleteSalesRepType(string SRTypeid, string userid)
    {
        SRepDAL = new SaleRepDAL();
        try
        {
            SRepDAL.DeleteSalesRepType(SRTypeid, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            SRepDAL = null;

        }
    
    }

    public string GetInsert_Update_SalesRepDetails(SalesRepBO vSR, string VFlag, string vSALEREPID, string UserId)
    {
        SRepDAL = new SaleRepDAL();
        string vSalesRepCode = string.Empty;
        try
        {
            vSalesRepCode = SRepDAL.Insert_Update_SalesRepDetails(vSR,VFlag, vSALEREPID, UserId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            SRepDAL = null;

        }
        return vSalesRepCode;
    
    }

    public DataTable GetLoadSalesRepDetails(string agentid)
    {
        SRepDAL = new SaleRepDAL();
        try
        {
            return SRepDAL.LoadSalesRepDetails(agentid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            SRepDAL = null;

        }
    }


    public void GetUploadPhoto(string Photo_URL, string SALEREPID)
    {
        SRepDAL = new SaleRepDAL();
        try
        {
            SRepDAL.UploadPhoto(Photo_URL, SALEREPID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            SRepDAL = null;

        }
    
    
    }


    public void GetUpdate_SalesRepDisableDetails(string status, SalesRepBO vSR, string SaleRepId)
    {
        SRepDAL = new SaleRepDAL();
        try
        {
            SRepDAL.Update_SalesRepDisableDetails(status, vSR, SaleRepId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            SRepDAL = null;

        }

    }
    #endregion

}