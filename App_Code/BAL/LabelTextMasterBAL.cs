using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public class LabelTextMasterBAL
{
    public LabelTextMasterBAL()
    {

    }

    public void FillGrid(string entitycode)
    {
        LabelTextMasterDAL lDAL = new LabelTextMasterDAL();
        try
        {
            lDAL.FillGrid(entitycode);
        }
        finally
        {
            lDAL = null;
        }
    }

    public DataTable FillLabelID(string formid)
    {
        LabelTextMasterDAL lDAL = new LabelTextMasterDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = lDAL.FillLabelID(formid);
        }
        finally
        {
            lDAL = null;
        }
        return dt;
    }

    public void SaveUpdate(MASTER_LABELTEXT label)
    {
        LabelTextMasterDAL lDAL = new LabelTextMasterDAL();
        try
        {
            lDAL.SaveUpdate(label);
        }
        finally
        {
            lDAL = null;
        }
    }

    public void GetLabelTextCache(string Formid, string Entitycode)
    {
        LabelTextMasterDAL lDAL = new LabelTextMasterDAL();
        try
        {
            lDAL.GetLabelTextCache(Formid,Entitycode);
        }
        finally
        {
            lDAL = null;
        }
    }

    public void CreateWebFormsCache()
    {
        LabelTextMasterDAL lDAL = new LabelTextMasterDAL();
        try
        {
            lDAL.CreateWebFormsCache();
        }
        finally
        {
            lDAL = null;
        }
    }


}
