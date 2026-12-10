// Extract XMP Metadata from PDF and Save to Text
//
// Shows how to bind a PDF to a PdfXmpMetadata object, read XMP properties such as title and
// creator, and write the values to a text file.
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
        const string pdfPath = "SummaryA.pdf";
        const string txtPath = "SummaryA_Meta.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {pdfPath}");
            return;
        }

        // Bind the PDF to a PdfXmpMetadata object to access XMP metadata.
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            // Load the PDF file.
            xmp.BindPdf(pdfPath);

            // Retrieve two XMP properties using TryGetValue.
            string title = string.Empty;
            string creator = string.Empty;

            if (xmp.TryGetValue("dc:title", out XmpValue titleVal))
                title = titleVal.ToStringValue();

            if (xmp.TryGetValue("dc:creator", out XmpValue creatorVal))
                creator = creatorVal.ToStringValue();

            // Prepare the output content.
            string output = $"Title: {title}{Environment.NewLine}Creator: {creator}{Environment.NewLine}";

            // Write the metadata values to a text file.
            try
            {
                File.WriteAllText(txtPath, output);
                Console.WriteLine($"Metadata written to '{txtPath}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to write metadata file: {ex.Message}");
            }
        }
    }
}
