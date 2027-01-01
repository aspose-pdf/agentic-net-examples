// Extract PDF XMP Metadata and Save to Text
//
// Demonstrates how to bind a PDF with Aspose.Pdf.Facades.PdfXmpMetadata, read specific XMP
// properties (dc:title and dc:creator), and write the extracted values to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "SummaryA.pdf";
        const string txtPath = "SummaryA_Meta.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind the PDF with XMP metadata handling
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(pdfPath);

        // Retrieve two XMP properties (Dublin Core: title and creator)
        string title = string.Empty;
        string creator = string.Empty;

        if (xmp.TryGetValue("dc:title", out XmpValue titleVal))
            title = titleVal.ToStringValue();

        if (xmp.TryGetValue("dc:creator", out XmpValue creatorVal))
            creator = creatorVal.ToStringValue();

        // Write the retrieved values to a text file
        string[] lines = {
            $"Title:   {title}",
            $"Creator: {creator}"
        };
        File.WriteAllLines(txtPath, lines);

        // Clean up
        xmp.Close();

        Console.WriteLine($"Metadata extracted to '{txtPath}'.");
    }
}
