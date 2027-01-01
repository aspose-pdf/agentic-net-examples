// Add Custom Metadata to PDF and Export to Text
//
// Demonstrates loading a PDF with PdfFileInfo, setting a custom metadata entry, saving the changes,
// retrieving the value, and writing it to a text file.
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
        const string outputTxt = "ConfidentialFlag.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load PDF file information
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf))
            {
                // Add or update custom metadata
                pdfInfo.SetMetaInfo("Confidential", "No");

                // Persist changes to the PDF (overwrites the original file)
                pdfInfo.Save(inputPdf);

                // Retrieve the metadata value
                string confidentialValue = pdfInfo.GetMetaInfo("Confidential") ?? string.Empty;

                // Write the extracted value to a text file
                File.WriteAllText(outputTxt, confidentialValue);
            }

            Console.WriteLine($"Metadata 'Confidential' saved to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}