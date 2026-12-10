// Copy XMP Custom Entry to PDF Title
//
// Loads a PDF, reads a custom XMP metadata entry named "proj:id", copies its value to the
// document's Title property, and saves the result as a new file.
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
        const string outputPath = "IdToTitle.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the custom XMP entry "proj:id" if it exists
            string projId = null;
            if (doc.Metadata != null && doc.Metadata.TryGetValue("proj:id", out XmpValue xmpValue))
            {
                // XmpValue may be null, so use the safe navigation operator
                projId = xmpValue?.ToString();
            }

            if (!string.IsNullOrEmpty(projId))
            {
                // Duplicate the XMP value into the document title
                doc.Info.Title = projId;
            }
            else
            {
                Console.Error.WriteLine("Custom XMP entry 'proj:id' not found.");
            }

            // Save the modified PDF (metadata is preserved automatically)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}' with Title set from XMP 'proj:id'.");
    }
}
