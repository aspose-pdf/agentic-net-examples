// Create a New PDF with an Empty Page
//
// Shows how to create a new PDF document, add a blank page, and save the file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add an empty page (default page size)
            doc.Pages.Add();

            // Save the document to a file
            doc.Save("new_document.pdf");
        }

        Console.WriteLine("PDF created and saved as 'new_document.pdf'.");
    }
}