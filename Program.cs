using DocumentFormat.OpenXml.Wordprocessing;
using System.Runtime.InteropServices.ComTypes;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using PayrollSystem.Data;
using PdfSharp;
using ClosedXML.Excel;
using System.IO;
using PdfSharp.License;




namespace PayrollSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            PdfSharpLicense.SetAgplLicense();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            PdfSharp.Fonts.GlobalFontSettings.UseWindowsFontsUnderWindows = true;

            Application.Run(new PayrollSystem.Forms.LoginForm());
        }
    }
}
