using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "Sample58.pdf";
        const string outputPath = "SampleNoteConclusion.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the existing PDF document
        using (Document doc = new Document(inputPath))
        {
            // Add a new page for the "Note"
            Page notePage = doc.Pages.Add();

            // Create a text fragment with the word "Note"
            TextFragment noteFragment = new TextFragment("Note")
            {
                // Position the text near the top-left of the page
                Position = new Position(100, 700)
            };
            notePage.Paragraphs.Add(noteFragment);

            // Add another new page for the "Conclusion"
            Page conclusionPage = doc.Pages.Add();

            // Create a text fragment with the word "Conclusion"
            TextFragment conclusionFragment = new TextFragment("Conclusion")
            {
                Position = new Position(100, 700)
            };
            conclusionPage.Paragraphs.Add(conclusionFragment);

            // Save the modified PDF to the specified output file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved as '{outputPath}'.");
    }
}