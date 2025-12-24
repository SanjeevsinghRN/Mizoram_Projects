using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public class EmailSMSConfigBAL
{
    public EmailSMSConfigBAL()
    {

    }

    public void Save(ENTITY_EMAILSMSCONFIG entity)
    {
        EmailSMSConfigDAL eDAL = new EmailSMSConfigDAL();
        try
        {
            eDAL.Save(entity);
        }
        finally
        {
            eDAL = null;
        }
    }

    public void SaveEmail(ENTITY_EMAILSMSCONFIG entity)
    {
        EmailSMSConfigDAL eDAL = new EmailSMSConfigDAL();
        try
        {
            eDAL.SaveEmail(entity);
        }
        finally
        {
            eDAL = null;
        }
    }

    public void SaveSMS(ENTITY_EMAILSMSCONFIG entity)
    {
        EmailSMSConfigDAL eDAL = new EmailSMSConfigDAL();
        try
        {
            eDAL.SaveSMS(entity);
        }
        finally
        {
            eDAL = null;
        }
    }

    public void FillGrid()
    {
        DataTable dt = new DataTable();
        EmailSMSConfigDAL eDAL = new EmailSMSConfigDAL();
        try
        {
            eDAL.FillGrid();
        }
        finally
        {
            eDAL = null;
        }
    }
}
