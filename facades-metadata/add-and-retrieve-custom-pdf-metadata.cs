// Add and Retrieve Custom PDF Metadata (Owner)
//
// Demonstrates loading a PDF with PdfFileInfo, adding a custom metadata entry, retrieving it, and
// saving the value to a text file.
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
        const string outputTxt = "OwnerInfo.txt";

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
                pdfInfo.SetMetaInfo("Owner", "Bob");

                // Retrieve the metadata value we just set
                string owner = pdfInfo.GetMetaInfo("Owner") ?? string.Empty;

                // Write the extracted value to a text file
                File.WriteAllText(outputTxt, owner);
            }

            Console.WriteLine($"Owner metadata extracted and saved to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}