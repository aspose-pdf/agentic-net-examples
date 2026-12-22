// Extract Superscript and Subscript Text from PDF Page
//
// Loads a PDF, extracts text fragments that are likely superscript or subscript on page three using
// a font‑size heuristic, and saves the collected text to a plain‑text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "extracted.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least three pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document does not contain a third page.");
                return;
            }

            // Create a TextFragmentAbsorber to capture text fragments with formatting info
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();

            // Extract fragments from page 3 (pages are 1‑based)
            doc.Pages[3].Accept(absorber);

            // Collect texts that are rendered as superscript or subscript.
            // Aspose.Pdf 26.x does not expose IsSuperscript/IsSubscript on TextFragmentState.
            // As a practical workaround, we treat fragments whose FontSize is smaller than the page's
            // default font size as potential superscript/subscript. This heuristic works for most PDFs.
            // You can adjust the threshold as needed.
            double defaultFontSize = GetPageDefaultFontSize(doc.Pages[3]);
            const double sizeThresholdFactor = 0.8; // fragments smaller than 80% of default are considered

            List<string> extractedLines = new List<string>();

            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Heuristic: smaller font size indicates superscript/subscript
                if (fragment.TextState.FontSize < defaultFontSize * sizeThresholdFactor)
                {
                    extractedLines.Add(fragment.Text);
                }
            }

            // Write the collected texts to a plain‑text file
            File.WriteAllText(outputPath, string.Join(Environment.NewLine, extractedLines));
        }

        Console.WriteLine($"Extraction completed. Results saved to '{outputPath}'.");
    }

    /// <summary>
    /// Attempts to determine a reasonable default font size for a page.
    /// It scans the first 10 text fragments and returns the most common font size.
    /// If no fragments are found, a fallback of 12 points is used.
    /// </summary>
    private static double GetPageDefaultFontSize(Page page)
    {
        TextFragmentAbsorber tempAbsorber = new TextFragmentAbsorber();
        page.Accept(tempAbsorber);
        var sizeCounts = new Dictionary<double, int>();
        int examined = 0;
        foreach (TextFragment tf in tempAbsorber.TextFragments)
        {
            double size = tf.TextState.FontSize;
            if (!sizeCounts.ContainsKey(size))
                sizeCounts[size] = 0;
            sizeCounts[size]++;
            examined++;
            if (examined >= 10) break; // limit work for large pages
        }
        if (sizeCounts.Count == 0) return 12.0; // fallback
        // Return the font size with the highest occurrence
        double mostCommon = 0;
        int maxCount = -1;
        foreach (var kvp in sizeCounts)
        {
            if (kvp.Value > maxCount)
            {
                maxCount = kvp.Value;
                mostCommon = kvp.Key;
            }
        }
        return mostCommon;
    }
}
