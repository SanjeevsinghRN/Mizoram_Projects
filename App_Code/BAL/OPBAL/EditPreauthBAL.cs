
using System;
using System.Data;
using System.Collections;

public class EditPreauthBAL
{
    #region PRIVATE FIELDS
    EditPreauthDAL objEditPreauthDAL = null;
    #endregion

    #region CONSTRUCTOR
    public EditPreauthBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS

    /*smart Card Verification*/
    public DataTable LoadMembInfo(string Policyno)
    {
        DataTable dt = null;
        objEditPreauthDAL = new EditPreauthDAL();
        try
        {
            dt = new DataTable();
            dt = objEditPreauthDAL.LoadMembInfo(Policyno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEditPreauthDAL = null;
        }
        return dt;
    }

    public DataTable LoadFamilyCardMembInfo(string familycardno)
    {
        DataTable dt = null;
        objEditPreauthDAL = new EditPreauthDAL();
        try
        {
            dt = new DataTable();
            dt = objEditPreauthDAL.LoadFamilyCardMembInfo(familycardno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEditPreauthDAL = null;
        }
        return dt;
    }

    public DataTable getPatientDemographicInfo(string refno, string entitycode)
    {
        DataTable dt = null;

        try
        {
            objEditPreauthDAL = new EditPreauthDAL();
            dt = new DataTable();
            dt = objEditPreauthDAL.getPatientDemographicInfo(refno, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;

    }

    public void EditPatientDemographicInfo(OPPreauthDraftBO ObjOPPreauthDraftBO, object[] DraftAuditTrail)
    {

        try
        {
            objEditPreauthDAL = new EditPreauthDAL();
            objEditPreauthDAL.EditPatientDemographicInfo(ObjOPPreauthDraftBO, DraftAuditTrail);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjOPPreauthDraftBO != null)
                ObjOPPreauthDraftBO = null;
            if (DraftAuditTrail != null)
                DraftAuditTrail = null;
        }
    }

    public DataTable getAllPatientDemographicInfoTrail(string entitycode)
    {
        DataTable dt = null;
        try
        {
            objEditPreauthDAL = new EditPreauthDAL();
            dt = objEditPreauthDAL.getAllPatientDemographicInfoTrail(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable getPatientDemographicInfoTrail(string searchKey, string entitycode)
    {
        DataTable dt = null;
        try
        {
            objEditPreauthDAL = new EditPreauthDAL();
            dt = objEditPreauthDAL.getPatientDemographicInfoTrail(searchKey, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }


    #endregion
}
