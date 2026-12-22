// Load the PDF, extract superscript and subscript text from every page, and save to a single txt
// file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "extracted.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        var sb = new StringBuilder();

        // Load PDF with deterministic disposal
        using (var pdfDoc = new Document(inputPdfPath))
        {
            // Iterate through all pages (1‑based index)
            for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
            {
                Page page = pdfDoc.Pages[pageNum];

                // Use TextFragmentAbsorber to get fragments with formatting info
                var absorber = new TextFragmentAbsorber();
                absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);
                page.Accept(absorber);

                // Gather fragments for baseline reference calculations
                var fragments = absorber.TextFragments;
                if (fragments == null || fragments.Count == 0)
                    continue;

                // Determine the typical (largest) font size on the page – used as a baseline reference
                double maxFontSize = 0;
                foreach (TextFragment f in fragments)
                {
                    if (f.TextState.FontSize > maxFontSize)
                        maxFontSize = f.TextState.FontSize;
                }

                // Compute average baseline (LLY) for fragments that use the max font size (assumed to be normal text)
                double baselineSum = 0;
                int baselineCount = 0;
                foreach (TextFragment f in fragments)
                {
                    if (Math.Abs(f.TextState.FontSize - maxFontSize) < 0.1) // tolerance
                    {
                        baselineSum += f.Rectangle.LLY;
                        baselineCount++;
                    }
                }
                double avgBaseline = baselineCount > 0 ? baselineSum / baselineCount : 0;

                // Thresholds for detecting superscript / subscript
                double sizeThreshold = maxFontSize * 0.8; // smaller than 80% of max size
                double baselineOffset = maxFontSize * 0.2; // 20% of max size up/down

                foreach (TextFragment fragment in fragments)
                {
                    bool isSmall = fragment.TextState.FontSize < sizeThreshold;
                    if (!isSmall)
                        continue; // not a candidate for superscript/subscript

                    double fragmentBaseline = fragment.Rectangle.LLY;
                    bool isSuperscript = fragmentBaseline > avgBaseline + baselineOffset;
                    bool isSubscript = fragmentBaseline < avgBaseline - baselineOffset;

                    if (isSuperscript || isSubscript)
                    {
                        string type = isSuperscript ? "Superscript" : "Subscript";
                        sb.AppendLine($"Page {pageNum} [{type}]: {fragment.Text}");
                    }
                }
            }
        }

        // Write results to a single UTF‑8 text file
        File.WriteAllText(outputTxtPath, sb.ToString(), Encoding.UTF8);
        Console.WriteLine($"Extraction complete. Results saved to '{outputTxtPath}'.");
    }
}
