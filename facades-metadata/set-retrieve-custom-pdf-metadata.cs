// Set and Retrieve Custom PDF Metadata using PdfFileInfo
//
// Demonstrates how to add a custom metadata entry to a PDF with PdfFileInfo, save the changes, and
// then read the value back and write it to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "ConfidentialLevel.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load PDF file information (metadata) using PdfFileInfo from Aspose.Pdf.Facades
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPdfPath);

        // Set a custom metadata entry
        pdfInfo.SetMetaInfo("ConfidentialLevel", "High");

        // Save the updated PDF (overwrites the original file)
        pdfInfo.Save(inputPdfPath);

        // Retrieve the custom metadata value
        string confidentialLevel = pdfInfo.GetMetaInfo("ConfidentialLevel") ?? string.Empty;

        // Write the extracted metadata to a text file
        try
        {
            using (StreamWriter writer = new StreamWriter(outputTxtPath, false))
            {
                writer.WriteLine(confidentialLevel);
            }
            Console.WriteLine($"Metadata extracted and saved to '{outputTxtPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error writing to text file: {ex.Message}");
        }
    }
}