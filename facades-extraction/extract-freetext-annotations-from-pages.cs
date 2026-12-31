// Extract FreeText Annotations from PDF Pages 2‑4
//
// Demonstrates how to load a PDF with Aspose.Pdf, iterate pages 2 to 4, extract the contents of
// FreeText annotations, and write them to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "FreeText_2_4.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document using Aspose.Pdf.Document (the core API)
        Document pdfDocument = new Document(inputPath);

        // Ensure the requested page range is within the document bounds
        int startPage = 2; // 1‑based index as required by Aspose.Pdf
        int endPage   = 4;
        endPage = Math.Min(endPage, pdfDocument.Pages.Count);

        // Open the output file for writing the extracted FreeText annotation contents
        using (StreamWriter writer = new StreamWriter(outputPath, false))
        {
            // Iterate over the desired pages
            for (int pageNumber = startPage; pageNumber <= endPage; pageNumber++)
            {
                Page page = pdfDocument.Pages[pageNumber];

                // Each page may contain a collection of annotations
                foreach (Annotation annotation in page.Annotations)
                {
                    // We are interested only in FreeText annotations
                    if (annotation is FreeTextAnnotation freeText)
                    {
                        // The textual content of a FreeText annotation is stored in the "Contents" property
                        writer.WriteLine(freeText.Contents);
                    }
                }
            }
        }

        Console.WriteLine($"FreeText annotations from pages {startPage}-{endPage} saved to '{outputPath}'.");
    }
}
