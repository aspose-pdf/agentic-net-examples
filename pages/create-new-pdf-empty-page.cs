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