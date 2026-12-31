// Count PDF Form Fields and Write to Text File
//
// Demonstrates how to bind a PDF using Aspose.Pdf.Facades.Form, count the interactive form fields,
// and save the count to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputTxt = "fieldcount.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Bind the PDF to the Form facade
            using (var form = new Form())
            {
                form.BindPdf(pdfPath);

                // Retrieve the field names collection and count them
                int fieldCount = form.FieldNames?.Length ?? 0;

                // Write the count to a text file
                File.WriteAllText(outputTxt, fieldCount.ToString());

                Console.WriteLine($"Field count ({fieldCount}) written to '{outputTxt}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
