using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Oracle.ManagedDataAccess.Client;
//using System.String;


public partial class UI_ManClaimsdownload : System.Web.UI.Page
{
    string filename11, filename12, filename13, filename14, filename15;
    string filename21, filename22, filename23, filename24, filename25;
    string filename31, filename32, filename33, filename34, filename35;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("../../../home.aspx");
        }

        DateTime dt = DateTime.Now.Subtract(new TimeSpan(1, 0, 0, 0));
        Response.Cache.SetExpires(dt);
        Response.Cache.SetCacheability(HttpCacheability.NoCache);

        
        string local = System.Configuration.ConfigurationManager.AppSettings["local"];

        OracleDataReader drpatientinfo3;

        string qs;
        qs = Convert.ToString(Request.QueryString["refno"]);

        OracleConnection con = new OracleConnection(local);
        string query1 = "select FILE1,FILE2,FILE3,FILE4,FILE5 from claims1 where refno='PA3921'";
        string query2 = "select FILE1,FILE2,FILE3,FILE4,FILE5 from claims2 where refno='PA3921'";
        string query3 = "select FILE1,FILE2,FILE3,FILE4,FILE5 from claims3 where refno='PA3921'";
        //Response.Write(query2);
        //Response.End();

        try
        {
            con.Open();
            OracleCommand cmd1 = new OracleCommand(query1, con);
            OracleCommand cmd2 = new OracleCommand(query2, con);
            OracleCommand cmd3 = new OracleCommand(query3, con);
            OracleDataReader drpatientinfo1 = cmd1.ExecuteReader();
            OracleDataReader drpatientinfo2 = cmd2.ExecuteReader();
            drpatientinfo3 = cmd3.ExecuteReader();
            drpatientinfo1.Read();
            if (drpatientinfo1 == null)
            {
            }
            else
            {
                if (drpatientinfo1["FILE1"].ToString().Length != 0)
                {
                    filename11 = drpatientinfo1["FILE1"].ToString();
                    file11.Text = drpatientinfo1["FILE1"].ToString().Replace("E:\\PPN\\Man\\preauth\\UI\\Data\\", " ");

                }
                else
                    btndown11.Enabled = false;

                if (drpatientinfo1["FILE2"].ToString().Length != 0)
                {

                    filename12 = drpatientinfo1["FILE2"].ToString();
                    file12.Text = drpatientinfo1["FILE2"].ToString().Replace("E:\\PPN\\Man\\preauth\\UI\\Data\\", " ");

                }
                else
                    btndown12.Enabled = false;

                if (drpatientinfo1["FILE3"].ToString().Length != 0)
                {

                    filename13 = drpatientinfo1["FILE3"].ToString();
                    file13.Text = drpatientinfo1["FILE3"].ToString().Replace("E:\\PPN\\Man\\preauth\\UI\\Data\\", " ");
                }
                else
                    btndown13.Enabled = false;

                if (drpatientinfo1["FILE4"].ToString().Length != 0)
                {
                    filename14 = drpatientinfo1["FILE4"].ToString();
                    file14.Text = drpatientinfo1["FILE4"].ToString().Replace("E:\\PPN\\Man\\preauth\\UI\\Data\\", " ");
                }
                else
                    btndown14.Enabled = false;

                if (drpatientinfo1["FILE5"].ToString().Length != 0)
                {
                    filename15 = drpatientinfo1["FILE5"].ToString();
                    file15.Text = drpatientinfo1["FILE5"].ToString().Replace("E:\\PPN\\Man\\preauth\\UI\\Data\\", " ");
                }
                else
                    btndown15.Enabled = false;
            }

            drpatientinfo2.Read();
            if (drpatientinfo2 == null)
            {
            }
            else
            {
                if (drpatientinfo2["FILE1"].ToString().Length != 0)
                {
                    filename21 = drpatientinfo2["FILE1"].ToString();
                    lblfile21.Text = drpatientinfo2["FILE1"].ToString().Replace("E:\\PPN\\Man\\preauth\\UI\\Data\\", " ");
                }
                else
                    btndown21.Enabled = false;

                if (drpatientinfo2["FILE2"].ToString().Length != 0)
                {
                    filename22 = drpatientinfo2["FILE2"].ToString();
                    lblfile22.Text = drpatientinfo2["FILE2"].ToString().Replace("E:\\PPN\\Man\\preauth\\UI\\Data\\", " ");
                }
                else
                    btndown22.Enabled = false;

                if (drpatientinfo2["FILE3"].ToString().Length != 0)
                {
                    filename23 = drpatientinfo2["FILE3"].ToString();
                    lblfile23.Text = drpatientinfo2["FILE3"].ToString().Replace("E:\\PPN\\Man\\preauth\\UI\\Data\\", " ");
                }
                else
                    btndown23.Enabled = false;

                if (drpatientinfo2["FILE4"].ToString().Length != 0)
                {

                    filename24 = drpatientinfo2["FILE4"].ToString();

                    lblfile24.Text = drpatientinfo2["FILE4"].ToString().Replace("E:\\PPN\\Man\\preauth\\UI\\Data\\", " ");
                }
                else
                    btndown24.Enabled = false;

                if (drpatientinfo2["FILE5"].ToString().Length != 0)
                {
                    filename25 = drpatientinfo2["FILE5"].ToString();
                    lblfile25.Text = drpatientinfo2["FILE5"].ToString().Replace("E:\\PPN\\Man\\preauth\\UI\\Data\\", " ");
                }
                else
                    btndown25.Enabled = false;
            }


            drpatientinfo3.Read();
            if (drpatientinfo3 == null)
            {
            }
            else
            {
                if (drpatientinfo3["FILE1"].ToString().Length != 0)
                {
                    filename31 = drpatientinfo3["FILE1"].ToString();
                    lblfile31.Text = drpatientinfo3["FILE1"].ToString().Replace("E:\\PPN\\Man\\preauth\\UI\\Data\\", " ");


                }
                else
                    btndown31.Enabled = false;

                if (drpatientinfo3["FILE2"].ToString().Length != 0)
                {
                    filename32 = drpatientinfo3["FILE2"].ToString();
                    lblfile32.Text = drpatientinfo3["FILE2"].ToString().Replace("E:\\PPN\\Man\\preauth\\UI\\Data\\", " ");

                }
                else
                    btndown32.Enabled = false;
                if (drpatientinfo3["FILE3"].ToString().Length != 0)
                {
                    filename33 = drpatientinfo3["FILE3"].ToString();
                    lblfile33.Text = drpatientinfo3["FILE3"].ToString().Replace("E:\\PPN\\Man\\preauth\\UI\\Data\\", " ");

                }
                else
                    btndown33.Enabled = false;
                if (drpatientinfo3["FILE4"].ToString().Length != 0)
                {
                    filename34 = drpatientinfo3["FILE4"].ToString();
                    lblfile34.Text = drpatientinfo3["FILE4"].ToString().Replace("E:\\PPN\\Man\\preauth\\UI\\Data\\", " ");

                }
                else
                    btndown34.Enabled = false;
                if (drpatientinfo3["FILE5"].ToString().Length != 0)
                {
                    filename35 = drpatientinfo3["FILE5"].ToString();
                    lblfile35.Text = drpatientinfo3["FILE5"].ToString().Replace("E:\\PPN\\Man\\preauth\\UI\\Data\\", " ");

                }
                else
                    btndown35.Enabled = false;
            }

        }
        catch (System.Exception ex)
        {
            Response.Write(ex.Message);

        }
        finally
        {
            con.Close();
        }
    }
    protected void btndown11_Click(object sender, EventArgs e)
    {
        try
        {

            if (filename11 != "")
            {
                string path = filename11;
                System.IO.FileInfo file = new System.IO.FileInfo(path);
                if (file.Exists)
                {

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);

                    Response.AddHeader("Content-Length", file.Length.ToString());

                    Response.ContentType = "application/octet-stream";

                    Response.WriteFile(file.FullName);

                    Response.End();

                }

                else
                {

                    Response.Write("This file does not exist.");

                }

            }



        }
        catch (System.Exception ex)
        {
            Response.Write(ex);

        }

    }
    protected void btndown12_Click(object sender, EventArgs e)
    {
        try
        {
            //string filename1 = file12.Text;

            if (filename12 != "")
            {

                string path = filename12;

                System.IO.FileInfo file = new System.IO.FileInfo(path);
                if (file.Exists)
                {

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);

                    Response.AddHeader("Content-Length", file.Length.ToString());

                    Response.ContentType = "application/octet-stream";

                    Response.WriteFile(file.FullName);

                    Response.End();

                }

                else
                {

                    Response.Write("This file does not exist.");

                }

            }



        }
        catch (System.Exception ex)
        {
            Response.Write(ex);

        }

    }
    protected void btndown13_Click(object sender, EventArgs e)
    {
        try
        {


            if (filename13 != "")
            {

                string path = filename13;

                System.IO.FileInfo file = new System.IO.FileInfo(path);
                if (file.Exists)
                {

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);

                    Response.AddHeader("Content-Length", file.Length.ToString());

                    Response.ContentType = "application/octet-stream";

                    Response.WriteFile(file.FullName);

                    Response.End();

                }

                else
                {

                    Response.Write("This file does not exist.");

                }

            }



        }
        catch (System.Exception ex)
        {
            Response.Write(ex);

        }

    }
    protected void btndown14_Click(object sender, EventArgs e)
    {
        try
        {
            //string filename14 = file14.Text;

            if (filename14 != "")
            {

                string path = filename14;

                System.IO.FileInfo file = new System.IO.FileInfo(path);
                if (file.Exists)
                {

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);

                    Response.AddHeader("Content-Length", file.Length.ToString());

                    Response.ContentType = "application/octet-stream";

                    Response.WriteFile(file.FullName);

                    Response.End();

                }

                else
                {

                    Response.Write("This file does not exist.");

                }

            }



        }
        catch (System.Exception ex)
        {
            Response.Write(ex);

        }

    }
    protected void btndown15_Click(object sender, EventArgs e)
    {
        try
        {
            if (filename15 != "")
            {

                string path = filename15;

                System.IO.FileInfo file = new System.IO.FileInfo(path);
                if (file.Exists)
                {

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);

                    Response.AddHeader("Content-Length", file.Length.ToString());

                    Response.ContentType = "application/octet-stream";

                    Response.WriteFile(file.FullName);

                    Response.End();

                }

                else
                {

                    Response.Write("This file does not exist.");

                }

            }



        }
        catch (System.Exception ex)
        {
            Response.Write(ex);

        }

    }
    protected void btndown21_Click(object sender, EventArgs e)
    {
        try
        {
            //string filename1 = lblfile21.Text;

            if (filename21 != "")
            {

                string path = filename21;

                System.IO.FileInfo file = new System.IO.FileInfo(path);
                if (file.Exists)
                {

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);

                    Response.AddHeader("Content-Length", file.Length.ToString());

                    Response.ContentType = "application/octet-stream";

                    Response.WriteFile(file.FullName);

                    Response.End();

                }

                else
                {

                    Response.Write("This file does not exist.");

                }

            }



        }
        catch (System.Exception ex)
        {
            Response.Write(ex);
        }
    }
    protected void btndown22_Click(object sender, EventArgs e)
    {
        try
        {
            //string filename1 = lblfile22.Text;

            if (filename22 != "")
            {

                string path = filename22;

                System.IO.FileInfo file = new System.IO.FileInfo(path);
                if (file.Exists)
                {

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);

                    Response.AddHeader("Content-Length", file.Length.ToString());

                    Response.ContentType = "application/octet-stream";

                    Response.WriteFile(file.FullName);

                    Response.End();

                }

                else
                {

                    Response.Write("This file does not exist.");

                }

            }



        }
        catch (System.Exception ex)
        {
            Response.Write(ex);
        }
    }
    protected void btndown23_Click(object sender, EventArgs e)
    {
        try
        {

            if (filename23 != "")
            {

                string path = filename23.ToString();

                System.IO.FileInfo file = new System.IO.FileInfo(path);
                if (file.Exists)
                {

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);

                    Response.AddHeader("Content-Length", file.Length.ToString());

                    Response.ContentType = "application/octet-stream";

                    Response.WriteFile(file.FullName);

                    Response.End();

                }

                else
                {

                    Response.Write("This file does not exist.");

                }

            }



        }
        catch (System.Exception ex)
        {
            Response.Write(ex);
        }
    }
    protected void btndown24_Click(object sender, EventArgs e)
    {
        try
        {
            //string
            //filename24 = lblfile24.Text;

            if (filename24 != "")
            {

                string path = filename24;

                System.IO.FileInfo file = new System.IO.FileInfo(path);
                if (file.Exists)
                {

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);

                    Response.AddHeader("Content-Length", file.Length.ToString());

                    Response.ContentType = "application/octet-stream";

                    Response.WriteFile(file.FullName);

                    Response.End();

                }

                else
                {

                    Response.Write("This file does not exist.");

                }

            }



        }
        catch (System.Exception ex)
        {
            Response.Write(ex);
        }
    }
    protected void btndown25_Click(object sender, EventArgs e)
    {
        try
        {
            //string filename25 = lblfile25.Text;

            if (filename25 != "")
            {

                string path = filename25;

                System.IO.FileInfo file = new System.IO.FileInfo(path);
                if (file.Exists)
                {

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);

                    Response.AddHeader("Content-Length", file.Length.ToString());

                    Response.ContentType = "application/octet-stream";

                    Response.WriteFile(file.FullName);

                    Response.End();

                }

                else
                {

                    Response.Write("This file does not exist.");

                }

            }



        }
        catch (System.Exception ex)
        {
            Response.Write(ex);
        }
    }
    protected void btndown31_Click(object sender, EventArgs e)
    {
        try
        {


            if (filename31 != "")
            {

                string path = filename31;

                System.IO.FileInfo file = new System.IO.FileInfo(path);
                if (file.Exists)
                {

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);

                    Response.AddHeader("Content-Length", file.Length.ToString());

                    Response.ContentType = "application/octet-stream";

                    Response.WriteFile(file.FullName);

                    Response.End();

                }

                else
                {

                    Response.Write("This file does not exist.");

                }

            }



        }
        catch (System.Exception ex)
        {
            Response.Write(ex);
        }
    }
    protected void btndown32_Click(object sender, EventArgs e)
    {
        try
        {
            if (filename32 != "")
            {

                string path = filename32;

                System.IO.FileInfo file = new System.IO.FileInfo(path);
                if (file.Exists)
                {

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);

                    Response.AddHeader("Content-Length", file.Length.ToString());

                    Response.ContentType = "application/octet-stream";

                    Response.WriteFile(file.FullName);

                    Response.End();

                }

                else
                {

                    Response.Write("This file does not exist.");

                }

            }



        }
        catch (System.Exception ex)
        {
            Response.Write(ex);
        }
    }
    protected void btndown33_Click(object sender, EventArgs e)
    {
        try
        {

            if (filename33 != "")
            {

                string path = filename33;

                System.IO.FileInfo file = new System.IO.FileInfo(path);
                if (file.Exists)
                {

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);

                    Response.AddHeader("Content-Length", file.Length.ToString());

                    Response.ContentType = "application/octet-stream";

                    Response.WriteFile(file.FullName);

                    Response.End();

                }

                else
                {

                    Response.Write("This file does not exist.");

                }

            }



        }
        catch (System.Exception ex)
        {
            Response.Write(ex);
        }
    }
    protected void btndown34_Click(object sender, EventArgs e)
    {
        try
        {

            if (filename34 != "")
            {

                string path = filename34;

                System.IO.FileInfo file = new System.IO.FileInfo(path);
                if (file.Exists)
                {

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);

                    Response.AddHeader("Content-Length", file.Length.ToString());

                    Response.ContentType = "application/octet-stream";

                    Response.WriteFile(file.FullName);

                    Response.End();

                }

                else
                {

                    Response.Write("This file does not exist.");

                }

            }



        }
        catch (System.Exception ex)
        {
            Response.Write(ex);
        }
    }
    protected void btndown35_Click(object sender, EventArgs e)
    {
        try
        {
            if (filename35 != "")
            {

                string path = filename35;

                System.IO.FileInfo file = new System.IO.FileInfo(path);
                if (file.Exists)
                {

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);

                    Response.AddHeader("Content-Length", file.Length.ToString());

                    Response.ContentType = "application/octet-stream";

                    Response.WriteFile(file.FullName);

                    Response.End();

                }

                else
                {

                    Response.Write("This file does not exist.");

                }

            }



        }
        catch (System.Exception ex)
        {
            Response.Write(ex);
        }
    }
    protected void ibtncontinue_Click(object sender, ImageClickEventArgs e)
    {
        string refno = Convert.ToString(Request.QueryString["refno"]);
        Response.Redirect("../UI/TPADetails.aspx?refno=" + refno, false);

    }
}
