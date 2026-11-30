using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for the PDF to inspect and the CSV report
        const string pdfPath = "input.pdf";
        const string csvPath = "report.csv";

        // Verify the PDF file exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Bind the PDF file to a PdfFileInfo object to access its security properties
            PdfFileInfo pdfInfo = new PdfFileInfo();
            pdfInfo.BindPdf(pdfPath);

            // Check whether the PDF is protected with an edit (modification) password
            bool hasEditPassword = pdfInfo.HasEditPassword;

            // Prepare a CSV line: FileName,HasEditPassword
            string csvLine = $"{Path.GetFileName(pdfPath)},{hasEditPassword}";

            // If the CSV does not exist, create it with a header row
            if (!File.Exists(csvPath))
            {
                string header = "FileName,HasEditPassword" + Environment.NewLine;
                File.WriteAllText(csvPath, header);
            }

            // Append the result to the CSV report
            File.AppendAllText(csvPath, csvLine + Environment.NewLine);

            Console.WriteLine($"Processed '{pdfPath}'. HasEditPassword = {hasEditPassword}");
            Console.WriteLine($"Result appended to '{csvPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}