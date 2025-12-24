using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for PayerTPAInsurerAffiliationBAL
/// </summary>
public class PayerTPAInsurerAffiliationBAL
{
	public PayerTPAInsurerAffiliationBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable FillAffiliationGrid(PayerAffentityTpaBO TpaAffBO)
    {
        PayerTPAInsurerAffiliationDAL TpaAffDAL = new PayerTPAInsurerAffiliationDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = TpaAffDAL.FillAffiliationGrid(TpaAffBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            TpaAffDAL = null;
        }
        return dt;
    }

    public DataTable FillInsuranceAffiliationGrid(PayerAffentityTpaBO TpaAffBO)
    {
        PayerTPAInsurerAffiliationDAL TpaAffDAL = new PayerTPAInsurerAffiliationDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = TpaAffDAL.FillInsuranceAffiliationGrid(TpaAffBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            TpaAffDAL = null;
        }
        return dt;
    }

    public DataTable FillUpdateTPA(PayerAffentityTpaBO TpaAffBO)
    {
        PayerTPAInsurerAffiliationDAL TpaAffDAL = new PayerTPAInsurerAffiliationDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = TpaAffDAL.FillUpdateTPA(TpaAffBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            TpaAffDAL = null;
        }
        return dt;
    }

    public void UpdateTPAAff(string EntityCode, DataTable Dt, string status)
    {
        PayerTPAInsurerAffiliationDAL TpaAffDAL = new PayerTPAInsurerAffiliationDAL();
        try
        {
            TpaAffDAL.UpdateTPAAff(EntityCode, Dt, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            TpaAffDAL = null;
        }
    }

    public DataTable FillUpdateINS(PayerAffentityTpaBO TpaAffBO)
    {
        PayerTPAInsurerAffiliationDAL TpaAffDAL = new PayerTPAInsurerAffiliationDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = TpaAffDAL.FillUpdateINS(TpaAffBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            TpaAffDAL = null;
        }
        return dt;
    }

    public void UpdateINSAff(string EntityCode,DataTable Dt,string status)
    {
        PayerTPAInsurerAffiliationDAL TpaAffDAL = new PayerTPAInsurerAffiliationDAL();
        try
        {
            TpaAffDAL.UpdateINSAff(EntityCode,Dt,status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            TpaAffDAL = null;
        }
    }

    public DataTable  GetPayerInsuranceAff(string entitycode)
    {
        PayerTPAInsurerAffiliationDAL TpaAffDAL = new PayerTPAInsurerAffiliationDAL();
        DataTable Dt = null;
        try
        {
            Dt = new DataTable();
            Dt= TpaAffDAL.PayerInsuranceAff(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {            
            TpaAffDAL = null;
        }
        return Dt;
    }

    public DataTable GetPayerTPAAff(string entitycode)
    {
        PayerTPAInsurerAffiliationDAL TpaAffDAL = new PayerTPAInsurerAffiliationDAL();
        DataTable Dt = null;
        try
        {
            Dt = new DataTable();
            Dt = TpaAffDAL.PayerTPAAff(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            TpaAffDAL = null;
        }
        return Dt;
    }
}
