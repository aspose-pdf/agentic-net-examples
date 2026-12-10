// Copy XMP dc:title to PDF Document Title
//
// Shows how to read the XMP dc:title metadata from a PDF, assign it to the document's Info.Title
// property, and save the updated file.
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
        const string outputPath = "TitleCopiedFromXmp.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // XMP dc:title is stored in the native XMP metadata dictionary.
            // The dictionary holds XmpValue objects, not plain strings.
            if (doc.Metadata != null &&
                doc.Metadata.TryGetValue("dc:title", out XmpValue xmpTitle) &&
                xmpTitle != null)
            {
                // Convert the XmpValue to its string representation and copy it to the Info dictionary.
                doc.Info.Title = xmpTitle.ToStringValue();
            }
            else
            {
                Console.WriteLine("No XMP dc:title found in the document.");
            }

            // Save the modified PDF (PDF format is the default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}'.");
    }
}
