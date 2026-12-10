using System;
using System.IO;
using Aspose.Pdf.Facades; // PdfXmpMetadata lives here

class Program
{
    static void Main()
    {
        const string inputPath  = "DocumentA.pdf";
        const string outputPath = "DocumentA_TwoMeta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Create an XMP metadata handler (Facades API)
            using (PdfXmpMetadata xmp = new PdfXmpMetadata())
            {
                // Bind the existing PDF document to the XMP handler
                xmp.BindPdf(inputPath);

                // Register the Dublin Core namespace (dc) – required for custom dc:* properties
                xmp.RegisterNamespaceURI("dc", "http://purl.org/dc/elements/1.1/");

                // Add two custom XMP metadata properties. The Add method accepts a string value directly.
                xmp.Add("dc:title",   "Sample Document Title");
                xmp.Add("dc:creator", "John Doe");

                // Save the PDF with the new metadata
                xmp.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with metadata: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
