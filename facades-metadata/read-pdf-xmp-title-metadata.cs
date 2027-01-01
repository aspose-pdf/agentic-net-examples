// Read XMP Metadata from PDF and Save to Text
//
// The example demonstrates how to bind XMP metadata to a PDF, retrieve a specific metadata property
// (e.g., the title), and write the extracted value to a text file.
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
        const string pdfPath = "ReportB.pdf";
        const string txtPath = "ReportB_Meta.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind XMP metadata to the PDF
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(pdfPath);

            // Retrieve a metadata property (e.g., the title) using TryGetValue
            string title = string.Empty;
            if (xmp.TryGetValue("dc:title", out XmpValue value))
            {
                title = value?.ToStringValue() ?? string.Empty;
            }

            // Write the retrieved value to a text file
            File.WriteAllText(txtPath, title);
        }

        Console.WriteLine($"Metadata written to '{txtPath}'.");
    }
}
