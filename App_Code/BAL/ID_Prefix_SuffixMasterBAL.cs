using System;
using System.Data;

public class ID_Prefix_SuffixMasterBAL
{
    #region PRIVATE FIELDS
    ID_Prefix_SuffixMasterDAL objID_Prefix_SuffixMasterDAL = new ID_Prefix_SuffixMasterDAL();
    #endregion

    #region CONSTRUCTOR
    public ID_Prefix_SuffixMasterBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

  
    #endregion

    #region PUBLIC METHODS
    public void insertIDPrefixSuffix(ID_Prefix_SuffixMasterBO objID_Prefix_SuffixMasterBO,string entitycode)
    {
        try
        {
            objID_Prefix_SuffixMasterDAL.insertIDPrefixSuffix(objID_Prefix_SuffixMasterBO, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable display(string entitycode)
    {

        DataTable dt = null;
        try
        {
            dt = objID_Prefix_SuffixMasterDAL.display(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    #endregion

}


