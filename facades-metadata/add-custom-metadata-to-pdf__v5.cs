// Add Custom Metadata to PDF and Verify
//
// Demonstrates how to load a PDF with PdfFileInfo, add a custom metadata entry, retrieve it for
// verification, and write the result to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "ConfidentialCheck.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // Load PDF file information using PdfFileInfo (IDisposable)
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf))
            {
                // Add custom metadata entry
                pdfInfo.SetMetaInfo("Confidential", "True");

                // Retrieve the metadata to verify it was set
                string metaValue = pdfInfo.GetMetaInfo("Confidential") ?? string.Empty;

                // Write verification result to a text file
                File.WriteAllText(outputTxt, $"Confidential = {metaValue}");
            }

            Console.WriteLine($"Metadata verified and written to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}