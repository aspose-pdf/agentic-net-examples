using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string reportPath = "KeywordsEncryptionReport.txt";

        // Verify the source PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPdfPath}");
            return;
        }

        // PdfFileInfo implements IDisposable – wrap in using for deterministic cleanup
        using (PdfFileInfo pdfInfo = new PdfFileInfo())
        {
            // Load the PDF file
            pdfInfo.BindPdf(inputPdfPath);

            // Set the Keywords metadata
            pdfInfo.Keywords = "Accessible, Example, Aspose.Pdf";

            // Save the modified PDF
            pdfInfo.Save(outputPdfPath);

            // Check whether the PDF is encrypted
            bool isEncrypted = pdfInfo.IsEncrypted;

            // Prepare report content
            string reportContent = $"Keywords set to: {pdfInfo.Keywords}{Environment.NewLine}" +
                                   $"IsEncrypted: {isEncrypted}";

            // Write the status report
            File.WriteAllText(reportPath, reportContent);
        }

        Console.WriteLine("Operation completed. Report written to " + reportPath);
    }
}