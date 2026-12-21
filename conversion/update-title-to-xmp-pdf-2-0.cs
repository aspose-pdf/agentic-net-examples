// Move Deprecated Title to XMP and Save as PDF 2.0
//
// The example updates the document's Title metadata, moves the deprecated Title field into XMP
// using the Dublin Core namespace, converts the file to PDF 2.0, and saves the result.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "TitleDeprecatedToXmp.pdf";
        const string logPath = "conversion_log.xml"; // temporary conversion log

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Update the title metadata (deprecated field)
            doc.Info.Title = "Updated Title";

            // Move the deprecated Title field to XMP metadata
            // Register the Dublin Core namespace and set the XMP title property
            doc.Metadata.RegisterNamespaceUri("dc", "http://purl.org/dc/elements/1.1/");
            doc.Metadata["dc:title"] = "Updated Title";

            // Optionally clear the deprecated field after moving it to XMP
            doc.Info.Title = null;

            // Convert the document to PDF 2.0 (the only way to set the version in the core API)
            doc.Convert(logPath, PdfFormat.v_2_0, ConvertErrorAction.Delete);

            // Save the updated document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with updated title and XMP metadata to '{outputPath}'.");
    }
}