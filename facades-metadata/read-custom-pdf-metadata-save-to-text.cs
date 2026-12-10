// Read Custom PDF Metadata and Save to Text File
//
// Demonstrates how to load a PDF with Aspose.Pdf, retrieve a custom metadata value using
// GetMetaInfo, and write that value to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "ProjectInfo.txt";
        const string metaKey = "Project";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable, so wrap it in a using block
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf))
            {
                // Retrieve the custom metadata attribute
                string projectValue = pdfInfo.GetMetaInfo(metaKey);

                if (string.IsNullOrEmpty(projectValue))
                {
                    Console.WriteLine($"Metadata key '{metaKey}' not found in the PDF.");
                }
                else
                {
                    // Write the retrieved value to a text file
                    File.WriteAllText(outputTxt, projectValue);
                    Console.WriteLine($"Saved '{metaKey}' value to '{outputTxt}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}