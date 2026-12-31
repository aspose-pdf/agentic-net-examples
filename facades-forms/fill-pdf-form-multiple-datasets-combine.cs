// Fill PDF Form from DataTable Rows and Merge into Combined PDF
//
// Demonstrates using Aspose.Pdf's AutoFiller to populate a PDF form with each DataTable row, then
// merging the filled pages into a single PDF for each dataset.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Data;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Path to the PDF form template (must contain form fields that match the DataTable column names)
        const string templatePath = "template.pdf";

        // Output directory for the combined PDFs (one per dataset)
        const string outputDir = "CombinedOutputs";

        // Ensure the template exists
        if (!File.Exists(templatePath))
        {
            Console.Error.WriteLine($"Template not found: {templatePath}");
            return;
        }

        // Create output directory if it does not exist
        Directory.CreateDirectory(outputDir);

        // -----------------------------------------------------------------
        // Create several synthetic DataTables – each represents a separate dataset
        // -----------------------------------------------------------------
        DataTable[] dataSets = new DataTable[3];

        // Dataset 1
        DataTable dt1 = new DataTable("Employees");
        dt1.Columns.Add("Name", typeof(string));
        dt1.Columns.Add("Position", typeof(string));
        dt1.Columns.Add("Salary", typeof(decimal));
        dt1.Rows.Add("Alice Johnson", "Manager", 85000);
        dt1.Rows.Add("Bob Smith", "Developer", 72000);
        dataSets[0] = dt1;

        // Dataset 2
        DataTable dt2 = new DataTable("Products");
        dt2.Columns.Add("ProductID", typeof(int));
        dt2.Columns.Add("ProductName", typeof(string));
        dt2.Columns.Add("Price", typeof(decimal));
        dt2.Rows.Add(101, "Laptop", 1199.99m);
        dt2.Rows.Add(102, "Smartphone", 799.49m);
        dt2.Rows.Add(103, "Tablet", 459.00m);
        dataSets[1] = dt2;

        // Dataset 3
        DataTable dt3 = new DataTable("Students");
        dt3.Columns.Add("StudentID", typeof(int));
        dt3.Columns.Add("FullName", typeof(string));
        dt3.Columns.Add("GPA", typeof(double));
        dt3.Rows.Add(2001, "Carol White", 3.8);
        dt3.Rows.Add(2002, "David Brown", 3.5);
        dataSets[2] = dt3;

        // -----------------------------------------------------------------
        // Process each DataTable: fill the template with a fresh AutoFiller,
        // then merge all filled instances into a single PDF for that dataset.
        // -----------------------------------------------------------------
        for (int dsIndex = 0; dsIndex < dataSets.Length; dsIndex++)
        {
            DataTable currentTable = dataSets[dsIndex];

            // The merged document that will contain all filled pages for this dataset
            using (Document mergedDoc = new Document())
            {
                // Iterate over each DataRow in the DataTable.
                foreach (DataRow row in currentTable.Rows)
                {
                    // Build a temporary DataTable that contains only this row.
                    DataTable singleRowTable = currentTable.Clone(); // copies schema
                    singleRowTable.ImportRow(row);

                    // Fill the template using AutoFiller (BindPdf -> ImportDataTable -> Save)
                    using (AutoFiller filler = new AutoFiller())
                    {
                        filler.BindPdf(templatePath);
                        filler.ImportDataTable(singleRowTable);

                        using (MemoryStream filledStream = new MemoryStream())
                        {
                            filler.Save(filledStream);
                            filler.Close(); // optional because of using, but keeps semantics clear
                            filledStream.Position = 0;

                            // Load the filled PDF into a Document so we can merge its pages
                            using (Document filledDoc = new Document(filledStream))
                            {
                                mergedDoc.Pages.Add(filledDoc.Pages);
                            }
                        }
                    }
                }

                // Save the combined PDF for this dataset.
                string outputPath = Path.Combine(outputDir, $"Combined_Dataset_{dsIndex + 1}.pdf");
                mergedDoc.Save(outputPath);
                Console.WriteLine($"Dataset {dsIndex + 1} combined PDF saved to '{outputPath}'.");
            }
        }
    }
}
