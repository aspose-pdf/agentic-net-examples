// Extract Text from Link Annotations in PDF
//
// Loads a PDF, iterates through its pages to find LinkAnnotation objects, extracts the text inside
// each annotation's rectangle using TextAbsorber, and writes the results to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "extracted_links.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Open a StreamWriter to write extracted texts
            using (StreamWriter writer = new StreamWriter(outputTxt, false))
            {
                // Pages are 1‑based in Aspose.Pdf
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];

                    // Iterate all annotations on the page
                    foreach (Annotation annot in page.Annotations)
                    {
                        // Process only LinkAnnotation objects
                        if (annot is LinkAnnotation link)
                        {
                            // The bounding rectangle of a link annotation is available via the Rect property
                            Aspose.Pdf.Rectangle rect = link.Rect;

                            // Configure TextAbsorber to extract text only inside the rectangle
                            TextAbsorber absorber = new TextAbsorber();
                            absorber.TextSearchOptions = new TextSearchOptions(rect);

                            // Apply absorber to the page
                            page.Accept(absorber);

                            string extracted = absorber.Text?.Trim();
                            if (!string.IsNullOrEmpty(extracted))
                            {
                                writer.WriteLine($"Page {i}, Link at [{rect.LLX}, {rect.LLY}, {rect.URX}, {rect.URY}]:");
                                writer.WriteLine(extracted);
                                writer.WriteLine(); // separate entries
                            }
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Link annotation texts saved to '{outputTxt}'.");
    }
}
