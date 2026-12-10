// Read PDF XMP Title Metadata and Save to Text File
//
// Demonstrates how to bind XMP metadata to a PDF, retrieve the dc:title property, and write the
// value to a text file using Aspose.Pdf.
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
        const string pdfPath = "ReportB.pdf";
        const string outputPath = "ReportB_Meta.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind XMP metadata to the PDF and retrieve a property
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(pdfPath);

            // Retrieve the title (dc:title) using TryGetValue
            string title = string.Empty;
            if (xmp.TryGetValue("dc:title", out XmpValue value))
            {
                title = value.ToStringValue();
            }

            // Write the retrieved value to a text file
            File.WriteAllText(outputPath, title);
        }

        Console.WriteLine($"Metadata written to '{outputPath}'.");
    }
}
