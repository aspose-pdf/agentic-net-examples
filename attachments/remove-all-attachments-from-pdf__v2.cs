// Remove All Attachments from a PDF
//
// Shows how to load a PDF with Aspose.Pdf, enumerate and delete every embedded file attachment, and
// save the cleaned document.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Remove all embedded files (attachments)
                // EmbeddedFiles.Delete expects the attachment name (string), not an index.
                // Collect the names first to avoid modifying the collection while iterating.
                var names = new System.Collections.Generic.List<string>();
                for (int i = 1; i <= doc.EmbeddedFiles.Count; i++)
                {
                    names.Add(doc.EmbeddedFiles[i].Name);
                }
                foreach (var name in names)
                {
                    doc.EmbeddedFiles.Delete(name);
                }

                // Save the cleaned PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
