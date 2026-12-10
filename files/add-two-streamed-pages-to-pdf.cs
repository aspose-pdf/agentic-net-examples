// Add Two Streamed Pages to a PDF
//
// Demonstrates loading a PDF from a MemoryStream, adding two new pages, inserting text on each
// page, and saving the result as a new PDF file.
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
        const string sourcePath = "Sample65.pdf";
        const string outputPath = "StreamedTwoPages.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the PDF from a memory stream
        using (FileStream fileStream = File.OpenRead(sourcePath))
        using (MemoryStream ms = new MemoryStream())
        {
            fileStream.CopyTo(ms);
            ms.Position = 0; // reset stream position before loading

            using (Document doc = new Document(ms))
            {
                // Add first new page (pages are 1‑based)
                Page firstPage = doc.Pages.Add();
                TextFragment tf1 = new TextFragment("First Streamed");
                firstPage.Paragraphs.Add(tf1);

                // Add second new page
                Page secondPage = doc.Pages.Add();
                TextFragment tf2 = new TextFragment("Second Streamed");
                secondPage.Paragraphs.Add(tf2);

                // Save the modified PDF
                doc.Save(outputPath);
            }
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}