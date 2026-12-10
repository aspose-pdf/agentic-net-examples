// Add Empty Page with TrimBox from Existing Page and Delete Source Page
//
// Shows how to append an empty page, copy the TrimBox from page 11 to it, then remove the original
// page and save both the intermediate and final PDFs.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputWithNewPage = "output_with_new_page.pdf";
        const string outputFinal = "output_final.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Verify that page 11 exists (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 11)
                {
                    Console.Error.WriteLine("The document contains fewer than 11 pages.");
                    return;
                }

                // Add an empty page at the end of the document
                Page newPage = doc.Pages.Add();

                // Copy the TrimBox from page 11 to the newly added page
                // Create a new Rectangle instance to avoid sharing the same object reference
                newPage.TrimBox = new Aspose.Pdf.Rectangle(
                    doc.Pages[11].TrimBox.LLX,
                    doc.Pages[11].TrimBox.LLY,
                    doc.Pages[11].TrimBox.URX,
                    doc.Pages[11].TrimBox.URY);

                // Save the PDF after adding the empty page (first output)
                doc.Save(outputWithNewPage);

                // Delete the original page 11
                doc.Pages.Delete(11);

                // Save the final PDF after the deletion (second output)
                doc.Save(outputFinal);
            }

            Console.WriteLine($"Intermediate PDF saved as: {outputWithNewPage}");
            Console.WriteLine($"Final PDF saved as: {outputFinal}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}