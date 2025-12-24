using System;
using System.Data;
using System.Collections;


/// <summary>
/// Summary description for courierNewBal
/// </summary>
public class CourierCompanyBAL
{
    #region CONSTRUCTOR
    public CourierCompanyBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHOD
    public int FillCompanyDataBAL(courier_company courier)
    {
        CourierCompanyDAL CourierDal = new CourierCompanyDAL();
        int count = 0;
        try
        {
            count = CourierDal.FillCompanydataDal(courier);
        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally
        {
            CourierDal = null;

        }
        return count;


    }

    public string SvaeCompanyDataBAL(courier_company courier, string btype)
    {
        string msg = "";
        CourierCompanyDAL SaveCompanyDal = new CourierCompanyDAL();
        try
        {
            msg = SaveCompanyDal.SaveCompanyDataDAL(courier, btype);
        }
        catch(Exception ex)
        {
            throw ex;

        }
        finally
        {
            SaveCompanyDal = null;
        }
        return msg;

    }

    public DataTable FillCompanyDetailBAL(courier_company courier, string search)
    {
        CourierCompanyDAL CompanyDal = new CourierCompanyDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = CompanyDal.FillCompanyDetailDAL(courier, search);
        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally
        {
            CompanyDal = null;
        }
        return dt;
    }

    public int ActiveCourierCompanyBAL(courier_company courier)
    {
        CourierCompanyDAL CourierDal = new CourierCompanyDAL();
        int count = 0;
        try
        {
            count = CourierDal.ActiveCourierCompanyDAL(courier);
        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally
        {
            CourierDal = null;

        }
        return count;

    }
    #endregion
}
