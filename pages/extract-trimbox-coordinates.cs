// Extract TrimBox Coordinates from PDF Pages
//
// Loads a PDF, iterates through each page, writes the TrimBox (or fallback MediaBox) coordinates to
// a markdown file, and saves the PDF unchanged.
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
        const string outputPdfPath = "output.pdf";
        const string markdownPath = "pages_trimbox.md";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create/overwrite the markdown file
            using (StreamWriter writer = new StreamWriter(markdownPath, false))
            {
                writer.WriteLine("# PDF TrimBox Coordinates");
                writer.WriteLine();

                // Pages are 1‑based in Aspose.Pdf
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];

                    // TrimBox may be null; fall back to MediaBox if needed
                    Aspose.Pdf.Rectangle trim = page.TrimBox ?? page.MediaBox;

                    writer.WriteLine($"## Page {i}");
                    writer.WriteLine($"- Lower‑Left X: {trim.LLX}");
                    writer.WriteLine($"- Lower‑Left Y: {trim.LLY}");
                    writer.WriteLine($"- Upper‑Right X: {trim.URX}");
                    writer.WriteLine($"- Upper‑Right Y: {trim.URY}");
                    writer.WriteLine();
                }
            }

            // Save the (unchanged) PDF to a new file
            doc.Save(outputPdfPath);
        }

        Console.WriteLine("TrimBox data written to markdown and PDF saved.");
    }
}