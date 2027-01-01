// Read and Update XMP Metadata in a PDF
//
// Demonstrates loading a PDF, binding it to Aspose.Pdf.Facades.PdfXmpMetadata, retrieving existing
// XMP values, adding a custom property, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // PdfXmpMetadata

class Program
{
    static void Main()
    {
        const string inputPath = "MinutesA.pdf";
        const string outputPath = "MinutesA_Updated.pdf";

        // Ensure the source PDF exists – create a minimal one if it does not.
        if (!File.Exists(inputPath))
        {
            var placeholder = new Document();
            placeholder.Pages.Add(); // add a blank page
            placeholder.Save(inputPath);
            Console.WriteLine($"Placeholder PDF created at '{inputPath}'.");
        }

        // Load the PDF document (required for binding XMP metadata via Facades)
        using (var pdfDoc = new Document(inputPath))
        {
            // Bind the PDF document to the XMP metadata handler
            var xmp = new PdfXmpMetadata();
            xmp.BindPdf(pdfDoc);

            // Retrieve existing XMP metadata values (title and creator) using TryGetValue
            if (xmp.TryGetValue("dc:title", out XmpValue titleVal))
                Console.WriteLine($"Existing Title  : {titleVal.ToStringValue()}");
            else
                Console.WriteLine("Title not found in XMP metadata.");

            if (xmp.TryGetValue("dc:creator", out XmpValue creatorVal))
                Console.WriteLine($"Existing Creator: {creatorVal.ToStringValue()}");
            else
                Console.WriteLine("Creator not found in XMP metadata.");

            // Register a custom namespace and add a new custom property
            xmp.RegisterNamespaceURI("my", "http://example.com/ns");
            xmp.Add("my:NewProperty", new XmpValue("Added by Aspose.Pdf.Facades"));

            // Save the updated PDF with the modified XMP metadata
            xmp.Save(outputPath);
            xmp.Close();
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
