using System;
using System.Collections.Generic;
using System.IO; 
using System.Web;
using System.Configuration;
/// <summary>
/// Summary description for Err_Log
/// </summary>
public class Err_Log
{
    string LogFullPath = ConfigurationManager.AppSettings["ApplicationError"];
    string line = Environment.NewLine;
    string filepath_err;
   
    //string LogPath = ConfigurationManager.AppSettings["ApplicationError"];
    public Err_Log()
	{
		//
		// TODO: Add constructor logic here
		//
        
	}

    public void Err_Log_Write(string Message)
    {
        //
        // TODO: Add constructor logic here
        //
        try
        {
            string filename_Err = "App_Log_Error_" + DateTime.Now.ToString("dd-MM-yyyy") + ".txt";
            if (!Directory.Exists(LogFullPath))
                Directory.CreateDirectory(LogFullPath);
            filepath_err = LogFullPath + filename_Err;
            if (File.Exists(filepath_err))
            {
                using (StreamWriter writer = new StreamWriter(filepath_err, true))
                {
                    writer.WriteLine(line + "-------------------START-------------" + DateTime.Now + line);
                    writer.WriteLine(Message);
                    writer.WriteLine(line + "-------------------END---------------" + line + line);
                }
            }
            else
            {
                StreamWriter writer = File.CreateText(filepath_err);
                writer.WriteLine(line + "-------------------START-------------" + DateTime.Now + line);
                writer.WriteLine(Message);
                writer.WriteLine(line + "-------------------END---------------" + line + line);
                writer.Close();
            }
        }
        catch (Exception ex)
        {
            string dffd = ex.Message;
        }

    }

    public void Err_Log_WriteGlobal(string Message)
    {
        //
        // TODO: Add constructor logic here
        //
        try
        {
            //string GlobalEnabled = GetGlobaltype();
            //if (GlobalEnabled.Equals("Y"))
            //{
                string filename_Err = "App_Log_ErrorGlobal_" + DateTime.Now.ToString("dd-MM-yyyy") + ".txt";
                if (!Directory.Exists(LogFullPath))
                    Directory.CreateDirectory(LogFullPath);
                filepath_err = LogFullPath + filename_Err;
                if (File.Exists(filepath_err))
                {
                    using (StreamWriter writer = new StreamWriter(filepath_err, true))
                    {
                        //writer.WriteLine(line + "-------------------START-------------" + DateTime.Now + line);
                        writer.WriteLine(Message);
                        //writer.WriteLine(line + "-------------------END---------------" + line + line);
                    }
                }
                else
                {
                    StreamWriter writer = File.CreateText(filepath_err);
                    //writer.WriteLine(line + "-------------------START-------------" + DateTime.Now + line);
                    writer.WriteLine(Message);
                    //writer.WriteLine(line + "-------------------END---------------" + line + line);
                    writer.Close();
                }
            //}
        }
        catch (Exception ex)
        {
            string dffd = ex.Message;
        }

    }


    public string GetGlobaltype()
    {
        string GlobalFile = null;
        string GlobalRead = "";
        try
        {
            GlobalFile = LogFullPath + "Global_Type.txt";
            if (File.Exists(GlobalFile))
            {
                StreamReader sr = new StreamReader(GlobalFile);
                GlobalRead = "";
                while (!sr.EndOfStream)
                {
                    GlobalRead = sr.ReadLine();
                }
                sr.Close();
            }
        }
        catch (Exception ex)
        {
            //smsEmail.AddtoLogFile_Err("Catch cs GetSMSemailtype() : " + ex.Message);
        }
        return GlobalRead;
    }
}