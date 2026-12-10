using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string csvPath = "output.csv";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind PdfFileInfo to the PDF to inspect its security information
        using (PdfFileInfo pdfInfo = new PdfFileInfo())
        {
            pdfInfo.BindPdf(pdfPath);

            // Retrieve the password type (None, User, Owner, Both)
            var passwordType = pdfInfo.PasswordType;

            // Create a CSV line with file name and password type
            string csvLine = $"{Path.GetFileName(pdfPath)},{passwordType}";

            // Append the line to the CSV file
            File.AppendAllText(csvPath, csvLine + Environment.NewLine);
            Console.WriteLine($"CSV entry written: {csvLine}");
        }
    }
}