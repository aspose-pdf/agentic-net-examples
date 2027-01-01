// Add Custom Metadata to PDF and Verify
//
// Demonstrates loading a PDF with PdfFileInfo, adding a custom metadata entry, retrieving it for
// verification, and writing the result to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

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
                string metaValue = pdfInfo.GetMetaInfo("Confidential") ?? "Not found";

                // Write verification result to a text file
                File.WriteAllText(outputTxt, $"Confidential: {metaValue}");
            }

            Console.WriteLine($"Metadata verification written to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}