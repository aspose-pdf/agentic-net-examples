using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "sized9.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document pdf = new Document(inputPath);

        // Ensure the document has at least 9 pages
        if (pdf.Pages.Count < 9)
        {
            Console.Error.WriteLine("The PDF does not contain a page 9.");
            return;
        }

        // Get page 9 (1‑based index)
        Page page = pdf.Pages[9];

        // Original dimensions
        double originalWidth = page.PageInfo.Width;
        double originalHeight = page.PageInfo.Height;

        // Calculate the new dimensions (110% width, 120% height)
        double newWidth = originalWidth * 1.10;
        double newHeight = originalHeight * 1.20;

        // Apply the new size via PageInfo
        page.PageInfo.Width = newWidth;
        page.PageInfo.Height = newHeight;

        // Save the modified PDF
        pdf.Save(outputPath);

        Console.WriteLine($"Page 9 resized and saved to '{outputPath}'.");
    }
}
