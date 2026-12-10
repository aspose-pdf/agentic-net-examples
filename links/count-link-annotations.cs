// Count Link Annotations in a PDF
//
// Loads a PDF, iterates through all pages, counts the LinkAnnotation objects, and writes the total
// count to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "link_annotation_count.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            int linkCount = 0;

            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate all annotations on the page and count LinkAnnotation instances
                foreach (Annotation annotation in page.Annotations)
                {
                    if (annotation is LinkAnnotation)
                        linkCount++;
                }
            }

            // Write the total count to a text file
            File.WriteAllText(outputTxtPath, linkCount.ToString());
            Console.WriteLine($"Total LinkAnnotations: {linkCount}");
            Console.WriteLine($"Count written to: {outputTxtPath}");
        }
    }
}