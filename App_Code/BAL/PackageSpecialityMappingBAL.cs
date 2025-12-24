using System;
using System.Data;


/// <summary>
/// Summary description for PackageSpecialityMappingBAL
/// </summary>
public class PackageSpecialityMappingBAL
{
    #region Constructor
    public PackageSpecialityMappingBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region public methods
    public void GetInsertSpeacialityMapping(string speciality, string categorty, string entitycode, string proc_code, string Status)
    {
        PackageSpecialityMappingDAL PkgDAL = new PackageSpecialityMappingDAL();
        try
        {
            PkgDAL.InsertSpeacialityMapping(speciality,categorty,entitycode,proc_code, Status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            PkgDAL = null;
        }
    }

    public DataTable GetFillPkg_SpecialityMapping(string entitycode)
    {
        PackageSpecialityMappingDAL PkgDAL = new PackageSpecialityMappingDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = PkgDAL.FillPkg_SpecialityMapping(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            PkgDAL = null;
        }
        return dt;
    }
    #endregion
}
