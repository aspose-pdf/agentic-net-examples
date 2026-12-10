// Add Local Hyperlink to PDF Using TextFragment and LinkAnnotation
//
// Demonstrates loading a PDF, creating a visible TextFragment hyperlink, attaching a LinkAnnotation
// with a GoToAction to page 15, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Annotations; // needed for LinkAnnotation and GoToAction

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Verify that page 15 exists (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 15)
                {
                    Console.Error.WriteLine("The document has fewer than 15 pages.");
                    return;
                }

                // Choose a page on which to place the hyperlink (page 1 in this example)
                Page targetPage = doc.Pages[1];

                // Create a text fragment that will serve as the visible hyperlink text
                TextFragment linkFragment = new TextFragment("Go to page 15");
                // Styling for visibility
                linkFragment.TextState.FontSize = 12;
                linkFragment.TextState.Underline = true; // Underline is a bool property
                linkFragment.TextState.ForegroundColor = Aspose.Pdf.Color.Blue;

                // Add the fragment to the chosen page's paragraph collection
                targetPage.Paragraphs.Add(linkFragment);

                // After the fragment is added it has a Rectangle that defines its position on the page.
                // Use that rectangle to create a LinkAnnotation that points to page 15.
                Aspose.Pdf.Rectangle linkRect = linkFragment.Rectangle;
                if (linkRect != null)
                {
                    LinkAnnotation linkAnnotation = new LinkAnnotation(targetPage, linkRect)
                    {
                        Action = new GoToAction(doc.Pages[15]) // local (internal) hyperlink to page 15
                    };
                    targetPage.Annotations.Add(linkAnnotation);
                }
                else
                {
                    // Fallback: define a simple rectangle if the fragment rectangle is not available.
                    // This ensures the code still works even in edge cases.
                    var fallbackRect = new Aspose.Pdf.Rectangle(100, 700, 300, 720);
                    var linkAnnotation = new LinkAnnotation(targetPage, fallbackRect)
                    {
                        Action = new GoToAction(doc.Pages[15])
                    };
                    targetPage.Annotations.Add(linkAnnotation);
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
