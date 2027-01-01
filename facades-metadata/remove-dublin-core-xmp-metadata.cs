// Remove Unwanted XMP Metadata from PDF
//
// Demonstrates how to load a PDF, bind it to the XMP metadata handler, delete specific XMP entries,
// and save the cleaned document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "cleaned_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the PDF file to the XMP metadata handler.
            using (PdfXmpMetadata xmp = new PdfXmpMetadata())
            {
                xmp.BindPdf(inputPath);

                // Define the XMP entry names that should be removed.
                // These are custom keys (namespace:property) – removal is done via Remove(string).
                string[] entriesToRemove = new string[]
                {
                    "dc:creator",
                    "xmp:CreateDate",
                    "pdf:Producer"
                };

                // Remove each unwanted entry if it exists.
                foreach (string entry in entriesToRemove)
                {
                    // PdfXmpMetadata.Remove(string) silently does nothing if the key is absent.
                    xmp.Remove(entry);
                }

                // Save the PDF with the cleaned XMP metadata.
                xmp.Save(outputPath);
            }

            Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}
