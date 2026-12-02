using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "Sample61.pdf";
        const string outputPath = "Sample61Added.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the existing PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Add a new blank page at the end of the document
                Page newPage = doc.Pages.Add();

                // Create a text fragment with the desired custom text
                TextFragment tf = new TextFragment("Custom Text");

                // Set position, font size, and color (using Aspose.Pdf.Color to avoid System.Drawing)
                tf.Position = new Position(100, 500); // X=100, Y=500 points from bottom-left
                tf.TextState.FontSize = 24;
                tf.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

                // Add the text fragment to the page's paragraph collection
                newPage.Paragraphs.Add(tf);

                // Save the modified document as a PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"File saved: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}