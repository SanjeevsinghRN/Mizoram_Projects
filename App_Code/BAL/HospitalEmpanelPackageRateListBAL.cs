using System;
using System.Data;

public class HospitalEmpanelPackageRateListBAL
{
    #region PRIVATE FIELDS
    HospitalEmpanelPackageRateListDAL objHospitalEmpanelPackageRateListDAL = null;
    #endregion
    
    #region CONSTRUCTOR
    public HospitalEmpanelPackageRateListBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public string GetUploadFileSequenceName()
    {
        string strSequenceName = string.Empty;
        try
        {
            objHospitalEmpanelPackageRateListDAL = new HospitalEmpanelPackageRateListDAL();
            strSequenceName = objHospitalEmpanelPackageRateListDAL.GetUploadFileSequenceName();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return strSequenceName;
    }

    public DataTable GetEmpanelPackageRateListData(string entitycode)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objHospitalEmpanelPackageRateListDAL = new HospitalEmpanelPackageRateListDAL();
            dtTable = objHospitalEmpanelPackageRateListDAL.GetEmpanelPackageRateListData(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public Boolean InsertEmpanelPackageRateList(HospitalEmpanelPackageRateListBO objHospitalEmpanelPackageRateListBO)
    {
        try
        {
            objHospitalEmpanelPackageRateListDAL = new HospitalEmpanelPackageRateListDAL();
            return objHospitalEmpanelPackageRateListDAL.InsertEmpanelPackageRateList(objHospitalEmpanelPackageRateListBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public Boolean UpdateEmpanelPackageRateList(HospitalEmpanelPackageRateListBO objHospitalEmpanelPackageRateListBO)
    {
        try
        {
            objHospitalEmpanelPackageRateListDAL = new HospitalEmpanelPackageRateListDAL();
            return objHospitalEmpanelPackageRateListDAL.UpdateEmpanelPackageRateList(objHospitalEmpanelPackageRateListBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    public string GetPackageListFileName(string entitycode)
    {
        //String filename = string.Empty;
        try
        {
            objHospitalEmpanelPackageRateListDAL = new HospitalEmpanelPackageRateListDAL();
            return objHospitalEmpanelPackageRateListDAL.GetPackageListFileName(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        //return filename;
    }

    #endregion
}
