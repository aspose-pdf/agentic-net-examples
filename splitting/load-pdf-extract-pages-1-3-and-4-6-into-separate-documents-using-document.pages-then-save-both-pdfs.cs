// Load Pdf Extract Pages 1 3 And 4 6 Into Separate Documents Using Document.Pages Then Save Both
// Pdfs
//
// Aspose.PDF for .NET 26.11.0 example (Splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath1 = "output_1_3.pdf";
        const string outputPath2 = "output_4_6.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF once
        using (Document sourceDoc = new Document(inputPath))
        {
            // Create first output document for pages 1‑3
            using (Document docPart1 = new Document())
            {
                // Pages are 1‑based; copy pages 1, 2, 3
                for (int i = 1; i <= 3 && i <= sourceDoc.Pages.Count; i++)
                {
                    docPart1.Pages.Add(sourceDoc.Pages[i]);
                }

                docPart1.Save(outputPath1); // Save as PDF
            }

            // Create second output document for pages 4‑6
            using (Document docPart2 = new Document())
            {
                // Copy pages 4, 5, 6 if they exist
                for (int i = 4; i <= 6 && i <= sourceDoc.Pages.Count; i++)
                {
                    docPart2.Pages.Add(sourceDoc.Pages[i]);
                }

                docPart2.Save(outputPath2); // Save as PDF
            }
        }

        Console.WriteLine($"Pages 1‑3 saved to '{outputPath1}'.");
        Console.WriteLine($"Pages 4‑6 saved to '{outputPath2}'.");
    }
}