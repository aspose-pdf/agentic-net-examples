using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "InputP.pdf";
        const string outputPath = "PageOnlyAdd.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add first new page (pages are 1‑based, but Add() appends at the end)
            Page firstNewPage = doc.Pages.Add();

            // Insert the required text on the newly added page
            TextFragment tf = new TextFragment("Initial Insert");
            firstNewPage.Paragraphs.Add(tf);

            // Add a second new page without any content
            doc.Pages.Add();

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}'.");
    }
}