using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Data.OleDb;
using System.IO;
using System.Collections;

/// <summary>
/// Summary description for ReadCSVFile
/// </summary>
public class ReadCSVFile
{
    public ReadCSVFile()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable ReadFile(string filepath, string filename, string fileextntion)
    {
        DataTable dt = new DataTable();
        DataTable slDt = new DataTable();
        StreamReader sr = null;
        string[,] strArray = null;
        long countrows = 0;
        string FileLocation = "";
        try
        {
            if (filename.Length > 0)
            {
                FileLocation = filepath + "_" + filename + "_" + DateTime.Now.ToString("dd-MM-yyyy") + fileextntion;
                sr = new StreamReader(FileLocation);
                string[,] strarray = null;
                int Row = 0;
                slDt.Columns.Add(new DataColumn("Bank_key", typeof(string)));
                slDt.Columns.Add(new DataColumn("Bank_ACCOUNT_NUMBER", typeof(string)));
                slDt.Columns.Add(new DataColumn("STATEMENT_NUMBER", typeof(string)));
                slDt.Columns.Add(new DataColumn("VALUE_DATE", typeof(string)));
                slDt.Columns.Add(new DataColumn("PRIMARY_note_NUMBER", typeof(string)));
                slDt.Columns.Add(new DataColumn("Note_to_payee1", typeof(string)));
                slDt.Columns.Add(new DataColumn("Bank_posting_text", typeof(string)));
                slDt.Columns.Add(new DataColumn("NOT_used1", typeof(string)));
                slDt.Columns.Add(new DataColumn("NOT_used2", typeof(string)));
                slDt.Columns.Add(new DataColumn("CHECK_NUMBER", typeof(string)));
                slDt.Columns.Add(new DataColumn("Amount", typeof(string)));
                slDt.Columns.Add(new DataColumn("NOT_used3", typeof(string)));
                slDt.Columns.Add(new DataColumn("NOT_used4", typeof(string)));
                slDt.Columns.Add(new DataColumn("Posting_DATE", typeof(string)));
                slDt.Columns.Add(new DataColumn("NOT_used5", typeof(string)));
                slDt.Columns.Add(new DataColumn("NOT_used6", typeof(string)));
                slDt.Columns.Add(new DataColumn("Note_to_payee2", typeof(string)));
                slDt.Columns.Add(new DataColumn("Note_to_payee3", typeof(string)));
                slDt.Columns.Add(new DataColumn("Note_to_payee4", typeof(string)));
                slDt.Columns.Add(new DataColumn("Note_to_payee5", typeof(string)));
                slDt.Columns.Add(new DataColumn("Note_to_payee6", typeof(string)));
                slDt.Columns.Add(new DataColumn("Note_to_payee7", typeof(string)));
                slDt.Columns.Add(new DataColumn("Note_to_payee8", typeof(string)));
                slDt.Columns.Add(new DataColumn("Note_to_payee9", typeof(string)));
                slDt.Columns.Add(new DataColumn("Note_to_payee10", typeof(string)));
                slDt.Columns.Add(new DataColumn("Note_to_payee11", typeof(string)));
                slDt.Columns.Add(new DataColumn("Note_to_payee12", typeof(string)));
                slDt.Columns.Add(new DataColumn("Note_to_payee13", typeof(string)));
                slDt.Columns.Add(new DataColumn("Note_to_payee14", typeof(string)));
                slDt.Columns.Add(new DataColumn("Business_partner1", typeof(string)));
                slDt.Columns.Add(new DataColumn("Business_partner2", typeof(string)));
                slDt.Columns.Add(new DataColumn("Bank_KEY_OF_partners_bank", typeof(string)));
                slDt.Columns.Add(new DataColumn("Bank_ACCOUNT_NUMBER_OF_partner", typeof(string)));
                slDt.Columns.Add(new DataColumn("Business_TRANSACTION_code", typeof(string)));
                slDt.Columns.Add(new DataColumn("TRANSACTION_code", typeof(string)));
                while (!sr.EndOfStream)
                {
                    countrows = CountLinesInFile(FileLocation);
                    string[] Line = sr.ReadLine().Split(';');
                    if (Row == 0)
                    {
                        strArray = new string[countrows, Line.Length];
                    }
                    DataRow dtrow = null;
                    dtrow = slDt.NewRow();
                    for (int column = 0; column < Line.Length; column++)
                    {
                        strArray[Row, column] = Line[column];
                    }
                    dtrow["Bank_key"] = Convert.ToString(strArray[Row, 0]);
                    dtrow["Bank_ACCOUNT_NUMBER"] = Convert.ToString(strArray[Row, 1]);
                    dtrow["STATEMENT_NUMBER"] = Convert.ToString(strArray[Row, 2]);
                    dtrow["VALUE_DATE"] = Convert.ToString(strArray[Row, 3]);
                    dtrow["PRIMARY_note_NUMBER"] = Convert.ToString(strArray[Row, 4]);
                    dtrow["Note_to_payee1"] = Convert.ToString(strArray[Row, 5]);
                    dtrow["Bank_posting_text"] = Convert.ToString(strArray[Row, 6]);
                    dtrow["NOT_used1"] = Convert.ToString(strArray[Row, 7]);
                    dtrow["NOT_used2"] = Convert.ToString(strArray[Row, 8]);
                    dtrow["CHECK_NUMBER"] = Convert.ToString(strArray[Row, 9]);
                    dtrow["Amount"] = Convert.ToString(strArray[Row, 10]);
                    dtrow["NOT_used3"] = Convert.ToString(strArray[Row, 11]);
                    dtrow["NOT_used4"] = Convert.ToString(strArray[Row, 12]);
                    dtrow["Posting_DATE"] = Convert.ToString(strArray[Row, 13]);
                    dtrow["NOT_used5"] = Convert.ToString(strArray[Row, 14]);
                    dtrow["NOT_used6"] = Convert.ToString(strArray[Row, 15]);
                    dtrow["Note_to_payee2"] = Convert.ToString(strArray[Row, 16]);
                    dtrow["Note_to_payee3"] = Convert.ToString(strArray[Row, 17]);
                    dtrow["Note_to_payee4"] = Convert.ToString(strArray[Row, 18]);
                    dtrow["Note_to_payee5"] = Convert.ToString(strArray[Row, 19]);
                    dtrow["Note_to_payee6"] = Convert.ToString(strArray[Row, 20]);
                    dtrow["Note_to_payee7"] = Convert.ToString(strArray[Row, 21]);
                    dtrow["Note_to_payee8"] = Convert.ToString(strArray[Row, 22]);
                    dtrow["Note_to_payee9"] = Convert.ToString(strArray[Row, 23]);
                    dtrow["Note_to_payee10"] = Convert.ToString(strArray[Row, 24]);
                    dtrow["Note_to_payee11"] = Convert.ToString(strArray[Row, 25]);
                    dtrow["Note_to_payee12"] = Convert.ToString(strArray[Row, 26]);
                    dtrow["Note_to_payee13"] = Convert.ToString(strArray[Row, 27]);
                    dtrow["Note_to_payee14"] = Convert.ToString(strArray[Row, 28]);
                    dtrow["Business_partner1"] = Convert.ToString(strArray[Row, 29]);
                    dtrow["Business_partner2"] = Convert.ToString(strArray[Row, 30]);
                    dtrow["Bank_KEY_OF_partners_bank"] = Convert.ToString(strArray[Row, 31]);
                    dtrow["Bank_ACCOUNT_NUMBER_OF_partner"] = Convert.ToString(strArray[Row, 32]);
                    dtrow["Business_TRANSACTION_code"] = Convert.ToString(strArray[Row, 33]);
                    dtrow["TRANSACTION_code"] = Convert.ToString(strArray[Row, 34]);
                    slDt.Rows.Add(dtrow);
                }
            }
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            sr.Close();
            sr.Dispose();
        }
        return slDt;
    }

    private long CountLinesInFile(string filename)
    {
        StreamReader sr = null;
        long count = 0;
        using (sr = new StreamReader(filename))
        {
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                count++;
            }
        }
        sr.Close();
        sr.Dispose();
        return count;
    }

}
