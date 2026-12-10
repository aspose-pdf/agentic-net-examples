using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "Standalone.pdf";

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add a new page (the document already contains one page by default)
            Page newPage = doc.Pages.Add();

            // Create a text fragment with the desired content
            TextFragment text = new TextFragment("Standalone Text");

            // Insert the text fragment into the new page
            newPage.Paragraphs.Add(text);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to {outputPath}");
    }
}