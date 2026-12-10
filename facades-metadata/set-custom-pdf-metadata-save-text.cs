// Set Custom PDF Metadata and Save to Text File
//
// Demonstrates how to load a PDF with PdfFileInfo, add a custom metadata entry, retrieve it, and
// write the value to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for input PDF and output text file
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "ConfidentialFlag.txt";

        // Verify the input PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load PDF metadata information using PdfFileInfo (facade API)
            PdfFileInfo pdfInfo = new PdfFileInfo(inputPdfPath);

            // Add custom metadata entry: key = "Confidential", value = "No"
            pdfInfo.SetMetaInfo("Confidential", "No");

            // Retrieve the value just set
            string confidentialValue = pdfInfo.GetMetaInfo("Confidential") ?? string.Empty;

            // Write the retrieved metadata to a text file
            File.WriteAllText(outputTxtPath, confidentialValue);

            Console.WriteLine($"Metadata 'Confidential' saved to '{outputTxtPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}