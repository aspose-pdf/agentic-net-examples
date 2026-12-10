// Add HTML Header to Each PDF Page
//
// Loads a PDF, creates an HTML fragment with custom styling, inserts it as a header on every page,
// and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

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

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // HTML fragment to be used as a header on each page.
                // Custom styling is defined via inline CSS.
                string htmlHeader = "<div style=\"font-family:Arial; font-size:14pt; color:#336699; text-align:center; margin-bottom:10pt;\">My Custom Header</div>";

                // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];

                    // Create an HtmlFragment from the HTML string
                    HtmlFragment headerFragment = new HtmlFragment(htmlHeader);

                    // Insert the fragment at the beginning of the page's content
                    page.Paragraphs.Insert(0, headerFragment);
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved to '{outputPath}'.");
        }
        // HTML rendering relies on GDI+ and is Windows‑only
        catch (TypeInitializationException)
        {
            Console.WriteLine("HTML rendering requires Windows (GDI+). Operation skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}