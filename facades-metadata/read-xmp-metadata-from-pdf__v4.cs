// Extract XMP Metadata from PDF and Save to Text
//
// Shows how to bind a PDF with Aspose.Pdf.Facades.PdfXmpMetadata, read common XMP properties
// (title, creator, description) and write the values to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf; // for XmpValue

class Program
{
    static void Main()
    {
        const string pdfPath = "DetailsA.pdf";
        const string txtPath = "DetailsA_Meta.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {pdfPath}");
            return;
        }

        // Bind the PDF with XMP metadata and read properties
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            // Load the PDF into the XMP metadata handler
            xmp.BindPdf(pdfPath);

            // Retrieve three common XMP properties using TryGetValue
            string title = string.Empty;
            string creator = string.Empty;
            string description = string.Empty;

            if (xmp.TryGetValue("dc:title", out XmpValue titleVal))
                title = titleVal.ToStringValue();

            if (xmp.TryGetValue("dc:creator", out XmpValue creatorVal))
                creator = creatorVal.ToStringValue();

            if (xmp.TryGetValue("dc:description", out XmpValue descVal))
                description = descVal.ToStringValue();

            // Write the retrieved values to a text file
            try
            {
                using (StreamWriter writer = new StreamWriter(txtPath, false))
                {
                    writer.WriteLine($"Title: {title}");
                    writer.WriteLine($"Creator: {creator}");
                    writer.WriteLine($"Description: {description}");
                }

                Console.WriteLine($"Metadata extracted to '{txtPath}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to write metadata file: {ex.Message}");
            }
        }
    }
}
