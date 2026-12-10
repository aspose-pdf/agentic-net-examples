// Prepend Prefix to PDF Title Metadata
//
// Demonstrates how to read a PDF's existing title, prepend a custom prefix, update both the Info
// dictionary and XMP dc:title metadata, and save the modified document.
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
        const string outputPath = "TitlePrepended.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Retrieve the existing title (may be null)
                string originalTitle = doc.Info.Title ?? string.Empty;

                // Prepend the required prefix
                string newTitle = "2024 - " + originalTitle;

                // Update the PDF Info dictionary
                doc.Info.Title = newTitle;

                // Update the XMP metadata (dc:title) using the native Metadata dictionary
                // The key format is "prefix:propertyName" – here "dc:title"
                doc.Metadata["dc:title"] = newTitle;

                // Save the modified document
                doc.Save(outputPath);
            }

            Console.WriteLine($"Title updated and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
