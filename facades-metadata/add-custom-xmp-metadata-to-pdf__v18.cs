// Add Custom XMP Metadata to PDF
//
// Shows how to bind a PDF with PdfXmpMetadata, register a custom namespace, add and retrieve a
// custom XMP property, and save the updated PDF.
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
        const string inputPath = "ProposalB.pdf";
        const string outputPath = "ProposalB_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create the XMP metadata facade and bind the PDF
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPath);

            // Define a custom namespace URI and register a prefix for it
            string customNamespace = "http://example.com/customns/";
            string prefix = "ex"; // any short prefix you like
            xmp.RegisterNamespaceURI(prefix, customNamespace);

            // Add a new custom XMP property (key: ex:ProjectID, value: 12345)
            string qualifiedKey = $"{prefix}:ProjectID";
            xmp.Add(qualifiedKey, new XmpValue("12345"));

            // Retrieve the property to verify it was added
            string retrievedValue = null;
            if (xmp.TryGetValue(qualifiedKey, out XmpValue val))
            {
                retrievedValue = val.ToStringValue();
            }
            Console.WriteLine($"Retrieved XMP property: ProjectID = {retrievedValue}");

            // Save the PDF with the updated XMP metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"PDF with updated metadata saved as '{outputPath}'.");
    }
}
