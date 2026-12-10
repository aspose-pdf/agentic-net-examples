// Add TextFragment with Line Break to PDF
//
// Shows how to load a PDF, insert a TextFragment containing a carriage‑return (\r) to start a new
// paragraph, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Create a TextFragment that contains a carriage‑return line break.
            // The "\r" forces a line break, effectively starting a new paragraph.
            TextFragment fragment = new TextFragment("This is the first line.\rThis is the second line.");

            // Add the fragment to the page's paragraph collection.
            page.Paragraphs.Add(fragment);

            // Save the modified PDF. No SaveOptions are needed for PDF output.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}