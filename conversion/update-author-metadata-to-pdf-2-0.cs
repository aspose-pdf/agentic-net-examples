// Move Author to XMP and Save as PDF 2.0
//
// Shows how to update the deprecated Author field, transfer it to XMP dc:creator metadata, convert
// the document to PDF 2.0, and save the result.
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
        const string outputPath = "AuthorDeprecatedToXmp.pdf";
        const string conversionLog = "conversion_log.xml"; // temporary log for Convert()

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Update the deprecated Author field
            const string newAuthor = "New Author Name";
            doc.Info.Author = newAuthor;

            // Move the Author value into XMP metadata (dc:creator) and clear the deprecated field
            // Register the Dublin Core namespace if it is not already present
            doc.Metadata.RegisterNamespaceUri("dc", "http://purl.org/dc/elements/1.1/");
            // XMP expects an array for dc:creator, but a simple string works as well – Aspose.Pdf will handle conversion
            doc.Metadata["dc:creator"] = newAuthor;
            // Clear the deprecated field so that only XMP holds the value
            doc.Info.Author = null;

            // Convert the document to PDF 2.0 (the Document.Version property is read‑only)
            // The Convert method creates a new PDF version while preserving the content.
            doc.Convert(conversionLog, PdfFormat.v_2_0, ConvertErrorAction.Delete);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        // Optional: clean up the temporary conversion log file
        if (File.Exists(conversionLog))
        {
            try { File.Delete(conversionLog); } catch { /* ignore */ }
        }

        Console.WriteLine($"Saved updated PDF to '{outputPath}'.");
    }
}
