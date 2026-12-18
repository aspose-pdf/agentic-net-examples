// Change StrikeOut Annotation Color to Red on Page 9
//
// Demonstrates loading a PDF, locating all StrikeOut annotations on the ninth page, changing their
// color to red, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "StrikesUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 9 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The document contains fewer than 9 pages.");
                return;
            }

            // Retrieve page 9
            Page page = doc.Pages[9];

            // Find all StrikeOutAnnotation objects on the page and set their color to red
            foreach (Annotation annot in page.Annotations)
            {
                if (annot is StrikeOutAnnotation strike)
                {
                    // Use Aspose.Pdf.Color to avoid System.Drawing dependency
                    strike.Color = Aspose.Pdf.Color.Red;
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}