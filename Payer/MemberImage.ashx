<%@ WebHandler Language="C#" Class="MemberImage" %>

using System;
using System.Web;
using System.Data.OleDb;
using System.Configuration;

//Implement default image functionality by Nithya on 13-09-2013

public class MemberImage : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        if (context.Request.QueryString["URN"] != null)
        {
            string urn = QueryStringModule.DecryptParam("URN", Convert.ToString(context.Request.QueryString["URN"]));
            System.IO.MemoryStream memoryStream = new System.IO.MemoryStream();
            context.Response.ContentType = "image/jpg";
            byte[] img = getPhoto(urn); //retrun actual photo or default photo
            int photo = img != null ? 1 : 0;
            if (photo == 0) //no default image in db
            {
                insertDefaultPhoto();
                img = getPhoto("NO");
            }

            if (img != null)
            {
                memoryStream.Write(img, 0, img.Length);
                context.Response.Buffer = true;
                context.Response.BinaryWrite(img);
                memoryStream.Dispose();
                if (context.Request.Browser.Browser == "IE" && context.Request.Browser.MajorVersion < 9)
                {
                    context.Response.ClearHeaders();
                }
                context.Response.OutputStream.Write(img, 0, img.Length);
                context.Response.BinaryWrite(img);
            }
        }
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
    private byte[] getPhoto(string urn)
    {
        //string sql = "select familyphotograph from txnphotograph where URN=?";  
        //string sql = "select familyphotograph from MEMB_TXNPHOTOGRAPH where URN=?";

        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
        byte[] img = null;
        OleDbCommand cmd = new OleDbCommand("USP_memberPhotograph", conn);
        cmd.CommandType = System.Data.CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@urn", urn);
        conn.Open();
        OleDbDataReader odr = cmd.ExecuteReader();
        if (odr.Read())
        {
            img = (byte[])odr["familyphotograph"];
        }
        odr.Close();
        cmd.Dispose();
        conn.Close();
        conn.Dispose();
        return img;
    }

    private void insertDefaultPhoto()
    {
        try
        {
            string imagename = System.AppDomain.CurrentDomain.BaseDirectory + "/images/nophoto.jpg";
            System.IO.FileStream fs = new System.IO.FileStream(imagename, System.IO.FileMode.Open, System.IO.FileAccess.Read);
            byte[] picbyte = new byte[fs.Length];
            fs.Read(picbyte, 0, System.Convert.ToInt32(fs.Length));
            fs.Close();

            System.Data.SqlClient.SqlConnection sqlConn = new System.Data.SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
            sqlConn.Open();
            string query = "insert into Member_Photo(URN,POLICYID,MIGRATIONID,familyphotograph) values('NO','NO','80391512013-09-13 11:58:20'," + " @pic)";
            System.Data.SqlClient.SqlParameter picparameter = new System.Data.SqlClient.SqlParameter();
            picparameter.SqlDbType = System.Data.SqlDbType.Image;
            picparameter.ParameterName = "pic";
            picparameter.Value = picbyte;

            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(query, sqlConn);
            cmd.Parameters.Add(picparameter);
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            sqlConn.Close();
            sqlConn.Dispose();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }  
}