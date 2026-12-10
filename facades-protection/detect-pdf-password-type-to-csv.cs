// Detect PDF Password Type and Log to CSV
//
// The example loads a PDF, binds it to a PdfFileInfo object to inspect its security settings,
// retrieves the password type, and appends a CSV line containing the file name and password type.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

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