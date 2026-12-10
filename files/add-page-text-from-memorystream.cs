// Add Page and Text to PDF from MemoryStream
//
// Demonstrates loading a PDF from a MemoryStream, adding a new blank page, inserting the text "Only
// Stream", and saving the result as a new file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Path to the source PDF file
        const string sourcePath = "Sample53.pdf";
        // Path for the output PDF file
        const string outputPath = "StreamOnly.pdf";

        // Ensure the source file exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the PDF into a MemoryStream
        using (FileStream fileStream = File.OpenRead(sourcePath))
        using (MemoryStream memoryStream = new MemoryStream())
        {
            fileStream.CopyTo(memoryStream);
            memoryStream.Position = 0; // reset position for reading

            // Open the PDF document from the MemoryStream
            using (Document doc = new Document(memoryStream))
            {
                // Add a new blank page (pages are 1‑based)
                Page newPage = doc.Pages.Add();

                // Insert the text "Only Stream" onto the new page
                TextFragment tf = new TextFragment("Only Stream");
                newPage.Paragraphs.Add(tf);

                // Save the modified document to a file
                doc.Save(outputPath);
            }
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}