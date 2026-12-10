// Create PDF with Mixed Embedded Fonts
//
// Demonstrates how to create a PDF, add a page, insert TextFragments using different fonts (Arial,
// Times New Roman, and a custom TrueType font), embed those fonts, and save the document as
// MixedFonts.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Output file path
        const string outputPath = "MixedFonts.pdf";

        // Ensure the output directory exists (handle possible null from GetDirectoryName)
        string fullPath = Path.GetFullPath(outputPath);
        string? outputDir = Path.GetDirectoryName(fullPath);
        // If GetDirectoryName returns null (e.g., when only a file name is supplied), use the current directory
        Directory.CreateDirectory(outputDir ?? ".");

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Load and embed the first font (Arial)
            Font arialFont = FontRepository.FindFont("Arial");
            if (arialFont != null)
                arialFont.IsEmbedded = true; // Ensure the font is embedded

            // Create a TextFragment with Arial font
            TextFragment tfArial = new TextFragment("This text uses Arial font.");
            tfArial.TextState.Font = arialFont;
            tfArial.TextState.FontSize = 14F;
            tfArial.Position = new Position(50, 750); // Position on the page
            page.Paragraphs.Add(tfArial);

            // Load and embed the second font (Times New Roman)
            Font timesFont = FontRepository.FindFont("Times New Roman");
            if (timesFont != null)
                timesFont.IsEmbedded = true; // Ensure the font is embedded

            // Create a TextFragment with Times New Roman font
            TextFragment tfTimes = new TextFragment("This text uses Times New Roman font.");
            tfTimes.TextState.Font = timesFont;
            tfTimes.TextState.FontSize = 14F;
            tfTimes.Position = new Position(50, 720);
            page.Paragraphs.Add(tfTimes);

            // Load and embed a custom TrueType font (e.g., Calibri)
            // Adjust the path to point to an existing .ttf file on your system
            string customFontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "calibri.ttf");
            if (File.Exists(customFontPath))
            {
                // Use OpenFont to load a font from a file path
                Font calibriFont = FontRepository.OpenFont(customFontPath);
                if (calibriFont != null)
                    calibriFont.IsEmbedded = true;

                TextFragment tfCustom = new TextFragment("This text uses Calibri (custom embedded) font.");
                tfCustom.TextState.Font = calibriFont;
                tfCustom.TextState.FontSize = 14F;
                tfCustom.Position = new Position(50, 690);
                page.Paragraphs.Add(tfCustom);
            }

            // Save the document as a PDF (no SaveOptions needed for PDF format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with mixed embedded fonts saved to '{outputPath}'.");
    }
}
