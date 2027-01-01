// Add and Retrieve Custom PDF Metadata using PdfFileInfo
//
// Demonstrates how to load a PDF with the PdfFileInfo facade, add a custom metadata entry, retrieve
// it, and write the value to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "OwnerInfo.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF metadata using PdfFileInfo (facade API)
        using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf))
        {
            // Add custom metadata entry
            pdfInfo.SetMetaInfo("Owner", "Bob");

            // Retrieve the value we just set
            string owner = pdfInfo.GetMetaInfo("Owner") ?? string.Empty;

            // Write the extracted value to a text file
            File.WriteAllText(outputTxt, owner);
        }

        Console.WriteLine($"Owner metadata written to '{outputTxt}'.");
    }
}