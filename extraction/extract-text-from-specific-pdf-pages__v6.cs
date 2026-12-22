// Extract Text from Specific PDF Pages
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting the text from pages 18 and 19 using
// TextAbsorber, and saving the combined result to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // TextAbsorber will collect text from the specified pages
            TextAbsorber absorber = new TextAbsorber();

            // Pages are 1‑based; extract pages 18 and 19
            for (int pageNum = 18; pageNum <= 19; pageNum++)
            {
                // Ensure the page exists before accessing it
                if (pageNum <= doc.Pages.Count)
                {
                    doc.Pages[pageNum].Accept(absorber);
                }
                else
                {
                    Console.Error.WriteLine($"Page {pageNum} does not exist in the document.");
                }
            }

            // Write the combined extracted text to a text file
            File.WriteAllText(outputPath, absorber.Text);
        }

        Console.WriteLine($"Extracted text from pages 18‑19 saved to '{outputPath}'.");
    }
}