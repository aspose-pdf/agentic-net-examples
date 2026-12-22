// Extract PDF Page Dimensions and Table Count to CSV
//
// The example loads a PDF, iterates through each page to obtain its width and height, counts the
// tables on the page using TableAbsorber, and writes these details to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.Text; // Added for TableAbsorber

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string csvPath   = "pages_info.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Prepare CSV content with header
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("PageNumber,Width,Height,TableCount");

            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                double width  = page.PageInfo.Width;
                double height = page.PageInfo.Height;

                // Use TableAbsorber to count tables on the current page
                var absorber = new TableAbsorber();
                absorber.Visit(page);
                int tableCount = absorber.TableList.Count;

                sb.AppendLine($"{i},{width},{height},{tableCount}");
            }

            // Write CSV to disk
            File.WriteAllText(csvPath, sb.ToString());
            Console.WriteLine($"CSV written to '{csvPath}'.");
        }
    }
}
