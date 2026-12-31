// Extract FreeText Annotations from the Last Five PDF Pages
//
// Shows how to load a PDF with Aspose.Pdf, iterate over the last five pages, collect FreeText
// annotation contents, and write them to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "LastFiveFreeText.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the document to access pages and annotations.
            using (Document doc = new Document(inputPdf))
            {
                int totalPages = doc.Pages.Count;

                // Determine the range for the last five pages (1‑based indexing).
                int startPage = Math.Max(1, totalPages - 4);
                int endPage   = totalPages;

                StringBuilder sb = new StringBuilder();

                // Iterate over the selected pages.
                for (int pageNum = startPage; pageNum <= endPage; pageNum++)
                {
                    Page page = doc.Pages[pageNum];

                    // Examine each annotation on the page.
                    foreach (Annotation annotation in page.Annotations)
                    {
                        // Filter FreeText annotations.
                        if (annotation is FreeTextAnnotation freeText)
                        {
                            // Append page number and annotation contents to the output.
                            sb.AppendLine($"Page {pageNum}: {freeText.Contents}");
                        }
                    }
                }

                // Write all collected FreeText annotation texts to the text file.
                File.WriteAllText(outputTxt, sb.ToString());
            }

            Console.WriteLine($"FreeText annotations from the last five pages saved to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
