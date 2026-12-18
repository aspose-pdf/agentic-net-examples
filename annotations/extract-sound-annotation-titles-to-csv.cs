// Extract Sound Annotation Titles from PDF Page to CSV
//
// Loads a PDF, retrieves all SoundAnnotation objects on page 5, and writes their titles into a CSV
// file.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string csvPath = "sound_titles.csv";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Ensure the document has at least 5 pages (pages are 1‑based)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document has fewer than 5 pages.");
                return;
            }

            // Retrieve page 5
            Page page5 = doc.Pages[5];

            // Open a StreamWriter for the CSV output
            using (StreamWriter writer = new StreamWriter(csvPath, false))
            {
                // Write CSV header (optional)
                writer.WriteLine("Title");

                // Iterate over all annotations on page 5
                foreach (Annotation annotation in page5.Annotations)
                {
                    // Filter only SoundAnnotation objects
                    if (annotation is SoundAnnotation soundAnno)
                    {
                        // Write the title to the CSV (escape commas if needed)
                        string title = soundAnno.Title ?? string.Empty;
                        // Simple CSV escaping for commas and quotes
                        if (title.Contains(",") || title.Contains("\""))
                        {
                            title = $"\"{title.Replace("\"", "\"\"")}\"";
                        }
                        writer.WriteLine(title);
                    }
                }
            }
        }

        Console.WriteLine($"Sound annotation titles from page 5 have been written to '{csvPath}'.");
    }
}