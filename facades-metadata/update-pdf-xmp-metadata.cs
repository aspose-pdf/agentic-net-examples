// Update PDF XMP Metadata Using PdfXmpMetadata
//
// Demonstrates how to bind an existing PDF to the PdfXmpMetadata facade, modify predefined XMP
// properties, and save the document with the updated metadata.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the XMP metadata handler and manipulate predefined properties
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            // Bind the existing PDF file
            xmp.BindPdf(inputPath);

            // Add/overwrite predefined XMP properties using string keys
            xmp.Add("Title", "Sample Document Title");
            xmp.Add("Author", "Alice Example");
            xmp.Add("Subject", "Demonstration of XMP metadata");
            xmp.Add("Keywords", "Aspose,PDF,XMP,Metadata");
            xmp.Add("CreatorTool", "Aspose.Pdf for .NET");
            xmp.Add("CreateDate", DateTime.UtcNow.ToString("o"));
            xmp.Add("ModifyDate", DateTime.UtcNow.ToString("o"));

            // Save the PDF with the updated XMP metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated XMP metadata to '{outputPath}'.");
    }
}
