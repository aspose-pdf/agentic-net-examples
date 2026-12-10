// Create PDF with Two Pages and Add Text
//
// Demonstrates how to create a PDF document, add two pages, place the text "Left" on the first page
// and "Right" on the second page, and save the file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Output file path
        const string outputPath = "LeftRight.pdf";

        // Ensure the output directory exists
        string outputDir = Path.GetDirectoryName(Path.GetFullPath(outputPath));
        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document and ensure it starts empty
        using (Document doc = new Document())
        {
            // Remove any default page that may exist
            doc.Pages.Clear();

            // Add first page and insert the text "Left"
            Page leftPage = doc.Pages.Add();
            TextFragment leftText = new TextFragment("Left");
            leftPage.Paragraphs.Add(leftText);

            // Add second page and insert the text "Right"
            Page rightPage = doc.Pages.Add();
            TextFragment rightText = new TextFragment("Right");
            rightPage.Paragraphs.Add(rightText);

            // Save the document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created and saved to '{outputPath}'.");
    }
}