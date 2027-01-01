// Update PDF XMP Metadata with PdfXmpMetadata
//
// Demonstrates how to bind a PDF to Aspose.Pdf.Facades.PdfXmpMetadata, modify built‑in XMP
// properties, and save the document with the updated metadata.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the XMP metadata handler
        using (var xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPath);

            // Helper to (re)assign a built‑in XMP property using string keys
            void SetIfExistsOrAdd(string propertyName, object value)
            {
                if (xmp.Contains(propertyName))
                {
                    xmp.Remove(propertyName);
                }
                // PdfXmpMetadata.Add accepts a string key and a value (string, DateTime, etc.)
                xmp.Add(propertyName, value);
            }

            // Manipulate predefined XMP properties via string keys
            SetIfExistsOrAdd("Title", "Sample PDF Title");
            SetIfExistsOrAdd("Author", "John Doe");
            SetIfExistsOrAdd("Subject", "Demonstration of XMP metadata manipulation");
            SetIfExistsOrAdd("Keywords", "Aspose.Pdf, XMP, Metadata");
            SetIfExistsOrAdd("CreatorTool", "Aspose.Pdf for .NET");
            SetIfExistsOrAdd("CreateDate", DateTime.UtcNow);
            SetIfExistsOrAdd("ModifyDate", DateTime.UtcNow);

            // Save the PDF with the updated metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated XMP metadata to '{outputPath}'.");
    }
}
