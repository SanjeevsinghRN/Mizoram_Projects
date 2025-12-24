using System;
using System.Data;


/// <summary>
/// Summary description for DocsBAL
/// </summary>
public class DocsBAL
{
	public DocsBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public void uploadMedicalDocs(string filename, string fremarks, string memberid)
    {
        DocsDAL objDocsDAL = null;
        try
        {
            objDocsDAL = new DocsDAL();
            objDocsDAL.uploadMedicalDocs(filename, fremarks, memberid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objDocsDAL = null;
        }
    }
}
