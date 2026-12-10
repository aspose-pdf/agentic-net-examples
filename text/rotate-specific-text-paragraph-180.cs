// Rotate Specific Text Paragraph in PDF by 180 Degrees
//
// Loads a PDF, finds the text paragraph containing "Terms and Conditions", sets its rotation to 180
// degrees, and saves the modified document.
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
        const string outputPath = "rotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Pages are 1‑based
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];
                    foreach (BaseParagraph paragraph in page.Paragraphs)
                    {
                        // In recent Aspose.Pdf versions the concrete text paragraph type is TextFragment
                        if (paragraph is TextFragment textFrag)
                        {
                            if (!string.IsNullOrEmpty(textFrag.Text) &&
                                textFrag.Text.Contains("Terms and Conditions"))
                            {
                                // Rotate the fragment 180 degrees using TextState
                                textFrag.TextState.Rotation = 180;
                            }
                        }
                    }
                }

                doc.Save(outputPath);
            }

            Console.WriteLine($"Rotated PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
