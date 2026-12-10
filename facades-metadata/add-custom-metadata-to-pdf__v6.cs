// Add Custom Metadata to PDF and Export to Text
//
// Loads a PDF with PdfFileInfo, sets a custom metadata entry "Department" to "R&D", saves the PDF,
// and writes the metadata value to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string metaOutputPath = "DepartmentMeta.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load PDF file information (metadata, etc.)
        var pdfInfo = new PdfFileInfo(inputPdfPath);

        // Add or update a custom metadata entry
        pdfInfo.SetMetaInfo("Department", "R&D");

        // Persist the updated metadata back to the PDF (overwrites the original file)
        pdfInfo.Save(inputPdfPath);

        // Since PdfFileInfo does not expose a method to enumerate all custom keys in recent
        // versions, we directly write the known custom entry to the output file.
        // If you need to list all metadata, you would have to use the XMP API (PdfXmpMetadata).
        using (var writer = new StreamWriter(metaOutputPath, false))
        {
            string value = pdfInfo.GetMetaInfo("Department");
            writer.WriteLine($"Department: {value}");
        }

        Console.WriteLine($"Custom metadata has been written to '{metaOutputPath}'.");
    }
}
