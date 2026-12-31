// Export PDF Form Data to FDF using Aspose.Pdf.Facades.Form
//
// Demonstrates how to bind a PDF containing form fields, export the filled form data to an FDF
// file, and release resources using the Aspose.Pdf.Facades.Form class.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "DemoForm.pdf";
        const string fdfPath = "FormData.fdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Create a Form object and bind the PDF containing the form fields
        Form form = new Form();
        form.BindPdf(pdfPath);

        // Export the form data to an FDF file using a FileStream
        using (FileStream fdfStream = new FileStream(fdfPath, FileMode.Create, FileAccess.Write))
        {
            form.ExportFdf(fdfStream);
        }

        // Release resources held by the Form object
        form.Close();

        Console.WriteLine($"Form data exported to '{fdfPath}'.");
    }
}