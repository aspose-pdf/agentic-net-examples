// Add Custom TabStops to a TextFragment
//
// Loads an existing PDF, creates a TextFragment with custom TabStops to align tab‑separated
// columns, places it on a page, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_tabstops.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Define custom tab stop positions (in points)
        // Example: three tab stops at 100, 200, and 300 points from the left margin
        TabStops customTabs = new TabStops();
        customTabs.Add(new TabStop(100));
        customTabs.Add(new TabStop(200));
        customTabs.Add(new TabStop(300));

        // Load the PDF, add a TextFragment that uses the custom TabStops, and save
        using (Document doc = new Document(inputPath))
        {
            // Ensure there is at least one page
            Page page = doc.Pages[1];

            // Text containing tab characters to align using the defined stops
            string text = "Column1\tColumn2\tColumn3";

            // Supply the TabStops to the TextFragment constructor
            TextFragment tf = new TextFragment(text, customTabs);

            // Position the fragment on the page (optional)
            tf.Position = new Position(50, 750);

            // Add the fragment to the page
            page.Paragraphs.Add(tf);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}