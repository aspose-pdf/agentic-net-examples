// Extract XMP Metadata from PDF and Save to Text
//
// Demonstrates how to bind a PDF file with Aspose.Pdf.Facades.PdfXmpMetadata, read specific XMP
// properties (title and creator), and write the values to a text file.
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
        const string pdfPath = "SummaryB.pdf";
        const string txtPath = "SummaryB_Meta.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Bind the PDF with XMP metadata handling
            using (PdfXmpMetadata xmp = new PdfXmpMetadata())
            {
                xmp.BindPdf(pdfPath);

                // Retrieve two XMP properties (title and creator from Dublin Core)
                string title = string.Empty;
                string creator = string.Empty;

                if (xmp.TryGetValue("dc:title", out XmpValue titleVal))
                    title = titleVal.ToStringValue();

                if (xmp.TryGetValue("dc:creator", out XmpValue creatorVal))
                    creator = creatorVal.ToStringValue();

                // Write the retrieved values to a text file
                using (StreamWriter writer = new StreamWriter(txtPath, false))
                {
                    writer.WriteLine($"Title:   {title}");
                    writer.WriteLine($"Creator: {creator}");
                }

                Console.WriteLine($"Metadata extracted to '{txtPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
