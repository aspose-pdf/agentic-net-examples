// Extract Table List with Page Numbers from PDF
//
// Loads a PDF, checks for tagged content, uses TableAbsorber to locate tables on each page, and
// writes each table's identifier (or placeholder) with its page number to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // TableAbsorber resides in Aspose.Pdf namespace, but include for clarity

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "tables_list.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPdfPath))
            {
                // The Document.IsTagged property does not exist.  Determine whether the PDF is tagged
                // by checking the TaggedContent property – it will be null for non‑tagged PDFs.
                if (doc.TaggedContent == null)
                {
                    Console.WriteLine("Document is not tagged. No table structure information available.");
                    return;
                }

                // Use TableAbsorber (core API) to locate tables on each page.  This avoids the
                // non‑existent TableElement.PageNumber property.
                using (StreamWriter writer = new StreamWriter(outputTxtPath, false))
                {
                    for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
                    {
                        TableAbsorber absorber = new TableAbsorber();
                        absorber.Visit(doc.Pages[pageIndex]);

                        foreach (AbsorbedTable table in absorber.TableList)
                        {
                            // Table identifier – the tagged‑structure API provides AlternativeText, but
                            // TableAbsorber does not expose it.  Use a placeholder when no identifier is
                            // available.
                            string identifier = "(no identifier)";

                            writer.WriteLine($"Table: {identifier} - Page {pageIndex}");
                        }
                    }
                }

                Console.WriteLine($"Table list written to '{outputTxtPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
