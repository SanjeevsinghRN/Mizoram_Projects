using System;
using System.Data;
using System.Collections;
/// <summary>
/// Summary description for CouriersaveupdateBAL
/// </summary>
public class CourierSaveUpdateBAL
{
    #region CONSTRUCTOR
    public CourierSaveUpdateBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertCourierData(courier_sentitems couriersent, courier_stausmanage courierstatus, string type)
    {
        CourierSaveUpdateDAL CourierDal = new CourierSaveUpdateDAL();
        try
        {
            CourierDal.Save_CourierData(couriersent, courierstatus, type);
        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally
        {
            CourierDal = null;
        }
    }

    public void InsertCorierReceiveData(CourierReceive courier, string type)
    {
        CourierSaveUpdateDAL CourierDal = new CourierSaveUpdateDAL();
        try
        {
            CourierDal.Save_CourierReceiveData(courier, type);
        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally
        {
            CourierDal = null;
        }
    }

    public int FechCourierDataBal(courier_sentitems courier)
    {
        CourierSaveUpdateDAL CourierDal = new CourierSaveUpdateDAL();
        int count = 0;
        try
        {
            count = CourierDal.FechCourierData(courier);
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

    public int FechReceiveCourierDataBal(CourierReceive courier)
    {
        CourierSaveUpdateDAL CourierDal = new CourierSaveUpdateDAL();
        int count = 0;
        try
        {
            count = CourierDal.FechReceiveCourierData(courier);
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

    public DataTable FillUserGridViewBAL(courier_sentitems courier, string str)
    {
        CourierSaveUpdateDAL CourierDal = new CourierSaveUpdateDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = CourierDal.FillUserGridViewDAL(courier, str);
        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally
        {
            CourierDal = null;
        }
        return dt;
    }

    public DataTable FillReceiveuserGridViewBAL(CourierReceive courier, string str)
    {
        CourierSaveUpdateDAL CourierDal = new CourierSaveUpdateDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = CourierDal.FillRecieveuserGridViewDAL(courier, str);
        }
        catch(Exception ex)
        {
            ex.ToString();
        }
        finally
        {
            CourierDal = null;
        }
        return dt;
    }

    public DataTable ConsigmentFillGridView(courier_stausmanage courier)
    {
        CourierSaveUpdateDAL CourierDal = new CourierSaveUpdateDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = CourierDal.ConsigmentFillGridViewDAL(courier);
        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally
        {
            CourierDal = null;
        }
        return dt;
    }
    //public DataTable RecieveConsigmentFillGridView(CourierReceive courier)
    //{

    //    DataTable dt = new DataTable();
    //    try
    //    {
    //        dt = courierdal.RecieveConsigmentFillGridViewDAL(courier);

    //    }
    //    catch(Exception ex)
    //    {
    //        throw ex;

    //    }
    //    finally
    //    {
    //        courierdal = null;
    //    }
    //    return dt;
    //}
    #endregion
}
