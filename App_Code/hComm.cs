using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Oracle.ManagedDataAccess.Client;
using System.Net;
using System.Net.Mail;
using System.Web.Services;
using System.Globalization;
using System.Collections;
using Encrypt;
using System.Net.Mime;
public class hComm
{
    public hComm()
    {

    }
    public static ListItem[] GetServiceBill()
    {
        ListItem[] ServiceBill = new ListItem[61];
        ServiceBill[0] = new ListItem(" Select Service", "0");
        ServiceBill[1] = new ListItem("Room Rent", "1");
        ServiceBill[2] = new ListItem("Nursing Charges", "2");
        ServiceBill[3] = new ListItem("ICU Charges", "3");
        ServiceBill[4] = new ListItem("ICU Nursing Charges", "4");
        ServiceBill[5] = new ListItem("Labour Room Charges", "5");
        ServiceBill[6] = new ListItem("Post operative Charges", "6");

        ServiceBill[7] = new ListItem("Specialist", "7");
        ServiceBill[8] = new ListItem("Visit Charges", "8");
        ServiceBill[9] = new ListItem("DMO Charges", "9");
        ServiceBill[10] = new ListItem("Medical Attendance", "10");
        ServiceBill[11] = new ListItem("Duty Doctors", "11");
        ServiceBill[12] = new ListItem("Surgeon Charges", "12");
        ServiceBill[13] = new ListItem("Asistant Surgeon", "13");
        ServiceBill[14] = new ListItem("Anaesthaetist Charges", "14");
        ServiceBill[15] = new ListItem("Other Consultation Charges", "15");

        ServiceBill[16] = new ListItem("X-Ray", "16");
        ServiceBill[17] = new ListItem("ECG", "17");
        ServiceBill[18] = new ListItem("USG", "18");
        ServiceBill[19] = new ListItem("MRI/CT/PET", "19");
        ServiceBill[20] = new ListItem("HPE", "20");
        ServiceBill[21] = new ListItem("LAB", "21");
        //ServiceBill[13] = new ListItem("Biochemistry", "22");
        ServiceBill[22] = new ListItem("Haematology", "23");
        //ServiceBill[15] = new ListItem("Microbiology", "24");
        ServiceBill[23] = new ListItem("Other Diagnostic Materials", "25");

        //ServiceBill[16] = new ListItem("Blood Charges", "26");
        //ServiceBill[17] = new ListItem("Medicines/Drugs", "27");

        ServiceBill[24] = new ListItem("OT Consumables", "28");
        ServiceBill[25] = new ListItem("Consumables", "29");
        ServiceBill[26] = new ListItem("Implants", "30");
        ServiceBill[27] = new ListItem("Miscellaneous Pharmacy Bills", "31");
        ServiceBill[28] = new ListItem("Artificial Limbs", "32");
        ServiceBill[29] = new ListItem("External Durable Appliances", "33");
        ServiceBill[30] = new ListItem("IV Fluids", "34");

        ServiceBill[31] = new ListItem("Operation Charges", "35");
        ServiceBill[32] = new ListItem("Instrument Charges", "36");
        ServiceBill[33] = new ListItem("Surgery Charges", "37");
        // ServiceBill[27] = new ListItem("OT Charges", "38");
        ServiceBill[34] = new ListItem("Other Surgical Items ", "39");

        ServiceBill[35] = new ListItem("Dialysis Charges", "40");
        ServiceBill[36] = new ListItem("Chemotherapy", "41");

        ServiceBill[37] = new ListItem("Radiotherapy", "42");
        ServiceBill[38] = new ListItem("Admission", "43");
        ServiceBill[39] = new ListItem("Administration", "44");
        // ServiceBill[27] = new ListItem("Registration", "45");
        ServiceBill[40] = new ListItem("Service Charges ", "46");
        ServiceBill[41] = new ListItem("Telephone Charges", "47");
        ServiceBill[42] = new ListItem("Diet Charges", "48");

        ServiceBill[43] = new ListItem("Ambulance Charges", "49");
        ServiceBill[44] = new ListItem("Procedure Charges", "50");
        ServiceBill[45] = new ListItem("MLC Charges", "51");
        ServiceBill[46] = new ListItem("Phototherapy", "52");
        ServiceBill[47] = new ListItem("Physiotherapy", "53");
        ServiceBill[48] = new ListItem("Dressing", "54");

        ServiceBill[49] = new ListItem("Nebulization", "55");
        ServiceBill[50] = new ListItem("Oxygen Charges", "56");
        ServiceBill[51] = new ListItem("Monitor Charges", "57");
        ServiceBill[52] = new ListItem("Ventilator Charges", "58");
        ServiceBill[53] = new ListItem("Miscellaneous Charges", "60");
        ServiceBill[54] = new ListItem("Establishment Charges", "61");
        ServiceBill[55] = new ListItem("Other Miscellaneous Charges", "62");

        ServiceBill[56] = new ListItem("Documentation Charges", "63");
        ServiceBill[57] = new ListItem("TPA Charges", "64");
        ServiceBill[58] = new ListItem("Surcharges", "65");
        ServiceBill[59] = new ListItem("Luxury Tax", "66");
        ServiceBill[60] = new ListItem("Other Taxes Levied By Hospital", "67");
        return ServiceBill;

    }  

    public static ListItem[] GetPackagePriority()
    {
        ListItem[] PackagePriority = new ListItem[3];
        PackagePriority[0] = new ListItem(" Select Package Priority", "0");
        PackagePriority[1] = new ListItem("Planned");
        PackagePriority[2] = new ListItem("Emergency");
        return PackagePriority;
    }

     public static ListItem[] GetEmploymentStatus()
    {
        ListItem[] EmploymentStatus = new ListItem[3];
        EmploymentStatus[0] = new ListItem(" Select Employment Status", "0");
        EmploymentStatus[1] = new ListItem("Employee");
        EmploymentStatus[2] = new ListItem("Ex-Employee");
        return EmploymentStatus;
    }

}
