// Extract XMP Metadata from PDF and Save to Text File
//
// Shows how to bind a PDF to the PdfXmpMetadata facade, enumerate all XMP property keys, retrieve
// their values, and write the key‑value pairs to a text file.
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
        const string pdfPath = "input.pdf";
        const string metadataPath = "metadata.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Bind the XMP metadata facade to the PDF file.
        using (var xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(pdfPath);

            // Enumerate all XMP property names via the Keys collection.
            using (var writer = new StreamWriter(metadataPath, false))
            {
                foreach (string key in xmp.Keys)
                {
                    if (xmp.TryGetValue(key, out XmpValue value))
                    {
                        // Convert the XmpValue to its string representation.
                        writer.WriteLine($"{key} = {value.ToStringValue()}");
                    }
                    else
                    {
                        // Fallback – write the key with an empty value if it cannot be retrieved.
                        writer.WriteLine($"{key} = ");
                    }
                }
            }
        }

        Console.WriteLine($"XMP metadata written to '{metadataPath}'.");
    }
}