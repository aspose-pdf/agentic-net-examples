using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "TwoBlankSized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Open the existing PDF inside a using block for proper disposal
            using (Document doc = new Document(inputPath))
            {
                // Add a new blank page to the document
                Page newPage = doc.Pages.Add();

                // Set the new page size to 500 x 500 points
                newPage.SetPageSize(500, 500);

                // Save the updated PDF as TwoBlankSized.pdf
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}