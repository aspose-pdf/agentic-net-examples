// Bind AcroForm PDF to AutoFiller and Populate from DataTable
//
// Demonstrates binding an existing AcroForm PDF to AutoFiller, importing field values from a
// DataTable, and saving the filled PDF to disk.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.Data;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for the source AcroForm PDF and the filled output PDF
        const string inputPdfPath  = "template_acroform.pdf";
        const string outputPdfPath = "filled_output.pdf";

        // Verify that the source PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Source PDF not found: {inputPdfPath}");
            return;
        }

        // Create a synthetic DataTable with column names matching the form field names
        DataTable formData = new DataTable();
        formData.Columns.Add("FirstName", typeof(string));
        formData.Columns.Add("LastName",  typeof(string));
        formData.Columns.Add("Email",     typeof(string));
        formData.Columns.Add("Phone",     typeof(string));
        formData.Rows.Add("John", "Doe", "john.doe@example.com", "555-1234");

        // Load the AcroForm PDF and bind it to AutoFiller
        using (Document pdfDoc = new Document(inputPdfPath))
        using (AutoFiller filler = new AutoFiller())
        {
            // Bind the loaded PDF document to the filler
            filler.BindPdf(pdfDoc);

            // Import the DataTable – each column name must match a field PartialName
            filler.ImportDataTable(formData);

            // Save the filled PDF to disk. The Save method of AutoFiller writes the
            // changes back into the bound Document and then persists it.
            filler.Save(outputPdfPath);

            // Close releases resources; after this the Document can still be used
            // (but we are done with it here).
            filler.Close();
        }

        Console.WriteLine($"Filled PDF saved to '{outputPdfPath}'.");
    }
}
