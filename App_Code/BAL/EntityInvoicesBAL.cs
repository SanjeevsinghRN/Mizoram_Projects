using System;
using System.Data;
using System.Web;
/// <summary>
/// Summary description for EntityInvoicesBAL
/// </summary>
public class EntityInvoicesBAL
{
    #region PRIVATE FIELDS
    EntityInvoicesDAL objEntityInvoicesDAL = null;
    #endregion

    #region CONSTRUCTORS
    public EntityInvoicesBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillInvoiceData(string entitycode)
    {
        DataTable dt = null;
        try
        {
            objEntityInvoicesDAL = new EntityInvoicesDAL();
            dt = objEntityInvoicesDAL.FillInvoiceData(entitycode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objEntityInvoicesDAL != null) { objEntityInvoicesDAL = null; }
        }
        return dt;
    }

    public DataTable FillInvoicePaymentData(string entitycode)
    {
        DataTable dt = null;
        try
        {
            objEntityInvoicesDAL = new EntityInvoicesDAL();
            dt = objEntityInvoicesDAL.FillInvoicePaymentData(entitycode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objEntityInvoicesDAL != null) { objEntityInvoicesDAL = null; }
        }
        return dt;
    }

    public void UpdateInvData(string flag, string entitycode, string entitytype, string platform, string busmodel, string servstartdate, string servenddate, string invsdate, string invfrequency, string agent, string remarks)
    {
        try
        {
            objEntityInvoicesDAL = new EntityInvoicesDAL();
            objEntityInvoicesDAL.UpdateInvData(flag, entitycode, entitytype, platform, busmodel, servstartdate, servenddate, invsdate, invfrequency, agent, remarks);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objEntityInvoicesDAL != null) { objEntityInvoicesDAL = null; }
        }
    }

    public void CreateInvoice(string flag, EntityInvoicePaymentBO objENTITYINVOICEPAYMENTBO)
    {
        try
        {
            objEntityInvoicesDAL = new EntityInvoicesDAL();
            objEntityInvoicesDAL.CreateInvoice(flag, objENTITYINVOICEPAYMENTBO);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objEntityInvoicesDAL != null) { objEntityInvoicesDAL = null; }
        }
    }

    public DataTable FillDemoInvoiceData(string platform, string invdate, string entitycode)
    {
        DataTable dt = null;
        try
        {
            objEntityInvoicesDAL = new EntityInvoicesDAL();
            dt = objEntityInvoicesDAL.FillDemoInvoiceData(platform, invdate, entitycode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objEntityInvoicesDAL != null) { objEntityInvoicesDAL = null; }
        }
        return dt;
    }

    public void isPayerPlatformEnable(string entitycode)
    {
        bool isenable = false;
        try
        {
            objEntityInvoicesDAL = new EntityInvoicesDAL();
            isenable =objEntityInvoicesDAL.isPayerPlatformEnable(entitycode);
            string cachekey = "PISEnable_" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #endregion
}
