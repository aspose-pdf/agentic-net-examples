// Create PDF with Centered Window and Title Display
//
// Demonstrates how to create a PDF, add a blank page, set the viewer window to open centered,
// enable display of the document title, and save the file.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            doc.Pages.Add();

            // Set the window to be centered when opened
            doc.CenterWindow = true;

            // Instruct PDF viewers to display the document title in the title bar
            doc.DisplayDocTitle = true;

            // Save the PDF to the specified file name
            doc.Save("CenteredTitle.pdf");
        }

        Console.WriteLine("PDF created and saved as 'CenteredTitle.pdf'.");
    }
}