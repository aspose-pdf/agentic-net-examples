// Append "(Reviewed)" to PDF Creator Metadata
//
// Demonstrates how to read the existing Creator value from a PDF, append a "(Reviewed)" suffix,
// update both the standard PDF Info field and the XMP dc:creator metadata, and save the modified
// document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "CreatorAppended.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Retrieve the existing Creator value from the document info
            string creator = doc.Info.Creator ?? string.Empty;

            // Append the "(Reviewed)" suffix
            string newCreator = creator + " (Reviewed)";

            // Update the standard PDF Info field
            doc.Info.Creator = newCreator;

            // Update XMP metadata (dc:creator) via the Document.Metadata dictionary
            // Aspose.Pdf automatically handles the required namespace for the "dc" prefix.
            doc.Metadata["dc:creator"] = newCreator;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Creator updated and saved to '{outputPath}'.");
    }
}
