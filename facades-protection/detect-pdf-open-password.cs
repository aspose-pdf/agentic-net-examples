// Detect Open Password Requirement in PDF
//
// The example loads a PDF, binds it to PdfFileInfo to inspect its security settings, and writes a
// message to a text file if the document requires an open password.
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
        const string outputPath = "output.txt";

        // Verify the PDF file exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind the PDF to PdfFileInfo to inspect its security properties
        PdfFileInfo pdfInfo = new PdfFileInfo();
        pdfInfo.BindPdf(pdfPath);

        // If the PDF requires an open password, write the message to a text file
        if (pdfInfo.HasOpenPassword)
        {
            File.WriteAllText(outputPath, "Open password required");
        }
        else
        {
            // Ensure no leftover file when password is not required
            if (File.Exists(outputPath))
                File.Delete(outputPath);
        }

        // No disposal needed for PdfFileInfo (it does not implement IDisposable)
    }
}