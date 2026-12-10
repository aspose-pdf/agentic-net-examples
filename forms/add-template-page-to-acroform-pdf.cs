// Add Template Page to AcroForm PDF
//
// Shows how to load an existing AcroForm PDF, duplicate its first page as a template for a second
// record, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "templated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing AcroForm PDF
        using (Document doc = new Document(inputPath))
        {
            // Assume the first page contains the form fields to be reused
            Page sourcePage = doc.Pages[1];

            // Add a copy of the source page as a new page (template for a second record)
            doc.Pages.Add(sourcePage);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Templated PDF saved to '{outputPath}'.");
    }
}