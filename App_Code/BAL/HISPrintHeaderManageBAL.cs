using System;
using System.Data;

/// <summary>
/// Summary description for HISPrintHeaderManageBAL
/// </summary>
public class HISPrintHeaderManageBAL
{
    #region PRIVATE FIELDS
    HISPrintHeaderManageDAL ObjHeaderDAL = new HISPrintHeaderManageDAL();
    #endregion

    #region CONSTRUCTOR
    public HISPrintHeaderManageBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveUpdateHFImages(string btnText, string headerImg, string footerImg, string entityCode, string userid)
    {
        DataTable dt = new DataTable();
        try
        {
        ObjHeaderDAL.SaveUpdateHFImages(btnText, headerImg, footerImg, entityCode, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable FillHeaderGrid()
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjHeaderDAL.FillHeaderGrid();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    #endregion
}
