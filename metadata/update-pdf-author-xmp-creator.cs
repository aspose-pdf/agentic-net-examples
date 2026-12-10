// Update PDF Author and XMP Creator Metadata
//
// Shows how to set the PDF Info.Author property and the XMP dc:creator metadata field using
// Aspose.Pdf, then save the document, overwriting the original file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "ComplexMetadata.pdf";
        const string outputPath = "ComplexMetadata.pdf"; // overwrites original

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set the PDF Info author
            doc.Info.Author = "Research Dept";

            // Set the XMP dc:creator metadata directly via the Metadata dictionary
            // The value can be a plain string; Aspose.Pdf.Xmp namespace is not required.
            doc.Metadata["dc:creator"] = "Research Dept";

            // Save the document (overwrites the original file)
            doc.Save(outputPath);
        }

        Console.WriteLine("Author and XMP dc:creator metadata have been updated.");
    }
}
