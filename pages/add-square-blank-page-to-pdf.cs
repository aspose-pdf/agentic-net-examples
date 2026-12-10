using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "SquareBlank.pdf";

        // If the source PDF does not exist, create an empty one first.
        if (!File.Exists(inputPath))
        {
            using (Document emptyDoc = new Document())
            {
                emptyDoc.Save(inputPath);
            }
        }

        // Open the existing PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Add a new page to the document.
            Page newPage = doc.Pages.Add();

            // Set the new page size to 400 × 400 points.
            newPage.SetPageSize(400, 400);

            // Save the updated document as SquareBlank.pdf.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved square blank PDF to '{outputPath}'.");
    }
}